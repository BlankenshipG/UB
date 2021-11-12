#pragma once
#include <iostream>
#include <string>
#include <sstream>
#include <iomanip>
#include <map>
#include "Recast.h"
#include "MeshLoaderObj.h"
#include "Detour/Include/DetourNavMeshBuilder.h"
#include "Detour/Include/DetourNavMesh.h"
#include "Detour/Include/DetourNavMeshQuery.h"

class UBRecastDetour {
    std::string _last_error;
    std::string _data_dir;
    unsigned int _landblock;
    rcMeshLoaderObj* m_mesh;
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

    public:
        UBRecastDetour(std::string data_directory, unsigned int landblock);
        ~UBRecastDetour();
        bool LoadOrBuild();
        std::string GetLastError();
        void Save();
    private:
        bool LoadGeometry();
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