#include "UBNavMeshGen.h"

bool loadMesh(const std::string& filepath) {
	m_mesh = new rcMeshLoaderObj;
	if (!m_mesh)
	{
		//std::cout << "loadMesh: Out of memory 'm_mesh'.";
		return false;
	}
	if (!m_mesh->load(filepath))
	{
		//std::cout << "buildTiledNavigation: Could not load '" << filepath.c_str() << "'";
		return false;
	}

	rcCalcBounds(m_mesh->getVerts(), m_mesh->getVertCount(), m_meshBMin, m_meshBMax);

	return true;
}

bool buildNavmesh() {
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
	m_cfg.cs = 0.18f; // cell width
	m_cfg.ch = 0.20f; // cell height
	m_cfg.walkableSlopeAngle = 25.0f;
	m_cfg.walkableHeight = (int)ceilf(1.5f / m_cfg.ch);
	m_cfg.walkableClimb = (int)floorf(0.9f / m_cfg.ch);
	m_cfg.walkableRadius = (int)ceilf(0.35f / m_cfg.cs);
	m_cfg.maxEdgeLen = (int)(12.0f / m_cfg.cs);
	m_cfg.maxSimplificationError = 1.3f;
	m_cfg.minRegionArea = (int)rcSqr(8.0f);		// Note: area = size*size
	m_cfg.mergeRegionArea = (int)rcSqr(20.0f);	// Note: area = size*size
	m_cfg.maxVertsPerPoly = (int)6;
	m_cfg.detailSampleDist = m_cfg.cs * 6.0f;
	m_cfg.detailSampleMaxError = m_cfg.ch * 1.0f;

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
	if (!m_solid)
	{
		//std::cout << "buildNavigation: Out of memory 'solid'.\n";
		return false;
	}
	if (!rcCreateHeightfield(&ctx, *m_solid, m_cfg.width, m_cfg.height, m_cfg.bmin, m_cfg.bmax, m_cfg.cs, m_cfg.ch))
	{
		//std::cout << "buildNavigation: Could not create solid heightfield.\n";
		return false;
	}

	// Allocate array that can hold triangle area types.
	// If you have multiple meshes you need to process, allocate
	// and array which can hold the max number of triangles you need to process.
	m_triareas = new unsigned char[ntris];
	if (!m_triareas)
	{
		//std::cout << "buildNavigation: Out of memory 'm_triareas' (" << ntris << ").\n";
		return false;
	}

	// Find triangles which are walkable based on their slope and rasterize them.
	// If your input data is multiple meshes, you can transform them here, calculate
	// the are type for each of the meshes and rasterize them.
	memset(m_triareas, 0, ntris * sizeof(unsigned char));
	rcMarkWalkableTriangles(&ctx, m_cfg.walkableSlopeAngle, verts, nverts, tris, ntris, m_triareas);
	if (!rcRasterizeTriangles(&ctx, verts, nverts, tris, m_triareas, ntris, *m_solid, m_cfg.walkableClimb))
	{
		//std::cout << "buildNavigation: Could not rasterize triangles.";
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
	rcFilterLedgeSpans(&ctx, m_cfg.walkableHeight, m_cfg.walkableClimb, *m_solid);
	rcFilterWalkableLowHeightSpans(&ctx, m_cfg.walkableHeight, *m_solid);


	//
	// Step 4. Partition walkable surface to simple regions.
	//

	// Compact the heightfield so that it is faster to handle from now on.
	// This will result more cache coherent data as well as the neighbours
	// between walkable cells will be calculated.
	m_chf = rcAllocCompactHeightfield();
	if (!m_chf)
	{
		//std::cout << "buildNavigation: Out of memory 'chf'.\n";
		return false;
	}
	if (!rcBuildCompactHeightfield(&ctx, m_cfg.walkableHeight, m_cfg.walkableClimb, *m_solid, *m_chf))
	{
		//std::cout << "buildNavigation: Could not build compact data.\n";
		return false;
	}

	rcFreeHeightField(m_solid);
	m_solid = 0;

	// Erode the walkable area by agent radius.
	if (!rcErodeWalkableArea(&ctx, m_cfg.walkableRadius, *m_chf))
	{
		//std::cout << "buildNavigation: Could not erode.\n";
		return false;
	}

	// Prepare for region partitioning, by calculating distance field along the walkable surface.
	if (!rcBuildDistanceField(&ctx, *m_chf))
	{
		//std::cout << "buildNavigation: Could not build distance field.\n";
		return false;
	}

	// Partition the walkable surface into simple regions without holes.
	if (!rcBuildRegions(&ctx, *m_chf, 0, m_cfg.minRegionArea, m_cfg.mergeRegionArea))
	{
		//std::cout << "buildNavigation: Could not build watershed regions.\n";
		return false;
	}

	//
	// Step 5. Trace and simplify region contours.
	//

	// Create contours.
	m_cset = rcAllocContourSet();
	if (!m_cset)
	{
		//std::cout << "buildNavigation: Out of memory 'cset'.\n";
		return false;
	}
	if (!rcBuildContours(&ctx, *m_chf, m_cfg.maxSimplificationError, m_cfg.maxEdgeLen, *m_cset))
	{
		//std::cout << "buildNavigation: Could not create contours.\n";
		return false;
	}

	//
	// Step 6. Build polygons mesh from contours.
	//

	// Build polygon navmesh from the contours.
	m_pmesh = rcAllocPolyMesh();
	if (!m_pmesh)
	{
		//std::cout << "buildNavigation: Out of memory 'pmesh'.\n";
		return false;
	}
	if (!rcBuildPolyMesh(&ctx, *m_cset, m_cfg.maxVertsPerPoly, *m_pmesh))
	{
		//std::cout << "buildNavigation: Could not triangulate contours.\n";
		return false;
	}

	//
	// Step 7. Create detail mesh which allows to access approximate height on each polygon.
	//

	m_dmesh = rcAllocPolyMeshDetail();
	if (!m_dmesh)
	{
		//std::cout << "buildNavigation: Out of memory 'pmdtl'.\n";
		return false;
	}

	if (!rcBuildPolyMeshDetail(&ctx, *m_pmesh, *m_chf, m_cfg.detailSampleDist, m_cfg.detailSampleMaxError, *m_dmesh))
	{
		//std::cout << "buildNavigation: Could not build detail mesh.\n";
		return false;
	}

	rcFreeCompactHeightfield(m_chf);
	m_chf = 0;
	rcFreeContourSet(m_cset);
	m_cset = 0;


	// dump tris for debug display
	//std::cout << "Got tris: " << m_dmesh->ntris << " and verts: " << m_dmesh->nverts << "\n";

	FILE* fp;
	fopen_s(&fp, "E:\\projects\\UBNavmeshGenerator\\Debug\\test.bin", "wb");
	if (!fp)
		return false;

	fwrite(&m_dmesh->nmeshes, sizeof(int), 1, fp);
	for (int i = 0; i < m_dmesh->nmeshes; ++i)
	{
		const unsigned int* m = &m_dmesh->meshes[i * 4];
		const unsigned int bverts = m[0];
		const unsigned int btris = m[2];
		const int ntris = (int)m[3];
		const float* verts = &m_dmesh->verts[bverts * 3];
		const unsigned char* tris = &m_dmesh->tris[btris * 4];

		fwrite(&ntris, sizeof(int), 1, fp);
		for (int j = 0; j < ntris; ++j)
		{
			fwrite(&verts[tris[j * 4 + 0] * 3], sizeof(float) * 3, 1, fp);
			fwrite(&verts[tris[j * 4 + 1] * 3], sizeof(float) * 3, 1, fp);
			fwrite(&verts[tris[j * 4 + 2] * 3], sizeof(float) * 3, 1, fp);
		}
	}

	fclose(fp);


	// detour navmesh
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
	/*
	params.offMeshConVerts = m_geom->getOffMeshConnectionVerts();
	params.offMeshConRad = m_geom->getOffMeshConnectionRads();
	params.offMeshConDir = m_geom->getOffMeshConnectionDirs();
	params.offMeshConAreas = m_geom->getOffMeshConnectionAreas();
	params.offMeshConFlags = m_geom->getOffMeshConnectionFlags();
	params.offMeshConUserID = m_geom->getOffMeshConnectionId();
	*/
	params.offMeshConCount = 0;//m_geom->getOffMeshConnectionCount();
	params.walkableHeight = m_cfg.walkableHeight;
	params.walkableRadius = m_cfg.walkableRadius;
	params.walkableClimb = m_cfg.walkableClimb;
	rcVcopy(params.bmin, m_pmesh->bmin);
	rcVcopy(params.bmax, m_pmesh->bmax);
	params.cs = m_cfg.cs;
	params.ch = m_cfg.ch;
	params.buildBvTree = true;

	unsigned char* navData = 0;
	int navDataSize = 0;
	if (!dtCreateNavMeshData(&params, &navData, &navDataSize))
	{
		//std::cout << "Could not build Detour navmesh.";
		return false;
	}

	dtNavMesh* m_navMesh = dtAllocNavMesh();
	if (!m_navMesh)
	{
		dtFree(navData);
		//std::cout << "Could not create Detour navmesh";
		return false;
	}

	dtStatus status;

	status = m_navMesh->init(navData, navDataSize, DT_TILE_FREE_DATA);
	if (dtStatusFailed(status))
	{
		dtFree(navData);
		//std::cout << "Could not init Detour navmesh";
		return false;
	}
	dtNavMeshQuery* m_navQuery = dtAllocNavMeshQuery();
	status = m_navQuery->init(m_navMesh, 2048);
	if (dtStatusFailed(status))
	{
		//std::cout << "Could not init Detour navmesh query";
		return false;
	}

	save("E:\\projects\\UBNavmeshGenerator\\Debug\\016CFFFE.navmesh", m_navMesh);

	dtFreeNavMeshQuery(m_navQuery);
	dtFreeNavMesh(m_navMesh);


	return true;
}

static const int NAVMESHSET_MAGIC = 'M' << 24 | 'S' << 16 | 'E' << 8 | 'T'; //'MSET';
static const int NAVMESHSET_VERSION = 1;

struct NavMeshSetHeader
{
	int magic;
	int version;
	int numTiles;
	dtNavMeshParams params;
};

struct NavMeshTileHeader
{
	dtTileRef tileRef;
	int dataSize;
};

void save(const char* path, const dtNavMesh* mesh)
{
	if (!mesh) return;

	FILE* fp;
	fopen_s(&fp, path, "wb");
	if (!fp)
		return;

	// Store header.
	NavMeshSetHeader header;
	header.magic = NAVMESHSET_MAGIC;
	header.version = NAVMESHSET_VERSION;
	header.numTiles = 0;
	for (int i = 0; i < mesh->getMaxTiles(); ++i)
	{
		const dtMeshTile* tile = mesh->getTile(i);
		if (!tile || !tile->header || !tile->dataSize) continue;
		header.numTiles++;
	}
	memcpy(&header.params, mesh->getParams(), sizeof(dtNavMeshParams));
	fwrite(&header, sizeof(NavMeshSetHeader), 1, fp);

	// Store tiles.
	for (int i = 0; i < mesh->getMaxTiles(); ++i)
	{
		const dtMeshTile* tile = mesh->getTile(i);
		if (!tile || !tile->header || !tile->dataSize) continue;

		NavMeshTileHeader tileHeader;
		tileHeader.tileRef = mesh->getTileRef(tile);
		tileHeader.dataSize = tile->dataSize;
		fwrite(&tileHeader, sizeof(tileHeader), 1, fp);

		fwrite(tile->data, tile->dataSize, 1, fp);
	}

	fclose(fp);
}