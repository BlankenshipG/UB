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
#include "Detour/Include/DetourCommon.h"


#define MAX_PATHPOLY		256  // max number of polygons in a path
#define MAX_PATHVERT		512 // max verts in a path 

typedef struct
{
    float PosX[MAX_PATHVERT];
    float PosY[MAX_PATHVERT];
    float PosZ[MAX_PATHVERT];
    unsigned short Flags[MAX_PATHVERT];
    int Count;
}
PATHDATA;

enum SamplePolyAreas
{
    SAMPLE_POLYAREA_GROUND,
    SAMPLE_POLYAREA_WATER,
    SAMPLE_POLYAREA_ROAD,
    SAMPLE_POLYAREA_DOOR,
    SAMPLE_POLYAREA_GRASS,
    SAMPLE_POLYAREA_JUMP_DOWN,
    SAMPLE_POLYAREA_JUMP_SMALL,
    SAMPLE_POLYAREA_JUMP_MEDIUM,
    SAMPLE_POLYAREA_JUMP_LARGE,
};
enum SamplePolyFlags
{
    SAMPLE_POLYFLAGS_WALK = 0x0001,		// Ability to walk (ground, grass, road)
    SAMPLE_POLYFLAGS_SWIM = 0x0002,		// Ability to swim (water).
    SAMPLE_POLYFLAGS_DOOR = 0x0004,		// Ability to move through doors.
    SAMPLE_POLYFLAGS_JUMP = 0x0008,		// Ability to jump.
    SAMPLE_POLYFLAGS_DISABLED = 0x0010,		// Disabled polygon
    SAMPLE_POLYFLAGS_JUMP_WALK_FORWARD = 0x0020,
    SAMPLE_POLYFLAGS_JUMP_WALK_BACKWARD = 0x0040,
    SAMPLE_POLYFLAGS_JUMP_WALK_SIDESTEP = 0x0080,
    SAMPLE_POLYFLAGS_JUMP_RUN_FORWARD = 0x0100,
    SAMPLE_POLYFLAGS_END = 0x8000,
    SAMPLE_POLYFLAGS_ALL = 0xffff	// All abilities.
};

class UBRecastDetour {
    const float m_AgentHeight = 2.0f;
    const float m_AgentRadius = 0.35f;
    const float m_WalkableClimb = 0.9f;
    const float m_MaxSlope = 50.0f;
    const float m_CellWidth = 0.10f;
    const float m_CellHeight = 0.2f;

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

    dtPolyRef PolyPath[MAX_PATHPOLY];
    dtPolyRef polys[MAX_PATHPOLY];
    float m_smoothPath[MAX_PATHVERT * 3];
    unsigned short m_smoothFlags[MAX_PATHVERT];
    int m_nsmoothPath;
    float m_straightPath[MAX_PATHVERT * 3];
    unsigned char m_straightPathFlags[MAX_PATHVERT];

    // todo: clean up these sizes...
    float possible_jumps[3 * 2048];
    unsigned short possible_jumps_regs[2048];
    int possible_jumps_len = 0;
    unsigned short used_conns[2048];
    float used_conns_dist[2048];
    int used_conns_jumps[2048];
    int used_conn_len = 0;
    unsigned short region_conns[2048];
    int region_conns_len = 0;
    unsigned short jump_downs_regs[2048];
    float jump_downs_pos[2048 * 3];
    int jump_downs_len = 0;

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
        virtual void tryMakeOffMeshconnections(float* start, float* end);
        virtual bool canMakeJump(float* start, float* end, short& flags);
        virtual bool jumpPointIsClear(float* p1, float* p2, float* m, float* dst_top, float* dst_btm);
        const float* getMeshBoundsMin() const { return m_meshBMin; }
        const float* getMeshBoundsMax() const { return m_meshBMax; }
    private:
        bool LoadGeometry(std::string objData);
        bool LoadNavMeshFromFile(std::string filePath);
        bool BuildNavMesh();
        bool BuildOffMeshConnections();
        bool BuildDetour();
        void markCeilingTriangles(rcContext* ctx, const float walkableSlopeAngle,
            const float* verts, int nv,
            const int* tris, int nt,
            unsigned char* areas);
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

static float frand() {
    //	return ((float)(rand() & 0xffff)/(float)0xffff);
    return (float)rand() / (float)RAND_MAX;
}

bool file_exists(const char* fileName);

static const rcContour* findContourFromSet(const rcContourSet& cset, unsigned short reg)
{
    for (int i = 0; i < cset.nconts; ++i)
    {
        if (cset.conts[i].reg == reg)
            return &cset.conts[i];
    }
    return 0;
}

inline bool inRange(const float* v1, const float* v2, const float r, const float h)
{
    const float dx = v2[0] - v1[0];
    const float dy = v2[1] - v1[1];
    const float dz = v2[2] - v1[2];
    return (dx * dx + dz * dz) < r * r && fabsf(dy) < h;
}


static int fixupCorridor(dtPolyRef* path, const int npath, const int maxPath,
    const dtPolyRef* visited, const int nvisited)
{
    int furthestPath = -1;
    int furthestVisited = -1;

    // Find furthest common polygon.
    for (int i = npath - 1; i >= 0; --i)
    {
        bool found = false;
        for (int j = nvisited - 1; j >= 0; --j)
        {
            if (path[i] == visited[j])
            {
                furthestPath = i;
                furthestVisited = j;
                found = true;
            }
        }
        if (found)
            break;
    }

    // If no intersection found just return current path. 
    if (furthestPath == -1 || furthestVisited == -1)
        return npath;

    // Concatenate paths.	

    // Adjust beginning of the buffer to include the visited.
    const int req = nvisited - furthestVisited;
    const int orig = rcMin(furthestPath + 1, npath);
    int size = rcMax(0, npath - orig);
    if (req + size > maxPath)
        size = maxPath - req;
    if (size)
        memmove(path + req, path + orig, size * sizeof(dtPolyRef));

    // Store visited
    for (int i = 0; i < req; ++i)
        path[i] = visited[(nvisited - 1) - i];

    return req + size;
}

// This function checks if the path has a small U-turn, that is,
// a polygon further in the path is adjacent to the first polygon
// in the path. If that happens, a shortcut is taken.
// This can happen if the target (T) location is at tile boundary,
// and we're (S) approaching it parallel to the tile edge.
// The choice at the vertex can be arbitrary, 
//  +---+---+
//  |:::|:::|
//  +-S-+-T-+
//  |:::|   | <-- the step can end up in here, resulting U-turn path.
//  +---+---+
static int fixupShortcuts(dtPolyRef* path, int npath, dtNavMeshQuery* navQuery)
{
    if (npath < 3)
        return npath;

    // Get connected polygons
    static const int maxNeis = 16;
    dtPolyRef neis[maxNeis];
    int nneis = 0;

    const dtMeshTile* tile = 0;
    const dtPoly* poly = 0;
    if (dtStatusFailed(navQuery->getAttachedNavMesh()->getTileAndPolyByRef(path[0], &tile, &poly)))
        return npath;

    for (unsigned int k = poly->firstLink; k != DT_NULL_LINK; k = tile->links[k].next)
    {
        const dtLink* link = &tile->links[k];
        if (link->ref != 0)
        {
            if (nneis < maxNeis)
                neis[nneis++] = link->ref;
        }
    }

    // If any of the neighbour polygons is within the next few polygons
    // in the path, short cut to that polygon directly.
    static const int maxLookAhead = 6;
    int cut = 0;
    for (int i = dtMin(maxLookAhead, npath) - 1; i > 1 && cut == 0; i--) {
        for (int j = 0; j < nneis; j++)
        {
            if (path[i] == neis[j]) {
                cut = i;
                break;
            }
        }
    }
    if (cut > 1)
    {
        int offset = cut - 1;
        npath -= offset;
        for (int i = 1; i < npath; i++)
            path[i] = path[i + offset];
    }

    return npath;
}

static bool getSteerTarget(dtNavMeshQuery* navQuery, const float* startPos, const float* endPos,
    const float minTargetDist,
    const dtPolyRef* path, const int pathSize,
    float* steerPos, unsigned char& steerPosFlag, dtPolyRef& steerPosRef,
    float* outPoints = 0, int* outPointCount = 0)
{
    // Find steer target.
    static const int MAX_STEER_POINTS = 3;
    float steerPath[MAX_STEER_POINTS * 3];
    unsigned char steerPathFlags[MAX_STEER_POINTS];
    dtPolyRef steerPathPolys[MAX_STEER_POINTS];
    int nsteerPath = 0;
    navQuery->findStraightPath(startPos, endPos, path, pathSize,
        steerPath, steerPathFlags, steerPathPolys, &nsteerPath, MAX_STEER_POINTS);
    if (!nsteerPath)
        return false;

    if (outPoints && outPointCount)
    {
        *outPointCount = nsteerPath;
        for (int i = 0; i < nsteerPath; ++i)
            dtVcopy(&outPoints[i * 3], &steerPath[i * 3]);
    }


    // Find vertex far enough to steer to.
    int ns = 0;
    while (ns < nsteerPath)
    {
        // Stop at Off-Mesh link or when point is further than slop away.
        if ((steerPathFlags[ns] & DT_STRAIGHTPATH_OFFMESH_CONNECTION) ||
            !inRange(&steerPath[ns * 3], startPos, minTargetDist, 1000.0f))
            break;
        ns++;
    }
    // Failed to find good point to steer to.
    if (ns >= nsteerPath)
        return false;

    dtVcopy(steerPos, &steerPath[ns * 3]);
    steerPos[1] = startPos[1];
    steerPosFlag = steerPathFlags[ns];
    steerPosRef = steerPathPolys[ns];

    return true;
}