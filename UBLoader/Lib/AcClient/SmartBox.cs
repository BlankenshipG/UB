using System;
using System.Runtime.InteropServices;

namespace AcClient {
    public unsafe struct SmartBox {
        // Struct:
        public SmartBox.Vtbl* vfptr;
        public int testMode;
        public Position viewer;
        public CObjCell* viewer_cell;
        public UInt32 head_index;
        public Position viewer_sought_position;
        public CameraManager* camera_manager;
        public CellManager* cell_manager;
        public CPhysics* physics;
        public CObjectMaint* m_pObjMaint;
        public LScape* lscape;
        public Ambient* ambient_sounds;
        public CommandInterpreter* cmdinterp;
        public int creature_mode;
        public Single m_fGameFOV;
        public Single m_fViewDistFOV;
        public Byte m_bUseViewDistance;
        public Single game_ambient_level;
        public UInt32 game_ambient_color;
        public int game_degrades_disabled;
        public int hidden;
        public int position_update_complete;
        public int waiting_for_teleport;
        public int has_been_teleported;
        public NIList<NetBlob>* in_queue;
        public NIList<NetBlob>* netblob_list;
        public _iobuf* position_and_movement_file;
        public UInt32 player_id;
        public CPhysicsObj* player;
        public UInt32 target_object_id;
        public static delegate* unmanaged[Cdecl]<UInt32, ObjectSelectStatus, tagRECT*, Single, void> target_callback; // void (__cdecl *target_callback)(unsigned int, ObjectSelectStatus, tagRECT *, float);
        public UInt32 num_cells;
        public CEnvCell** cells;
        public UInt32 num_objects;
        public CPhysicsObj** objects;
        public static delegate* unmanaged[Cdecl]<void> m_renderingCallback; // void (__cdecl *m_renderingCallback)();
        public override string ToString() => $"vfptr:->(SmartBox.Vtbl*)0x{(int)vfptr:X8}, testMode(int):{testMode}, viewer(Position):{viewer}, viewer_cell:->(CObjCell*)0x{(int)viewer_cell:X8}, head_index:{head_index:X8}, viewer_sought_position(Position):{viewer_sought_position}, camera_manager:->(CameraManager*)0x{(int)camera_manager:X8}, cell_manager:->(CellManager*)0x{(int)cell_manager:X8}, physics:->(CPhysics*)0x{(int)physics:X8}, m_pObjMaint:->(CObjectMaint*)0x{(int)m_pObjMaint:X8}, lscape:->(LScape*)0x{(int)lscape:X8}, ambient_sounds:->(Ambient*)0x{(int)ambient_sounds:X8}, cmdinterp:->(CommandInterpreter*)0x{(int)cmdinterp:X8}, creature_mode(int):{creature_mode}, m_fGameFOV:{m_fGameFOV:n5}, m_fViewDistFOV:{m_fViewDistFOV:n5}, m_bUseViewDistance:{m_bUseViewDistance:X2}, game_ambient_level:{game_ambient_level:n5}, game_ambient_color:{game_ambient_color:X8}, game_degrades_disabled(int):{game_degrades_disabled}, hidden(int):{hidden}, position_update_complete(int):{position_update_complete}, waiting_for_teleport(int):{waiting_for_teleport}, has_been_teleported(int):{has_been_teleported}, in_queue:->(NIList<NetBlob>*)0x{(int)in_queue:X8}, netblob_list:->(NIList<NetBlob>*)0x{(int)netblob_list:X8}, position_and_movement_file:->(_iobuf*)0x{(int)position_and_movement_file:X8}, player_id:{player_id:X8}, player:->(CPhysicsObj*)0x{(int)player:X8}, target_object_id:{target_object_id:X8}, num_cells:{num_cells:X8}, cells:->(CEnvCell**)0x{(int)cells:X8}, num_objects:{num_objects:X8}, objects:->(CPhysicsObj**)0x{(int)objects:X8}";
        public unsafe struct Vtbl {
            public static delegate* unmanaged[Thiscall]<SmartBox*, UInt32, void*> __vecDelDtor; // void *(__thiscall *__vecDelDtor)(SmartBox *this, unsigned int);
            public static delegate* unmanaged[Thiscall]<SmartBox*, NetBlob*, int> IsReadyToDispatchEvent; // int (__thiscall *IsReadyToDispatchEvent)(SmartBox *this, NetBlob *);
            public static delegate* unmanaged[Thiscall]<SmartBox*, NetBlob*, NetBlobProcessedStatus> DispatchSmartBoxEvent; // NetBlobProcessedStatus (__thiscall *DispatchSmartBoxEvent)(SmartBox *this, NetBlob *);
        }

        // Functions:

        // SmartBox.__Ctor:
        public void __Ctor(NIList<NetBlob>* _in_queue) => ((delegate* unmanaged[Thiscall]<ref SmartBox, NIList<NetBlob>*, void>)0x00454640)(ref this, _in_queue); // .text:004545A0 ; void __thiscall SmartBox::SmartBox(SmartBox *this, NIList<NetBlob *> *_in_queue) .text:004545A0 ??0SmartBox@@QAE@PAV?$NIList@PAVNetBlob@@@@@Z

        // SmartBox.BlipPlayer:
        public void BlipPlayer(Position* new_pos) => ((delegate* unmanaged[Thiscall]<ref SmartBox, Position*, void>)0x004539E0)(ref this, new_pos); // .text:00453940 ; void __thiscall SmartBox::BlipPlayer(SmartBox *this, Position *new_pos) .text:00453940 ?BlipPlayer@SmartBox@@IAEXABVPosition@@@Z

        // SmartBox.Cleanup:
        public static void Cleanup(SmartBox* _smartbox) => ((delegate* unmanaged[Cdecl]<SmartBox*, void>)0x004538E0)(_smartbox); // .text:00453840 ; void __cdecl SmartBox::Cleanup(SmartBox *_smartbox) .text:00453840 ?Cleanup@SmartBox@@SAXPAV1@@Z

        // SmartBox.DestroyQueuedNetBlobs:
        public void DestroyQueuedNetBlobs() => ((delegate* unmanaged[Thiscall]<ref SmartBox, void>)0x00453AB0)(ref this); // .text:00453A10 ; void __thiscall SmartBox::DestroyQueuedNetBlobs(SmartBox *this) .text:00453A10 ?DestroyQueuedNetBlobs@SmartBox@@IAEXXZ

        // SmartBox.DisableDegrades:
        public static void DisableDegrades(int disable) => ((delegate* unmanaged[Cdecl]<int, void>)0x00451DE0)(disable); // .text:00451DA0 ; void __cdecl SmartBox::DisableDegrades(int disable) .text:00451DA0 ?DisableDegrades@SmartBox@@SAXH@Z

        // SmartBox.DisableFogging:
        public static void DisableFogging(int disable) => ((delegate* unmanaged[Cdecl]<int, void>)0x00451DF0)(disable); // .text:00451DB0 ; void __cdecl SmartBox::DisableFogging(int disable) .text:00451DB0 ?DisableFogging@SmartBox@@SAXH@Z

        // SmartBox.DispatchSmartBoxEvent:
        public NetBlobProcessedStatus DispatchSmartBoxEvent(NetBlob* blob) => ((delegate* unmanaged[Thiscall]<ref SmartBox, NetBlob*, NetBlobProcessedStatus>)0x00451BB0)(ref this, blob); // .text:00451B70 ; NetBlobProcessedStatus __thiscall SmartBox::DispatchSmartBoxEvent(SmartBox *this, NetBlob *blob) .text:00451B70 ?DispatchSmartBoxEvent@SmartBox@@UAE?AW4NetBlobProcessedStatus@@PAVNetBlob@@@Z

        // SmartBox.DoParentEvent:
        public void DoParentEvent(CPhysicsObj* child, CPhysicsObj* parent, UInt32 child_location, UInt32 placement_id, UInt16 position_stamp) => ((delegate* unmanaged[Thiscall]<ref SmartBox, CPhysicsObj*, CPhysicsObj*, UInt32, UInt32, UInt16, void>)0x004522D0)(ref this, child, parent, child_location, placement_id, position_stamp); // .text:00452290 ; void __thiscall SmartBox::DoParentEvent(SmartBox *this, CPhysicsObj *child, CPhysicsObj *parent, unsigned int child_location, unsigned int placement_id, unsigned __int16 position_stamp) .text:00452290 ?DoParentEvent@SmartBox@@QAEXPAVCPhysicsObj@@0KKG@Z

        // SmartBox.DoPickupEvent:
        public void DoPickupEvent(CPhysicsObj* _object, UInt16 position_timestamp) => ((delegate* unmanaged[Thiscall]<ref SmartBox, CPhysicsObj*, UInt16, void>)0x00452280)(ref this, _object, position_timestamp); // .text:00452240 ; void __thiscall SmartBox::DoPickupEvent(SmartBox *this, CPhysicsObj *object, unsigned __int16 position_timestamp) .text:00452240 ?DoPickupEvent@SmartBox@@QAEXPAVCPhysicsObj@@G@Z

        // SmartBox.DoSetState:
        public void DoSetState(CPhysicsObj* _object, UInt32 state, UInt16 state_timestamp) => ((delegate* unmanaged[Thiscall]<ref SmartBox, CPhysicsObj*, UInt32, UInt16, void>)0x00452110)(ref this, _object, state, state_timestamp); // .text:004520D0 ; void __thiscall SmartBox::DoSetState(SmartBox *this, CPhysicsObj *object, unsigned int state, unsigned __int16 state_timestamp) .text:004520D0 ?DoSetState@SmartBox@@QAEXPAVCPhysicsObj@@KG@Z

        // SmartBox.DoVectorUpdate:
        public void DoVectorUpdate(CPhysicsObj* _object, AC1Legacy.Vector3* velocity, AC1Legacy.Vector3* omega, UInt16 vector_timestamp) => ((delegate* unmanaged[Thiscall]<ref SmartBox, CPhysicsObj*, AC1Legacy.Vector3*, AC1Legacy.Vector3*, UInt16, void>)0x00452200)(ref this, _object, velocity, omega, vector_timestamp); // .text:004521C0 ; void __thiscall SmartBox::DoVectorUpdate(SmartBox *this, CPhysicsObj *object, AC1Legacy::Vector3 *velocity, AC1Legacy::Vector3 *omega, unsigned __int16 vector_timestamp) .text:004521C0 ?DoVectorUpdate@SmartBox@@QAEXPAVCPhysicsObj@@ABVVector3@AC1Legacy@@1G@Z

        // SmartBox.Draw:
        public void Draw() => ((delegate* unmanaged[Thiscall]<ref SmartBox, void>)0x00455610)(ref this); // .text:00455570 ; void __thiscall SmartBox::Draw(SmartBox *this) .text:00455570 ?Draw@SmartBox@@QAEXXZ

        // SmartBox.DrawNoBlit:
        // public void DrawNoBlit() => ((delegate* unmanaged[Thiscall]<ref SmartBox, void>)0xDEADBEEF)(ref this); // .text:00454C20 ; void __thiscall SmartBox::DrawNoBlit(SmartBox *this) .text:00454C20 ?DrawNoBlit@SmartBox@@QAEXXZ

        // SmartBox.DrawNoBlit:
        // (ERR) .text:00454CC0 ; public: void __thiscall SmartBox::DrawNoBlit(void) .text:00454CC0 ?DrawNoBlit@SmartBox@@QAEXXZ:

        // SmartBox.EnableWeather:
        public void EnableWeather(int enable) => ((delegate* unmanaged[Thiscall]<ref SmartBox, int, void>)0x00451E10)(ref this, enable); // .text:00451DD0 ; void __thiscall SmartBox::EnableWeather(SmartBox *this, int enable) .text:00451DD0 ?EnableWeather@SmartBox@@QAEXH@Z

        // SmartBox.GetObjectBoundingBox:
        public ObjectSelectStatus GetObjectBoundingBox(UInt32 object_iid, tagRECT* bbox, Single* heading) => ((delegate* unmanaged[Thiscall]<ref SmartBox, UInt32, tagRECT*, Single*, ObjectSelectStatus>)0x00452E60)(ref this, object_iid, bbox, heading); // .text:00452E20 ; ObjectSelectStatus __thiscall SmartBox::GetObjectBoundingBox(SmartBox *this, unsigned int object_iid, tagRECT *bbox, float *heading) .text:00452E20 ?GetObjectBoundingBox@SmartBox@@QBE?AW4ObjectSelectStatus@@KAAUtagRECT@@AAM@Z

        // SmartBox.GetOverrideFovDistance:
        public Single GetOverrideFovDistance() => ((delegate* unmanaged[Thiscall]<ref SmartBox, Single>)0x00451C20)(ref this); // .text:00451BE0 ; float __thiscall SmartBox::GetOverrideFovDistance(SmartBox *this) .text:00451BE0 ?GetOverrideFovDistance@SmartBox@@QAEMXZ

        // SmartBox.HandleCreateObject:
        public NetBlobProcessedStatus HandleCreateObject(NetBlob* blob, UInt32 object_id, VisualDesc* vdesc, PhysicsDesc* physicsdesc, WeenieDesc* wdesc, int force_recreate) => ((delegate* unmanaged[Thiscall]<ref SmartBox, NetBlob*, UInt32, VisualDesc*, PhysicsDesc*, WeenieDesc*, int, NetBlobProcessedStatus>)0x00454D20)(ref this, blob, object_id, vdesc, physicsdesc, wdesc, force_recreate); // .text:00454C80 ; NetBlobProcessedStatus __thiscall SmartBox::HandleCreateObject(SmartBox *this, NetBlob *blob, unsigned int object_id, VisualDesc *vdesc, PhysicsDesc *physicsdesc, WeenieDesc *wdesc, int force_recreate) .text:00454C80 ?HandleCreateObject@SmartBox@@QAE?AW4NetBlobProcessedStatus@@PAVNetBlob@@KABVVisualDesc@@ABVPhysicsDesc@@ABVWeenieDesc@@H@Z

        // SmartBox.HandleCreatePlayer:
        public NetBlobProcessedStatus HandleCreatePlayer(NetBlob* blob, UInt32 object_id) => ((delegate* unmanaged[Thiscall]<ref SmartBox, NetBlob*, UInt32, NetBlobProcessedStatus>)0x004551B0)(ref this, blob, object_id); // .text:00455110 ; NetBlobProcessedStatus __thiscall SmartBox::HandleCreatePlayer(SmartBox *this, NetBlob *blob, unsigned int object_id) .text:00455110 ?HandleCreatePlayer@SmartBox@@QAE?AW4NetBlobProcessedStatus@@PAVNetBlob@@K@Z

        // SmartBox.HandleDeleteObject:
        public NetBlobProcessedStatus HandleDeleteObject(NetBlob* blob, UInt32 object_id, UInt16 instance_timestamp) => ((delegate* unmanaged[Thiscall]<ref SmartBox, NetBlob*, UInt32, UInt16, NetBlobProcessedStatus>)0x00451EE0)(ref this, blob, object_id, instance_timestamp); // .text:00451EA0 ; NetBlobProcessedStatus __thiscall SmartBox::HandleDeleteObject(SmartBox *this, NetBlob *blob, unsigned int object_id, unsigned __int16 instance_timestamp) .text:00451EA0 ?HandleDeleteObject@SmartBox@@QAE?AW4NetBlobProcessedStatus@@PAVNetBlob@@KG@Z

        // SmartBox.HandleObjDescEvent:
        public NetBlobProcessedStatus HandleObjDescEvent(NetBlob* blob, UInt32 object_id, VisualDesc* vdesc, PhysicsTimestampPack* timestamps) => ((delegate* unmanaged[Thiscall]<ref SmartBox, NetBlob*, UInt32, VisualDesc*, PhysicsTimestampPack*, NetBlobProcessedStatus>)0x00453380)(ref this, blob, object_id, vdesc, timestamps); // .text:00453340 ; NetBlobProcessedStatus __thiscall SmartBox::HandleObjDescEvent(SmartBox *this, NetBlob *blob, unsigned int object_id, VisualDesc *vdesc, PhysicsTimestampPack *timestamps) .text:00453340 ?HandleObjDescEvent@SmartBox@@QAE?AW4NetBlobProcessedStatus@@PAVNetBlob@@KABVVisualDesc@@ABVPhysicsTimestampPack@@@Z

        // SmartBox.HandleParentEvent:
        public NetBlobProcessedStatus HandleParentEvent(NetBlob* blob, UInt32 object_id, UInt32 child_id, UInt32 child_location, UInt32 placement_id, PhysicsTimestampPack* timestamps) => ((delegate* unmanaged[Thiscall]<ref SmartBox, NetBlob*, UInt32, UInt32, UInt32, UInt32, PhysicsTimestampPack*, NetBlobProcessedStatus>)0x00453610)(ref this, blob, object_id, child_id, child_location, placement_id, timestamps); // .text:004535D0 ; NetBlobProcessedStatus __thiscall SmartBox::HandleParentEvent(SmartBox *this, NetBlob *blob, unsigned int object_id, unsigned int child_id, unsigned int child_location, unsigned int placement_id, PhysicsTimestampPack *timestamps) .text:004535D0 ?HandleParentEvent@SmartBox@@QAE?AW4NetBlobProcessedStatus@@PAVNetBlob@@KKKKABVPhysicsTimestampPack@@@Z

        // SmartBox.HandlePickupEvent:
        public NetBlobProcessedStatus HandlePickupEvent(NetBlob* blob, UInt32 object_id, PhysicsTimestampPack* timestamps) => ((delegate* unmanaged[Thiscall]<ref SmartBox, NetBlob*, UInt32, PhysicsTimestampPack*, NetBlobProcessedStatus>)0x00453570)(ref this, blob, object_id, timestamps); // .text:00453530 ; NetBlobProcessedStatus __thiscall SmartBox::HandlePickupEvent(SmartBox *this, NetBlob *blob, unsigned int object_id, PhysicsTimestampPack *timestamps) .text:00453530 ?HandlePickupEvent@SmartBox@@QAE?AW4NetBlobProcessedStatus@@PAVNetBlob@@KABVPhysicsTimestampPack@@@Z

        // SmartBox.HandlePlayScriptID:
        public NetBlobProcessedStatus HandlePlayScriptID(NetBlob* blob, UInt32 object_id, UInt32 script_id) => ((delegate* unmanaged[Thiscall]<ref SmartBox, NetBlob*, UInt32, UInt32, NetBlobProcessedStatus>)0x00452060)(ref this, blob, object_id, script_id); // .text:00452020 ; NetBlobProcessedStatus __thiscall SmartBox::HandlePlayScriptID(SmartBox *this, NetBlob *blob, unsigned int object_id, IDClass<_tagDataID,32,0> script_id) .text:00452020 ?HandlePlayScriptID@SmartBox@@QAE?AW4NetBlobProcessedStatus@@PAVNetBlob@@KV?$IDClass@U_tagDataID@@$0CA@$0A@@@@Z

        // SmartBox.HandlePlayScriptType:
        public NetBlobProcessedStatus HandlePlayScriptType(NetBlob* blob, UInt32 object_id, int script_type, Single mod) => ((delegate* unmanaged[Thiscall]<ref SmartBox, NetBlob*, UInt32, int, Single, NetBlobProcessedStatus>)0x004520B0)(ref this, blob, object_id, script_type, mod); // .text:00452070 ; NetBlobProcessedStatus __thiscall SmartBox::HandlePlayScriptType(SmartBox *this, NetBlob *blob, unsigned int object_id, int script_type, float mod) .text:00452070 ?HandlePlayScriptType@SmartBox@@QAE?AW4NetBlobProcessedStatus@@PAVNetBlob@@KJM@Z

        // SmartBox.HandlePlayerTeleport:
        public NetBlobProcessedStatus HandlePlayerTeleport(NetBlob* blob, UInt16 physics_timestamp) => ((delegate* unmanaged[Thiscall]<ref SmartBox, NetBlob*, UInt16, NetBlobProcessedStatus>)0x00452190)(ref this, blob, physics_timestamp); // .text:00452150 ; NetBlobProcessedStatus __thiscall SmartBox::HandlePlayerTeleport(SmartBox *this, NetBlob *blob, unsigned __int16 physics_timestamp) .text:00452150 ?HandlePlayerTeleport@SmartBox@@QAE?AW4NetBlobProcessedStatus@@PAVNetBlob@@G@Z

        // SmartBox.HandleReceivedPosition:
        public void HandleReceivedPosition(CPhysicsObj* _object, Position* position, UInt32 placement_id, int has_contact, AC1Legacy.Vector3* velocity, UInt16 position_timestamp, UInt16 teleport_timestamp, UInt16 force_position_timestamp) => ((delegate* unmanaged[Thiscall]<ref SmartBox, CPhysicsObj*, Position*, UInt32, int, AC1Legacy.Vector3*, UInt16, UInt16, UInt16, void>)0x00454070)(ref this, _object, position, placement_id, has_contact, velocity, position_timestamp, teleport_timestamp, force_position_timestamp); // .text:00453FD0 ; void __thiscall SmartBox::HandleReceivedPosition(SmartBox *this, CPhysicsObj *object, Position *position, unsigned int placement_id, int has_contact, AC1Legacy::Vector3 *velocity, unsigned __int16 position_timestamp, unsigned __int16 teleport_timestamp, unsigned __int16 force_position_timestamp) .text:00453FD0 ?HandleReceivedPosition@SmartBox@@QAEXPAVCPhysicsObj@@ABVPosition@@KHABVVector3@AC1Legacy@@GGG@Z

        // SmartBox.HandleRenderOption:
        public int HandleRenderOption(int argc, char** argv, char** status_string, char** textbox_string) => ((delegate* unmanaged[Thiscall]<ref SmartBox, int, char**, char**, char**, int>)0x00451E60)(ref this, argc, argv, status_string, textbox_string); // .text:00451E20 ; int __thiscall SmartBox::HandleRenderOption(SmartBox *this, int argc, char **argv, const char **status_string, const char **textbox_string) .text:00451E20 ?HandleRenderOption@SmartBox@@QAEHHPAPADAAPBD1@Z

        // SmartBox.HandleSetState:
        public NetBlobProcessedStatus HandleSetState(NetBlob* blob, UInt32 object_id, UInt32 new_state, PhysicsTimestampPack* timestamps) => ((delegate* unmanaged[Thiscall]<ref SmartBox, NetBlob*, UInt32, UInt32, PhysicsTimestampPack*, NetBlobProcessedStatus>)0x00453420)(ref this, blob, object_id, new_state, timestamps); // .text:004533E0 ; NetBlobProcessedStatus __thiscall SmartBox::HandleSetState(SmartBox *this, NetBlob *blob, unsigned int object_id, unsigned int new_state, PhysicsTimestampPack *timestamps) .text:004533E0 ?HandleSetState@SmartBox@@QAE?AW4NetBlobProcessedStatus@@PAVNetBlob@@KKABVPhysicsTimestampPack@@@Z

        // SmartBox.HandleSoundEvent:
        public NetBlobProcessedStatus HandleSoundEvent(NetBlob* blob, UInt32 object_id, int sound, Single volume) => ((delegate* unmanaged[Thiscall]<ref SmartBox, NetBlob*, UInt32, int, Single, NetBlobProcessedStatus>)0x00452000)(ref this, blob, object_id, sound, volume); // .text:00451FC0 ; NetBlobProcessedStatus __thiscall SmartBox::HandleSoundEvent(SmartBox *this, NetBlob *blob, unsigned int object_id, int sound, float volume) .text:00451FC0 ?HandleSoundEvent@SmartBox@@QAE?AW4NetBlobProcessedStatus@@PAVNetBlob@@KJM@Z

        // SmartBox.HandleUpdateObject:
        public NetBlobProcessedStatus HandleUpdateObject(NetBlob* blob, UInt32 object_id, VisualDesc* objdesc, PhysicsDesc* physicsdesc, WeenieDesc* wdesc) => ((delegate* unmanaged[Thiscall]<ref SmartBox, NetBlob*, UInt32, VisualDesc*, PhysicsDesc*, WeenieDesc*, NetBlobProcessedStatus>)0x00455620)(ref this, blob, object_id, objdesc, physicsdesc, wdesc); // .text:00455580 ; NetBlobProcessedStatus __thiscall SmartBox::HandleUpdateObject(SmartBox *this, NetBlob *blob, unsigned int object_id, VisualDesc *objdesc, PhysicsDesc *physicsdesc, WeenieDesc *wdesc) .text:00455580 ?HandleUpdateObject@SmartBox@@QAE?AW4NetBlobProcessedStatus@@PAVNetBlob@@KABVVisualDesc@@ABVPhysicsDesc@@ABVWeenieDesc@@@Z

        // SmartBox.HandleVectorUpdate:
        public NetBlobProcessedStatus HandleVectorUpdate(NetBlob* blob, UInt32 object_id, AC1Legacy.Vector3* velocity, AC1Legacy.Vector3* omega, PhysicsTimestampPack* timestamps) => ((delegate* unmanaged[Thiscall]<ref SmartBox, NetBlob*, UInt32, AC1Legacy.Vector3*, AC1Legacy.Vector3*, PhysicsTimestampPack*, NetBlobProcessedStatus>)0x004534C0)(ref this, blob, object_id, velocity, omega, timestamps); // .text:00453480 ; NetBlobProcessedStatus __thiscall SmartBox::HandleVectorUpdate(SmartBox *this, NetBlob *blob, unsigned int object_id, AC1Legacy::Vector3 *velocity, AC1Legacy::Vector3 *omega, PhysicsTimestampPack *timestamps) .text:00453480 ?HandleVectorUpdate@SmartBox@@QAE?AW4NetBlobProcessedStatus@@PAVNetBlob@@KABVVector3@AC1Legacy@@1ABVPhysicsTimestampPack@@@Z

        // SmartBox.Hide:
        public void Hide() => ((delegate* unmanaged[Thiscall]<ref SmartBox, void>)0x00451D80)(ref this); // .text:00451D40 ; void __thiscall SmartBox::Hide(SmartBox *this) .text:00451D40 ?Hide@SmartBox@@QAEXXZ

        // SmartBox.Init:
        public static SmartBox* Init(NIList<NetBlob>* _in_queue, int test_mode) => ((delegate* unmanaged[Cdecl]<NIList<NetBlob>*, int, SmartBox*>)0x00455710)(_in_queue, test_mode); // .text:00455670 ; SmartBox *__cdecl SmartBox::Init(NIList<NetBlob *> *_in_queue, int test_mode) .text:00455670 ?Init@SmartBox@@SAPAV1@PAV?$NIList@PAVNetBlob@@@@H@Z

        // SmartBox.InitInternal:
        public Byte InitInternal(NIList<NetBlob>* _in_queue) => ((delegate* unmanaged[Thiscall]<ref SmartBox, NIList<NetBlob>*, Byte>)0x00455290)(ref this, _in_queue); // .text:004551F0 ; bool __thiscall SmartBox::InitInternal(SmartBox *this, NIList<NetBlob *> *_in_queue) .text:004551F0 ?InitInternal@SmartBox@@IAE_NPAV?$NIList@PAVNetBlob@@@@@Z

        // SmartBox.PlayerPhysicsUpdatedCallback:
        public void PlayerPhysicsUpdatedCallback() => ((delegate* unmanaged[Thiscall]<ref SmartBox, void>)0x00452DA0)(ref this); // .text:00452D60 ; void __thiscall SmartBox::PlayerPhysicsUpdatedCallback(SmartBox *this) .text:00452D60 ?PlayerPhysicsUpdatedCallback@SmartBox@@QAEXXZ

        // SmartBox.PlayerPositionUpdated:
        public void PlayerPositionUpdated(int teleporting, Single distance_moved) => ((delegate* unmanaged[Thiscall]<ref SmartBox, int, Single, void>)0x00453910)(ref this, teleporting, distance_moved); // .text:00453870 ; void __thiscall SmartBox::PlayerPositionUpdated(SmartBox *this, int teleporting, float distance_moved) .text:00453870 ?PlayerPositionUpdated@SmartBox@@IAEXHM@Z

        // SmartBox.ProcessNetBlobs:
        public void ProcessNetBlobs() => ((delegate* unmanaged[Thiscall]<ref SmartBox, void>)0x00454B10)(ref this); // .text:00454A70 ; void __thiscall SmartBox::ProcessNetBlobs(SmartBox *this) .text:00454A70 ?ProcessNetBlobs@SmartBox@@IAEXXZ

        // SmartBox.ProcessObjectNetBlobs:
        public void ProcessObjectNetBlobs(CPhysicsObj* _object) => ((delegate* unmanaged[Thiscall]<ref SmartBox, CPhysicsObj*, void>)0x00454BC0)(ref this, _object); // .text:00454B20 ; void __thiscall SmartBox::ProcessObjectNetBlobs(SmartBox *this, CPhysicsObj *object) .text:00454B20 ?ProcessObjectNetBlobs@SmartBox@@IAEXPAVCPhysicsObj@@@Z

        // SmartBox.QueueBlobForObject:
        public void QueueBlobForObject(UInt32 object_id, NetBlob* blob) => ((delegate* unmanaged[Thiscall]<ref SmartBox, UInt32, NetBlob*, void>)0x00451BD0)(ref this, object_id, blob); // .text:00451B90 ; void __thiscall SmartBox::QueueBlobForObject(SmartBox *this, unsigned int object_id, NetBlob *blob) .text:00451B90 ?QueueBlobForObject@SmartBox@@IAEXKPAVNetBlob@@@Z

        // SmartBox.QueueNetBlob:
        public void QueueNetBlob(NetBlob* blob) => ((delegate* unmanaged[Thiscall]<ref SmartBox, NetBlob*, void>)0x00453A20)(ref this, blob); // .text:00453980 ; void __thiscall SmartBox::QueueNetBlob(SmartBox *this, NetBlob *blob) .text:00453980 ?QueueNetBlob@SmartBox@@IAEXPAVNetBlob@@@Z

        // SmartBox.RenderNormalMode:
        public void RenderNormalMode() => ((delegate* unmanaged[Thiscall]<ref SmartBox, void>)0x00453B40)(ref this); // .text:00453AA0 ; void __thiscall SmartBox::RenderNormalMode(SmartBox *this) .text:00453AA0 ?RenderNormalMode@SmartBox@@IAEXXZ

        // SmartBox.Reset:
        public void Reset(int clear_objects) => ((delegate* unmanaged[Thiscall]<ref SmartBox, int, void>)0x00453C90)(ref this, clear_objects); // .text:00453BF0 ; void __thiscall SmartBox::Reset(SmartBox *this, int clear_objects) .text:00453BF0 ?Reset@SmartBox@@QAEXH@Z

        // SmartBox.ResetDetailTexturing:
        public static Byte ResetDetailTexturing() => ((delegate* unmanaged[Cdecl]<Byte>)0x004530B0)(); // .text:00453070 ; bool __cdecl SmartBox::ResetDetailTexturing() .text:00453070 ?ResetDetailTexturing@SmartBox@@SA_NXZ

        // SmartBox.SetDefaultFov:
        public void SetDefaultFov(Single degrees) => ((delegate* unmanaged[Thiscall]<ref SmartBox, Single, void>)0x00451EA0)(ref this, degrees); // .text:00451E60 ; void __thiscall SmartBox::SetDefaultFov(SmartBox *this, float degrees) .text:00451E60 ?SetDefaultFov@SmartBox@@QAEXM@Z

        // SmartBox.SetDetailTexturing:
        public Byte SetDetailTexturing(Byte landscape, Byte environment) => ((delegate* unmanaged[Thiscall]<ref SmartBox, Byte, Byte, Byte>)0x00451E30)(ref this, landscape, environment); // .text:00451DF0 ; bool __thiscall SmartBox::SetDetailTexturing(SmartBox *this, bool landscape, bool environment) .text:00451DF0 ?SetDetailTexturing@SmartBox@@QAE_N_N0@Z

        // SmartBox.SetMode:
        public int SetMode(int _x, int _y, int _width, int _height) => ((delegate* unmanaged[Thiscall]<ref SmartBox, int, int, int, int, int>)0x00451D90)(ref this, _x, _y, _width, _height); // .text:00451D50 ; int __thiscall SmartBox::SetMode(SmartBox *this, int _x, int _y, int _width, int _height) .text:00451D50 ?SetMode@SmartBox@@QAEHHHHH@Z

        // SmartBox.SetNormalMode:
        public int SetNormalMode() => ((delegate* unmanaged[Thiscall]<ref SmartBox, int>)0x00453160)(ref this); // .text:00453120 ; int __thiscall SmartBox::SetNormalMode(SmartBox *this) .text:00453120 ?SetNormalMode@SmartBox@@QAEHXZ

        // SmartBox.SetOverrideFovDistance:
        public void SetOverrideFovDistance(Byte fEnable, Single i_vdst) => ((delegate* unmanaged[Thiscall]<ref SmartBox, Byte, Single, void>)0x00451C00)(ref this, fEnable, i_vdst); // .text:00451BC0 ; void __thiscall SmartBox::SetOverrideFovDistance(SmartBox *this, bool fEnable, float i_vdst) .text:00451BC0 ?SetOverrideFovDistance@SmartBox@@QAEX_NM@Z

        // SmartBox.SetRegion:
        public int SetRegion(UInt32 region_num) => ((delegate* unmanaged[Thiscall]<ref SmartBox, UInt32, int>)0x00453230)(ref this, region_num); // .text:004531F0 ; int __thiscall SmartBox::SetRegion(SmartBox *this, unsigned int region_num) .text:004531F0 ?SetRegion@SmartBox@@QAEHK@Z

        // SmartBox.SetTargetObjectID:
        public void SetTargetObjectID(UInt32 new_target_object_id) => ((delegate* unmanaged[Thiscall]<ref SmartBox, UInt32, void>)0x00451D60)(ref this, new_target_object_id); // .text:00451D20 ; void __thiscall SmartBox::SetTargetObjectID(SmartBox *this, unsigned int new_target_object_id) .text:00451D20 ?SetTargetObjectID@SmartBox@@QAEXK@Z

        // SmartBox.SetTargettingCallback:
        public void SetTargettingCallback(delegate* unmanaged[Cdecl]<UInt32, ObjectSelectStatus, tagRECT*, Single> targetting_callback_func) => ((delegate* unmanaged[Thiscall]<ref SmartBox, delegate* unmanaged[Cdecl]<UInt32, ObjectSelectStatus, tagRECT*, Single>, void>)0x00451D50)(ref this, targetting_callback_func); // .text:00451D10 ; void __thiscall SmartBox::SetTargettingCallback(SmartBox *this, void (__cdecl *targetting_callback_func)(unsigned int, ObjectSelectStatus, tagRECT *, const float)) .text:00451D10 ?SetTargettingCallback@SmartBox@@QAEXP6AXKW4ObjectSelectStatus@@ABUtagRECT@@M@Z@Z

        // SmartBox.SetWorldAmbientLight:
        public void SetWorldAmbientLight(Single intensity, UInt32 color) => ((delegate* unmanaged[Thiscall]<ref SmartBox, Single, UInt32, void>)0x004530E0)(ref this, intensity, color); // .text:004530A0 ; void __thiscall SmartBox::SetWorldAmbientLight(SmartBox *this, float intensity, unsigned int color) .text:004530A0 ?SetWorldAmbientLight@SmartBox@@QAEXMK@Z

        // SmartBox.Show:
        public void Show() => ((delegate* unmanaged[Thiscall]<ref SmartBox, void>)0x00451D70)(ref this); // .text:00451D30 ; void __thiscall SmartBox::Show(SmartBox *this) .text:00451D30 ?Show@SmartBox@@QAEXXZ

        // SmartBox.TeleportPlayer:
        public void TeleportPlayer(Position* new_pos) => ((delegate* unmanaged[Thiscall]<ref SmartBox, Position*, void>)0x004539B0)(ref this, new_pos); // .text:00453910 ; void __thiscall SmartBox::TeleportPlayer(SmartBox *this, Position *new_pos) .text:00453910 ?TeleportPlayer@SmartBox@@IAEXABVPosition@@@Z

        // SmartBox.UnpackPositionEvent:
        public NetBlobProcessedStatus UnpackPositionEvent(UInt32 object_id, void** buff, UInt32 size) => ((delegate* unmanaged[Thiscall]<ref SmartBox, UInt32, void**, UInt32, NetBlobProcessedStatus>)0x00454360)(ref this, object_id, buff, size); // .text:004542C0 ; NetBlobProcessedStatus __thiscall SmartBox::UnpackPositionEvent(SmartBox *this, unsigned int object_id, void **buff, unsigned int size) .text:004542C0 ?UnpackPositionEvent@SmartBox@@QAE?AW4NetBlobProcessedStatus@@KAAPAXI@Z

        // SmartBox.UpdateVisualDesc:
        public int UpdateVisualDesc(CPhysicsObj* _object, VisualDesc* vdesc, UInt16 vdesc_ts) => ((delegate* unmanaged[Thiscall]<ref SmartBox, CPhysicsObj*, VisualDesc*, UInt16, int>)0x00451F80)(ref this, _object, vdesc, vdesc_ts); // .text:00451F40 ; int __thiscall SmartBox::UpdateVisualDesc(SmartBox *this, CPhysicsObj *object, VisualDesc *vdesc, unsigned __int16 vdesc_ts) .text:00451F40 ?UpdateVisualDesc@SmartBox@@QAEHPAVCPhysicsObj@@ABVVisualDesc@@G@Z

        // SmartBox.UseTime:
        public void UseTime() => ((delegate* unmanaged[Thiscall]<ref SmartBox, void>)0x004554B0)(ref this); // .text:00455410 ; void __thiscall SmartBox::UseTime(SmartBox *this) .text:00455410 ?UseTime@SmartBox@@QAEXXZ

        // SmartBox.convert_to_player_space:
        public int convert_to_player_space(CPhysicsObj* _object, AC1Legacy.Vector3* _return_vector) => ((delegate* unmanaged[Thiscall]<ref SmartBox, CPhysicsObj*, AC1Legacy.Vector3*, int>)0x00452DE0)(ref this, _object, _return_vector); // .text:00452DA0 ; int __thiscall SmartBox::convert_to_player_space(SmartBox *this, CPhysicsObj *object, AC1Legacy::Vector3 *_return_vector) .text:00452DA0 ?convert_to_player_space@SmartBox@@QBEHPAVCPhysicsObj@@AAVVector3@AC1Legacy@@@Z

        // SmartBox.find_object:
        public static Byte find_object(UInt32 _mouseX, UInt32 _mouseY) => ((delegate* unmanaged[Cdecl]<UInt32, UInt32, Byte>)0x00451CA0)(_mouseX, _mouseY); // .text:00451C60 ; bool __cdecl SmartBox::find_object(unsigned int _mouseX, unsigned int _mouseY) .text:00451C60 ?find_object@SmartBox@@SA_NKK@Z

        // SmartBox.get_found_object_id:
        public static UInt32 get_found_object_id() => ((delegate* unmanaged[Cdecl]<UInt32>)0x00451D20)(); // .text:00451CE0 ; unsigned int __cdecl SmartBox::get_found_object_id() .text:00451CE0 ?get_found_object_id@SmartBox@@SAKXZ

        // SmartBox.get_player_visualdesc:
        public VisualDesc* get_player_visualdesc() => ((delegate* unmanaged[Thiscall]<ref SmartBox, VisualDesc*>)0x00451BC0)(ref this); // .text:00451B80 ; VisualDesc *__thiscall SmartBox::get_player_visualdesc(SmartBox *this) .text:00451B80 ?get_player_visualdesc@SmartBox@@QBEPAVVisualDesc@@XZ

        // SmartBox.init_player:
        public void init_player(CPhysicsObj* player_object, int autonomous) => ((delegate* unmanaged[Thiscall]<ref SmartBox, CPhysicsObj*, int, void>)0x00453D20)(ref this, player_object, autonomous); // .text:00453C80 ; void __thiscall SmartBox::init_player(SmartBox *this, CPhysicsObj *player_object, int autonomous) .text:00453C80 ?init_player@SmartBox@@IAEXPAVCPhysicsObj@@H@Z

        // SmartBox.is_player_outside:
        public int is_player_outside() => ((delegate* unmanaged[Thiscall]<ref SmartBox, int>)0x00451EC0)(ref this); // .text:00451E80 ; int __thiscall SmartBox::is_player_outside(SmartBox *this) .text:00451E80 ?is_player_outside@SmartBox@@QBEHXZ

        // SmartBox.is_selected_object_in_view:
        public static Byte is_selected_object_in_view() => ((delegate* unmanaged[Cdecl]<Byte>)0x00451BF0)(); // .text:00451BB0 ; bool __cdecl SmartBox::is_selected_object_in_view() .text:00451BB0 ?is_selected_object_in_view@SmartBox@@SA_NXZ

        // SmartBox.set_found_object:
        public static void set_found_object(UInt32 iid, UInt32 index) => ((delegate* unmanaged[Cdecl]<UInt32, UInt32, void>)0x00451D30)(iid, index); // .text:00451CF0 ; void __cdecl SmartBox::set_found_object(unsigned int iid, unsigned int index) .text:00451CF0 ?set_found_object@SmartBox@@SAXKK@Z

        // SmartBox.set_mid_radius:
        public int set_mid_radius(int mid_radius) => ((delegate* unmanaged[Thiscall]<ref SmartBox, int, int>)0x004531C0)(ref this, mid_radius); // .text:00453180 ; int __thiscall SmartBox::set_mid_radius(SmartBox *this, int mid_radius) .text:00453180 ?set_mid_radius@SmartBox@@QAEHJ@Z

        // SmartBox.set_selected_object_id:
        public static void set_selected_object_id(UInt32 _id) => ((delegate* unmanaged[Cdecl]<UInt32, void>)0x00451BE0)(_id); // .text:00451BA0 ; void __cdecl SmartBox::set_selected_object_id(unsigned int _id) .text:00451BA0 ?set_selected_object_id@SmartBox@@SAXK@Z

        // SmartBox.set_viewer:
        public void set_viewer(Position* new_viewer, int set_sought_position) => ((delegate* unmanaged[Thiscall]<ref SmartBox, Position*, int, void>)0x00452C80)(ref this, new_viewer, set_sought_position); // .text:00452C40 ; void __thiscall SmartBox::set_viewer(SmartBox *this, Position *new_viewer, int set_sought_position) .text:00452C40 ?set_viewer@SmartBox@@QAEXABVPosition@@H@Z

        // SmartBox.set_viewer_home:
        public void set_viewer_home() => ((delegate* unmanaged[Thiscall]<ref SmartBox, void>)0x00453280)(ref this); // .text:00453240 ; void __thiscall SmartBox::set_viewer_home(SmartBox *this) .text:00453240 ?set_viewer_home@SmartBox@@QAEXXZ

        // SmartBox.teleport_in_progress:
        public Byte teleport_in_progress() => ((delegate* unmanaged[Thiscall]<ref SmartBox, Byte>)0x00451C60)(ref this); // .text:00451C20 ; bool __thiscall SmartBox::teleport_in_progress(SmartBox *this) .text:00451C20 ?teleport_in_progress@SmartBox@@QAE_NXZ

        // SmartBox.teleport_occured:
        public int teleport_occured() => ((delegate* unmanaged[Thiscall]<ref SmartBox, int>)0x00451C80)(ref this); // .text:00451C40 ; int __thiscall SmartBox::teleport_occured(SmartBox *this) .text:00451C40 ?teleport_occured@SmartBox@@QAEHXZ

        // SmartBox.update_viewer:
        public void update_viewer() => ((delegate* unmanaged[Thiscall]<ref SmartBox, void>)0x00453D80)(ref this); // .text:00453CE0 ; void __thiscall SmartBox::update_viewer(SmartBox *this) .text:00453CE0 ?update_viewer@SmartBox@@IAEXXZ

        // Globals:
        public static int* click_object_index = (int*)0x00819618; // .data:00818618 ; int SmartBox::click_object_index .data:00818618 ?click_object_index@SmartBox@@1HA
        public static UInt32* click_object_id = (UInt32*)0x0083DA44; // .data:0083CA44 ; unsigned int SmartBox::click_object_id .data:0083CA44 ?click_object_id@SmartBox@@1KA
        public static UInt32* m_cyWindowFindPos = (UInt32*)0x0083DA50; // .data:0083CA50 ; unsigned int SmartBox::m_cyWindowFindPos .data:0083CA50 ?m_cyWindowFindPos@SmartBox@@1KA
        public static Single* s_fViewerLightFalloff = (Single*)0x00819610; // .data:00818610 ; float SmartBox::s_fViewerLightFalloff .data:00818610 ?s_fViewerLightFalloff@SmartBox@@1MA
        public static UInt32* m_cxWindowFindPos = (UInt32*)0x0083DA4C; // .data:0083CA4C ; unsigned int SmartBox::m_cxWindowFindPos .data:0083CA4C ?m_cxWindowFindPos@SmartBox@@1KA
        public static int* clear_screen = (int*)0x0083DA54; // .data:0083CA54 ; int SmartBox::clear_screen .data:0083CA54 ?clear_screen@SmartBox@@1HA
        public static SmartBox** smartbox = (SmartBox**)0x0083DA58; // .data:0083CA58 ; SmartBox *SmartBox::smartbox .data:0083CA58 ?smartbox@SmartBox@@1PAV1@A
        public static Single* s_fViewerLightIntensity = (Single*)0x0083DC10; // .data:0083CC10 ; float SmartBox::s_fViewerLightIntensity .data:0083CC10 ?s_fViewerLightIntensity@SmartBox@@1MA
        public static Byte* lookingForObject = (Byte*)0x0083DA48; // .data:0083CA48 ; bool SmartBox::lookingForObject .data:0083CA48 ?lookingForObject@SmartBox@@1_NA
    }
    public unsafe struct PhysicsTimestampPack {
        // Struct:
        public PackObj a0;
        public UInt16 ts1;
        public UInt16 ts2;
        public override string ToString() => $"a0(PackObj):{a0}, ts1:{ts1:X4}, ts2:{ts2:X4}";

        // Functions:

        // PhysicsTimestampPack.__Ctor:
        public void __Ctor() => ((delegate* unmanaged[Thiscall]<ref PhysicsTimestampPack, void>)0x005179F0)(ref this); // .text:00516EF0 ; void __thiscall PhysicsTimestampPack::PhysicsTimestampPack(PhysicsTimestampPack *this) .text:00516EF0 ??0PhysicsTimestampPack@@QAE@XZ

        // PhysicsTimestampPack.Pack:
        public UInt32 Pack(void** addr, UInt32 size) => ((delegate* unmanaged[Thiscall]<ref PhysicsTimestampPack, void**, UInt32, UInt32>)0x00517A10)(ref this, addr, size); // .text:00516F10 ; unsigned int __thiscall PhysicsTimestampPack::Pack(PhysicsTimestampPack *this, void **addr, unsigned int size) .text:00516F10 ?Pack@PhysicsTimestampPack@@UAEIAAPAXI@Z

        // PhysicsTimestampPack.UnPack:
        public int UnPack(void** addr, UInt32 size) => ((delegate* unmanaged[Thiscall]<ref PhysicsTimestampPack, void**, UInt32, int>)0x00517A50)(ref this, addr, size); // .text:00516F50 ; int __thiscall PhysicsTimestampPack::UnPack(PhysicsTimestampPack *this, void **addr, unsigned int size) .text:00516F50 ?UnPack@PhysicsTimestampPack@@UAEHAAPAXI@Z
    }

    public unsafe struct VisualDesc {
        public PackObj packObj;
    };
    public unsafe struct CameraManager {
        // Struct:
        public CInputHandler a0;
        public IInputActionCallback a1;
        public Single t_stiffness;
        public Single r_stiffness;
        public UInt32 pivot_object_id;
        public int pivot_part_index;
        public AC1Legacy.Vector3 pivot_offset;
        public UInt32 target_object_id;
        public int target_part_index;
        public AC1Legacy.Vector3 target_offset;
        public AC1Legacy.Vector3 direction;
        public CameraTarget target_status;
        public AC1Legacy.Vector3 viewer_offset;
        public Byte m_bAlignCameraToSlope;
        public Single m_rCameraStiffness;
        public Single m_rCameraAdjustmentSpeed;
        public UInt32 m_dwPivotOffsetMovement;
        public UInt32 m_dwCameraOffsetMovement;
        public Single m_rMovementSpeed;
        public Single scale;
        public Double last_update_time;
        public fixed int old_velocities[5];
        public int old_velocity_num;
        public Byte m_bEnabled;
        public CameraSet* m_pCurrentCameraSet;
        public override string ToString() => $"a0(CInputHandler):{a0}, a1(IInputActionCallback):{a1}, t_stiffness:{t_stiffness:n5}, r_stiffness:{r_stiffness:n5}, pivot_object_id:{pivot_object_id:X8}, pivot_part_index(int):{pivot_part_index}, pivot_offset(AC1Legacy.Vector3):{pivot_offset}, target_object_id:{target_object_id:X8}, target_part_index(int):{target_part_index}, target_offset(AC1Legacy.Vector3):{target_offset}, direction(AC1Legacy.Vector3):{direction}, target_status(CameraTarget):{target_status}, viewer_offset(AC1Legacy.Vector3):{viewer_offset}, m_bAlignCameraToSlope:{m_bAlignCameraToSlope:X2}, m_rCameraStiffness:{m_rCameraStiffness:n5}, m_rCameraAdjustmentSpeed:{m_rCameraAdjustmentSpeed:n5}, m_dwPivotOffsetMovement:{m_dwPivotOffsetMovement:X8}, m_dwCameraOffsetMovement:{m_dwCameraOffsetMovement:X8}, m_rMovementSpeed:{m_rMovementSpeed:n5}, scale:{scale:n5}, last_update_time:{last_update_time:n5}, old_velocities[5](fixed int):{old_velocities[5]}, old_velocity_num(int):{old_velocity_num}, m_bEnabled:{m_bEnabled:X2}, m_pCurrentCameraSet:->(CameraSet*)0x{(int)m_pCurrentCameraSet:X8}";
        // Enums:
        public enum MovementDirectionFlags : UInt32 {
            mdf_Left = 0x1,
            mdf_Right = 0x2,
            mdf_XAxis = 0x3,
            mdf_Forward = 0x4,
            mdf_Backward = 0x8,
            mdf_YAxis = 0xC,
            mdf_Up = 0x10,
            mdf_Down = 0x20,
            mdf_ZAxis = 0x30,
        };

        // Functions:

        // CameraManager.__Ctor:
        public void __Ctor() => ((delegate* unmanaged[Thiscall]<ref CameraManager, void>)0x004571B0)(ref this); // .text:00457090 ; void __thiscall CameraManager::CameraManager(CameraManager *this) .text:00457090 ??0CameraManager@@QAE@XZ

        // CameraManager.ClearTarget:
        public void ClearTarget() => ((delegate* unmanaged[Thiscall]<ref CameraManager, void>)0x00455FA0)(ref this); // .text:00455E80 ; void __thiscall CameraManager::ClearTarget(CameraManager *this) .text:00455E80 ?ClearTarget@CameraManager@@QAEXXZ

        // CameraManager.FlagsToVector:
        public AC1Legacy.Vector3* FlagsToVector(AC1Legacy.Vector3* result, UInt32 flags) => ((delegate* unmanaged[Thiscall]<ref CameraManager, AC1Legacy.Vector3*, UInt32, AC1Legacy.Vector3*>)0x00456510)(ref this, result, flags); // .text:004563F0 ; AC1Legacy::Vector3 *__thiscall CameraManager::FlagsToVector(CameraManager *this, AC1Legacy::Vector3 *result, unsigned int flags) .text:004563F0 ?FlagsToVector@CameraManager@@IBE?AVVector3@AC1Legacy@@K@Z

        // CameraManager.MouseLookHandler:
        public void MouseLookHandler(int i_nXMove, int i_nYMove) => ((delegate* unmanaged[Thiscall]<ref CameraManager, int, int, void>)0x00456260)(ref this, i_nXMove, i_nYMove); // .text:00456140 ; void __thiscall CameraManager::MouseLookHandler(CameraManager *this, int i_nXMove, int i_nYMove) .text:00456140 ?MouseLookHandler@CameraManager@@MAEXJJ@Z

        // CameraManager.OnAction:
        public Byte OnAction(InputEvent* i_evt) => ((delegate* unmanaged[Thiscall]<ref CameraManager, InputEvent*, Byte>)0x00456060)(ref this, i_evt); // .text:00455F40 ; bool __thiscall CameraManager::OnAction(CameraManager *this, InputEvent *i_evt) .text:00455F40 ?OnAction@CameraManager@@MAE_NABVInputEvent@@@Z

        // CameraManager.OnStiffnessChanged:
        public static void OnStiffnessChanged(PStringBase<char>* i_sPref) => ((delegate* unmanaged[Cdecl]<PStringBase<char>*, void>)0x004565B0)(i_sPref); // .text:00456490 ; void __cdecl CameraManager::OnStiffnessChanged(PStringBase<char> *i_sPref) .text:00456490 ?OnStiffnessChanged@CameraManager@@SAXABV?$PStringBase@D@@@Z

        // CameraManager.QueryPivotPosition:
        public int QueryPivotPosition(Position* pivot_position) => ((delegate* unmanaged[Thiscall]<ref CameraManager, Position*, int>)0x00456610)(ref this, pivot_position); // .text:004564F0 ; int __thiscall CameraManager::QueryPivotPosition(CameraManager *this, Position *pivot_position) .text:004564F0 ?QueryPivotPosition@CameraManager@@QBEHAAVPosition@@@Z

        // CameraManager.SetCameraSet:
        public void SetCameraSet(CameraSet* pCameraSet) => ((delegate* unmanaged[Thiscall]<ref CameraManager, CameraSet*, void>)0x00456430)(ref this, pCameraSet); // .text:00456310 ; void __thiscall CameraManager::SetCameraSet(CameraManager *this, CameraSet *pCameraSet) .text:00456310 ?SetCameraSet@CameraManager@@QAEXPAVCameraSet@@@Z

        // CameraManager.SetPivotObject:
        public void SetPivotObject(UInt32 object_id, int part_index) => ((delegate* unmanaged[Thiscall]<ref CameraManager, UInt32, int, void>)0x00455FC0)(ref this, object_id, part_index); // .text:00455EA0 ; void __thiscall CameraManager::SetPivotObject(CameraManager *this, unsigned int object_id, int part_index) .text:00455EA0 ?SetPivotObject@CameraManager@@QAEXKJ@Z

        // CameraManager.SetRotationalStiffness:
        public int SetRotationalStiffness(Single stiffness) => ((delegate* unmanaged[Thiscall]<ref CameraManager, Single, int>)0x00456020)(ref this, stiffness); // .text:00455F00 ; int __thiscall CameraManager::SetRotationalStiffness(CameraManager *this, float stiffness) .text:00455F00 ?SetRotationalStiffness@CameraManager@@QAEHM@Z

        // CameraManager.SetStiffness:
        public Byte SetStiffness(Single stiffness) => ((delegate* unmanaged[Thiscall]<ref CameraManager, Single, Byte>)0x004574E0)(ref this, stiffness); // .text:004573C0 ; bool __thiscall CameraManager::SetStiffness(CameraManager *this, float stiffness) .text:004573C0 ?SetStiffness@CameraManager@@QAE_NM@Z

        // CameraManager.SetTarget:
        public void SetTarget(CameraTarget target) => ((delegate* unmanaged[Thiscall]<ref CameraManager, CameraTarget, void>)0x00455FB0)(ref this, target); // .text:00455E90 ; void __thiscall CameraManager::SetTarget(CameraManager *this, CameraTarget target) .text:00455E90 ?SetTarget@CameraManager@@QAEXW4CameraTarget@@@Z

        // CameraManager.SetTargetDirection:
        public void SetTargetDirection(AC1Legacy.Vector3* dir) => ((delegate* unmanaged[Thiscall]<ref CameraManager, AC1Legacy.Vector3*, void>)0x004564C0)(ref this, dir); // .text:004563A0 ; void __thiscall CameraManager::SetTargetDirection(CameraManager *this, AC1Legacy::Vector3 *dir) .text:004563A0 ?SetTargetDirection@CameraManager@@QAEXABVVector3@AC1Legacy@@@Z

        // CameraManager.SetTargetObject:
        public void SetTargetObject(UInt32 object_id, int part_index) => ((delegate* unmanaged[Thiscall]<ref CameraManager, UInt32, int, void>)0x004564A0)(ref this, object_id, part_index); // .text:00456380 ; void __thiscall CameraManager::SetTargetObject(CameraManager *this, unsigned int object_id, int part_index) .text:00456380 ?SetTargetObject@CameraManager@@QAEXKJ@Z

        // CameraManager.SetTranslationalStiffness:
        public int SetTranslationalStiffness(Single stiffness) => ((delegate* unmanaged[Thiscall]<ref CameraManager, Single, int>)0x00455FE0)(ref this, stiffness); // .text:00455EC0 ; int __thiscall CameraManager::SetTranslationalStiffness(CameraManager *this, float stiffness) .text:00455EC0 ?SetTranslationalStiffness@CameraManager@@QAEHM@Z

        // CameraManager.ToggleMouseLook:
        public void ToggleMouseLook(int camera_on) => ((delegate* unmanaged[Thiscall]<ref CameraManager, int, void>)0x00456280)(ref this, camera_on); // .text:00456160 ; void __thiscall CameraManager::ToggleMouseLook(CameraManager *this, int camera_on) .text:00456160 ?ToggleMouseLook@CameraManager@@QAEXH@Z

        // CameraManager.UpdateCamera:
        public Position* UpdateCamera(Position* result, Position* viewer_pos) => ((delegate* unmanaged[Thiscall]<ref CameraManager, Position*, Position*, Position*>)0x00456780)(ref this, result, viewer_pos); // .text:00456660 ; Position *__thiscall CameraManager::UpdateCamera(CameraManager *this, Position *result, Position *viewer_pos) .text:00456660 ?UpdateCamera@CameraManager@@QAE?AVPosition@@ABV2@@Z
    }

    public unsafe struct CameraSet {
        // Struct:
        public Turbine_RefCount a0;
        public CameraManager* cm;
        public SmartBox* sbox;
        public int looking_down;
        public int in_map_mode;
        public int mouselook_active;
        public int camera_movement_active;
        public int targeting;
        public int rot_left;
        public int rot_right;
        public int lower;
        public int raise;
        public int farther;
        public int closer;
        public Single current_stiffness;
        public Int16 mouselook_x_extent;
        public Int16 mouselook_y_extent;
        public AC1Legacy.Vector3 lookdown_saved_offset;
        public AC1Legacy.Vector3 lookdown_saved_target_dir;
        public Double m_ttLastRotate;
        public Double m_ttLastRaiseOrLower;
        public Double m_ttLastZoom;
        public Double m_LastServerMessage;
        public Double m_LastMouseMovement;
        public override string ToString() => $"a0(Turbine_RefCount):{a0}, cm:->(CameraManager*)0x{(int)cm:X8}, sbox:->(SmartBox*)0x{(int)sbox:X8}, looking_down(int):{looking_down}, in_map_mode(int):{in_map_mode}, mouselook_active(int):{mouselook_active}, camera_movement_active(int):{camera_movement_active}, targeting(int):{targeting}, rot_left(int):{rot_left}, rot_right(int):{rot_right}, lower(int):{lower}, raise(int):{raise}, farther(int):{farther}, closer(int):{closer}, current_stiffness:{current_stiffness:n5}, mouselook_x_extent:{mouselook_x_extent}, mouselook_y_extent:{mouselook_y_extent}, lookdown_saved_offset(AC1Legacy.Vector3):{lookdown_saved_offset}, lookdown_saved_target_dir(AC1Legacy.Vector3):{lookdown_saved_target_dir}, m_ttLastRotate:{m_ttLastRotate:n5}, m_ttLastRaiseOrLower:{m_ttLastRaiseOrLower:n5}, m_ttLastZoom:{m_ttLastZoom:n5}, m_LastServerMessage:{m_LastServerMessage:n5}, m_LastMouseMovement:{m_LastMouseMovement:n5}";

        // Functions:

        // CameraSet.__Ctor:
        public void __Ctor(SmartBox* _sbox) => ((delegate* unmanaged[Thiscall]<ref CameraSet, SmartBox*, void>)0x004591E0)(ref this, _sbox); // .text:004590C0 ; void __thiscall CameraSet::CameraSet(CameraSet *this, SmartBox *_sbox) .text:004590C0 ??0CameraSet@@QAE@PAVSmartBox@@@Z

        // CameraSet.Closer:
        public void Closer(int keep_going, Single i_fChangeModOverride) => ((delegate* unmanaged[Thiscall]<ref CameraSet, int, Single, void>)0x004587F0)(ref this, keep_going, i_fChangeModOverride); // .text:004586D0 ; void __thiscall CameraSet::Closer(CameraSet *this, int keep_going, float i_fChangeModOverride) .text:004586D0 ?Closer@CameraSet@@QAEXHM@Z

        // CameraSet.Farther:
        public void Farther(int keep_going, Single i_fChangeModOverride) => ((delegate* unmanaged[Thiscall]<ref CameraSet, int, Single, void>)0x004589B0)(ref this, keep_going, i_fChangeModOverride); // .text:00458890 ; void __thiscall CameraSet::Farther(CameraSet *this, int keep_going, float i_fChangeModOverride) .text:00458890 ?Farther@CameraSet@@QAEXHM@Z

        // CameraSet.FilterMouseInput:
        public void FilterMouseInput(Single _DeltaX, Single _DeltaY, Single _MouseSmoothingAmount, Single* o_FilteredX, Single* o_FilteredY) => ((delegate* unmanaged[Thiscall]<ref CameraSet, Single, Single, Single, Single*, Single*, void>)0x00457650)(ref this, _DeltaX, _DeltaY, _MouseSmoothingAmount, o_FilteredX, o_FilteredY); // .text:00457530 ; void __thiscall CameraSet::FilterMouseInput(CameraSet *this, const float _DeltaX, const float _DeltaY, const float _MouseSmoothingAmount, float *o_FilteredX, float *o_FilteredY) .text:00457530 ?FilterMouseInput@CameraSet@@IAEXMMMAAM0@Z

        // CameraSet.InHead:
        public int InHead(AC1Legacy.Vector3 camera_off) => ((delegate* unmanaged[Thiscall]<ref CameraSet, AC1Legacy.Vector3, int>)0x00457570)(ref this, camera_off); // .text:00457450 ; int __thiscall CameraSet::InHead(CameraSet *this, AC1Legacy::Vector3 camera_off) .text:00457450 ?InHead@CameraSet@@QAEHVVector3@AC1Legacy@@@Z

        // CameraSet.InHead:
        public int InHead() => ((delegate* unmanaged[Thiscall]<ref CameraSet, int>)0x004577A0)(ref this); // .text:00457680 ; int __thiscall CameraSet::InHead(CameraSet *this) .text:00457680 ?InHead@CameraSet@@QAEHXZ

        // CameraSet.LookDown:
        public void LookDown(int look_down) => ((delegate* unmanaged[Thiscall]<ref CameraSet, int, void>)0x00458110)(ref this, look_down); // .text:00457FF0 ; void __thiscall CameraSet::LookDown(CameraSet *this, int look_down) .text:00457FF0 ?LookDown@CameraSet@@QAEXH@Z

        // CameraSet.Lower:
        public void Lower(int keep_going, Single i_fChangeModOverride) => ((delegate* unmanaged[Thiscall]<ref CameraSet, int, Single, void>)0x00457E10)(ref this, keep_going, i_fChangeModOverride); // .text:00457CF0 ; void __thiscall CameraSet::Lower(CameraSet *this, int keep_going, float i_fChangeModOverride) .text:00457CF0 ?Lower@CameraSet@@QAEXHM@Z

        // CameraSet.MouseLookHandler:
        public void MouseLookHandler(int i_nXMove, int i_nYMove) => ((delegate* unmanaged[Thiscall]<ref CameraSet, int, int, void>)0x00458EA0)(ref this, i_nXMove, i_nYMove); // .text:00458D80 ; void __thiscall CameraSet::MouseLookHandler(CameraSet *this, int i_nXMove, int i_nYMove) .text:00458D80 ?MouseLookHandler@CameraSet@@QAEXJJ@Z

        // CameraSet.Raise:
        public void Raise(int keep_going, Single i_fChangeModOverride) => ((delegate* unmanaged[Thiscall]<ref CameraSet, int, Single, void>)0x00457AA0)(ref this, keep_going, i_fChangeModOverride); // .text:00457980 ; void __thiscall CameraSet::Raise(CameraSet *this, int keep_going, float i_fChangeModOverride) .text:00457980 ?Raise@CameraSet@@QAEXHM@Z

        // CameraSet.Rotate:
        public void Rotate(int clockwise_dir, int keep_going, Single i_fChangeModOverride, int camera_keys) => ((delegate* unmanaged[Thiscall]<ref CameraSet, int, int, Single, int, void>)0x00458430)(ref this, clockwise_dir, keep_going, i_fChangeModOverride, camera_keys); // .text:00458310 ; void __thiscall CameraSet::Rotate(CameraSet *this, int clockwise_dir, int keep_going, float i_fChangeModOverride, int camera_keys) .text:00458310 ?Rotate@CameraSet@@QAEXHHMH@Z

        // CameraSet.SetDefaultOffsets:
        public void SetDefaultOffsets(int move_camera) => ((delegate* unmanaged[Thiscall]<ref CameraSet, int, void>)0x004590A0)(ref this, move_camera); // .text:00458F80 ; void __thiscall CameraSet::SetDefaultOffsets(CameraSet *this, int move_camera) .text:00458F80 ?SetDefaultOffsets@CameraSet@@QAEXH@Z

        // CameraSet.SetInHead:
        public void SetInHead() => ((delegate* unmanaged[Thiscall]<ref CameraSet, void>)0x00458E00)(ref this); // .text:00458CE0 ; void __thiscall CameraSet::SetInHead(CameraSet *this) .text:00458CE0 ?SetInHead@CameraSet@@QAEXXZ

        // CameraSet.SetMapMode:
        public void SetMapMode(int map_mode) => ((delegate* unmanaged[Thiscall]<ref CameraSet, int, void>)0x004582F0)(ref this, map_mode); // .text:004581D0 ; void __thiscall CameraSet::SetMapMode(CameraSet *this, int map_mode) .text:004581D0 ?SetMapMode@CameraSet@@QAEXH@Z

        // CameraSet.SetScale:
        public void SetScale(Single _scale) => ((delegate* unmanaged[Thiscall]<ref CameraSet, Single, void>)0x00457960)(ref this, _scale); // .text:00457840 ; void __thiscall CameraSet::SetScale(CameraSet *this, float _scale) .text:00457840 ?SetScale@CameraSet@@QAEXM@Z

        // CameraSet.SetStiffness:
        public void SetStiffness(Single _stiffness) => ((delegate* unmanaged[Thiscall]<ref CameraSet, Single, void>)0x00457910)(ref this, _stiffness); // .text:004577F0 ; void __thiscall CameraSet::SetStiffness(CameraSet *this, float _stiffness) .text:004577F0 ?SetStiffness@CameraSet@@QAEXM@Z

        // CameraSet.SetTargetForOffset:
        public void SetTargetForOffset(AC1Legacy.Vector3 camera_off) => ((delegate* unmanaged[Thiscall]<ref CameraSet, AC1Legacy.Vector3, void>)0x00457800)(ref this, camera_off); // .text:004576E0 ; void __thiscall CameraSet::SetTargetForOffset(CameraSet *this, AC1Legacy::Vector3 camera_off) .text:004576E0 ?SetTargetForOffset@CameraSet@@QAEXVVector3@AC1Legacy@@@Z

        // CameraSet.StopCloser:
        public void StopCloser() => ((delegate* unmanaged[Thiscall]<ref CameraSet, void>)0x00457550)(ref this); // .text:00457430 ; void __thiscall CameraSet::StopCloser(CameraSet *this) .text:00457430 ?StopCloser@CameraSet@@QAEXXZ

        // CameraSet.StopFarther:
        public void StopFarther() => ((delegate* unmanaged[Thiscall]<ref CameraSet, void>)0x00457560)(ref this); // .text:00457440 ; void __thiscall CameraSet::StopFarther(CameraSet *this) .text:00457440 ?StopFarther@CameraSet@@QAEXXZ

        // CameraSet.StopLowering:
        public void StopLowering() => ((delegate* unmanaged[Thiscall]<ref CameraSet, void>)0x00457540)(ref this); // .text:00457420 ; void __thiscall CameraSet::StopLowering(CameraSet *this) .text:00457420 ?StopLowering@CameraSet@@QAEXXZ

        // CameraSet.StopRaising:
        public void StopRaising() => ((delegate* unmanaged[Thiscall]<ref CameraSet, void>)0x00457530)(ref this); // .text:00457410 ; void __thiscall CameraSet::StopRaising(CameraSet *this) .text:00457410 ?StopRaising@CameraSet@@QAEXXZ

        // CameraSet.StopRotating:
        public void StopRotating(int __formal) => ((delegate* unmanaged[Thiscall]<ref CameraSet, int, void>)0x00457510)(ref this, __formal); // .text:004573F0 ; void __thiscall CameraSet::StopRotating(CameraSet *this, int __formal) .text:004573F0 ?StopRotating@CameraSet@@QAEXH@Z

        // CameraSet.ToggleLookDown:
        public void ToggleLookDown() => ((delegate* unmanaged[Thiscall]<ref CameraSet, void>)0x00455F60)(ref this); // .text:00455E40 ; void __thiscall CameraSet::ToggleLookDown(CameraSet *this) .text:00455E40 ?ToggleLookDown@CameraSet@@QAEXXZ

        // CameraSet.ToggleMapMode:
        public void ToggleMapMode() => ((delegate* unmanaged[Thiscall]<ref CameraSet, void>)0x00455F80)(ref this); // .text:00455E60 ; void __thiscall CameraSet::ToggleMapMode(CameraSet *this) .text:00455E60 ?ToggleMapMode@CameraSet@@QAEXXZ

        // CameraSet.ToggleMouseLook:
        public void ToggleMouseLook(int mouse_on) => ((delegate* unmanaged[Thiscall]<ref CameraSet, int, void>)0x004575B0)(ref this, mouse_on); // .text:00457490 ; void __thiscall CameraSet::ToggleMouseLook(CameraSet *this, int mouse_on) .text:00457490 ?ToggleMouseLook@CameraSet@@QAEXH@Z

        // CameraSet.TrackTarget:
        public void TrackTarget(UInt32 _gid) => ((delegate* unmanaged[Thiscall]<ref CameraSet, UInt32, void>)0x004583A0)(ref this, _gid); // .text:00458280 ; void __thiscall CameraSet::TrackTarget(CameraSet *this, unsigned int _gid) .text:00458280 ?TrackTarget@CameraSet@@QAEXK@Z

        // CameraSet.UpdateCamera:
        public void UpdateCamera() => ((delegate* unmanaged[Thiscall]<ref CameraSet, void>)0x00458C00)(ref this); // .text:00458AE0 ; void __thiscall CameraSet::UpdateCamera(CameraSet *this) .text:00458AE0 ?UpdateCamera@CameraSet@@QAEXXZ
    }
    public unsafe struct CommandInterpreter {
        // Struct:
        public IInputActionCallback a0;
        public SmartBox* smartbox;
        public CPhysicsObj* player;
        public CommandList SubstateList;
        public CommandList TurnList;
        public CommandList SidestepList;
        public UInt32 autonomy_level;
        public int controlled_by_server;
        public int hold_run;
        public int hold_sidestep;
        public int transient_state;
        public int enabled;
        public int auto_run;
        public int mouselook_active;
        public int mouseleft_down;
        public Single autorun_speed;
        public UInt32 action_stamp;
        public Double last_sent_position_time;
        public Position last_sent_position;
        public Plane last_sent_contact_plane;
        public Double time_between_position_events;
        public override string ToString() => $"a0(IInputActionCallback):{a0}, smartbox:->(SmartBox*)0x{(int)smartbox:X8}, player:->(CPhysicsObj*)0x{(int)player:X8}, SubstateList(CommandList):{SubstateList}, TurnList(CommandList):{TurnList}, SidestepList(CommandList):{SidestepList}, autonomy_level:{autonomy_level:X8}, controlled_by_server(int):{controlled_by_server}, hold_run(int):{hold_run}, hold_sidestep(int):{hold_sidestep}, transient_state(int):{transient_state}, enabled(int):{enabled}, auto_run(int):{auto_run}, mouselook_active(int):{mouselook_active}, mouseleft_down(int):{mouseleft_down}, autorun_speed:{autorun_speed:n5}, action_stamp:{action_stamp:X8}, last_sent_position_time:{last_sent_position_time:n5}, last_sent_position(Position):{last_sent_position}, last_sent_contact_plane(Plane):{last_sent_contact_plane}, time_between_position_events:{time_between_position_events:n5}";

        // Functions:

        // CommandInterpreter.__Ctor:
        public void __Ctor() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, void>)0x006B4D80)(ref this); // .text:006B3E40 ; void __thiscall CommandInterpreter::CommandInterpreter(CommandInterpreter *this) .text:006B3E40 ??0CommandInterpreter@@QAE@XZ

        // CommandInterpreter.AddCommand:
        public void AddCommand(UInt32 cmd, Single speed, int mouse, int new_hold_run) => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, UInt32, Single, int, int, void>)0x006B48E0)(ref this, cmd, speed, mouse, new_hold_run); // .text:006B39A0 ; void __thiscall CommandInterpreter::AddCommand(CommandInterpreter *this, unsigned int cmd, float speed, int mouse, int new_hold_run) .text:006B39A0 ?AddCommand@CommandInterpreter@@MAEXKMHH@Z

        // CommandInterpreter.ApplyCurrentMovement:
        public void ApplyCurrentMovement() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, void>)0x006B4370)(ref this); // .text:006B3430 ; void __thiscall CommandInterpreter::ApplyCurrentMovement(CommandInterpreter *this) .text:006B3430 ?ApplyCurrentMovement@CommandInterpreter@@UAEXXZ

        // CommandInterpreter.ApplyHoldKeysToCommand:
        public void ApplyHoldKeysToCommand(UInt32* cmd, Single* speed) => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, UInt32*, Single*, void>)0x006B4280)(ref this, cmd, speed); // .text:006B3340 ; void __thiscall CommandInterpreter::ApplyHoldKeysToCommand(CommandInterpreter *this, unsigned int *cmd, float *speed) .text:006B3340 ?ApplyHoldKeysToCommand@CommandInterpreter@@MAEXAAKAAM@Z

        // CommandInterpreter.ApplyListHeadMovement:
        public void ApplyListHeadMovement(CommandList* list) => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, CommandList*, void>)0x006B4450)(ref this, list); // .text:006B3510 ; void __thiscall CommandInterpreter::ApplyListHeadMovement(CommandInterpreter *this, CommandList *list) .text:006B3510 ?ApplyListHeadMovement@CommandInterpreter@@MAEXABVCommandList@@@Z

        // CommandInterpreter.BookkeepCommandAndModifyIfNecessary:
        public int BookkeepCommandAndModifyIfNecessary(UInt32* cmd, int* start, Single* speed, int* mouse, int* new_hold_run) => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, UInt32*, int*, Single*, int*, int*, int>)0x006B4A10)(ref this, cmd, start, speed, mouse, new_hold_run); // .text:006B3AD0 ; int __thiscall CommandInterpreter::BookkeepCommandAndModifyIfNecessary(CommandInterpreter *this, unsigned int *cmd, int *start, float *speed, int *mouse, int *new_hold_run) .text:006B3AD0 ?BookkeepCommandAndModifyIfNecessary@CommandInterpreter@@MAEHAAKAAHAAM11@Z

        // CommandInterpreter.ClearAllCommands:
        public void ClearAllCommands() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, void>)0x006B40E0)(ref this); // .text:006B31A0 ; void __thiscall CommandInterpreter::ClearAllCommands(CommandInterpreter *this) .text:006B31A0 ?ClearAllCommands@CommandInterpreter@@MAEXXZ

        // CommandInterpreter.Disable:
        public void Disable() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, void>)0x006B4190)(ref this); // .text:006B3250 ; void __thiscall CommandInterpreter::Disable(CommandInterpreter *this) .text:006B3250 ?Disable@CommandInterpreter@@UAEXXZ

        // CommandInterpreter.Enable:
        public void Enable() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, void>)0x006B41D0)(ref this); // .text:006B3290 ; void __thiscall CommandInterpreter::Enable(CommandInterpreter *this) .text:006B3290 ?Enable@CommandInterpreter@@UAEXXZ

        // CommandInterpreter.GetMouseLeftDown:
        public int GetMouseLeftDown() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, int>)0x0058CA00)(ref this); // .text:0058BBD0 ; int __thiscall CommandInterpreter::GetMouseLeftDown(CommandInterpreter *this) .text:0058BBD0 ?GetMouseLeftDown@CommandInterpreter@@UAEHXZ

        // CommandInterpreter.GetMouseLookActive:
        public int GetMouseLookActive() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, int>)0x0058C9E0)(ref this); // .text:0058BBB0 ; int __thiscall CommandInterpreter::GetMouseLookActive(CommandInterpreter *this) .text:0058BBB0 ?GetMouseLookActive@CommandInterpreter@@UAEHXZ

        // CommandInterpreter.HandleExhaustion:
        public void HandleExhaustion() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, void>)0x006B4BB0)(ref this); // .text:006B3C70 ; void __thiscall CommandInterpreter::HandleExhaustion(CommandInterpreter *this) .text:006B3C70 ?HandleExhaustion@CommandInterpreter@@UAEXXZ

        // CommandInterpreter.HandleKeyboardCommand:
        public void HandleKeyboardCommand(CmdStruct* cmdstruct) => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, CmdStruct*, void>)0x006B45D0)(ref this, cmdstruct); // .text:006B3690 ; void __thiscall CommandInterpreter::HandleKeyboardCommand(CommandInterpreter *this, CmdStruct *cmdstruct) .text:006B3690 ?HandleKeyboardCommand@CommandInterpreter@@UAEXAAVCmdStruct@@@Z

        // CommandInterpreter.HandleLogOff:
        public void HandleLogOff() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, void>)0x006B4270)(ref this); // .text:006B3330 ; void __thiscall CommandInterpreter::HandleLogOff(CommandInterpreter *this) .text:006B3330 ?HandleLogOff@CommandInterpreter@@UAEXXZ

        // CommandInterpreter.HandleMouseMovementCommand:
        public void HandleMouseMovementCommand(CmdStruct* cmdstruct) => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, CmdStruct*, void>)0x006B47B0)(ref this, cmdstruct); // .text:006B3870 ; void __thiscall CommandInterpreter::HandleMouseMovementCommand(CommandInterpreter *this, CmdStruct *cmdstruct) .text:006B3870 ?HandleMouseMovementCommand@CommandInterpreter@@UAEXAAVCmdStruct@@@Z

        // CommandInterpreter.HandleNewForwardMovement:
        public void HandleNewForwardMovement() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, void>)0x006B4CA0)(ref this); // .text:006B3D60 ; void __thiscall CommandInterpreter::HandleNewForwardMovement(CommandInterpreter *this) .text:006B3D60 ?HandleNewForwardMovement@CommandInterpreter@@MAEXXZ

        // CommandInterpreter.HandleSelectLeft:
        public int HandleSelectLeft(int start) => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, int, int>)0x006B4570)(ref this, start); // .text:006B3630 ; int __thiscall CommandInterpreter::HandleSelectLeft(CommandInterpreter *this, int start) .text:006B3630 ?HandleSelectLeft@CommandInterpreter@@UAEHH@Z

        // CommandInterpreter.IsActive:
        public int IsActive() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, int>)0x006B4C20)(ref this); // .text:006B3CE0 ; int __thiscall CommandInterpreter::IsActive(CommandInterpreter *this) .text:006B3CE0 ?IsActive@CommandInterpreter@@UBEHXZ

        // CommandInterpreter.IsEnabled:
        public int IsEnabled() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, int>)0x0058C9C0)(ref this); // .text:0058BB90 ; int __thiscall CommandInterpreter::IsEnabled(CommandInterpreter *this) .text:0058BB90 ?IsEnabled@CommandInterpreter@@UBEHXZ

        // CommandInterpreter.IsStandingStill:
        public int IsStandingStill() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, int>)0x006B4BE0)(ref this); // .text:006B3CA0 ; int __thiscall CommandInterpreter::IsStandingStill(CommandInterpreter *this) .text:006B3CA0 ?IsStandingStill@CommandInterpreter@@UBEHXZ

        // CommandInterpreter.LoseControlToServer:
        public void LoseControlToServer() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, void>)0x006B40B0)(ref this); // .text:006B3170 ; void __thiscall CommandInterpreter::LoseControlToServer(CommandInterpreter *this) .text:006B3170 ?LoseControlToServer@CommandInterpreter@@UAEXXZ

        // CommandInterpreter.LoseKeyboardFocus:
        public void LoseKeyboardFocus() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, void>)0x006B4130)(ref this); // .text:006B31F0 ; void __thiscall CommandInterpreter::LoseKeyboardFocus(CommandInterpreter *this) .text:006B31F0 ?LoseKeyboardFocus@CommandInterpreter@@UAEXXZ

        // CommandInterpreter.MaybeStopCompletely:
        public int MaybeStopCompletely() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, int>)0x006B4AD0)(ref this); // .text:006B3B90 ; int __thiscall CommandInterpreter::MaybeStopCompletely(CommandInterpreter *this) .text:006B3B90 ?MaybeStopCompletely@CommandInterpreter@@UAEHXZ

        // CommandInterpreter.MovePlayer:
        public void MovePlayer(UInt32 cmd, int start, Single speed, int mouse, int new_hold_run) => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, UInt32, int, Single, int, int, void>)0x006B4E80)(ref this, cmd, start, speed, mouse, new_hold_run); // .text:006B3F40 ; void __thiscall CommandInterpreter::MovePlayer(CommandInterpreter *this, unsigned int cmd, int start, float speed, int mouse, int new_hold_run) .text:006B3F40 ?MovePlayer@CommandInterpreter@@UAEXKHMHH@Z

        // CommandInterpreter.MovePlayer_NonAutonomous:
        public void MovePlayer_NonAutonomous(UInt32 cmd, int start, Single speed, HoldKey key) => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, UInt32, int, Single, HoldKey, void>)0x006B4C40)(ref this, cmd, start, speed, key); // .text:006B3D00 ; void __thiscall CommandInterpreter::MovePlayer_NonAutonomous(CommandInterpreter *this, unsigned int cmd, int start, float speed, HoldKey key) .text:006B3D00 ?MovePlayer_NonAutonomous@CommandInterpreter@@MAEXKHMW4HoldKey@@@Z

        // CommandInterpreter.NewPlayer:
        public void NewPlayer(int autonomous_movement) => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, int, void>)0x006B4100)(ref this, autonomous_movement); // .text:006B31C0 ; void __thiscall CommandInterpreter::NewPlayer(CommandInterpreter *this, int autonomous_movement) .text:006B31C0 ?NewPlayer@CommandInterpreter@@UAEXH@Z

        // CommandInterpreter.NukeCommand:
        public int NukeCommand(UInt32* cmd, int* start, Single* speed, int* mouse, int* new_hold_run) => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, UInt32*, int*, Single*, int*, int*, int>)0x006B4960)(ref this, cmd, start, speed, mouse, new_hold_run); // .text:006B3A20 ; int __thiscall CommandInterpreter::NukeCommand(CommandInterpreter *this, unsigned int *cmd, int *start, float *speed, int *mouse, int *new_hold_run) .text:006B3A20 ?NukeCommand@CommandInterpreter@@MAEHAAKAAHAAM11@Z

        // CommandInterpreter.PlayerIsDead:
        public int PlayerIsDead() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, int>)0x006B4CB0)(ref this); // .text:006B3D70 ; int __thiscall CommandInterpreter::PlayerIsDead(CommandInterpreter *this) .text:006B3D70 ?PlayerIsDead@CommandInterpreter@@UAEHXZ

        // CommandInterpreter.PlayerTeleported:
        public void PlayerTeleported() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, void>)0x006B41F0)(ref this); // .text:006B32B0 ; void __thiscall CommandInterpreter::PlayerTeleported(CommandInterpreter *this) .text:006B32B0 ?PlayerTeleported@CommandInterpreter@@UAEXXZ

        // CommandInterpreter.SendMovementEvent:
        public void SendMovementEvent() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, void>)0x006B55C0)(ref this); // .text:006B4680 ; void __thiscall CommandInterpreter::SendMovementEvent(CommandInterpreter *this) .text:006B4680 ?SendMovementEvent@CommandInterpreter@@UAEXXZ

        // CommandInterpreter.SendPositionEvent:
        public void SendPositionEvent() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, void>)0x006B56B0)(ref this); // .text:006B4770 ; void __thiscall CommandInterpreter::SendPositionEvent(CommandInterpreter *this) .text:006B4770 ?SendPositionEvent@CommandInterpreter@@UAEXXZ

        // CommandInterpreter.SetAutoRun:
        public void SetAutoRun(int val, int apply_movement) => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, int, int, void>)0x006B5790)(ref this, val, apply_movement); // .text:006B4850 ; void __thiscall CommandInterpreter::SetAutoRun(CommandInterpreter *this, int val, int apply_movement) .text:006B4850 ?SetAutoRun@CommandInterpreter@@UAEXHH@Z

        // CommandInterpreter.SetAutonomyLevel:
        public int SetAutonomyLevel(UInt32 new_level) => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, UInt32, int>)0x006B4AF0)(ref this, new_level); // .text:006B3BB0 ; int __thiscall CommandInterpreter::SetAutonomyLevel(CommandInterpreter *this, unsigned int new_level) .text:006B3BB0 ?SetAutonomyLevel@CommandInterpreter@@UAEHI@Z

        // CommandInterpreter.SetHoldRun:
        public void SetHoldRun(int new_value) => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, int, void>)0x006B42B0)(ref this, new_value); // .text:006B3370 ; void __thiscall CommandInterpreter::SetHoldRun(CommandInterpreter *this, int new_value) .text:006B3370 ?SetHoldRun@CommandInterpreter@@MAEXH@Z

        // CommandInterpreter.SetHoldSidestep:
        public void SetHoldSidestep(int new_value) => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, int, void>)0x006B4350)(ref this, new_value); // .text:006B3410 ; void __thiscall CommandInterpreter::SetHoldSidestep(CommandInterpreter *this, int new_value) .text:006B3410 ?SetHoldSidestep@CommandInterpreter@@MAEXH@Z

        // CommandInterpreter.SetMouseLeftDown:
        public void SetMouseLeftDown(int active) => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, int, void>)0x0058C9F0)(ref this, active); // .text:0058BBC0 ; void __thiscall CommandInterpreter::SetMouseLeftDown(CommandInterpreter *this, int active) .text:0058BBC0 ?SetMouseLeftDown@CommandInterpreter@@UAEXH@Z

        // CommandInterpreter.SetMouseLookActive:
        public void SetMouseLookActive(int active) => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, int, void>)0x0058C9D0)(ref this, active); // .text:0058BBA0 ; void __thiscall CommandInterpreter::SetMouseLookActive(CommandInterpreter *this, int active) .text:0058BBA0 ?SetMouseLookActive@CommandInterpreter@@UAEXH@Z

        // CommandInterpreter.SetSmartBox:
        public void SetSmartBox(SmartBox* i_smartbox) => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, SmartBox*, void>)0x006B4080)(ref this, i_smartbox); // .text:006B3140 ; void __thiscall CommandInterpreter::SetSmartBox(CommandInterpreter *this, SmartBox *i_smartbox) .text:006B3140 ?SetSmartBox@CommandInterpreter@@UAEXPAVSmartBox@@@Z

        // CommandInterpreter.ShouldSendPositionEvent:
        public int ShouldSendPositionEvent() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, int>)0x006B5520)(ref this); // .text:006B45E0 ; int __thiscall CommandInterpreter::ShouldSendPositionEvent(CommandInterpreter *this) .text:006B45E0 ?ShouldSendPositionEvent@CommandInterpreter@@UBEHXZ

        // CommandInterpreter.StopCompletely:
        public int StopCompletely() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, int>)0x006B4A90)(ref this); // .text:006B3B50 ; int __thiscall CommandInterpreter::StopCompletely(CommandInterpreter *this) .text:006B3B50 ?StopCompletely@CommandInterpreter@@UAEHXZ

        // CommandInterpreter.StopDrift:
        public void StopDrift() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, void>)0x006B5450)(ref this); // .text:006B4510 ; void __thiscall CommandInterpreter::StopDrift(CommandInterpreter *this) .text:006B4510 ?StopDrift@CommandInterpreter@@UAEXXZ

        // CommandInterpreter.StopListHeadMovement:
        public void StopListHeadMovement(CommandList* list) => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, CommandList*, void>)0x006B44E0)(ref this, list); // .text:006B35A0 ; void __thiscall CommandInterpreter::StopListHeadMovement(CommandInterpreter *this, CommandList *list) .text:006B35A0 ?StopListHeadMovement@CommandInterpreter@@MAEXABVCommandList@@@Z

        // CommandInterpreter.TakeControlFromServer:
        public void TakeControlFromServer() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, void>)0x006B4210)(ref this); // .text:006B32D0 ; void __thiscall CommandInterpreter::TakeControlFromServer(CommandInterpreter *this) .text:006B32D0 ?TakeControlFromServer@CommandInterpreter@@UAEXXZ

        // CommandInterpreter.ToggleAutoRun:
        public void ToggleAutoRun() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, void>)0x006B4C00)(ref this); // .text:006B3CC0 ; void __thiscall CommandInterpreter::ToggleAutoRun(CommandInterpreter *this) .text:006B3CC0 ?ToggleAutoRun@CommandInterpreter@@UAEXXZ

        // CommandInterpreter.TurnToHeading:
        public int TurnToHeading(Single new_heading, int run) => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, Single, int, int>)0x006B54B0)(ref this, new_heading, run); // .text:006B4570 ; int __thiscall CommandInterpreter::TurnToHeading(CommandInterpreter *this, float new_heading, int run) .text:006B4570 ?TurnToHeading@CommandInterpreter@@UAEHMH@Z

        // CommandInterpreter.UpdateToggleRun:
        public void UpdateToggleRun() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, void>)0x006B4BC0)(ref this); // .text:006B3C80 ; void __thiscall CommandInterpreter::UpdateToggleRun(CommandInterpreter *this) .text:006B3C80 ?UpdateToggleRun@CommandInterpreter@@UAEXXZ

        // CommandInterpreter.UsePositionFromServer:
        public int UsePositionFromServer() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, int>)0x006B4A80)(ref this); // .text:006B3B40 ; int __thiscall CommandInterpreter::UsePositionFromServer(CommandInterpreter *this) .text:006B3B40 ?UsePositionFromServer@CommandInterpreter@@UAEHXZ

        // CommandInterpreter.UseTime:
        public void UseTime() => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, void>)0x006B4B30)(ref this); // .text:006B3BF0 ; void __thiscall CommandInterpreter::UseTime(CommandInterpreter *this) .text:006B3BF0 ?UseTime@CommandInterpreter@@UAEXXZ

        // CommandInterpreter.WhichList:
        public CommandList* WhichList(UInt32 cmd) => ((delegate* unmanaged[Thiscall]<ref CommandInterpreter, UInt32, CommandList*>)0x006B4890)(ref this, cmd); // .text:006B3950 ; CommandList *__thiscall CommandInterpreter::WhichList(CommandInterpreter *this, unsigned int cmd) .text:006B3950 ?WhichList@CommandInterpreter@@MAEPAVCommandList@@K@Z
    }
    public unsafe struct CmdStruct {
        // Struct:
        public fixed byte args[256];
        public UInt32 size;
        public UInt32 curr;
        public UInt32 command;
        public override string ToString() => $"args[256](fixed int):{args[0]}, size:{size:X8}, curr:{curr:X8}, command:{command:X8}";
    }
    public unsafe struct CommandList {
        // Struct:
        public CommandListElement* head;
        public CommandListElement* mouse_command;
        public CommandListElement* current;
        public override string ToString() => $"head:->(CommandListElement*)0x{(int)head:X8}, mouse_command:->(CommandListElement*)0x{(int)mouse_command:X8}, current:->(CommandListElement*)0x{(int)current:X8}";

        // Functions:

        // CommandList.AddCommand:
        public void AddCommand(UInt32 command, Single speed, int mouse, int hold_run) => ((delegate* unmanaged[Thiscall]<ref CommandList, UInt32, Single, int, int, void>)0x006B5AC0)(ref this, command, speed, mouse, hold_run); // .text:006B4B80 ; void __thiscall CommandList::AddCommand(CommandList *this, unsigned int command, float speed, int mouse, int hold_run) .text:006B4B80 ?AddCommand@CommandList@@QAEXKMHH@Z

        // CommandList.ClearAllCommands:
        public void ClearAllCommands() => ((delegate* unmanaged[Thiscall]<ref CommandList, void>)0x006B59B0)(ref this); // .text:006B4A70 ; void __thiscall CommandList::ClearAllCommands(CommandList *this) .text:006B4A70 ?ClearAllCommands@CommandList@@QAEXXZ

        // CommandList.ClearKeyboardCommands:
        public void ClearKeyboardCommands() => ((delegate* unmanaged[Thiscall]<ref CommandList, void>)0x006B5A10)(ref this); // .text:006B4AD0 ; void __thiscall CommandList::ClearKeyboardCommands(CommandList *this) .text:006B4AD0 ?ClearKeyboardCommands@CommandList@@QAEXXZ

        // CommandList.GetHead:
        public UInt32 GetHead() => ((delegate* unmanaged[Thiscall]<ref CommandList, UInt32>)0x006B5980)(ref this); // .text:006B4A40 ; unsigned int __thiscall CommandList::GetHead(ChatDisplayInfo *this) .text:006B4A40 ?GetHead@CommandList@@QBEPBVCommandListElement@@XZ

        // CommandList.HeadIsMouse:
        public int HeadIsMouse() => ((delegate* unmanaged[Thiscall]<ref CommandList, int>)0x006B5990)(ref this); // .text:006B4A50 ; int __thiscall CommandList::HeadIsMouse(CommandList *this) .text:006B4A50 ?HeadIsMouse@CommandList@@QBEHXZ

        // CommandList.RemoveCommand:
        public int RemoveCommand(UInt32 command, Single speed, int mouse) => ((delegate* unmanaged[Thiscall]<ref CommandList, UInt32, Single, int, int>)0x006B58A0)(ref this, command, speed, mouse); // .text:006B4960 ; int __thiscall CommandList::RemoveCommand(CommandList *this, unsigned int command, float speed, int mouse) .text:006B4960 ?RemoveCommand@CommandList@@QAEHKMH@Z
    }
    public unsafe struct LScape {
        // Struct:
        public int mid_radius;
        public int mid_width;
        public CLandBlock** land_blocks;
        public CLandBlock** block_draw_list;
        public UInt32 loaded_cell_id;
        public UInt32 viewer_cell_id;
        public int viewer_b_xoff;
        public int viewer_b_yoff;
        public GameSky* sky;
        public CSurface* landscape_detail_surface;
        public CSurface* environment_detail_surface;
        public CSurface* building_detail_surface;
        public CSurface* object_detail_surface;
        public override string ToString() => $"mid_radius(int):{mid_radius}, mid_width(int):{mid_width}, land_blocks:->(CLandBlock**)0x{(int)land_blocks:X8}, block_draw_list:->(CLandBlock**)0x{(int)block_draw_list:X8}, loaded_cell_id:{loaded_cell_id:X8}, viewer_cell_id:{viewer_cell_id:X8}, viewer_b_xoff(int):{viewer_b_xoff}, viewer_b_yoff(int):{viewer_b_yoff}, sky:->(GameSky*)0x{(int)sky:X8}, landscape_detail_surface:->(CSurface*)0x{(int)landscape_detail_surface:X8}, environment_detail_surface:->(CSurface*)0x{(int)environment_detail_surface:X8}, building_detail_surface:->(CSurface*)0x{(int)building_detail_surface:X8}, object_detail_surface:->(CSurface*)0x{(int)object_detail_surface:X8}";

        // Functions:

        // LScape.__Ctor:
        public void __Ctor() => ((delegate* unmanaged[Thiscall]<ref LScape, void>)0x00505DD0)(ref this); // .text:00505370 ; void __thiscall LScape::LScape(LScape *this) .text:00505370 ??0LScape@@QAE@XZ

        // LScape.ChangeRegion:
        public void ChangeRegion() => ((delegate* unmanaged[Thiscall]<ref LScape, void>)0x00507710)(ref this); // .text:00506CB0 ; void __thiscall LScape::ChangeRegion(LScape *this) .text:00506CB0 ?ChangeRegion@LScape@@QAEXXZ

        // LScape.CleanupDetailSurfaces:
        // public void CleanupDetailSurfaces() => ((delegate* unmanaged[Thiscall]<ref LScape, void>)0xDEADBEEF)(ref this); // .text:00504AE0 ; void __thiscall LScape::CleanupDetailSurfaces(LScape *this) .text:00504AE0 ?CleanupDetailSurfaces@LScape@@QAEXXZ

        // LScape.GenerateDetailSurface:
        // public CSurface* GenerateDetailSurface(UInt32 terrain_number) => ((delegate* unmanaged[Thiscall]<ref LScape, UInt32, CSurface*>)0xDEADBEEF)(ref this, terrain_number); // .text:00506230 ; CSurface *__thiscall LScape::GenerateDetailSurface(LScape *this, unsigned int terrain_number) .text:00506230 ?GenerateDetailSurface@LScape@@QBEPAVCSurface@@K@Z

        // LScape.PreFetchCells:
        public int PreFetchCells(UInt32 block_id, UInt32* num_waiting_elements) => ((delegate* unmanaged[Thiscall]<ref LScape, UInt32, UInt32*, int>)0x005060C0)(ref this, block_id, num_waiting_elements); // .text:00505660 ; int __thiscall LScape::PreFetchCells(LScape *this, IDClass<_tagDataID,32,0> block_id, unsigned int *num_waiting_elements) .text:00505660 ?PreFetchCells@LScape@@QAEHV?$IDClass@U_tagDataID@@$0CA@$0A@@@AAK@Z

        // LScape.SetDay:
        public static void SetDay(int on) => ((delegate* unmanaged[Cdecl]<int, void>)0x00505D40)(on); // .text:005052E0 ; void __cdecl LScape::SetDay(int on) .text:005052E0 ?SetDay@LScape@@SAXH@Z

        // LScape.SetDetailTexturing:
        public Byte SetDetailTexturing(int landscape, int building, int environment, int _object) => ((delegate* unmanaged[Thiscall]<ref LScape, int, int, int, int, Byte>)0x005075A0)(ref this, landscape, building, environment, _object); // .text:00506B40 ; bool __thiscall LScape::SetDetailTexturing(LScape *this, int landscape, int building, int environment, int object) .text:00506B40 ?SetDetailTexturing@LScape@@QAE_NHHHH@Z

        // LScape.SetMidRadius:
        public int SetMidRadius(int radius) => ((delegate* unmanaged[Thiscall]<ref LScape, int, int>)0x00505660)(ref this, radius); // .text:00504C00 ; int __thiscall LScape::SetMidRadius(LScape *this, int radius) .text:00504C00 ?SetMidRadius@LScape@@QAEHJ@Z

        // LScape.UseTime:
        public void UseTime() => ((delegate* unmanaged[Thiscall]<ref LScape, void>)0x005062E0)(ref this); // .text:00505880 ; void __thiscall LScape::UseTime(LScape *this) .text:00505880 ?UseTime@LScape@@QAEXXZ

        // LScape.add_ambient_sounds:
        public void add_ambient_sounds(Ambient* ambient_sounds) => ((delegate* unmanaged[Thiscall]<ref LScape, Ambient*, void>)0x00506270)(ref this, ambient_sounds); // .text:00505810 ; void __thiscall LScape::add_ambient_sounds(LScape *this, Ambient *ambient_sounds) .text:00505810 ?add_ambient_sounds@LScape@@QAEXPAVAmbient@@@Z

        // LScape.calc_draw_order:
        // public void calc_draw_order(UInt32 cell_id, int calc_block_order) => ((delegate* unmanaged[Thiscall]<ref LScape, UInt32, int, void>)0xDEADBEEF)(ref this, cell_id, calc_block_order); // .text:00505C70 ; void __thiscall LScape::calc_draw_order(LScape *this, unsigned int cell_id, int calc_block_order) .text:00505C70 ?calc_draw_order@LScape@@AAEXKH@Z

        // LScape.calc_frame:
        // public void calc_frame(CLandBlock* block, int ix, int iy) => ((delegate* unmanaged[Thiscall]<ref LScape, CLandBlock*, int, int, void>)0xDEADBEEF)(ref this, block, ix, iy); // .text:00505460 ; void __thiscall LScape::calc_frame(LScape *this, CLandBlock *block, int ix, int iy) .text:00505460 ?calc_frame@LScape@@AAEXPAVCLandBlock@@JJ@Z

        // LScape.calc_object_light:
        public static Single calc_object_light() => ((delegate* unmanaged[Cdecl]<Single>)0x00455850)(); // .text:00455730 ; float __cdecl LScape::calc_object_light() .text:00455730 ?calc_object_light@LScape@@SAMXZ

        // LScape.draw:
        // public void draw() => ((delegate* unmanaged[Thiscall]<ref LScape, void>)0xDEADBEEF)(ref this); // .text:00506330 ; void __thiscall LScape::draw(LScape *this) .text:00506330 ?draw@LScape@@QAEXXZ

        // LScape.draw_check_blocks:
        // public void draw_check_blocks() => ((delegate* unmanaged[Thiscall]<ref LScape, void>)0xDEADBEEF)(ref this); // .text:00505F80 ; void __thiscall LScape::draw_check_blocks(LScape *this) .text:00505F80 ?draw_check_blocks@LScape@@AAEXXZ

        // LScape.get_all:
        // public CLandBlock* get_all(UInt32 gid) => ((delegate* unmanaged[Thiscall]<ref LScape, UInt32, CLandBlock*>)0xDEADBEEF)(ref this, gid); // .text:00505DD0 ; CLandBlock *__thiscall LScape::get_all(LScape *this, IDClass<_tagDataID,32,0> gid) .text:00505DD0 ?get_all@LScape@@AAEPAVCLandBlock@@V?$IDClass@U_tagDataID@@$0CA@$0A@@@@Z

        // LScape.get_block_order:
        // public void get_block_order() => ((delegate* unmanaged[Thiscall]<ref LScape, void>)0xDEADBEEF)(ref this); // .text:00504C50 ; void __thiscall LScape::get_block_order(LScape *this) .text:00504C50 ?get_block_order@LScape@@AAEXXZ

        // LScape.get_block_orient:
        public void get_block_orient(int ix, int iy, int* size, LandDefs.Direction* dir) => ((delegate* unmanaged[Thiscall]<ref LScape, int, int, int*, LandDefs.Direction*, void>)0x005059F0)(ref this, ix, iy, size, dir); // .text:00504F90 ; void __thiscall LScape::get_block_orient(LScape *this, int ix, int iy, int *size, LandDefs::Direction *dir) .text:00504F90 ?get_block_orient@LScape@@AAEXJJAAJAAW4Direction@LandDefs@@@Z

        // LScape.get_block_shift:
        // public int get_block_shift(UInt32 cell_id1, UInt32 cell_id2, int* x_shift, int* y_shift) => ((delegate* unmanaged[Thiscall]<ref LScape, UInt32, UInt32, int*, int*, int>)0xDEADBEEF)(ref this, cell_id1, cell_id2, x_shift, y_shift); // .text:00504A60 ; int __thiscall LScape::get_block_shift(LScape *this, unsigned int cell_id1, unsigned int cell_id2, int *x_shift, int *y_shift) .text:00504A60 ?get_block_shift@LScape@@AAEHKKAAJ0@Z

        // LScape.get_landblock:
        // public CLandBlock* get_landblock(UInt32 cell_id) => ((delegate* unmanaged[Thiscall]<ref LScape, UInt32, CLandBlock*>)0xDEADBEEF)(ref this, cell_id); // .text:00505E40 ; CLandBlock *__thiscall LScape::get_landblock(LScape *this, unsigned int cell_id) .text:00505E40 ?get_landblock@LScape@@QAEPAVCLandBlock@@K@Z

        // LScape.get_landcell:
        public CLandCell* get_landcell(UInt32 cell_id) => ((delegate* unmanaged[Thiscall]<ref LScape, UInt32, CLandCell*>)0x00506970)(ref this, cell_id); // .text:00505F10 ; CLandCell *__thiscall LScape::get_landcell(LScape *this, unsigned int cell_id) .text:00505F10 ?get_landcell@LScape@@QAEPAVCLandCell@@K@Z

        // LScape.grab_visible_cells:
        public void grab_visible_cells() => ((delegate* unmanaged[Thiscall]<ref LScape, void>)0x00505920)(ref this); // .text:00504EC0 ; void __thiscall LScape::grab_visible_cells(LScape *this) .text:00504EC0 ?grab_visible_cells@LScape@@QAEXXZ

        // LScape.landcell_check:
        public void landcell_check(CLandBlock* block) => ((delegate* unmanaged[Thiscall]<ref LScape, CLandBlock*, void>)0x00505B00)(ref this, block); // .text:005050A0 ; void __thiscall LScape::landcell_check(LScape *this, CLandBlock *block) .text:005050A0 ?landcell_check@LScape@@AAEXPAVCLandBlock@@@Z

        // LScape.release_all:
        public void release_all() => ((delegate* unmanaged[Thiscall]<ref LScape, void>)0x005055C0)(ref this); // .text:00504B60 ; void __thiscall LScape::release_all(LScape *this) .text:00504B60 ?release_all@LScape@@QAEXXZ

        // LScape.release_visible_cells:
        public void release_visible_cells() => ((delegate* unmanaged[Thiscall]<ref LScape, void>)0x005059B0)(ref this); // .text:00504F50 ; void __thiscall LScape::release_visible_cells(LScape *this) .text:00504F50 ?release_visible_cells@LScape@@QAEXXZ

        // LScape.set_landscape_lighting:
        // public void set_landscape_lighting(Single _ambient_level, RGBAUnion _ambient_color, AC1Legacy.Vector3* _sunlight, RGBAUnion _sunlight_color) => ((delegate* unmanaged[Thiscall]<ref LScape, Single, RGBAUnion, AC1Legacy.Vector3*, RGBAUnion, void>)0xDEADBEEF)(ref this, _ambient_level, _ambient_color, _sunlight, _sunlight_color); // .text:005054D0 ; void __thiscall LScape::set_landscape_lighting(LScape *this, float _ambient_level, RGBAUnion _ambient_color, AC1Legacy::Vector3 *_sunlight, RGBAUnion _sunlight_color) .text:005054D0 ?set_landscape_lighting@LScape@@QAEXMVRGBAUnion@@ABVVector3@AC1Legacy@@0@Z

        // LScape.set_sky_position:
        public void set_sky_position(Position* p) => ((delegate* unmanaged[Thiscall]<ref LScape, Position*, void>)0x00505690)(ref this, p); // .text:00504C30 ; void __thiscall LScape::set_sky_position(LScape *this, Position *p) .text:00504C30 ?set_sky_position@LScape@@QAEXABVPosition@@@Z

        // LScape.update_block:
        // public void update_block(UInt32 cell_id, int x_shift, int y_shift, int refresh) => ((delegate* unmanaged[Thiscall]<ref LScape, UInt32, int, int, int, void>)0xDEADBEEF)(ref this, cell_id, x_shift, y_shift, refresh); // .text:005063A0 ; void __thiscall LScape::update_block(LScape *this, unsigned int cell_id, int x_shift, int y_shift, int refresh) .text:005063A0 ?update_block@LScape@@AAEXKJJH@Z

        // LScape.update_loadpoint:
        public void update_loadpoint(UInt32 cell_id) => ((delegate* unmanaged[Thiscall]<ref LScape, UInt32, void>)0x00507730)(ref this, cell_id); // .text:00506CD0 ; void __thiscall LScape::update_loadpoint(LScape *this, unsigned int cell_id) .text:00506CD0 ?update_loadpoint@LScape@@QAEXK@Z

        // LScape.update_viewpoint:
        // public void update_viewpoint(UInt32 cell_id) => ((delegate* unmanaged[Thiscall]<ref LScape, UInt32, void>)0xDEADBEEF)(ref this, cell_id); // .text:005062D0 ; void __thiscall LScape::update_viewpoint(LScape *this, unsigned int cell_id) .text:005062D0 ?update_viewpoint@LScape@@QAEXK@Z

        // Globals:
        public static RGBAUnion* m_override_fog_color = (RGBAUnion*)0x00842784; // .data:00841774 ; RGBAUnion LScape::m_override_fog_color .data:00841774 ?m_override_fog_color@LScape@@0VRGBAUnion@@A
        public static Double* next_tick = (Double*)0x00842798; // .data:00841788 ; long double LScape::next_tick .data:00841788 ?next_tick@LScape@@0NA
        public static Byte* m_override_enabled = (Byte*)0x008427A9; // .data:00841799 ; bool LScape::m_override_enabled .data:00841799 ?m_override_enabled@LScape@@0_NA
        public static RGBAUnion* ambient_color = (RGBAUnion*)0x0084277C; // .data:0084176C ; RGBAUnion LScape::ambient_color .data:0084176C ?ambient_color@LScape@@0VRGBAUnion@@A
        public static Double* next_light_tick = (Double*)0x008427A0; // .data:00841790 ; long double LScape::next_light_tick .data:00841790 ?next_light_tick@LScape@@0NA
        public static Byte* m_fAlwaysDaylight = (Byte*)0x008427A8; // .data:00841798 ; bool LScape::m_fAlwaysDaylight .data:00841798 ?m_fAlwaysDaylight@LScape@@0_NA
        public static Single* m_override_fog_min = (Single*)0x008427B0; // .data:008417A0 ; float LScape::m_override_fog_min .data:008417A0 ?m_override_fog_min@LScape@@0MA
        public static Single* m_override_transition = (Single*)0x008427B8; // .data:008417A8 ; float LScape::m_override_transition .data:008417A8 ?m_override_transition@LScape@@0MA
        public static Single* ambient_level = (Single*)0x00842780; // .data:00841770 ; float LScape::ambient_level .data:00841770 ?ambient_level@LScape@@0MA
        public static Byte* weather_enabled = (Byte*)0x0081DBF9; // .data:0081CBE9 ; bool LScape::weather_enabled .data:0081CBE9 ?weather_enabled@LScape@@0_NA
                                                                 // public static AC1Legacy.Vector3* sunlight = (AC1Legacy.Vector3*)0xDEADBEEF; // .data:00841940 ; AC1Legacy::Vector3 LScape::sunlight .data:00841940 ?sunlight@LScape@@0VVector3@AC1Legacy@@A
                                                                 // public static Single* min_ambient = (Single*)0xDEADBEEF; // .data:0084194C ; float LScape::min_ambient .data:0084194C ?min_ambient@LScape@@0MA
                                                                 // public static Byte* m_fFogEnabled = (Byte*)0xDEADBEEF; // .data:0081CBE8 ; bool LScape::m_fFogEnabled .data:0081CBE8 ?m_fFogEnabled@LScape@@0_NA
        public static RGBAUnion* m_override_ambient_color = (RGBAUnion*)0x00842788; // .data:00841778 ; RGBAUnion LScape::m_override_ambient_color .data:00841778 ?m_override_ambient_color@LScape@@0VRGBAUnion@@A
        public static Single* m_override_ambient_level = (Single*)0x008427AC; // .data:0084179C ; float LScape::m_override_ambient_level .data:0084179C ?m_override_ambient_level@LScape@@0MA
        public static Single* m_override_fog_max = (Single*)0x008427B4; // .data:008417A4 ; float LScape::m_override_fog_max .data:008417A4 ?m_override_fog_max@LScape@@0MA
                                                                        // public static RGBAUnion* sunlight_color = (RGBAUnion*)0xDEADBEEF; // .data:00841768 ; RGBAUnion LScape::sunlight_color .data:00841768 ?sunlight_color@LScape@@0VRGBAUnion@@A
    }
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct RGBAUnion {
        // Struct:
        [FieldOffset(0)] public UInt32 color;
        [FieldOffset(0)] public Byte b;
        [FieldOffset(1)] public Byte g;
        [FieldOffset(2)] public Byte r;
        [FieldOffset(3)] public Byte a;
        public override string ToString() => $"color:0x{color:X8}(A:{a},R:{r},G:{g},B:{b})";
    }

    public unsafe struct GameSky {
        public AC1Legacy.SmartArray<PTR<CelestialPosition>> sky_obj_pos;
        public AC1Legacy.SmartArray<PTR<CPhysicsObj>> sky_obj;
        public AC1Legacy.SmartArray<UInt32> property_array;
        public CEnvCell* before_sky_cell;
        public CEnvCell* after_sky_cell;
        public override string ToString() => $"sky_obj_pos(AC1Legacy.SmartArray<CelestialPosition>):{sky_obj_pos}, sky_obj(AC1Legacy.SmartArray<CPhysicsObj*>):{sky_obj}, property_array(AC1Legacy.SmartArray<UInt32>):{property_array}, before_sky_cell:->(CEnvCell*)0x{(int)before_sky_cell:X8}, after_sky_cell:->(CEnvCell*)0x{(int)after_sky_cell:X8}";

        // Functions:

        // GameSky.__Ctor:
        // public void __Ctor() => ((delegate* unmanaged[Thiscall]<ref GameSky, void>)0xDEADBEEF)(ref this); // .text:005071F0 ; void __thiscall GameSky::GameSky(GameSky *this) .text:005071F0 ??0GameSky@@QAE@XZ

        // GameSky.CalcFrame:
        // public void CalcFrame(Frame* dummy_frame, Single heading, Single rotation) => ((delegate* unmanaged[Thiscall]<ref GameSky, Frame*, Single, Single, void>)0xDEADBEEF)(ref this, dummy_frame, heading, rotation); // .text:00506F80 ; void __thiscall GameSky::CalcFrame(GameSky *this, Frame *dummy_frame, float heading, float rotation) .text:00506F80 ?CalcFrame@GameSky@@AAEXAAVFrame@@MM@Z

        // GameSky.CreateDeletePhysicsObjects:
        // public void CreateDeletePhysicsObjects() => ((delegate* unmanaged[Thiscall]<ref GameSky, void>)0xDEADBEEF)(ref this); // .text:005073C0 ; void __thiscall GameSky::CreateDeletePhysicsObjects(GameSky *this) .text:005073C0 ?CreateDeletePhysicsObjects@GameSky@@AAEXXZ

        // GameSky.Draw:
        // public void Draw(int after) => ((delegate* unmanaged[Thiscall]<ref GameSky, int, void>)0xDEADBEEF)(ref this, after); // .text:00506FF0 ; void __thiscall GameSky::Draw(GameSky *this, int after) .text:00506FF0 ?Draw@GameSky@@QAEXH@Z

        // GameSky.MakeObject:
        // public CPhysicsObj* MakeObject(UInt32 id, AC1Legacy.Vector3* tex_velocity, int after, int weather) => ((delegate* unmanaged[Thiscall]<ref GameSky, UInt32, AC1Legacy.Vector3*, int, int, CPhysicsObj*>)0xDEADBEEF)(ref this, id, tex_velocity, after, weather); // .text:00506EE0 ; CPhysicsObj *__thiscall GameSky::MakeObject(GameSky *this, IDClass<_tagDataID,32,0> id, AC1Legacy::Vector3 *tex_velocity, int after, int weather) .text:00506EE0 ?MakeObject@GameSky@@AAEPAVCPhysicsObj@@V?$IDClass@U_tagDataID@@$0CA@$0A@@@ABVVector3@AC1Legacy@@HH@Z

        // GameSky.OnTimeAdjustment:
        // public static void OnTimeAdjustment(PStringBase<char>* i_Name) => ((delegate* unmanaged[Cdecl]<PStringBase<char>*, void>)0xDEADBEEF)(i_Name); // .text:00507120 ; void __cdecl GameSky::OnTimeAdjustment(PStringBase<char> *i_Name) .text:00507120 ?OnTimeAdjustment@GameSky@@CAXABV?$PStringBase@D@@@Z

        // GameSky.SetInactive:
        // public void SetInactive() => ((delegate* unmanaged[Thiscall]<ref GameSky, void>)0xDEADBEEF)(ref this); // .text:00507760 ; void __thiscall GameSky::SetInactive(GameSky *this) .text:00507760 ?SetInactive@GameSky@@QAEXXZ

        // GameSky.UpdatePosition:
        // public void UpdatePosition(Position* p) => ((delegate* unmanaged[Thiscall]<ref GameSky, Position*, void>)0xDEADBEEF)(ref this, p); // .text:00506DD0 ; void __thiscall GameSky::UpdatePosition(GameSky *this, Position *p) .text:00506DD0 ?UpdatePosition@GameSky@@QAEXABVPosition@@@Z

        // GameSky.UseTime:
        // public void UseTime() => ((delegate* unmanaged[Thiscall]<ref GameSky, void>)0xDEADBEEF)(ref this); // .text:005075B0 ; void __thiscall GameSky::UseTime(GameSky *this) .text:005075B0 ?UseTime@GameSky@@QAEXXZ

        // Globals:
        // public static Byte* s_weatherEnabled = (Byte*)0xDEADBEEF; // .data:0081CD2C ; bool GameSky::s_weatherEnabled .data:0081CD2C ?s_weatherEnabled@GameSky@@0_NA
        // public static Double* s_timeAdjustment = (Double*)0xDEADBEEF; // .data:00841960 ; long double GameSky::s_timeAdjustment .data:00841960 ?s_timeAdjustment@GameSky@@0NA
    }
    public unsafe struct AmbientSound {
        // Struct:
        public AmbientSound.Vtbl* vfptr;
        public int on_queue;
        public Single sound_count;
        public AmbientSTBDesc* desc;
        public UInt32 ambient_sound_id;
        public int constant_sound;
        public override string ToString() => $"vfptr:->(AmbientSound.Vtbl*)0x{(int)vfptr:X8}, on_queue(int):{on_queue}, sound_count:{sound_count:n5}, desc:->(AmbientSTBDesc*)0x{(int)desc:X8}, ambient_sound_id:{ambient_sound_id:X8}, constant_sound(int):{constant_sound}";
        public unsafe struct Vtbl {
            public static delegate* unmanaged[Thiscall]<AmbientSound*, void> ResetCount; // void (__thiscall *ResetCount)(AmbientSound *this);
            public static delegate* unmanaged[Thiscall]<AmbientSound*, Single> GetVolume; // float (__thiscall *GetVolume)(AmbientSound *this);
            public static delegate* unmanaged[Thiscall]<AmbientSound*, int> CanHear; // int (__thiscall *CanHear)(AmbientSound *this);
            public static delegate* unmanaged[Thiscall]<AmbientSound*, int> PlayNow; // int (__thiscall *PlayNow)(AmbientSound *this);
            public static delegate* unmanaged[Thiscall]<AmbientSound*, Single> GetPlayInterval; // float (__thiscall *GetPlayInterval)(AmbientSound *this);
            public static delegate* unmanaged[Thiscall]<AmbientSound*, Single, AC1Legacy.Vector3*, LandDefs.Direction, void> AddTo; // void (__thiscall *AddTo)(AmbientSound *this, float, AC1Legacy::Vector3 *, LandDefs::Direction);
            public static delegate* unmanaged[Thiscall]<AmbientSound*, Single, void> UpdateSound; // void (__thiscall *UpdateSound)(AmbientSound *this, float);
            public static delegate* unmanaged[Thiscall]<AmbientSound*, Position*, int> GetSoundPos; // int (__thiscall *GetSoundPos)(AmbientSound *this, Position *);
        }

        // Functions:

        // AmbientSound.GetVolume:
        public Single GetVolume() => ((delegate* unmanaged[Thiscall]<ref AmbientSound, Single>)0x005518E0)(ref this); // .text:0069CE00 ; float __thiscall AmbientSound::GetVolume(AmbientSound *this) .text:0069CE00 ?GetVolume@AmbientSound@@UAEMXZ
    }
    public unsafe struct AmbientSTBDesc {
        // Struct:
        public UInt32 stb_id;
        public int stb_not_found;
        public AC1Legacy.SmartArray<PTR<AmbientSoundDesc>> ambient_sounds;
        public CSoundTable* sound_table;
        public UInt32 play_count;
        public override string ToString() => $"stb_id:{stb_id:X8}, stb_not_found(int):{stb_not_found}, ambient_sounds(AC1Legacy.SmartArray<AmbientSoundDesc*>):{ambient_sounds}, sound_table:->(CSoundTable*)0x{(int)sound_table:X8}, play_count:{play_count:X8}";

        // Functions:

        // AmbientSTBDesc.__Ctor:
        public void __Ctor() => ((delegate* unmanaged[Thiscall]<ref AmbientSTBDesc, void>)0x00551DC0)(ref this); // .text:005511A0 ; void __thiscall AmbientSTBDesc::AmbientSTBDesc(AmbientSTBDesc *this) .text:005511A0 ??0AmbientSTBDesc@@QAE@XZ

        // AmbientSTBDesc.InitSoundTable:
        public int InitSoundTable() => ((delegate* unmanaged[Thiscall]<ref AmbientSTBDesc, int>)0x004FF4E0)(ref this); // .text:004FEA60 ; int __thiscall AmbientSTBDesc::InitSoundTable(AmbientSTBDesc *this) .text:004FEA60 ?InitSoundTable@AmbientSTBDesc@@QAEHXZ

        // AmbientSTBDesc.Pack:
        public UInt32 Pack(void** addr, UInt32* size) => ((delegate* unmanaged[Thiscall]<ref AmbientSTBDesc, void**, UInt32*, UInt32>)0x00551E40)(ref this, addr, size); // .text:00551220 ; unsigned int __thiscall AmbientSTBDesc::Pack(AmbientSTBDesc *this, void **addr, unsigned int *size) .text:00551220 ?Pack@AmbientSTBDesc@@QAEIAAPAXAAI@Z

        // AmbientSTBDesc.UnPack:
        public int UnPack(void** addr, UInt32* size) => ((delegate* unmanaged[Thiscall]<ref AmbientSTBDesc, void**, UInt32*, int>)0x00552510)(ref this, addr, size); // .text:005518F0 ; int __thiscall AmbientSTBDesc::UnPack(AmbientSTBDesc *this, void **addr, unsigned int *size) .text:005518F0 ?UnPack@AmbientSTBDesc@@QAEHAAPAXAAI@Z

        // AmbientSTBDesc.pack_size:
        public UInt32 pack_size() => ((delegate* unmanaged[Thiscall]<ref AmbientSTBDesc, UInt32>)0x00551F20)(ref this); // .text:00551300 ; unsigned int __thiscall AmbientSTBDesc::pack_size(AmbientSTBDesc *this) .text:00551300 ?pack_size@AmbientSTBDesc@@QAEIXZ
    }

    public unsafe struct AmbientSoundDesc {
        public SoundType stype;
        public Int32 is_continuous;
        public Single volume;
        public Single base_chance;
        public Single min_rate;
        public Single max_rate;

        public override string ToString() => $"{stype}:{(is_continuous == 0 ? "" : "(continuous)")} volume:{volume:n2} base_chance:{base_chance:n2} min_rate:{min_rate:n2} max_rate:{max_rate:n2}";
    };
    public unsafe struct CommandListElement {
        // Struct:
        public CommandListElement* next;
        public CommandListElement* prev;
        public UInt32 command;
        public Single speed;
        public int hold_run;
        public override string ToString() => $"next:->(CommandListElement*)0x{(int)next:X8}, prev:->(CommandListElement*)0x{(int)prev:X8}, command:{command:X8}, speed:{speed:n5}, hold_run(int):{hold_run}";
    }
    public unsafe struct CelestialPosition {
        // Struct:
        public UInt32 gfx_id;
        public UInt32 pes_id;
        public Single heading;
        public Single rotation;
        public AC1Legacy.Vector3 tex_velocity;
        public Single transparent;
        public Single luminosity;
        public Single max_bright;
        public UInt32 properties;
        public override string ToString() => $"gfx_id:{gfx_id:X8}, pes_id:{pes_id:X8}, heading:{heading:n5}, rotation:{rotation:n5}, tex_velocity(AC1Legacy.Vector3):{tex_velocity}, transparent:{transparent:n5}, luminosity:{luminosity:n5}, max_bright:{max_bright:n5}, properties:{properties:X8}";
    }
    public unsafe struct CellManager {
        // Struct:
        public LScape* lscape;
        public Ambient* ambient_sounds;
        public UInt32 last_prefetch_cell_id;
        public Double last_prefetch_check;
        public Byte blocking_for_cells;
        public Byte all_cells_available;
        public UInt32 num_cells_waiting;
        public UInt32 total_num_cells_waiting;
        public CObjCell* curr_cell;
        public Position load_pos;
        public int keep_lscape_loaded;
        public override string ToString() => $"lscape:->(LScape*)0x{(int)lscape:X8}, ambient_sounds:->(Ambient*)0x{(int)ambient_sounds:X8}, last_prefetch_cell_id:{last_prefetch_cell_id:X8}, last_prefetch_check:{last_prefetch_check:n5}, blocking_for_cells:{blocking_for_cells:X2}, all_cells_available:{all_cells_available:X2}, num_cells_waiting:{num_cells_waiting:X8}, total_num_cells_waiting:{total_num_cells_waiting:X8}, curr_cell:->(CObjCell*)0x{(int)curr_cell:X8}, load_pos(Position):{load_pos}, keep_lscape_loaded(int):{keep_lscape_loaded}";

        // Functions:

        // CellManager.__Ctor:
        public void __Ctor() => ((delegate* unmanaged[Thiscall]<ref CellManager, void>)0x004558D0)(ref this); // .text:004557B0 ; void __thiscall CellManager::CellManager(CellManager *this) .text:004557B0 ??0CellManager@@QAE@XZ

        // CellManager.ChangePosition:
        public void ChangePosition(Position* p, int blocking) => ((delegate* unmanaged[Thiscall]<ref CellManager, Position*, int, void>)0x00455AD0)(ref this, p, blocking); // .text:004559B0 ; void __thiscall CellManager::ChangePosition(CellManager *this, Position *p, int blocking) .text:004559B0 ?ChangePosition@CellManager@@QAEXABVPosition@@H@Z

        // CellManager.CheckPrefetchStatus:
        public int CheckPrefetchStatus() => ((delegate* unmanaged[Thiscall]<ref CellManager, int>)0x00455D00)(ref this); // .text:00455BE0 ; int __thiscall CellManager::CheckPrefetchStatus(CellManager *this) .text:00455BE0 ?CheckPrefetchStatus@CellManager@@QAEHXZ

        // CellManager.PreFetchCells:
        public int PreFetchCells(UInt32 cell_did, int blocking) => ((delegate* unmanaged[Thiscall]<ref CellManager, UInt32, int, int>)0x00455940)(ref this, cell_did, blocking); // .text:00455820 ; int __thiscall CellManager::PreFetchCells(CellManager *this, IDClass<_tagDataID,32,0> cell_did, int blocking) .text:00455820 ?PreFetchCells@CellManager@@IAEHV?$IDClass@U_tagDataID@@$0CA@$0A@@@H@Z

        // CellManager.Reset:
        public void Reset() => ((delegate* unmanaged[Thiscall]<ref CellManager, void>)0x00455A50)(ref this); // .text:00455930 ; void __thiscall CellManager::Reset(CellManager *this) .text:00455930 ?Reset@CellManager@@QAEXXZ

        // CellManager.UpdateLoadPoint:
        public void UpdateLoadPoint() => ((delegate* unmanaged[Thiscall]<ref CellManager, void>)0x00455830)(ref this); // .text:00455710 ; void __thiscall CellManager::UpdateLoadPoint(CellManager *this) .text:00455710 ?UpdateLoadPoint@CellManager@@QAEXXZ
    }
    public unsafe struct Ambient {
        // Struct:
        public Position player_pos;
        public Single total_sound_count;
        public UInt32 num_sounds;
        public DArray<PTR<AmbientSound>> sounds;
        public AC1Legacy.PQueueArray<Double> sound_queue;
        public override string ToString() => $"player_pos(Position):{player_pos}, total_sound_count:{total_sound_count:n5}, num_sounds:{num_sounds:X8}, sounds(DArray<AmbientSound*>):{sounds}, sound_queue(AC1Legacy.PQueueArray<Double>):{sound_queue}";

        // Functions:

        // Ambient.__Ctor:
        public void __Ctor() => ((delegate* unmanaged[Thiscall]<ref Ambient, void>)0x00552300)(ref this); // .text:005516E0 ; void __thiscall Ambient::Ambient(Ambient *this) .text:005516E0 ??0Ambient@@QAE@XZ

        // Ambient.AddSound:
        public void AddSound(AmbientSTBDesc* in_desc, Position* pos) => ((delegate* unmanaged[Thiscall]<ref Ambient, AmbientSTBDesc*, Position*, void>)0x00552230)(ref this, in_desc, pos); // .text:00551610 ; void __thiscall Ambient::AddSound(Ambient *this, AmbientSTBDesc *in_desc, Position *pos) .text:00551610 ?AddSound@Ambient@@QAEXPAVAmbientSTBDesc@@ABVPosition@@@Z

        // Ambient.CalcDir:
        public LandDefs.Direction CalcDir(AC1Legacy.Vector3* view_diff) => ((delegate* unmanaged[Thiscall]<ref Ambient, AC1Legacy.Vector3*, LandDefs.Direction>)0x00551A60)(ref this, view_diff); // .text:00550E40 ; LandDefs::Direction __thiscall Ambient::CalcDir(Ambient *this, AC1Legacy::Vector3 *view_diff) .text:00550E40 ?CalcDir@Ambient@@QAE?AW4Direction@LandDefs@@ABVVector3@AC1Legacy@@@Z

        // Ambient.CalcWeight:
        public Single CalcWeight(AC1Legacy.Vector3* view_diff) => ((delegate* unmanaged[Thiscall]<ref Ambient, AC1Legacy.Vector3*, Single>)0x005519F0)(ref this, view_diff); // .text:00550DD0 ; float __thiscall Ambient::CalcWeight(Ambient *this, AC1Legacy::Vector3 *view_diff) .text:00550DD0 ?CalcWeight@Ambient@@QAEMABVVector3@AC1Legacy@@@Z

        // Ambient.Destroy:
        public void Destroy() => ((delegate* unmanaged[Thiscall]<ref Ambient, void>)0x005521A0)(ref this); // .text:00551580 ; void __thiscall Ambient::Destroy(Ambient *this) .text:00551580 ?Destroy@Ambient@@QAEXXZ

        // Ambient.FlushSoundTables:
        public void FlushSoundTables() => ((delegate* unmanaged[Thiscall]<ref Ambient, void>)0x00452960)(ref this); // .text:00452920 ; void __thiscall Ambient::FlushSoundTables(Ambient *this) .text:00452920 ?FlushSoundTables@Ambient@@QAEXXZ

        // Ambient.GetSound:
        public AmbientSound* GetSound(AmbientSTBDesc* sound_desc, UInt32 sound_id) => ((delegate* unmanaged[Thiscall]<ref Ambient, AmbientSTBDesc*, UInt32, AmbientSound*>)0x00551CD0)(ref this, sound_desc, sound_id); // .text:005510B0 ; AmbientSound *__thiscall Ambient::GetSound(Ambient *this, AmbientSTBDesc *sound_desc, unsigned int sound_id) .text:005510B0 ?GetSound@Ambient@@AAEPAVAmbientSound@@PAVAmbientSTBDesc@@K@Z

        // Ambient.InitSounds:
        public void InitSounds(Position* play_pos) => ((delegate* unmanaged[Thiscall]<ref Ambient, Position*, void>)0x005521F0)(ref this, play_pos); // .text:005515D0 ; void __thiscall Ambient::InitSounds(Ambient *this, Position *play_pos) .text:005515D0 ?InitSounds@Ambient@@QAEXPBVPosition@@@Z

        // Ambient.Play:
        public void Play(AmbientSound* asound) => ((delegate* unmanaged[Thiscall]<ref Ambient, AmbientSound*, void>)0x005523C0)(ref this, asound); // .text:005517A0 ; void __thiscall Ambient::Play(Ambient *this, AmbientSound *asound) .text:005517A0 ?Play@Ambient@@QAEXPAVAmbientSound@@@Z

        // Ambient.PlaySoundA:
        public void PlaySoundA(SoundType stype, CSoundTable* stable, Position* pos, Single volume) => ((delegate* unmanaged[Thiscall]<ref Ambient, SoundType, CSoundTable*, Position*, Single, void>)0x005519B0)(ref this, stype, stable, pos, volume); // .text:00550D90 ; void __thiscall Ambient::PlaySoundA(Ambient *this, SoundType stype, CSoundTable *stable, Position *pos, float volume) .text:00550D90 ?PlaySoundA@Ambient@@QAEXW4SoundType@@PBVCSoundTable@@PBVPosition@@M@Z

        // Ambient.ReleaseSoundTables:
        public void ReleaseSoundTables() => ((delegate* unmanaged[Thiscall]<ref Ambient, void>)0x00455890)(ref this); // .text:00455770 ; void __thiscall Ambient::ReleaseSoundTables(Ambient *this) .text:00455770 ?ReleaseSoundTables@Ambient@@QAEXXZ

        // Ambient.UpdatePlayQueue:
        public void UpdatePlayQueue() => ((delegate* unmanaged[Thiscall]<ref Ambient, void>)0x00552670)(ref this); // .text:00551A50 ; void __thiscall Ambient::UpdatePlayQueue(Ambient *this) .text:00551A50 ?UpdatePlayQueue@Ambient@@QAEXXZ

        // Ambient.UseTime:
        public void UseTime() => ((delegate* unmanaged[Thiscall]<ref Ambient, void>)0x005524A0)(ref this); // .text:00551880 ; void __thiscall Ambient::UseTime(Ambient *this) .text:00551880 ?UseTime@Ambient@@QAEXXZ

        // Globals:
        public static Single* ambient_sound_max_dist_sq = (Single*)0x00820164; // .data:0081F154 ; float Ambient::ambient_sound_max_dist_sq .data:0081F154 ?ambient_sound_max_dist_sq@Ambient@@2MA
        public static Single* ambient_sound_min_vol = (Single*)0x00820168; // .data:0081F158 ; float Ambient::ambient_sound_min_vol .data:0081F158 ?ambient_sound_min_vol@Ambient@@2MA
        public static Single* ambient_sound_min_dist = (Single*)0x00820158; // .data:0081F148 ; float Ambient::ambient_sound_min_dist .data:0081F148 ?ambient_sound_min_dist@Ambient@@2MA
        public static Single* ambient_sound_min_dist_sq = (Single*)0x0082015C; // .data:0081F14C ; float Ambient::ambient_sound_min_dist_sq .data:0081F14C ?ambient_sound_min_dist_sq@Ambient@@2MA
                                                                               // public static Single* ambient_sound_max_dist = (Single*)0xDEADBEEF; // .data:0081F150 ; float Ambient::ambient_sound_max_dist .data:0081F150 ?ambient_sound_max_dist@Ambient@@2MA
    }

}
