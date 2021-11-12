#pragma once
#include "Recast.h"
#include "MeshLoaderObj.h"
#include "Detour/Include/DetourNavMeshBuilder.h"
#include "Detour/Include/DetourNavMesh.h"
#include "Detour/Include/DetourNavMeshQuery.h"

rcMeshLoaderObj* m_mesh;
float m_meshBMin[3], m_meshBMax[3];
rcConfig m_cfg;
unsigned char* m_triareas;
rcHeightfield* m_solid;
rcCompactHeightfield* m_chf;
rcContourSet* m_cset;
rcPolyMesh* m_pmesh;
rcPolyMeshDetail* m_dmesh;

bool loadMesh(const std::string& filepath);
bool buildNavmesh();
void save(const char* path, const dtNavMesh* mesh);
