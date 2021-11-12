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

    bool LoadOrBuild() {
        const unsigned int _lb = *safe_cast<System::UInt32^>(_landblock);
        auto inst = get_ubrd_instance(_lb);
        if (inst == 0)
            return false;
        return inst->LoadOrBuild();
    }

    System::String^ GetLastError() {
        const unsigned int _lb = *safe_cast<System::UInt32^>(_landblock);
        auto inst = get_ubrd_instance(_lb);
        if (inst == 0)
            return "Unable to find ubrd instance";
        return gcnew System::String(inst->GetLastError().c_str());
    }

    void Save() {
        const unsigned int _lb = *safe_cast<System::UInt32^>(_landblock);
        auto inst = get_ubrd_instance(_lb);
        if (inst == 0)
            return;
        return inst->Save();
    }
};