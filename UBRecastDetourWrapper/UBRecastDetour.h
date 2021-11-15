#pragma once
#include <iostream>
#include <string>
#include <sstream>
#include <iomanip>
#include <map>
#include <fstream>
#include "Recast.h"
#include "StringObjMeshLoader.h"
#include "Detour/Include/DetourNavMeshBuilder.h"
#include "Detour/Include/DetourNavMesh.h"
#include "Detour/Include/DetourNavMeshQuery.h"

#define MAX_PATHSLOT		128 // how many paths we can store
#define MAX_PATHPOLY		256 // max number of polygons in a path
#define MAX_PATHVERT		512 // most verts in a path 

typedef struct
{
    float PosX[MAX_PATHVERT];
    float PosY[MAX_PATHVERT];
    float PosZ[MAX_PATHVERT];
    int MaxVertex;
    int Target;
}
PATHDATA;

enum SamplePolyAreas
{
    SAMPLE_POLYAREA_GROUND,
    SAMPLE_POLYAREA_WATER,
    SAMPLE_POLYAREA_ROAD,
    SAMPLE_POLYAREA_DOOR,
    SAMPLE_POLYAREA_GRASS,
    SAMPLE_POLYAREA_JUMP,
};
enum SamplePolyFlags
{
    SAMPLE_POLYFLAGS_WALK = 0x01,		// Ability to walk (ground, grass, road)
    SAMPLE_POLYFLAGS_SWIM = 0x02,		// Ability to swim (water).
    SAMPLE_POLYFLAGS_DOOR = 0x04,		// Ability to move through doors.
    SAMPLE_POLYFLAGS_JUMP = 0x08,		// Ability to jump.
    SAMPLE_POLYFLAGS_DISABLED = 0x10,		// Disabled polygon
    SAMPLE_POLYFLAGS_ALL = 0xffff	// All abilities.
};

class UBRecastDetour {
    const float m_AgentHeight = 1.5f;
    const float m_AgentRadius = 0.4f;
    const float m_WalkableClimb = 0.9f;
    const float m_MaxSlope = 45.0f;
    const float m_CellWidth = 0.15f;
    const float m_CellHeight = 0.20f;

    std::string _last_error;
    std::string _data_dir;
    unsigned int _landblock;
    StringObjMeshLoader* m_mesh;
    float m_meshBMin[3], m_meshBMax[3];
    rcConfig m_cfg;
    unsigned char* m_triareas;
    rcHeightfield* m_solid;
    rcCompactHeightfield* m_chf;
    rcContourSet* m_cset;
    rcPolyMesh* m_pmesh;
    rcPolyMeshDetail* m_dmesh;
    dtNavMesh* m_navMesh;
    dtNavMeshQuery* m_navQuery;
    int nVertCount = 0;

    PATHDATA m_path;

    public:
        UBRecastDetour(std::string data_directory, unsigned int landblock);
        ~UBRecastDetour();
        bool LoadOrBuild(std::string objData);
        std::string NavMeshPath();
        std::string GetLastError();
        int GetPathVertCount();
        void SaveNavMeshToFile();
        bool FindPath(const float* pStartPos, const float* pEndPos);
        PATHDATA GetPath();
    private:
        bool LoadGeometry(std::string objData);
        bool LoadNavMeshFromFile(std::string filePath);
        bool BuildNavMesh();
        bool BuildDetour();
};

static std::map<const unsigned int, UBRecastDetour*> _ub_recast_detour_cache = {};

static UBRecastDetour* get_ubrd_instance(const unsigned int _lb) {
    auto old_ubrd_check = _ub_recast_detour_cache.find(_lb);
    if (old_ubrd_check != _ub_recast_detour_cache.end()) {
        return _ub_recast_detour_cache.at(_lb);
    }

    return 0;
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


/// Convert integer value `val` to text in hexadecimal format.
/// The minimum width is padded with leading zeros; if not 
/// specified, this `width` is derived from the type of the 
/// argument. Function suitable from char to long long.
/// Pointers, floating point values, etc. are not supported; 
/// passing them will result in an (intentional!) compiler error.
/// Basics from: http://stackoverflow.com/a/5100745/2932052
template <typename T>
inline std::string int_to_hex(T val, size_t width = sizeof(T) * 2) {
    std::stringstream ss;
    ss << std::setfill('0') << std::setw(width) << std::hex << (val | 0);
    return ss.str();
}

bool file_exists(const char* fileName);
