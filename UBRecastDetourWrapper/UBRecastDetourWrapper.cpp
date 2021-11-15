#include "UBRecastDetourWrapper.h"

public ref class UBRecastDetourWrapper {
    System::String^ _data_dir;
    System::UInt32^ _landblock;

public:
    UBRecastDetourWrapper(System::String^ data_directory, const unsigned int landblock) {
        _data_dir = data_directory;
        _landblock = landblock;
        const unsigned int _lb = *safe_cast<System::UInt32^>(landblock);

        UBRecastDetour* ubrd = new UBRecastDetour(std_string_from_managed(_data_dir), _lb);
        auto old_ubrd_check = _ub_recast_detour_cache.find(_lb);
        if (old_ubrd_check != _ub_recast_detour_cache.end()) {
            auto old_ubrd = _ub_recast_detour_cache.at(_lb);
            old_ubrd->~UBRecastDetour();
            _ub_recast_detour_cache.erase(_lb);
        }

        _ub_recast_detour_cache.insert_or_assign(_lb, ubrd);
    }

    ~UBRecastDetourWrapper() {
        const unsigned int _lb = *safe_cast<System::UInt32^>(_landblock);
        auto inst = get_ubrd_instance(_lb);
        if (inst == 0)
            return;
        inst->~UBRecastDetour();
        _ub_recast_detour_cache.erase(_lb);
    }

    bool LoadOrBuild(System::String^ objData) {
        const unsigned int _lb = *safe_cast<System::UInt32^>(_landblock);
        auto inst = get_ubrd_instance(_lb);
        if (inst == 0)
            return false;
        return inst->LoadOrBuild(std_string_from_managed(objData));
    }

    System::String^ GetLastError() {
        const unsigned int _lb = *safe_cast<System::UInt32^>(_landblock);
        auto inst = get_ubrd_instance(_lb);
        if (inst == 0)
            return "Unable to find ubrd instance";
        return gcnew System::String(inst->GetLastError().c_str());
    }

    System::String^ GetNavMeshPath() {
        const unsigned int _lb = *safe_cast<System::UInt32^>(_landblock);
        auto inst = get_ubrd_instance(_lb);
        if (inst == 0)
            return "Unable to find ubrd instance";
        return gcnew System::String(inst->NavMeshPath().c_str());
    }

    bool FindPath(float pStartPosX, float pStartPosY, float pStartPosZ, float pEndPosX, float pEndPosY, float pEndPosZ) {
        const float startPos[3] = { -pStartPosX, pStartPosZ, -pStartPosY };
        const float endPos[3] = { -pEndPosX, pEndPosZ, -pEndPosY };
        const unsigned int _lb = *safe_cast<System::UInt32^>(_landblock);
        auto inst = get_ubrd_instance(_lb);
        if (inst == 0)
            return false;
        return inst->FindPath(startPos, endPos);
    }

    array<float>^ GetPath() {
        const unsigned int _lb = *safe_cast<System::UInt32^>(_landblock);
        auto inst = get_ubrd_instance(_lb);
        if (inst == 0) {
            array<float>^ p = gcnew array<float>(0);
            return p;
        }

        
        PATHDATA pData = inst->GetPath();
        array<float>^ path = gcnew array<float>(pData.MaxVertex * 3);
        for (int i = 0; i < pData.MaxVertex; i++) {
            path[(i * 3) + 0] = pData.PosX[i];
            path[(i * 3) + 1] = pData.PosY[i];
            path[(i * 3) + 2] = pData.PosZ[i];
        }

        return path;
        
    }

    void Save() {
        const unsigned int _lb = *safe_cast<System::UInt32^>(_landblock);
        auto inst = get_ubrd_instance(_lb);
        if (inst == 0)
            return;
        return inst->SaveNavMeshToFile();
    }
};