#include "UBRecastDetourWrapper.h"
#include "Waypoint.h"

public ref class UBRecastDetourWrapper {
    System::String^ _data_dir;
    System::UInt32^ _landblock;
    System::UInt32^ _client_id;
    System::UInt32^ _instance_id;
    System::String^ _last_error;

public:
    UBRecastDetourWrapper(System::String^ data_directory, const unsigned int landblock, const unsigned int clientId) {
        _data_dir = data_directory;
        _landblock = landblock;
        _client_id = clientId;
        _instance_id = clientId; //(landblock & clientId);

        const unsigned int _iid = *safe_cast<System::UInt32^>(_instance_id);
        UBRecastDetour* ubrd = new UBRecastDetour(std_string_from_managed(_data_dir), _iid);
        auto old_ubrd_check = _ub_recast_detour_cache.find(_iid);
        if (old_ubrd_check != _ub_recast_detour_cache.end()) {
            auto old_ubrd = _ub_recast_detour_cache.at(_iid);
            old_ubrd->~UBRecastDetour();
            _ub_recast_detour_cache.erase(_iid);
        }

        _ub_recast_detour_cache.insert_or_assign(_iid, ubrd);
    }

    ~UBRecastDetourWrapper() {
        const unsigned int _iid = *safe_cast<System::UInt32^>(_instance_id);
        auto inst = get_ubrd_instance(_iid);
        if (inst == 0)
            return;
        delete inst;
        inst = 0;
        _ub_recast_detour_cache.erase(_iid);
    }

    unsigned int GetLandblock() {
        unsigned int lb = *safe_cast<System::UInt32^>(_landblock);
        return lb;
    }

    bool LoadOrBuild(System::String^ objData) {
        try {
            const unsigned int _iid = *safe_cast<System::UInt32^>(_instance_id);
            auto inst = get_ubrd_instance(_iid);
            if (inst == 0)
                return false;
            return inst->LoadOrBuild(std_string_from_managed(objData));
        }
        catch (const std::exception& e) {
            _last_error = gcnew System::String(e.what());
        }
    }

    System::String^ GetLastError() {
        try {
            const unsigned int _iid = *safe_cast<System::UInt32^>(_instance_id);
            auto inst = get_ubrd_instance(_iid);
            if (inst == 0)
                return "Unable to find ubrd instance";
            return gcnew System::String(inst->GetLastError().c_str());
        }
        catch (const std::exception& e) {
            _last_error = gcnew System::String(e.what());
        }
    }

    System::String^ GetNavMeshPath() {
        try {
            const unsigned int _iid = *safe_cast<System::UInt32^>(_instance_id);
            auto inst = get_ubrd_instance(_iid);
            if (inst == 0)
                return "Unable to find ubrd instance";
            return gcnew System::String(inst->NavMeshPath().c_str());
        }
        catch (const std::exception& e) {
            _last_error = gcnew System::String(e.what());
        }
    }

    bool FindPath(Waypoint start, Waypoint end) {
        try {
            // convert from ac coord system
            const float startPos[3] = { -start.X, start.Z, -start.Y };
            const float endPos[3] = { -end.X, end.Z, -end.Y };
            const unsigned int _iid = *safe_cast<System::UInt32^>(_instance_id);
            auto inst = get_ubrd_instance(_iid);
            if (inst == 0)
                return false;
            return inst->FindPath(startPos, endPos);
        }
        catch (const std::exception& e) {
            _last_error = gcnew System::String(e.what());
        }
    }

    array<Waypoint>^ GetPath() {
        try {
            const unsigned int _iid = *safe_cast<System::UInt32^>(_instance_id);
            auto inst = get_ubrd_instance(_iid);
            if (inst == 0) {
                array<Waypoint>^ p = gcnew array<Waypoint>(0);
                return p;
            }


            PATHDATA pData = inst->GetPath();
            array<Waypoint>^ path = gcnew array<Waypoint>(pData.Count);
            for (int i = 0; i < pData.Count; i++) {
                // convert back to ac coord system
                path[i] = Waypoint();
                path[i].X = -pData.PosX[i];
                path[i].Y = -pData.PosZ[i];
                path[i].Z = pData.PosY[i];
                path[i].Flags = pData.Flags[i];
                path[i].Landblock = *safe_cast<System::UInt32^>(_landblock);
            }

            return path;
        }
        catch (const std::exception& e) {
            _last_error = gcnew System::String(e.what());
        }
    }

    void Save() {
        try {
            const unsigned int _iid = *safe_cast<System::UInt32^>(_landblock);
            auto inst = get_ubrd_instance(_iid);
            if (inst == 0)
                return;
            return inst->SaveNavMeshToFile();
        }
        catch (const std::exception& e) {
            _last_error = gcnew System::String(e.what());
        }
    }
};