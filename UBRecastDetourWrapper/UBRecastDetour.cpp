#include "UBRecastDetour.h"
#include "BallisticHelpers.h"
#include <DetourCommon.h>

UBRecastDetour::UBRecastDetour(std::string data_directory, unsigned int landblock) {
	_data_dir = data_directory;
	_landblock = landblock;
	_last_error = "null";
	srand(time(NULL));
}

UBRecastDetour::~UBRecastDetour() {
	if (m_chf) {
		rcFreeCompactHeightfield(m_chf);
		m_chf = 0;
	}
	if (m_solid) {
		rcFreeHeightField(m_solid);
		m_solid = 0;
	}
	if (m_triareas) {
		delete[] m_triareas;
		m_triareas = 0;
	}
	if (m_cset) {
		rcFreeContourSet(m_cset);
		m_cset = 0;
	}
	if (m_pmesh) {
		rcFreePolyMesh(m_pmesh);
		m_pmesh = 0;
	}
	if (m_dmesh) {
		rcFreePolyMeshDetail(m_dmesh);
		m_dmesh = 0;
	}
	if (m_navQuery) {
		dtFreeNavMeshQuery(m_navQuery);
		m_navQuery = 0;
	}
	if (m_navMesh) {
		dtFreeNavMesh(m_navMesh);
		m_navMesh = 0;
	}
}

std::string UBRecastDetour::GetLastError() {
	return _last_error;
}

bool file_exists(const char* fileName) {
	std::ifstream infile(fileName);
	return infile.good();
}

bool UBRecastDetour::LoadOrBuild(std::string objData) {
	if (file_exists(NavMeshPath().c_str()) && LoadNavMeshFromFile(NavMeshPath().c_str())) {
		std::cout << "did load from file\n";
		return true;
	}

	if (!LoadGeometry(objData)) {
		_last_error = "Unable to LoadGeometry: " + _last_error;
		return false;
	}

	if (!BuildNavMesh()) {
		_last_error = "Unable to BuildNavMesh: " + _last_error;
		return false;
	}

	if (!BuildOffMeshConnections()) {
		_last_error = "Unable to BuildOffMeshConnections: " + _last_error;
		return false;
	}

	if (!BuildDetour()) {
		_last_error = "Unable to BuildDetour: " + _last_error;
		return false;
	}

	return true;
}

bool UBRecastDetour::LoadGeometry(std::string objData) {
	m_mesh = new StringObjMeshLoader();

	if (!m_mesh) {
		_last_error = "Out of memory \'m_mesh\'.";
		return false;
	}

	if (!m_mesh->load(objData)) {
		_last_error = m_mesh->_last_error;
		return false;
	}

	rcCalcBounds(m_mesh->getVerts(), m_mesh->getVertCount(), m_meshBMin, m_meshBMax);

	return true;
}

bool UBRecastDetour::BuildNavMesh() {
	const float* bmin = m_meshBMin;
	const float* bmax = m_meshBMax;
	const float* verts = m_mesh->getVerts();
	const int nverts = m_mesh->getVertCount();
	const int* tris = m_mesh->getTris();
	const int ntris = m_mesh->getTriCount();

	rcContext ctx = new rcContext(false);

	//
	// Step 1. Initialize build config.
	//

	// TODO: expose these? do we need to?
	memset(&m_cfg, 0, sizeof(m_cfg));
	m_cfg.cs = m_CellWidth; // cell width
	m_cfg.ch = m_CellHeight; // cell height
	m_cfg.walkableSlopeAngle = m_MaxSlope;
	m_cfg.walkableHeight = (int)ceilf(m_AgentHeight / m_cfg.ch);
	m_cfg.walkableClimb = (int)floorf(m_WalkableClimb / m_cfg.ch);
	m_cfg.walkableRadius = (int)ceilf(m_AgentRadius / m_cfg.cs);
	m_cfg.maxEdgeLen = (int)(12.0f / m_cfg.cs);
	m_cfg.maxSimplificationError = 1.3f;
	m_cfg.minRegionArea = (int)rcSqr(4.0f);		// Note: area = size*size
	m_cfg.mergeRegionArea = (int)rcSqr(64.0f);	// Note: area = size*size
	m_cfg.maxVertsPerPoly = (int)6;
	m_cfg.detailSampleDist = m_CellHeight * 6.0f;
	m_cfg.detailSampleMaxError = m_CellHeight * 1.0f;

	// Set the area where the navigation will be build.
	// Here the bounds of the input mesh are used, but the
	// area could be specified by an user defined box, etc.
	rcVcopy(m_cfg.bmin, bmin);
	rcVcopy(m_cfg.bmax, bmax);
	rcCalcGridSize(m_cfg.bmin, m_cfg.bmax, m_cfg.cs, &m_cfg.width, &m_cfg.height);

	//
	// Step 2. Rasterize input polygon soup.
	//

	// Allocate voxel heightfield where we rasterize our input data to.
	m_solid = rcAllocHeightfield();
	if (!m_solid) {
		_last_error = "Out of memory \'m_solid\'.";
		return false;
	}
	if (!rcCreateHeightfield(&ctx, *m_solid, m_cfg.width, m_cfg.height, m_cfg.bmin, m_cfg.bmax, m_cfg.cs, m_cfg.ch)) {
		_last_error = "Could not create solid heightfield.";
		return false;
	}

	// Allocate array that can hold triangle area types.
	// If you have multiple meshes you need to process, allocate
	// and array which can hold the max number of triangles you need to process.
	m_triareas = new unsigned char[ntris];
	if (!m_triareas) {
		_last_error = "Out of memory \'m_triareas\' (" + std::to_string(ntris) + ").";
		return false;
	}

	// Find triangles which are walkable based on their slope and rasterize them.
	// If your input data is multiple meshes, you can transform them here, calculate
	// the are type for each of the meshes and rasterize them.
	memset(m_triareas, 0, ntris * sizeof(unsigned char));
	rcMarkWalkableTriangles(&ctx, m_cfg.walkableSlopeAngle, verts, nverts, tris, ntris, m_triareas);
	if (!rcRasterizeTriangles(&ctx, verts, nverts, tris, m_triareas, ntris, *m_solid, m_cfg.walkableClimb)) {
		_last_error = "Could not rasterize triangles.";
		return false;
	}

	delete[] m_triareas;
	m_triareas = 0;

	//
	// Step 3. Filter walkables surfaces.
	//

	// Once all geoemtry is rasterized, we do initial pass of filtering to
	// remove unwanted overhangs caused by the conservative rasterization
	// as well as filter spans where the character cannot possibly stand.
	rcFilterLowHangingWalkableObstacles(&ctx, m_cfg.walkableClimb, *m_solid);
	//rcFilterLedgeSpans(&ctx, m_cfg.walkableHeight, m_cfg.walkableClimb, *m_solid);
	rcFilterWalkableLowHeightSpans(&ctx, m_cfg.walkableHeight, *m_solid);


	//
	// Step 4. Partition walkable surface to simple regions.
	//

	// Compact the heightfield so that it is faster to handle from now on.
	// This will result more cache coherent data as well as the neighbours
	// between walkable cells will be calculated.
	m_chf = rcAllocCompactHeightfield();
	if (!m_chf) {
		_last_error = "Out of memory \'chf\'.";
		return false;
	}
	if (!rcBuildCompactHeightfield(&ctx, m_cfg.walkableHeight, m_cfg.walkableClimb, *m_solid, *m_chf)) {
		_last_error = "Could not build compact data.";
		return false;
	}

	rcFreeHeightField(m_solid);
	m_solid = 0;

	// Erode the walkable area by agent radius.
	if (!rcErodeWalkableArea(&ctx, m_cfg.walkableRadius, *m_chf)) {
		_last_error = "Could not erode.";
		return false;
	}


	// Prepare for region partitioning, by calculating distance field along the walkable surface.
	if (!rcBuildDistanceField(&ctx, *m_chf)) {
		_last_error = "Could not build distance field.";
		return false;
	}

	// Partition the walkable surface into simple regions without holes.
	if (!rcBuildRegions(&ctx, *m_chf, 0, m_cfg.minRegionArea, m_cfg.mergeRegionArea)) {
		_last_error = "Could not build watershed regions.";
		return false;
	}

	//
	// Step 5. Trace and simplify region contours.
	//

	// Create contours.
	m_cset = rcAllocContourSet();
	if (!m_cset) {
		_last_error = "Out of memory \'cset\'.";
		return false;
	}
	if (!rcBuildContours(&ctx, *m_chf, m_cfg.maxSimplificationError, m_cfg.maxEdgeLen, *m_cset)) {
		_last_error = "Could not create contours.";
		return false;
	}

	//
	// Step 6. Build polygons mesh from contours.
	//

	// Build polygon navmesh from the contours.
	m_pmesh = rcAllocPolyMesh();
	if (!m_pmesh) {
		_last_error = "Out of memory \'pmesh\'.";
		return false;
	}
	if (!rcBuildPolyMesh(&ctx, *m_cset, m_cfg.maxVertsPerPoly, *m_pmesh)) {
		_last_error = "Could not triangulate contours.";
		return false;
	}

	//
	// Step 7. Create detail mesh which allows to access approximate height on each polygon.
	//

	m_dmesh = rcAllocPolyMeshDetail();
	if (!m_dmesh) {
		_last_error = "Out of memory \'pmdtl\'.";
		return false;
	}

	if (!rcBuildPolyMeshDetail(&ctx, *m_pmesh, *m_chf, m_cfg.detailSampleDist, m_cfg.detailSampleMaxError, *m_dmesh)) {
		_last_error = "Could not build detail mesh.";
		return false;
	}

	return true;
}

bool UBRecastDetour::BuildOffMeshConnections() {
	//
	// Build OffMesh Connections
	//
	//*
	// loop through navmesh polys
	// in this first loop through, we look for possible jump point locations
	// we also record jump down locations for each jump point
	for (int i = 0; i < m_pmesh->npolys; ++i) {
		const unsigned short* p = &m_pmesh->polys[i * m_pmesh->nvp * 2];

		const float* orig = m_pmesh->bmin;
		float height = 0.2f;
		// loop through poly vertices
		for (int j = 0; j < m_pmesh->nvp; ++j) {
			if (p[j] == RC_MESH_NULL_IDX) break;
			if ((p[m_pmesh->nvp + j] & 0x8000) == 0) continue;
			const int nj = (j + 1 >= m_pmesh->nvp || p[j + 1] == RC_MESH_NULL_IDX) ? 0 : j + 1;
			const unsigned short* v1 = &m_pmesh->verts[p[j] * 3];
			const unsigned short* v2 = &m_pmesh->verts[p[nj] * 3];

			// these two points form an edge on our navmesh that has no neighbors
			float p1[3] = { orig[0] + v1[0] * m_pmesh->cs, orig[1] + (v1[1] + 1) * m_pmesh->ch + 0.1f, orig[2] + v1[2] * m_pmesh->cs };
			float p2[3] = { orig[0] + v2[0] * m_pmesh->cs, orig[1] + (v2[1] + 1) * m_pmesh->ch + 0.1f, orig[2] + v2[2] * m_pmesh->cs };

			// slopes dont ever seem to be a good jump point, so we skip those
			if (fabsf(p1[1] - p2[1]) > 0.01f)
				continue;

			float m[3] = { 0, 0, 0 };
			float dst_top[3] = { 0, 0, 0 };
			float dst_btm[3] = { 0, 0, 0 };
			float tm = 0;

			// raycast down to find point on level geometry
			float c_top[3] = { p1[0], p1[1] + 1.0f, p1[2] };
			float c_bot[3] = { p1[0], p1[1] - 20.0f, p1[2] };
			if (!m_mesh->raycastMesh(c_top, c_bot, tm))
				continue;

			p1[1] = (c_top[1] + (c_bot[1] - c_top[1]) * tm) + 0.01f;
			p2[1] = (c_top[1] + (c_bot[1] - c_top[1]) * tm) + 0.01f;

			if (jumpPointIsClear(p1, p2, m, dst_top, dst_btm)) {
				// check that this isnt on the ceiling...
				if (getMeshBoundsMax()[1] - 4.0f <= m[1])
					continue;

				possible_jumps[(possible_jumps_len * 3)] = m[0];
				possible_jumps[(possible_jumps_len * 3) + 1] = m[1];
				possible_jumps[(possible_jumps_len * 3) + 2] = m[2];
				possible_jumps_regs[possible_jumps_len] = m_pmesh->regs[i];
				possible_jumps_len++;

				// using the line downwards above, we find the first floor below us that we collide with and mark it as a jump landing spot
				float tmin = 0;
				if (m_mesh->raycastMesh(dst_top, dst_btm, tmin)) {
					float dst_f[3] = { dst_btm[0], (dst_top[1] + (dst_btm[1] - dst_top[1]) * tmin) + 0.01f, dst_btm[2] };
					bool skip = false;

					// check that we dont already have a jumpdown from this region to the landing spot
					for (int x = 0; x < jump_downs_len; x++) {
						float dist_top = sqrtf(powf(jump_downs_pos[x * 6] - m[0], 2) + powf(jump_downs_pos[x * 6 + 2] - m[2], 2));
						float dist_btm = sqrtf(powf(jump_downs_pos[x * 6 + 3] - dst_f[0], 2) + powf(jump_downs_pos[x * 6 + 5] - dst_f[2], 2));

						if (dist_top < 8.0f && dist_btm < 8.0f && fabsf(jump_downs_pos[x * 6 + 1] - m[1]) < 2.0f && fabsf(jump_downs_pos[x * 6 + 4] - dst_f[1]) < 2.0f) {
							skip = true;
							break;
						}
						if (jump_downs_regs[x] == m_pmesh->regs[i] && dist_top < 8.0f && fabsf(jump_downs_pos[x * 6 + 1] - m[1]) < 2.0f) {
							skip = true;
							break;
						}
					}

					if (skip)
						continue;

					jump_downs_pos[(jump_downs_len * 6)] = m[0];
					jump_downs_pos[(jump_downs_len * 6) + 1] = m[1];
					jump_downs_pos[(jump_downs_len * 6) + 2] = m[2];
					jump_downs_pos[(jump_downs_len * 6) + 3] = dst_f[0];
					jump_downs_pos[(jump_downs_len * 6) + 4] = dst_f[1];
					jump_downs_pos[(jump_downs_len * 6) + 5] = dst_f[2];
					jump_downs_regs[jump_downs_len] = m_pmesh->regs[i];
					jump_downs_len++;

					short ff = 0;
					unsigned char dir = canMakeJump(dst_f, m, ff) ? 1 : 0;
					m_mesh->addOffMeshConnection(m, dst_f, 1.0f, dir, SAMPLE_POLYAREA_JUMP_DOWN, SAMPLE_POLYFLAGS_JUMP);
				}
			}
		}
	}

	//*
	// record connections between regions, to avoid duplicate region<->region jumps later
	for (int i = 0; i < m_cset->nconts; ++i) {
		const rcContour* cont = &m_cset->conts[i];
		for (int j = 0; j < cont->nverts; ++j) {
			const int* v = &cont->verts[j * 4];
			if (v[3] == 0 || (unsigned short)v[3] < cont->reg) continue;
			const rcContour* cont2 = findContourFromSet(*m_cset, (unsigned short)v[3]);
			if (cont2) {
				bool found_match = false;
				for (int x = 0; x < region_conns_len; x++) {
					if (region_conns[x * 2] == cont->reg && region_conns[x * 2 + 1] == cont2->reg) {
						found_match = true;
						break;
					}
				}

				if (found_match)
					continue;

				region_conns[region_conns_len * 2] = cont->reg;
				region_conns[region_conns_len * 2 + 1] = cont2->reg;
				region_conns_len++;
			}
		}
	}

	// try and find connections between possible jump points in different regions
	for (int i = 0; i < possible_jumps_len; i++) {
		float* start_point = &possible_jumps[i * 3];

		for (int j = 0; j < possible_jumps_len; j++) {
			if (possible_jumps_regs[i] == possible_jumps_regs[j] || i == j)
				continue;

			float* target_point = &possible_jumps[j * 3];
			float dist = sqrtf(powf(target_point[0] - start_point[0], 2) + powf(target_point[1] - start_point[1], 2) + powf(target_point[2] - start_point[2], 2));

			// dumb max jump length, need actual jump physics
			if (dist > 11)
				continue;

			float hitTime = 0;
			float rsp[3] = { start_point[0], start_point[1], start_point[2] };
			float rtp[3] = { target_point[0], target_point[1], target_point[2] };

			short flags = 0;
			if (canMakeJump(rsp, rtp, flags)) {
				bool skip = false;
				bool do_conn_replace = false;
				int conn_replacement_index = 0;

				// record used connections between regions, and only allow for one per
				// this overwrites previous connections if a new connection is shorter
				for (int x = 0; x < used_conn_len; x++) {
					if ((used_conns[x * 2] == possible_jumps_regs[i] && used_conns[x * 2 + 1] == possible_jumps_regs[j]) ||
						(used_conns[x * 2] == possible_jumps_regs[j] && used_conns[x * 2 + 1] == possible_jumps_regs[i])) {
						// if these jump point regions are directly connected, no need to define a jump point
						// todo: this would be better to check against sets of connects regions, instead of just a single directly connected pair
						for (int y = 0; y < region_conns_len; y++) {
							if ((used_conns[x * 2] == region_conns[y * 2] && used_conns[x * 2 + 1] == region_conns[y * 2 + 1]) ||
								(used_conns[x * 2] == region_conns[y * 2 + 1] && used_conns[x * 2 + 1] == region_conns[y * 2])) {

								skip = true;
								break;
							}
						}

						if (used_conns_dist[x] <= dist) {
							skip = true;
							break;
						}
						else {
							conn_replacement_index = x;
							do_conn_replace = true;
							used_conns_dist[conn_replacement_index] = dist;
						}
					}
				}


				if (skip)
					continue;

				if (do_conn_replace) {
					used_conns[conn_replacement_index * 2] = possible_jumps_regs[i];
					used_conns[conn_replacement_index * 2 + 1] = possible_jumps_regs[j];
					used_conns_jumps[conn_replacement_index * 2] = i;
					used_conns_jumps[conn_replacement_index * 2 + 1] = j;
				}
				else {
					used_conns[used_conn_len * 2] = possible_jumps_regs[i];
					used_conns[used_conn_len * 2 + 1] = possible_jumps_regs[j];
					used_conns_jumps[used_conn_len * 2] = i;
					used_conns_jumps[used_conn_len * 2 + 1] = j;
					used_conns_dist[used_conn_len] = dist;
					used_conn_len++;
				}
			}
		}
	}

	// now we can loop through all of our jump connections and actually add them as off mesh connections
	// todo: needs jump physics check from start->end and end->start to set proper bidirectionality
	for (int i = 0; i < used_conn_len; i++) {
		bool skip = false;
		// check if these regions are directly connected, if so we can skip the jump
		// this skips things like pits we can easily walk around
		for (int y = 0; y < region_conns_len; y++) {
			if ((used_conns[i * 2] == region_conns[y * 2] && used_conns[i * 2 + 1] == region_conns[y * 2 + 1]) ||
				(used_conns[i * 2 + 1] == region_conns[y * 2] && used_conns[i * 2] == region_conns[y * 2 + 1])) {
				skip = true;
				break;
			}
		}

		if (skip)
			continue;

		float* start = &possible_jumps[used_conns_jumps[i * 2] * 3];
		float* end = &possible_jumps[used_conns_jumps[i * 2 + 1] * 3];
		tryMakeOffMeshconnections(start, end);
	}

	rcFreeCompactHeightfield(m_chf);
	m_chf = 0;
	rcFreeContourSet(m_cset);
	m_cset = 0;

	return true;
}

bool UBRecastDetour::BuildDetour() {

	// Update poly flags from areas.
	for (int i = 0; i < m_pmesh->npolys; ++i)
	{
		if (m_pmesh->areas[i] == RC_WALKABLE_AREA)
			m_pmesh->areas[i] = SAMPLE_POLYAREA_GROUND;

		if (m_pmesh->areas[i] == SAMPLE_POLYAREA_GROUND ||
			m_pmesh->areas[i] == SAMPLE_POLYAREA_GRASS ||
			m_pmesh->areas[i] == SAMPLE_POLYAREA_ROAD)
		{
			m_pmesh->flags[i] = SAMPLE_POLYFLAGS_WALK;
		}
		else if (m_pmesh->areas[i] == SAMPLE_POLYAREA_WATER)
		{
			//m_pmesh->flags[i] = SAMPLE_POLYFLAGS_SWIM;
		}
		else if (m_pmesh->areas[i] == SAMPLE_POLYAREA_DOOR)
		{
			m_pmesh->flags[i] = SAMPLE_POLYFLAGS_WALK | SAMPLE_POLYFLAGS_DOOR;
		}
		else if (m_pmesh->areas[i] == SAMPLE_POLYAREA_JUMP_SMALL ||
			m_pmesh->areas[i] == SAMPLE_POLYAREA_JUMP_MEDIUM ||
			m_pmesh->areas[i] == SAMPLE_POLYAREA_JUMP_LARGE ||
			m_pmesh->areas[i] == SAMPLE_POLYAREA_JUMP_DOWN)
		{
			m_pmesh->flags[i] = m_pmesh->flags[i] | SAMPLE_POLYFLAGS_JUMP;
		}
	}

	dtNavMeshCreateParams params;
	memset(&params, 0, sizeof(params));
	params.verts = m_pmesh->verts;
	params.vertCount = m_pmesh->nverts;
	params.polys = m_pmesh->polys;
	params.polyAreas = m_pmesh->areas;
	params.polyFlags = m_pmesh->flags;
	params.polyCount = m_pmesh->npolys;
	params.nvp = m_pmesh->nvp;
	params.detailMeshes = m_dmesh->meshes;
	params.detailVerts = m_dmesh->verts;
	params.detailVertsCount = m_dmesh->nverts;
	params.detailTris = m_dmesh->tris;
	params.detailTriCount = m_dmesh->ntris;
	params.offMeshConVerts = m_mesh->getOffMeshConnectionVerts();
	params.offMeshConRad = m_mesh->getOffMeshConnectionRads();
	params.offMeshConDir = m_mesh->getOffMeshConnectionDirs();
	params.offMeshConAreas = m_mesh->getOffMeshConnectionAreas();
	params.offMeshConFlags = m_mesh->getOffMeshConnectionFlags();
	params.offMeshConUserID = m_mesh->getOffMeshConnectionId();
	params.offMeshConCount = m_mesh->getOffMeshConnectionCount();
	params.walkableHeight = m_AgentHeight;
	params.walkableRadius = m_AgentRadius;
	params.walkableClimb = m_WalkableClimb;
	rcVcopy(params.bmin, m_pmesh->bmin);
	rcVcopy(params.bmax, m_pmesh->bmax);
	params.cs = m_CellWidth;
	params.ch = m_CellHeight;
	params.buildBvTree = true;

	unsigned char* navData = 0;
	int navDataSize = 0;
	if (!dtCreateNavMeshData(&params, &navData, &navDataSize)) {
		_last_error = "Could not build Detour navmesh.";
		return false;
	}

	m_navMesh = dtAllocNavMesh();
	if (!m_navMesh) {
		dtFree(navData);
		_last_error = "Could not create Detour navmesh";
		return false;
	}

	dtStatus status;

	status = m_navMesh->init(navData, navDataSize, DT_TILE_FREE_DATA);
	if (dtStatusFailed(status)) {
		dtFree(navData);
		_last_error = "Could not init Detour navmesh";
		return false;
	}

	m_navQuery = dtAllocNavMeshQuery();
	status = m_navQuery->init(m_navMesh, 2048);
	if (dtStatusFailed(status)) {
		_last_error = "Could not init Detour navmesh query";
		return false;
	}

	/*
	if (m_mesh) {
		delete m_mesh;
	}
	if (m_chf) {
		rcFreeCompactHeightfield(m_chf);
		m_chf = 0;
	}
	if (m_solid) {
		rcFreeHeightField(m_solid);
		m_solid = 0;
	}
	if (m_triareas) {
		delete[] m_triareas;
		m_triareas = 0;
	}
	if (m_chf) {
		rcFreeCompactHeightfield(m_chf);
		m_chf = 0;
	}
	if (m_cset) {
		rcFreeContourSet(m_cset);
		m_cset = 0;
	}
	if (m_pmesh) {
		rcFreePolyMesh(m_pmesh);
		m_pmesh = 0;
	}
	if (m_dmesh) {
		rcFreePolyMeshDetail(m_dmesh);
		m_dmesh = 0;
	}
	*/

	return true;
}

int UBRecastDetour::GetPathVertCount() {
	return m_path.Count;
}

bool UBRecastDetour::FindPath(const float* pStartPos, const float* pEndPos) {
	dtStatus status;
	float pExtents[3] = { 5.0f, 3.0f, 5.0f }; // size of box around start/end points to look for nav polygons
	dtPolyRef StartPoly;
	float StartNearest[3];
	dtPolyRef EndPoly;
	float EndNearest[3];
	int nPathCount = 0;

	// setup the filter
	dtQueryFilter Filter = dtQueryFilter();
	Filter.setIncludeFlags(SAMPLE_POLYFLAGS_ALL ^ SAMPLE_POLYFLAGS_DISABLED);
	Filter.setExcludeFlags(0);

	// find the start polygon
	status = m_navQuery->findNearestPoly(pStartPos, pExtents, &Filter, &StartPoly, StartNearest);
	if ((status & DT_FAILURE) || (status & DT_STATUS_DETAIL_MASK)) {
		_last_error = "Could not find start polygon";
		return false;
	}


	// find the end polygon
	status = m_navQuery->findNearestPoly(pEndPos, pExtents, &Filter, &EndPoly, EndNearest);
	//status = m_navQuery->findRandomPoint(&Filter, frand, &EndPoly, EndNearest);
	//status = m_navQuery->findRandomPointAroundCircle(StartPoly, pStartPos, 80.0f + (frand() * 50.0f), &Filter, frand, &EndPoly, EndNearest);
	if ((status & DT_FAILURE) || (status & DT_STATUS_DETAIL_MASK)) {
		_last_error = "Could not find end polygon";
		return false;
	}


	std::cout << "StartPos: " << pStartPos[0] << "," << pStartPos[1] << "," << pStartPos[2] << "  " << "EndPos: " << pEndPos[0] << "," << pEndPos[1] << "," << pEndPos[2] << "  " << "StartPoly: " << StartPoly << " EndPoly: " << EndPoly << "\n";

	status = m_navQuery->findPath(StartPoly, EndPoly, StartNearest, EndNearest, &Filter, PolyPath, &nPathCount, MAX_PATHPOLY);
	if ((status & DT_STATUS_DETAIL_MASK)) {
		if ((status & DT_INVALID_PARAM))
			_last_error = "DT_INVALID_PARAM";
		if ((status & DT_BUFFER_TOO_SMALL))
			_last_error = "DT_BUFFER_TOO_SMALL";
		if ((status & DT_OUT_OF_NODES))
			_last_error = "DT_OUT_OF_NODES";
		if ((status & DT_PARTIAL_RESULT))
			_last_error = "DT_PARTIAL_RESULT";
		if ((status & DT_ALREADY_OCCUPIED))
			_last_error = "DT_ALREADY_OCCUPIED";
		return false;
	}
	if ((status & DT_FAILURE)) {
		_last_error = "Could not create path: failure";
		return false;
	}
	if (nPathCount == 0) {
		_last_error = "Could not find path";
		return false;
	}

	///////////////
	m_navQuery->findPath(StartPoly, EndPoly, pStartPos, pEndPos, &Filter, PolyPath, &nPathCount, MAX_PATHPOLY);

	int m_nsmoothPath = 0;
	unsigned short flags = 0;

	if (nPathCount)
	{
		// Iterate over the path to find smooth path on the detail mesh surface.
		memcpy(polys, PolyPath, sizeof(dtPolyRef) * nPathCount);
		int npolys = nPathCount;

		float iterPos[3], targetPos[3];
		status = m_navQuery->closestPointOnPoly(StartPoly, pStartPos, iterPos, 0);
		status = m_navQuery->closestPointOnPoly(polys[npolys - 1], pEndPos, targetPos, 0);

		static const float STEP_SIZE = 1.0f;
		static const float SLOP = 0.001f;

		m_nsmoothPath = 0;

		dtVcopy(&m_smoothPath[m_nsmoothPath * 3], iterPos);
		status = m_navQuery->getAttachedNavMesh()->getPolyFlags(StartPoly, &flags);
		m_smoothFlags[m_nsmoothPath] = flags;
		m_nsmoothPath++;

		// Move towards target a small advancement at a time until target reached or
		// when ran out of memory to store the path.
		while (npolys && m_nsmoothPath < MAX_PATHVERT)
		{
			// Find location to steer towards.
			float steerPos[3];
			unsigned char steerPosFlag;
			dtPolyRef steerPosRef;

			if (!getSteerTarget(m_navQuery, iterPos, targetPos, SLOP,
				polys, npolys, steerPos, steerPosFlag, steerPosRef))
				break;

			bool endOfPath = (steerPosFlag & DT_STRAIGHTPATH_END) ? true : false;
			bool offMeshConnection = (steerPosFlag & DT_STRAIGHTPATH_OFFMESH_CONNECTION) ? true : false;

			// Find movement delta.
			float delta[3], len;
			dtVsub(delta, steerPos, iterPos);
			len = dtMathSqrtf(dtVdot(delta, delta));
			// If the steer target is end of path or off-mesh link, do not move past the location.
			if ((endOfPath || offMeshConnection) && len < STEP_SIZE)
				len = 1;
			else
				len = STEP_SIZE / len;
			float moveTgt[3];
			dtVmad(moveTgt, iterPos, delta, len);

			// Move
			float result[3];
			dtPolyRef visited[16];
			int nvisited = 0;
			m_navQuery->moveAlongSurface(polys[0], iterPos, moveTgt, &Filter,
				result, visited, &nvisited, 16);

			npolys = fixupCorridor(polys, npolys, MAX_PATHPOLY, visited, nvisited);
			npolys = fixupShortcuts(polys, npolys, m_navQuery);

			float h = 0;
			m_navQuery->getPolyHeight(polys[0], result, &h);
			result[1] = h;
			dtVcopy(iterPos, result);

			// Handle end of path and off-mesh links when close enough.
			if (endOfPath && inRange(iterPos, steerPos, SLOP, 1.0f))
			{
				// Reached end of path.
				dtVcopy(iterPos, targetPos);
				if (m_nsmoothPath < MAX_PATHVERT)
				{
					dtVcopy(&m_smoothPath[m_nsmoothPath * 3], iterPos);
					m_smoothFlags[m_nsmoothPath] = SAMPLE_POLYFLAGS_END;
					m_nsmoothPath++;
				}
				break;
			}
			else if (offMeshConnection && inRange(iterPos, steerPos, SLOP, 1.0f))
			{
				// Reached off-mesh connection.
				float startPos[3], endPos[3];

				// Advance the path up to and over the off-mesh connection.
				dtPolyRef prevRef = 0, polyRef = polys[0];
				int npos = 0;
				while (npos < npolys && polyRef != steerPosRef)
				{
					prevRef = polyRef;
					polyRef = polys[npos];
					npos++;
				}
				for (int i = npos; i < npolys; ++i)
					polys[i - npos] = polys[i];
				npolys -= npos;

				// Handle the connection.
				dtStatus status = m_navMesh->getOffMeshConnectionPolyEndPoints(prevRef, polyRef, startPos, endPos);
				if (dtStatusSucceed(status))
				{
					const dtOffMeshConnection connection = *m_navMesh->getOffMeshConnectionByRef(polyRef);
					if (m_nsmoothPath < MAX_PATHVERT)
					{
						dtVcopy(&m_smoothPath[m_nsmoothPath * 3], startPos);
						m_smoothFlags[m_nsmoothPath] = SAMPLE_POLYFLAGS_JUMP;
						m_nsmoothPath++;
					}
					// Move position at the other side of the off-mesh link.
					dtVcopy(iterPos, endPos);
					//float eh = 0.0f;
					//m_navQuery->getPolyHeight(polys[0], iterPos, &eh);
					//iterPos[1] = eh;
				}
			}

			// Store results.
			if (m_nsmoothPath < MAX_PATHVERT)
			{
				dtVcopy(&m_smoothPath[m_nsmoothPath * 3], iterPos);
				status = m_navQuery->getAttachedNavMesh()->getPolyFlags(steerPosRef, &flags);
				m_smoothFlags[m_nsmoothPath] = SAMPLE_POLYFLAGS_WALK;
				m_nsmoothPath++;
			}
		}
	}

	if (m_nsmoothPath == 0) {
		_last_error = "Could not find path";
		return false;
	}

	// At this point we have our path.  Copy it to the path store
	for (int nVert = 0; nVert < m_nsmoothPath * 3; nVert++)
	{
		m_path.PosX[nVert] = m_smoothPath[(nVert * 3)];
		m_path.PosY[nVert] = m_smoothPath[(nVert * 3) + 1];
		m_path.PosZ[nVert] = m_smoothPath[(nVert * 3) + 2];
		m_path.Flags[nVert] = m_smoothFlags[nVert];
	}
	m_path.Count = m_nsmoothPath;

	return m_nsmoothPath;

}

PATHDATA UBRecastDetour::GetPath() {
	return m_path;
}


std::string UBRecastDetour::NavMeshPath() {
	return (_data_dir + "\\navmesh\\dmesh-" + int_to_hex(_landblock) + ".navmesh").c_str();
}

void UBRecastDetour::SaveNavMeshToFile() {
	if (!m_navMesh) return;

	FILE* fp;
	fopen_s(&fp, NavMeshPath().c_str(), "wb");
	if (!fp)
		return;

	// Store header.
	NavMeshSetHeader header;
	header.magic = NAVMESHSET_MAGIC;
	header.version = NAVMESHSET_VERSION;
	header.numTiles = 0;
	for (int i = 0; i < m_navMesh->getMaxTiles(); ++i)
	{
		const dtMeshTile* tile = m_navMesh->getTile(i);
		if (!tile || !tile->header || !tile->dataSize) continue;
		header.numTiles++;
	}
	memcpy(&header.params, m_navMesh->getParams(), sizeof(dtNavMeshParams));
	fwrite(&header, sizeof(NavMeshSetHeader), 1, fp);

	// Store tiles.
	for (int i = 0; i < m_navMesh->getMaxTiles(); ++i)
	{
		const dtMeshTile* tile = m_navMesh->getTile(i);
		if (!tile || !tile->header || !tile->dataSize) continue;

		NavMeshTileHeader tileHeader;
		tileHeader.tileRef = m_navMesh->getTileRef(tile);
		tileHeader.dataSize = tile->dataSize;
		fwrite(&tileHeader, sizeof(tileHeader), 1, fp);

		fwrite(tile->data, tile->dataSize, 1, fp);
	}

	fclose(fp);
}

bool UBRecastDetour::LoadNavMeshFromFile(std::string filePath) {
	FILE* fp = fopen(filePath.c_str(), "rb");
	if (!fp) return false;

	// Read header.
	NavMeshSetHeader header;
	size_t readLen = fread(&header, sizeof(NavMeshSetHeader), 1, fp);
	if (readLen != 1)
	{
		fclose(fp);
		return false;
	}
	if (header.magic != NAVMESHSET_MAGIC)
	{
		fclose(fp);
		return false;
	}
	if (header.version != NAVMESHSET_VERSION)
	{
		fclose(fp);
		return false;
	}

	m_navMesh = dtAllocNavMesh();
	if (!m_navMesh)
	{
		fclose(fp);
		dtFreeNavMesh(m_navMesh);
		m_navMesh = 0;
		return false;
	}
	dtStatus status = m_navMesh->init(&header.params);
	if (dtStatusFailed(status))
	{
		fclose(fp);
		dtFreeNavMesh(m_navMesh);
		m_navMesh = 0;
		return false;
	}

	// Read tiles.
	for (int i = 0; i < header.numTiles; ++i)
	{
		NavMeshTileHeader tileHeader;
		readLen = fread(&tileHeader, sizeof(tileHeader), 1, fp);
		if (readLen != 1)
		{
			fclose(fp);
			dtFreeNavMesh(m_navMesh);
			m_navMesh = 0;
			return false;
		}

		if (!tileHeader.tileRef || !tileHeader.dataSize)
			break;

		unsigned char* data = (unsigned char*)dtAlloc(tileHeader.dataSize, DT_ALLOC_PERM);
		if (!data) break;
		memset(data, 0, tileHeader.dataSize);
		readLen = fread(data, tileHeader.dataSize, 1, fp);
		if (readLen != 1)
		{
			dtFree(data);
			fclose(fp);
			dtFreeNavMesh(m_navMesh);
			m_navMesh = 0;
			return false;
		}

		m_navMesh->addTile(data, tileHeader.dataSize, DT_TILE_FREE_DATA, tileHeader.tileRef, 0);
	}

	m_navQuery = dtAllocNavMeshQuery();
	status = m_navQuery->init(m_navMesh, 2048);
	if (dtStatusFailed(status)) {
		_last_error = "Could not init Detour navmesh query";
		return false;
	}

	fclose(fp);
	return true;
}

bool UBRecastDetour::canMakeJump(float* start, float* end, short& flags) {
	flags = SAMPLE_POLYFLAGS_JUMP;
	float wanted_vector[3];
	float time;
	float jumpSkill = 600;
	float speeds[4] = { 2.495308f, 3.195212f, 3.803824f, 12.17224f };
	short _flags[4] = { SAMPLE_POLYFLAGS_JUMP_WALK_SIDESTEP, SAMPLE_POLYFLAGS_JUMP_WALK_BACKWARD, SAMPLE_POLYFLAGS_JUMP_WALK_FORWARD, SAMPLE_POLYFLAGS_JUMP_RUN_FORWARD };
	bool foundJump = false;

	//get normal perpendicular to our jump direction
	float p[3] = { start[0] - (end[2] - start[2]), 0, start[2] + (end[0] - start[0]) };

	// normalize perpendicular point to dist len
	float dist = 3.5f;
	float diff[3] = { p[0] - start[0], 0, p[2] - start[2] };
	float mag = sqrtf((diff[0] * diff[0]) + (diff[2] * diff[2]));
	float side_dist = 0.37f;

	for (int i = 0; i < 4; i++) {
		if (SolveBallisticArc(start, speeds[i], end, wanted_vector, time) && GetJumpPowerFromTargetVelocity(wanted_vector, jumpSkill) <= 1.0f) {
			float height = GetJumpHeightFromTargetVelocity(wanted_vector, jumpSkill);
			int arcPointCount = 10;
			float arcPoints[3 * 10];
			GetJumpArcPoints(start, end, wanted_vector, time, arcPointCount, arcPoints);
			bool jumpHeightReached = start[1] >= end[1];
			bool hitMesh = false;
			float tmin;
			float prevHeight = start[1];

			for (int x = 1; x < arcPointCount; x++) {
				if (start[1] < end[1]) {
					if (arcPoints[(x * 3) + 1] < prevHeight) {
						jumpHeightReached = true;
					}
					prevHeight = arcPoints[(x * 3) + 1];
				}

				// we are drawing rays at each dot below somewhat match player cylsphere shape
				//     .
				//   ./ \.
				//    \./
				// 	 ./ \.
				//    \./   

				// foot level arc
				if (m_mesh->raycastMesh(&arcPoints[(x - 1) * 3], &arcPoints[x * 3], tmin)) {
					hitMesh = true;
					break;
				}

				// head level arc
				float top_point_s[3] = { arcPoints[(x - 1) * 3],  arcPoints[(x - 1) * 3 + 1] + m_AgentHeight, arcPoints[(x - 1) * 3 + 2] };
				float top_point_e[3] = { arcPoints[x * 3],  arcPoints[x * 3 + 1] + m_AgentHeight, arcPoints[x * 3 + 2] };
				if (m_mesh->raycastMesh(top_point_s, top_point_e, tmin)) {
					hitMesh = true;
					break;
				}

				// chest level arc
				float chest_point_s[3] = { arcPoints[(x - 1) * 3],  arcPoints[(x - 1) * 3 + 1] + m_AgentHeight / 2.0f, arcPoints[(x - 1) * 3 + 2] };
				float chest_point_e[3] = { arcPoints[x * 3],  arcPoints[x * 3 + 1] + m_AgentHeight / 2.0f, arcPoints[x * 3 + 2] };
				if (m_mesh->raycastMesh(chest_point_s, chest_point_e, tmin)) {
					hitMesh = true;
					break;
				}

				// bottom side level arc
				float btm_side_point_s[3] = { arcPoints[((x - 1) * 3) + 0] + (diff[0] / mag) * side_dist, arcPoints[((x - 1) * 3) + 1] + 0.2f, arcPoints[((x - 1) * 3) + 2] + (diff[2] / mag) * side_dist };
				float btm_side_point_e[3] = { arcPoints[(x * 3) + 0] + (diff[0] / mag) * side_dist, arcPoints[(x * 3) + 1] + 0.2f, arcPoints[(x * 3) + 2] + (diff[2] / mag) * side_dist };
				if (m_mesh->raycastMesh(btm_side_point_s, btm_side_point_e, tmin)) {
					hitMesh = true;
					break;
				}

				// bottom side2 level arc
				float btm_side2_point_s[3] = { arcPoints[((x - 1) * 3) + 0] + (diff[0] / mag) * -side_dist, arcPoints[((x - 1) * 3) + 1] + 0.2f, arcPoints[((x - 1) * 3) + 2] + (diff[2] / mag) * -side_dist };
				float btm_side2_point_e[3] = { arcPoints[(x * 3) + 0] + (diff[0] / mag) * -side_dist, arcPoints[(x * 3) + 1] + 0.2f, arcPoints[(x * 3) + 2] + (diff[2] / mag) * -side_dist };
				if (m_mesh->raycastMesh(btm_side2_point_s, btm_side2_point_e, tmin)) {
					hitMesh = true;
					break;
				}

				// top side level arc
				float top_side_point_s[3] = { arcPoints[((x - 1) * 3) + 0] + (diff[0] / mag) * side_dist, arcPoints[((x - 1) * 3) + 1] + m_AgentHeight - 0.2f, arcPoints[((x - 1) * 3) + 2] + (diff[2] / mag) * side_dist };
				float top_side_point_e[3] = { arcPoints[(x * 3) + 0] + (diff[0] / mag) * side_dist, arcPoints[(x * 3) + 1] + m_AgentHeight - 0.2f, arcPoints[(x * 3) + 2] + (diff[2] / mag) * side_dist };
				if (m_mesh->raycastMesh(top_side_point_s, top_side_point_e, tmin)) {
					hitMesh = true;
					break;
				}

				// top side2 level arc
				float top_side2_point_s[3] = { arcPoints[((x - 1) * 3) + 0] + (diff[0] / mag) * -side_dist, arcPoints[((x - 1) * 3) + 1] + m_AgentHeight - 0.2f, arcPoints[((x - 1) * 3) + 2] + (diff[2] / mag) * -side_dist };
				float top_side2_point_e[3] = { arcPoints[(x * 3) + 0] + (diff[0] / mag) * -side_dist, arcPoints[(x * 3) + 1] + m_AgentHeight - 0.2f, arcPoints[(x * 3) + 2] + (diff[2] / mag) * -side_dist };
				if (m_mesh->raycastMesh(top_side2_point_s, top_side2_point_e, tmin)) {
					hitMesh = true;
					break;
				}

				prevHeight = arcPoints[(x * 3) + 1];
			}

			if (jumpHeightReached && !hitMesh) {
				flags = (flags | _flags[i]);
				foundJump = true;
				break;
			}
		}
	}
	return foundJump;
}

bool UBRecastDetour::jumpPointIsClear(float* p1, float* p2, float* m, float* dst_top, float* dst_btm) {
	// midpoint (possible jump location)
	m[0] = (p1[0] + p2[0]) / 2.0f;
	m[1] = (p1[1] + p2[1]) / 2.0f;
	m[2] = (p1[2] + p2[2]) / 2.0f;

	float tmin = 0;
	float ms[3] = { m[0], m[1] + 0.5f, m[2] };
	float me[3] = { m[0], m[1] - 10.5f, m[2] };
	// fix midpoint to be placed on the ground
	if (m_mesh->raycastMesh(ms, me, tmin)) {
		m[1] = (ms[1] + (me[1] - ms[1]) * tmin) + 0.01f;
	}

	// check that this isnt on the ceiling...
	if (getMeshBoundsMax()[1] - 4.0f <= m[1])
		return false;

	const float checkAboveAmount = 0.1f;
	const float checkForwardAmount = 3.5f;
	const float checkSideAmount = 0.5f;
	float src[3] = { m[0], m[1] + checkAboveAmount, m[2] };

	// calculate perpendicular line from our edge, facing away from navmesh
	// used for collision detection against env walls
	float p[3] = { m[0] - (p2[2] - m[2]), 0, m[2] + (p2[0] - m[0]) };

	// normalize perpendicular point to dist len
	float diff[3] = { p[0] - src[0], 0, p[2] - src[2] };
	float mag = sqrtf((diff[0] * diff[0]) + (diff[2] * diff[2]));
	float dst[3] = { src[0] + (diff[0] / mag) * checkForwardAmount, src[1], src[2] + (diff[2] / mag) * checkForwardAmount };
	float dst_short[3] = { src[0] + (diff[0] / mag) * (checkForwardAmount / 3.0f), src[1], src[2] + (diff[2] / mag) * (checkForwardAmount / 3.0f) };

	// side points, for narrow corridors
	float sv[3] = { p1[0] - p2[0], 0, p1[2] - p2[2] };
	float mag2 = sqrtf((sv[0] * sv[0]) + (sv[2] * sv[2]));
	float dst_left[3] = { src[0] + (sv[0] / mag2) * checkSideAmount, src[1], src[2] + (sv[2] / mag2) * checkSideAmount };
	float dst_right[3] = { src[0] + (sv[0] / mag2) * -checkSideAmount, src[1], src[2] + (sv[2] / mag2) * -checkSideAmount };
	float dst_left2[3] = { dst_left[0] + (diff[0] / mag) * (checkForwardAmount), dst_left[1], dst_left[2] + (diff[2] / mag) * (checkForwardAmount) };
	float dst_right2[3] = { dst_right[0] + (diff[0] / mag) * (checkForwardAmount), dst_right[1], dst_right[2] + (diff[2] / mag) * (checkForwardAmount) };

	// line back slightly downwards below nav mesh
	float dst2[3] = { dst[0], dst[1] - 2.2f, dst[2] };
	float dst2_short[3] = { dst_short[0], dst_short[1] - 2.2f, dst_short[2] };

	// line back slightly upwards to catch low ceilings
	float dst3[3] = { src[0] + (diff[0] / mag) * checkForwardAmount, src[1] + 1.7f, src[2] + (diff[2] / mag) * checkForwardAmount };

	// check that our perpendicular line didnt hit any env walls, if not we can draw it as a possible jump point
	if (!m_mesh->raycastMesh(src, dst, tmin) &&
		!m_mesh->raycastMesh(dst, dst2, tmin) &&
		!m_mesh->raycastMesh(dst2, dst3, tmin) &&
		!m_mesh->raycastMesh(dst_short, dst2_short, tmin) &&
		!m_mesh->raycastMesh(dst_left, dst_left2, tmin) &&
		!m_mesh->raycastMesh(dst_right, dst_right2, tmin)) {

		dst_top[0] = dst[0];
		dst_top[1] = dst[1];
		dst_top[2] = dst[2];
		dst_btm[0] = dst_top[0];
		dst_btm[1] = dst_top[1] - 500.0f;
		dst_btm[2] = dst_top[2];

		return true;
	}
	else {
		return false;
	}
}


void UBRecastDetour::tryMakeOffMeshconnections(float* start, float* end) {
	short flags = 0;
	short flags2 = 0;
	bool foundStartEndJump = canMakeJump(start, end, flags);
	bool foundEndStartJump = canMakeJump(end, start, flags2);

	const unsigned char area = SAMPLE_POLYAREA_JUMP_SMALL;
	if (foundStartEndJump) {
		m_mesh->addOffMeshConnection(start, end, 1.0f, foundStartEndJump && foundEndStartJump ? 1 : 0, area, flags);
	}
	else if (foundEndStartJump) {
		m_mesh->addOffMeshConnection(end, start, 1.0f, 0, area, flags2);
	}
}