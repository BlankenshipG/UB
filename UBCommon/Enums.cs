using System;

namespace UBCommon.Enums {

    /// <summary>
    /// Represents the direction of a network message
    /// </summary>
    public enum MessageDirection : byte {
        /// <summary>
        /// Server to Client
        /// </summary>
        S2C = 1,

        /// <summary>
        /// Client to Server
        /// </summary>
        C2S = 2
    }

    /// <summary>
    /// TODO
    /// </summary>
    public enum Queues : uint {
        /// <summary>
        /// C2S, small number of admin messages and a few others
        /// </summary>
        Control = 0x0002,

        /// <summary>
        /// C2S, most all game actions, all ordered
        /// </summary>
        Weenie = 0x0003,

        /// <summary>
        /// Bidirectional, login messages, turbine chat
        /// </summary>
        Logon = 0x0004,

        /// <summary>
        /// Bidirectional, DAT patching
        /// </summary>
        CLCache = 0x0005,

        /// <summary>
        /// S2C, game events (ordered) and other character related messages
        /// </summary>
        UIQueue = 0x0009,

        /// <summary>
        /// S2C, messages mostly related to object creation/deletion and their motion, effects
        /// </summary>
        SmartBox = 0x000A,

    }

    /// <summary>
    /// All message types of game messages
    /// </summary>
    public enum MessageType : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_AllegianceUpdateAborted = 0x0003,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_PopUpString = 0x0004,

        /// <summary>
        /// TODO
        /// </summary>
        Character_PlayerOptionChangedEvent = 0x0005,

        /// <summary>
        /// TODO
        /// </summary>
        Combat_TargetedMeleeAttack = 0x0008,

        /// <summary>
        /// TODO
        /// </summary>
        Combat_TargetedMissileAttack = 0x000A,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_SetAFKMode = 0x000F,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_SetAFKMessage = 0x0010,

        /// <summary>
        /// TODO
        /// </summary>
        Login_PlayerDescription = 0x0013,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_Talk = 0x0015,

        /// <summary>
        /// TODO
        /// </summary>
        Social_RemoveFriend = 0x0017,

        /// <summary>
        /// TODO
        /// </summary>
        Social_AddFriend = 0x0018,

        /// <summary>
        /// TODO
        /// </summary>
        Inventory_PutItemInContainer = 0x0019,

        /// <summary>
        /// TODO
        /// </summary>
        Inventory_GetAndWieldItem = 0x001A,

        /// <summary>
        /// TODO
        /// </summary>
        Inventory_DropItem = 0x001B,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_SwearAllegiance = 0x001D,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_BreakAllegiance = 0x001E,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_UpdateRequest = 0x001F,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_AllegianceUpdate = 0x0020,

        /// <summary>
        /// TODO
        /// </summary>
        Social_FriendsUpdate = 0x0021,

        /// <summary>
        /// TODO
        /// </summary>
        Item_ServerSaysContainID = 0x0022,

        /// <summary>
        /// TODO
        /// </summary>
        Item_WearItem = 0x0023,

        /// <summary>
        /// TODO
        /// </summary>
        Item_ServerSaysRemove = 0x0024,

        /// <summary>
        /// TODO
        /// </summary>
        Social_ClearFriends = 0x0025,

        /// <summary>
        /// TODO
        /// </summary>
        Character_TeleToPKLArena = 0x0026,

        /// <summary>
        /// TODO
        /// </summary>
        Character_TeleToPKArena = 0x0027,

        /// <summary>
        /// TODO
        /// </summary>
        Social_CharacterTitleTable = 0x0029,

        /// <summary>
        /// TODO
        /// </summary>
        Social_AddOrSetCharacterTitle = 0x002B,

        /// <summary>
        /// TODO
        /// </summary>
        Social_SetDisplayCharacterTitle = 0x002C,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_QueryAllegianceName = 0x0030,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_ClearAllegianceName = 0x0031,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_TalkDirect = 0x0032,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_SetAllegianceName = 0x0033,

        /// <summary>
        /// TODO
        /// </summary>
        Inventory_UseWithTargetEvent = 0x0035,

        /// <summary>
        /// TODO
        /// </summary>
        Inventory_UseEvent = 0x0036,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_SetAllegianceOfficer = 0x003B,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_SetAllegianceOfficerTitle = 0x003C,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_ListAllegianceOfficerTitles = 0x003D,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_ClearAllegianceOfficerTitles = 0x003E,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_DoAllegianceLockAction = 0x003F,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_SetAllegianceApprovedVassal = 0x0040,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_AllegianceChatGag = 0x0041,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_DoAllegianceHouseAction = 0x0042,

        /// <summary>
        /// TODO
        /// </summary>
        Train_TrainAttribute2nd = 0x0044,

        /// <summary>
        /// TODO
        /// </summary>
        Train_TrainAttribute = 0x0045,

        /// <summary>
        /// TODO
        /// </summary>
        Train_TrainSkill = 0x0046,

        /// <summary>
        /// TODO
        /// </summary>
        Train_TrainSkillAdvancementClass = 0x0047,

        /// <summary>
        /// TODO
        /// </summary>
        Magic_CastUntargetedSpell = 0x0048,

        /// <summary>
        /// TODO
        /// </summary>
        Magic_CastTargetedSpell = 0x004A,

        /// <summary>
        /// TODO
        /// </summary>
        Item_StopViewingObjectContents = 0x0052,

        /// <summary>
        /// TODO
        /// </summary>
        Combat_ChangeCombatMode = 0x0053,

        /// <summary>
        /// TODO
        /// </summary>
        Inventory_StackableMerge = 0x0054,

        /// <summary>
        /// TODO
        /// </summary>
        Inventory_StackableSplitToContainer = 0x0055,

        /// <summary>
        /// TODO
        /// </summary>
        Inventory_StackableSplitTo3D = 0x0056,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_ModifyCharacterSquelch = 0x0058,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_ModifyAccountSquelch = 0x0059,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_ModifyGlobalSquelch = 0x005B,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_TalkDirectByName = 0x005D,

        /// <summary>
        /// TODO
        /// </summary>
        Vendor_Buy = 0x005F,

        /// <summary>
        /// TODO
        /// </summary>
        Vendor_Sell = 0x0060,

        /// <summary>
        /// TODO
        /// </summary>
        Vendor_VendorInfo = 0x0062,

        /// <summary>
        /// TODO
        /// </summary>
        Character_TeleToLifestone = 0x0063,

        /// <summary>
        /// TODO
        /// </summary>
        Character_StartBarber = 0x0075,

        /// <summary>
        /// TODO
        /// </summary>
        Character_ServerSaysAttemptFailed = 0x00A0,

        /// <summary>
        /// TODO
        /// </summary>
        Character_LoginCompleteNotification = 0x00A1,

        /// <summary>
        /// TODO
        /// </summary>
        Fellowship_Create = 0x00A2,

        /// <summary>
        /// TODO
        /// </summary>
        Fellowship_Quit = 0x00A3,

        /// <summary>
        /// TODO
        /// </summary>
        Fellowship_Dismiss = 0x00A4,

        /// <summary>
        /// TODO
        /// </summary>
        Fellowship_Recruit = 0x00A5,

        /// <summary>
        /// TODO
        /// </summary>
        Fellowship_UpdateRequest = 0x00A6,

        /// <summary>
        /// TODO
        /// </summary>
        Writing_BookAddPage = 0x00AA,

        /// <summary>
        /// TODO
        /// </summary>
        Writing_BookModifyPage = 0x00AB,

        /// <summary>
        /// TODO
        /// </summary>
        Writing_BookData = 0x00AC,

        /// <summary>
        /// TODO
        /// </summary>
        Writing_BookDeletePage = 0x00AD,

        /// <summary>
        /// TODO
        /// </summary>
        Writing_BookPageData = 0x00AE,

        /// <summary>
        /// TODO
        /// </summary>
        Writing_BookOpen = 0x00B4,

        /// <summary>
        /// TODO
        /// </summary>
        Writing_BookAddPageResponse = 0x00B6,

        /// <summary>
        /// TODO
        /// </summary>
        Writing_BookDeletePageResponse = 0x00B7,

        /// <summary>
        /// TODO
        /// </summary>
        Writing_BookPageDataResponse = 0x00B8,

        /// <summary>
        /// TODO
        /// </summary>
        Writing_SetInscription = 0x00BF,

        /// <summary>
        /// TODO
        /// </summary>
        Item_GetInscriptionResponse = 0x00C3,

        /// <summary>
        /// TODO
        /// </summary>
        Item_Appraise = 0x00C8,

        /// <summary>
        /// TODO
        /// </summary>
        Item_SetAppraiseInfo = 0x00C9,

        /// <summary>
        /// TODO
        /// </summary>
        Inventory_GiveObjectRequest = 0x00CD,

        /// <summary>
        /// TODO
        /// </summary>
        Advocate_Teleport = 0x00D6,

        /// <summary>
        /// TODO
        /// </summary>
        Character_AbuseLogRequest = 0x0140,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_AddToChannel = 0x0145,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_RemoveFromChannel = 0x0146,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_ChannelBroadcast = 0x0147,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_ChannelList = 0x0148,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_ChannelIndex = 0x0149,

        /// <summary>
        /// TODO
        /// </summary>
        Inventory_NoLongerViewingContents = 0x0195,

        /// <summary>
        /// TODO
        /// </summary>
        Item_OnViewContents = 0x0196,

        /// <summary>
        /// TODO
        /// </summary>
        Item_UpdateStackSize = 0x0197,

        /// <summary>
        /// TODO
        /// </summary>
        Item_ServerSaysMoveItem = 0x019A,

        /// <summary>
        /// TODO
        /// </summary>
        Inventory_StackableSplitToWield = 0x019B,

        /// <summary>
        /// TODO
        /// </summary>
        Character_AddShortCut = 0x019C,

        /// <summary>
        /// TODO
        /// </summary>
        Character_RemoveShortCut = 0x019D,

        /// <summary>
        /// TODO
        /// </summary>
        Combat_HandlePlayerDeathEvent = 0x019E,

        /// <summary>
        /// TODO
        /// </summary>
        Character_CharacterOptionsEvent = 0x01A1,

        /// <summary>
        /// TODO
        /// </summary>
        Combat_HandleAttackDoneEvent = 0x01A7,

        /// <summary>
        /// TODO
        /// </summary>
        Magic_RemoveSpell = 0x01A8,

        /// <summary>
        /// TODO
        /// </summary>
        Combat_HandleVictimNotificationEventSelf = 0x01AC,

        /// <summary>
        /// TODO
        /// </summary>
        Combat_HandleVictimNotificationEventOther = 0x01AD,

        /// <summary>
        /// TODO
        /// </summary>
        Combat_HandleAttackerNotificationEvent = 0x01B1,

        /// <summary>
        /// TODO
        /// </summary>
        Combat_HandleDefenderNotificationEvent = 0x01B2,

        /// <summary>
        /// TODO
        /// </summary>
        Combat_HandleEvasionAttackerNotificationEvent = 0x01B3,

        /// <summary>
        /// TODO
        /// </summary>
        Combat_HandleEvasionDefenderNotificationEvent = 0x01B4,

        /// <summary>
        /// TODO
        /// </summary>
        Combat_CancelAttack = 0x01B7,

        /// <summary>
        /// TODO
        /// </summary>
        Combat_HandleCommenceAttackEvent = 0x01B8,

        /// <summary>
        /// TODO
        /// </summary>
        Combat_QueryHealth = 0x01BF,

        /// <summary>
        /// TODO
        /// </summary>
        Combat_QueryHealthResponse = 0x01C0,

        /// <summary>
        /// TODO
        /// </summary>
        Character_QueryAge = 0x01C2,

        /// <summary>
        /// TODO
        /// </summary>
        Character_QueryAgeResponse = 0x01C3,

        /// <summary>
        /// TODO
        /// </summary>
        Character_QueryBirth = 0x01C4,

        /// <summary>
        /// TODO
        /// </summary>
        Item_UseDone = 0x01C7,

        /// <summary>
        /// TODO
        /// </summary>
        Fellowship_FellowUpdateDone = 0x01C9,

        /// <summary>
        /// TODO
        /// </summary>
        Fellowship_FellowStatsDone = 0x01CA,

        /// <summary>
        /// TODO
        /// </summary>
        Item_AppraiseDone = 0x01CB,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateRemoveIntEvent = 0x01D1,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_RemoveIntEvent = 0x01D2,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateRemoveBoolEvent = 0x01D3,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_RemoveBoolEvent = 0x01D4,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateRemoveFloatEvent = 0x01D5,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_RemoveFloatEvent = 0x01D6,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateRemoveStringEvent = 0x01D7,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_RemoveStringEvent = 0x01D8,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateRemoveDataIDEvent = 0x01D9,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_RemoveDataIDEvent = 0x01DA,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateRemoveInstanceIDEvent = 0x01DB,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_RemoveInstanceIDEvent = 0x01DC,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateRemovePositionEvent = 0x01DD,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_RemovePositionEvent = 0x01DE,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_Emote = 0x01DF,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_HearEmote = 0x01E0,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_SoulEmote = 0x01E1,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_HearSoulEmote = 0x01E2,

        /// <summary>
        /// TODO
        /// </summary>
        Character_AddSpellFavorite = 0x01E3,

        /// <summary>
        /// TODO
        /// </summary>
        Character_RemoveSpellFavorite = 0x01E4,

        /// <summary>
        /// TODO
        /// </summary>
        Character_RequestPing = 0x01E9,

        /// <summary>
        /// TODO
        /// </summary>
        Character_ReturnPing = 0x01EA,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_SetSquelchDB = 0x01F4,

        /// <summary>
        /// TODO
        /// </summary>
        Trade_OpenTradeNegotiations = 0x01F6,

        /// <summary>
        /// TODO
        /// </summary>
        Trade_CloseTradeNegotiations = 0x01F7,

        /// <summary>
        /// TODO
        /// </summary>
        Trade_AddToTrade_C2S = 0x01F8,

        /// <summary>
        /// TODO
        /// </summary>
        Trade_AcceptTrade_C2S = 0x01FA,

        /// <summary>
        /// TODO
        /// </summary>
        Trade_DeclineTrade_C2S = 0x01FB,

        /// <summary>
        /// TODO
        /// </summary>
        Trade_RegisterTrade = 0x01FD,

        /// <summary>
        /// TODO
        /// </summary>
        Trade_OpenTrade = 0x01FE,

        /// <summary>
        /// TODO
        /// </summary>
        Trade_CloseTrade = 0x01FF,

        /// <summary>
        /// TODO
        /// </summary>
        Trade_AddToTrade = 0x0200,

        /// <summary>
        /// TODO
        /// </summary>
        Trade_RemoveFromTrade = 0x0201,

        /// <summary>
        /// TODO
        /// </summary>
        Trade_AcceptTrade = 0x0202,

        /// <summary>
        /// TODO
        /// </summary>
        Trade_DeclineTrade = 0x0203,

        /// <summary>
        /// TODO
        /// </summary>
        Trade_ResetTrade_C2S = 0x0204,

        /// <summary>
        /// TODO
        /// </summary>
        Trade_ResetTrade = 0x0205,

        /// <summary>
        /// TODO
        /// </summary>
        Trade_TradeFailure = 0x0207,

        /// <summary>
        /// TODO
        /// </summary>
        Trade_ClearTradeAcceptance = 0x0208,

        /// <summary>
        /// TODO
        /// </summary>
        Character_ClearPlayerConsentList = 0x0216,

        /// <summary>
        /// TODO
        /// </summary>
        Character_DisplayPlayerConsentList = 0x0217,

        /// <summary>
        /// TODO
        /// </summary>
        Character_RemoveFromPlayerConsentList = 0x0218,

        /// <summary>
        /// TODO
        /// </summary>
        Character_AddPlayerPermission = 0x0219,

        /// <summary>
        /// TODO
        /// </summary>
        House_BuyHouse = 0x021C,

        /// <summary>
        /// TODO
        /// </summary>
        House_HouseProfile = 0x021D,

        /// <summary>
        /// TODO
        /// </summary>
        House_QueryHouse = 0x021E,

        /// <summary>
        /// TODO
        /// </summary>
        House_AbandonHouse = 0x021F,

        /// <summary>
        /// TODO
        /// </summary>
        Character_RemovePlayerPermission = 0x0220,

        /// <summary>
        /// TODO
        /// </summary>
        House_RentHouse = 0x0221,

        /// <summary>
        /// TODO
        /// </summary>
        Character_SetDesiredComponentLevel = 0x0224,

        /// <summary>
        /// TODO
        /// </summary>
        House_HouseData = 0x0225,

        /// <summary>
        /// TODO
        /// </summary>
        House_HouseStatus = 0x0226,

        /// <summary>
        /// TODO
        /// </summary>
        House_UpdateRentTime = 0x0227,

        /// <summary>
        /// TODO
        /// </summary>
        House_UpdateRentPayment = 0x0228,

        /// <summary>
        /// TODO
        /// </summary>
        House_AddPermanentGuest = 0x0245,

        /// <summary>
        /// TODO
        /// </summary>
        House_RemovePermanentGuest = 0x0246,

        /// <summary>
        /// TODO
        /// </summary>
        House_SetOpenHouseStatus = 0x0247,

        /// <summary>
        /// TODO
        /// </summary>
        House_UpdateRestrictions = 0x0248,

        /// <summary>
        /// TODO
        /// </summary>
        House_ChangeStoragePermission = 0x0249,

        /// <summary>
        /// TODO
        /// </summary>
        House_BootSpecificHouseGuest = 0x024A,

        /// <summary>
        /// TODO
        /// </summary>
        House_RemoveAllStoragePermission = 0x024C,

        /// <summary>
        /// TODO
        /// </summary>
        House_RequestFullGuestList = 0x024D,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_SetMotd = 0x0254,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_QueryMotd = 0x0255,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_ClearMotd = 0x0256,

        /// <summary>
        /// TODO
        /// </summary>
        House_UpdateHAR = 0x0257,

        /// <summary>
        /// TODO
        /// </summary>
        House_QueryLord = 0x0258,

        /// <summary>
        /// TODO
        /// </summary>
        House_HouseTransaction = 0x0259,

        /// <summary>
        /// TODO
        /// </summary>
        House_AddAllStoragePermission = 0x025C,

        /// <summary>
        /// TODO
        /// </summary>
        House_RemoveAllPermanentGuests = 0x025E,

        /// <summary>
        /// TODO
        /// </summary>
        House_BootEveryone = 0x025F,

        /// <summary>
        /// TODO
        /// </summary>
        House_TeleToHouse = 0x0262,

        /// <summary>
        /// TODO
        /// </summary>
        Item_QueryItemMana = 0x0263,

        /// <summary>
        /// TODO
        /// </summary>
        Item_QueryItemManaResponse = 0x0264,

        /// <summary>
        /// TODO
        /// </summary>
        House_SetHooksVisibility = 0x0266,

        /// <summary>
        /// TODO
        /// </summary>
        House_ModifyAllegianceGuestPermission = 0x0267,

        /// <summary>
        /// TODO
        /// </summary>
        House_ModifyAllegianceStoragePermission = 0x0268,

        /// <summary>
        /// TODO
        /// </summary>
        Game_Join = 0x0269,

        /// <summary>
        /// TODO
        /// </summary>
        Game_Quit = 0x026A,

        /// <summary>
        /// TODO
        /// </summary>
        Game_Move = 0x026B,

        /// <summary>
        /// TODO
        /// </summary>
        Game_MovePass = 0x026D,

        /// <summary>
        /// TODO
        /// </summary>
        Game_Stalemate = 0x026E,

        /// <summary>
        /// TODO
        /// </summary>
        House_ListAvailableHouses = 0x0270,

        /// <summary>
        /// TODO
        /// </summary>
        House_AvailableHouses = 0x0271,

        /// <summary>
        /// TODO
        /// </summary>
        Character_ConfirmationRequest = 0x0274,

        /// <summary>
        /// TODO
        /// </summary>
        Character_ConfirmationResponse = 0x0275,

        /// <summary>
        /// TODO
        /// </summary>
        Character_ConfirmationDone = 0x0276,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_BreakAllegianceBoot = 0x0277,

        /// <summary>
        /// TODO
        /// </summary>
        House_TeleToMansion = 0x0278,

        /// <summary>
        /// TODO
        /// </summary>
        Character_Suicide = 0x0279,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_AllegianceLoginNotificationEvent = 0x027A,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_AllegianceInfoRequest = 0x027B,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_AllegianceInfoResponseEvent = 0x027C,

        /// <summary>
        /// TODO
        /// </summary>
        Inventory_CreateTinkeringTool = 0x027D,

        /// <summary>
        /// TODO
        /// </summary>
        Game_JoinGameResponse = 0x0281,

        /// <summary>
        /// TODO
        /// </summary>
        Game_StartGame = 0x0282,

        /// <summary>
        /// TODO
        /// </summary>
        Game_MoveResponse = 0x0283,

        /// <summary>
        /// TODO
        /// </summary>
        Game_OpponentTurn = 0x0284,

        /// <summary>
        /// TODO
        /// </summary>
        Game_OpponentStalemateState = 0x0285,

        /// <summary>
        /// TODO
        /// </summary>
        Character_SpellbookFilterEvent = 0x0286,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_WeenieError = 0x028A,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_WeenieErrorWithString = 0x028B,

        /// <summary>
        /// TODO
        /// </summary>
        Game_GameOver = 0x028C,

        /// <summary>
        /// TODO
        /// </summary>
        Character_TeleToMarketplace = 0x028D,

        /// <summary>
        /// TODO
        /// </summary>
        Character_EnterPKLite = 0x028F,

        /// <summary>
        /// TODO
        /// </summary>
        Fellowship_AssignNewLeader = 0x0290,

        /// <summary>
        /// TODO
        /// </summary>
        Fellowship_ChangeFellowOpeness = 0x0291,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_ChatRoomTracker = 0x0295,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_AllegianceChatBoot = 0x02A0,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_AddAllegianceBan = 0x02A1,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_RemoveAllegianceBan = 0x02A2,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_ListAllegianceBans = 0x02A3,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_RemoveAllegianceOfficer = 0x02A5,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_ListAllegianceOfficers = 0x02A6,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_ClearAllegianceOfficers = 0x02A7,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance_RecallAllegianceHometown = 0x02AB,

        /// <summary>
        /// TODO
        /// </summary>
        Admin_QueryPluginList = 0x02AE,

        /// <summary>
        /// TODO
        /// </summary>
        Admin_QueryPluginListResponse = 0x02AF,

        /// <summary>
        /// TODO
        /// </summary>
        Admin_QueryPlugin = 0x02B1,

        /// <summary>
        /// TODO
        /// </summary>
        Admin_QueryPluginResponse = 0x02B2,

        /// <summary>
        /// TODO
        /// </summary>
        Admin_QueryPluginResponse2 = 0x02B3,

        /// <summary>
        /// TODO
        /// </summary>
        Inventory_SalvageOperationsResultData = 0x02B4,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateRemoveInt64Event = 0x02B8,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_RemoveInt64Event = 0x02B9,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_HearSpeech = 0x02BB,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_HearRangedSpeech = 0x02BC,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_HearDirectSpeech = 0x02BD,

        /// <summary>
        /// TODO
        /// </summary>
        Fellowship_FullUpdate = 0x02BE,

        /// <summary>
        /// TODO
        /// </summary>
        Fellowship_Disband = 0x02BF,

        /// <summary>
        /// TODO
        /// </summary>
        Fellowship_UpdateFellow = 0x02C0,

        /// <summary>
        /// TODO
        /// </summary>
        Magic_UpdateSpell = 0x02C1,

        /// <summary>
        /// TODO
        /// </summary>
        Magic_UpdateEnchantment = 0x02C2,

        /// <summary>
        /// TODO
        /// </summary>
        Magic_RemoveEnchantment = 0x02C3,

        /// <summary>
        /// TODO
        /// </summary>
        Magic_UpdateMultipleEnchantments = 0x02C4,

        /// <summary>
        /// TODO
        /// </summary>
        Magic_RemoveMultipleEnchantments = 0x02C5,

        /// <summary>
        /// TODO
        /// </summary>
        Magic_PurgeEnchantments = 0x02C6,

        /// <summary>
        /// TODO
        /// </summary>
        Magic_DispelEnchantment = 0x02C7,

        /// <summary>
        /// TODO
        /// </summary>
        Magic_DispelMultipleEnchantments = 0x02C8,

        /// <summary>
        /// TODO
        /// </summary>
        Misc_PortalStormBrewing = 0x02C9,

        /// <summary>
        /// TODO
        /// </summary>
        Misc_PortalStormImminent = 0x02CA,

        /// <summary>
        /// TODO
        /// </summary>
        Misc_PortalStorm = 0x02CB,

        /// <summary>
        /// TODO
        /// </summary>
        Misc_PortalStormSubsided = 0x02CC,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateUpdateInt = 0x02CD,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_UpdateInt = 0x02CE,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateUpdateInt64 = 0x02CF,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_UpdateInt64 = 0x02D0,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateUpdateBool = 0x02D1,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_UpdateBool = 0x02D2,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateUpdateFloat = 0x02D3,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_UpdateFloat = 0x02D4,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateUpdateString = 0x02D5,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_UpdateString = 0x02D6,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateUpdateDataID = 0x02D7,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_UpdateDataID = 0x02D8,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateUpdateInstanceID = 0x02D9,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_UpdateInstanceID = 0x02DA,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateUpdatePosition = 0x02DB,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_UpdatePosition = 0x02DC,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateUpdateSkill = 0x02DD,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_UpdateSkill = 0x02DE,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateUpdateSkillLevel = 0x02DF,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_UpdateSkillLevel = 0x02E0,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateUpdateSkillAC = 0x02E1,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_UpdateSkillAC = 0x02E2,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateUpdateAttribute = 0x02E3,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_UpdateAttribute = 0x02E4,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateUpdateAttributeLevel = 0x02E5,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_UpdateAttributeLevel = 0x02E6,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateUpdateAttribute2nd = 0x02E7,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_UpdateAttribute2nd = 0x02E8,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_PrivateUpdateAttribute2ndLevel = 0x02E9,

        /// <summary>
        /// TODO
        /// </summary>
        Qualities_UpdateAttribute2ndLevel = 0x02EA,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_TransientString = 0x02EB,

        /// <summary>
        /// TODO
        /// </summary>
        Character_FinishBarber = 0x0311,

        /// <summary>
        /// TODO
        /// </summary>
        Magic_PurgeBadEnchantments = 0x0312,

        /// <summary>
        /// TODO
        /// </summary>
        Social_SendClientContractTrackerTable = 0x0314,

        /// <summary>
        /// TODO
        /// </summary>
        Social_SendClientContractTracker = 0x0315,

        /// <summary>
        /// TODO
        /// </summary>
        Social_AbandonContract = 0x0316,

        /// <summary>
        /// TODO
        /// </summary>
        Admin_Environs = 0xEA60,

        /// <summary>
        /// TODO
        /// </summary>
        Movement_PositionAndMovementEvent = 0xF619,

        /// <summary>
        /// TODO
        /// </summary>
        Movement_Jump = 0xF61B,

        /// <summary>
        /// TODO
        /// </summary>
        Movement_MoveToState = 0xF61C,

        /// <summary>
        /// TODO
        /// </summary>
        Movement_DoMovementCommand = 0xF61E,

        /// <summary>
        /// TODO
        /// </summary>
        Item_ObjDescEvent = 0xF625,

        /// <summary>
        /// TODO
        /// </summary>
        Character_SetPlayerVisualDesc = 0xF630,

        /// <summary>
        /// TODO
        /// </summary>
        Character_CharGenVerificationResponse = 0xF643,

        /// <summary>
        /// TODO
        /// </summary>
        Movement_TurnToEvent = 0xF649,

        /// <summary>
        /// TODO
        /// </summary>
        Login_AwaitingSubscriptionExpiration = 0xF651,

        /// <summary>
        /// TODO
        /// </summary>
        Login_LogOffCharacter = 0xF653,

        /// <summary>
        /// TODO
        /// </summary>
        Login_ExecuteLogOff = 0xF653,

        /// <summary>
        /// TODO
        /// </summary>
        Character_CharacterDelete = 0xF655,

        /// <summary>
        /// TODO
        /// </summary>
        Character_SendCharGenResult = 0xF656,

        /// <summary>
        /// TODO
        /// </summary>
        Login_SendEnterWorld = 0xF657,

        /// <summary>
        /// TODO
        /// </summary>
        Login_LoginCharacterSet = 0xF658,

        /// <summary>
        /// TODO
        /// </summary>
        Character_CharacterError = 0xF659,

        /// <summary>
        /// TODO
        /// </summary>
        Movement_StopMovementCommand = 0xF661,

        /// <summary>
        /// TODO
        /// </summary>
        Object_SendForceObjdesc = 0xF6EA,

        /// <summary>
        /// TODO
        /// </summary>
        Item_CreateObject = 0xF745,

        /// <summary>
        /// TODO
        /// </summary>
        Login_CreatePlayer = 0xF746,

        /// <summary>
        /// TODO
        /// </summary>
        Item_DeleteObject = 0xF747,

        /// <summary>
        /// TODO
        /// </summary>
        Movement_PositionEvent = 0xF748,

        /// <summary>
        /// TODO
        /// </summary>
        Item_ParentEvent = 0xF749,

        /// <summary>
        /// TODO
        /// </summary>
        Inventory_PickupEvent = 0xF74A,

        /// <summary>
        /// TODO
        /// </summary>
        Item_SetState = 0xF74B,

        /// <summary>
        /// TODO
        /// </summary>
        Movement_SetObjectMovement = 0xF74C,

        /// <summary>
        /// TODO
        /// </summary>
        Movement_VectorUpdate = 0xF74E,

        /// <summary>
        /// TODO
        /// </summary>
        Effects_SoundEvent = 0xF750,

        /// <summary>
        /// TODO
        /// </summary>
        Effects_PlayerTeleport = 0xF751,

        /// <summary>
        /// TODO
        /// </summary>
        Movement_AutonomyLevel = 0xF752,

        /// <summary>
        /// TODO
        /// </summary>
        Movement_AutonomousPosition = 0xF753,

        /// <summary>
        /// TODO
        /// </summary>
        Effects_PlayScriptID = 0xF754,

        /// <summary>
        /// TODO
        /// </summary>
        Effects_PlayScriptType = 0xF755,

        /// <summary>
        /// TODO
        /// </summary>
        Network_WOrderHdr = 0xF7B0,

        /// <summary>
        /// TODO
        /// </summary>
        Network_OrderHdr = 0xF7B1,

        /// <summary>
        /// TODO
        /// </summary>
        Login_AccountBanned = 0xF7C1,

        /// <summary>
        /// TODO
        /// </summary>
        Login_SendEnterWorldRequest = 0xF7C8,

        /// <summary>
        /// TODO
        /// </summary>
        Movement_Jump_NonAutonomous = 0xF7C9,

        /// <summary>
        /// TODO
        /// </summary>
        Admin_ReceiveAccountData = 0xF7CA,

        /// <summary>
        /// TODO
        /// </summary>
        Admin_ReceivePlayerData = 0xF7CB,

        /// <summary>
        /// TODO
        /// </summary>
        Admin_SendAdminGetServerVersion = 0xF7CC,

        /// <summary>
        /// TODO
        /// </summary>
        Social_SendFriendsCommand = 0xF7CD,

        /// <summary>
        /// TODO
        /// </summary>
        Admin_SendAdminRestoreCharacter = 0xF7D9,

        /// <summary>
        /// TODO
        /// </summary>
        Item_UpdateObject = 0xF7DB,

        /// <summary>
        /// TODO
        /// </summary>
        Login_AccountBooted = 0xF7DC,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_TurbineChat = 0xF7DE,

        /// <summary>
        /// TODO
        /// </summary>
        Login_EnterGame_ServerReady = 0xF7DF,

        /// <summary>
        /// TODO
        /// </summary>
        Communication_TextboxString = 0xF7E0,

        /// <summary>
        /// TODO
        /// </summary>
        Login_WorldInfo = 0xF7E1,

        /// <summary>
        /// TODO
        /// </summary>
        DDD_DataMessage = 0xF7E2,

        /// <summary>
        /// TODO
        /// </summary>
        DDD_RequestDataMessage = 0xF7E3,

        /// <summary>
        /// TODO
        /// </summary>
        DDD_ErrorMessage = 0xF7E4,

        /// <summary>
        /// TODO
        /// </summary>
        DDD_InterrogationMessage = 0xF7E5,

        /// <summary>
        /// TODO
        /// </summary>
        DDD_InterrogationResponseMessage = 0xF7E6,

        /// <summary>
        /// TODO
        /// </summary>
        DDD_BeginDDDMessage = 0xF7E7,

        /// <summary>
        /// TODO
        /// </summary>
        DDD_OnEndDDD = 0xF7EA,

        /// <summary>
        /// TODO
        /// </summary>
        DDD_EndDDDMessage = 0xF7EB,

    }

    /// <summary>
    /// Set of predefined status messages, some of which take additional data as input
    /// </summary>
    public enum StatusMessage : uint {
        /// <summary>
        /// You failed to go to non-combat mode.
        /// </summary>
        u_0x17 = 0x17,

        /// <summary>
        /// You&#39;re too busy!
        /// </summary>
        u_0x1D = 0x1D,

        /// <summary>
        ///  is too busy to accept gifts right now.\n
        /// </summary>
        u_0x1E = 0x1E,

        /// <summary>
        /// You must control both objects!
        /// </summary>
        u_0x20 = 0x20,

        /// <summary>
        /// Unable to move to object!
        /// </summary>
        u_0x23 = 0x23,

        /// <summary>
        /// You can&#39;t jump while in the air
        /// </summary>
        u_0x24 = 0x24,

        /// <summary>
        /// That is not a valid command.
        /// </summary>
        u_0x26 = 0x26,

        /// <summary>
        /// The item is under someone else&#39;s control!
        /// </summary>
        u_0x28 = 0x28,

        /// <summary>
        /// You cannot pick that up!
        /// </summary>
        u_0x29 = 0x29,

        /// <summary>
        /// You are too encumbered to carry that!
        /// </summary>
        u_0x2A = 0x2A,

        /// <summary>
        ///  cannot carry anymore.\n
        /// </summary>
        u_0x2B = 0x2B,

        /// <summary>
        /// Action cancelled!
        /// </summary>
        u_0x36 = 0x36,

        /// <summary>
        /// Unable to move to object!
        /// </summary>
        Unable_to_move_to_object_1 = 0x37,

        /// <summary>
        /// Unable to move to object!
        /// </summary>
        Unable_to_move_to_object_2 = 0x38,

        /// <summary>
        /// Unable to move to object!
        /// </summary>
        Unable_to_move_to_object_3 = 0x39,

        /// <summary>
        /// You can&#39;t do that... you&#39;re dead!
        /// </summary>
        u_0x3A = 0x3A,

        /// <summary>
        /// You charged too far!
        /// </summary>
        u_0x3D = 0x3D,

        /// <summary>
        /// You are too tired to do that!
        /// </summary>
        u_0x3E = 0x3E,

        /// <summary>
        /// The container is closed!
        /// </summary>
        u_0x3EE = 0x3EE,

        /// <summary>
        ///  is not accepting gifts right now.\n
        /// </summary>
        u_0x3EF = 0x3EF,

        /// <summary>
        /// You failed to go to non-combat mode.
        /// </summary>
        You_failed_to_go_to_noncombat_mode_2 = 0x3F1,

        /// <summary>
        /// You are too fatigued to attack!
        /// </summary>
        u_0x3F7 = 0x3F7,

        /// <summary>
        /// You are out of ammunition!
        /// </summary>
        u_0x3F8 = 0x3F8,

        /// <summary>
        /// Your missile attack misfired!
        /// </summary>
        u_0x3F9 = 0x3F9,

        /// <summary>
        /// You&#39;ve attempted an impossible spell path!
        /// </summary>
        u_0x3FA = 0x3FA,

        /// <summary>
        /// You don&#39;t know that spell!
        /// </summary>
        u_0x3FE = 0x3FE,

        /// <summary>
        /// Incorrect target type
        /// </summary>
        u_0x3FF = 0x3FF,

        /// <summary>
        /// You don&#39;t have all the components for this spell.
        /// </summary>
        u_0x400 = 0x400,

        /// <summary>
        /// You don&#39;t have enough Mana to cast this spell.
        /// </summary>
        u_0x401 = 0x401,

        /// <summary>
        /// Your spell fizzled.\n
        /// </summary>
        u_0x402 = 0x402,

        /// <summary>
        /// Your spell&#39;s target is missing!
        /// </summary>
        u_0x403 = 0x403,

        /// <summary>
        /// Your projectile spell mislaunched!
        /// </summary>
        u_0x404 = 0x404,

        /// <summary>
        /// Your spell cannot be cast outside
        /// </summary>
        u_0x407 = 0x407,

        /// <summary>
        /// Your spell cannot be cast inside
        /// </summary>
        u_0x408 = 0x408,

        /// <summary>
        /// You are unprepared to cast a spell
        /// </summary>
        u_0x40A = 0x40A,

        /// <summary>
        /// You&#39;ve already sworn your Allegiance
        /// </summary>
        u_0x40B = 0x40B,

        /// <summary>
        /// You don&#39;t have enough experience available to swear Allegiance
        /// </summary>
        u_0x40C = 0x40C,

        /// <summary>
        /// %s is already one of your followers
        /// </summary>
        u_0x413 = 0x413,

        /// <summary>
        /// You are not in an allegiance!
        /// </summary>
        u_0x414 = 0x414,

        /// <summary>
        /// %s cannot have any more Vassals
        /// </summary>
        u_0x416 = 0x416,

        /// <summary>
        /// You must be the leader of a Fellowship
        /// </summary>
        u_0x41D = 0x41D,

        /// <summary>
        /// Your Fellowship is full
        /// </summary>
        u_0x41E = 0x41E,

        /// <summary>
        /// That Fellowship name is not permitted
        /// </summary>
        u_0x41F = 0x41F,

        /// <summary>
        /// That channel doesn&#39;t exist.
        /// </summary>
        u_0x422 = 0x422,

        /// <summary>
        /// You can&#39;t use that channel.
        /// </summary>
        u_0x423 = 0x423,

        /// <summary>
        /// You&#39;re already on that channel.
        /// </summary>
        u_0x424 = 0x424,

        /// <summary>
        /// You&#39;re not currently on that channel.
        /// </summary>
        u_0x425 = 0x425,

        /// <summary>
        /// You cannot merge different stacks!
        /// </summary>
        u_0x427 = 0x427,

        /// <summary>
        /// You cannot merge enchanted items!
        /// </summary>
        u_0x428 = 0x428,

        /// <summary>
        /// You must control at least one stack!
        /// </summary>
        u_0x429 = 0x429,

        /// <summary>
        /// Your craft attempt fails.
        /// </summary>
        u_0x432 = 0x432,

        /// <summary>
        /// Your craft attempt fails.
        /// </summary>
        Your_craft_attempt_fails_2 = 0x433,

        /// <summary>
        /// Given that number of items, you cannot craft anything.
        /// </summary>
        u_0x434 = 0x434,

        /// <summary>
        /// Your craft attempt fails.
        /// </summary>
        Your_craft_attempt_fails_3 = 0x435,

        /// <summary>
        /// Either you or one of the items involved does not pass the requirements for this craft interaction.
        /// </summary>
        u_0x437 = 0x437,

        /// <summary>
        /// You do not have all the neccessary items.
        /// </summary>
        u_0x438 = 0x438,

        /// <summary>
        /// Not all the items are avaliable.
        /// </summary>
        u_0x439 = 0x439,

        /// <summary>
        /// You must be at rest in peace mode to do trade skills.
        /// </summary>
        u_0x43A = 0x43A,

        /// <summary>
        /// You are not trained in that trade skill.
        /// </summary>
        u_0x43B = 0x43B,

        /// <summary>
        /// Your hands must be free.
        /// </summary>
        u_0x43C = 0x43C,

        /// <summary>
        /// You cannot link to that portal!\n
        /// </summary>
        u_0x43D = 0x43D,

        /// <summary>
        /// You have solved this quest too recently!\n
        /// </summary>
        u_0x43E = 0x43E,

        /// <summary>
        /// You have solved this quest too many times!\n
        /// </summary>
        u_0x43F = 0x43F,

        /// <summary>
        /// This item requires you to complete a specific quest before you can pick it up!\n
        /// </summary>
        u_0x445 = 0x445,

        /// <summary>
        /// Player killers may not interact with that portal!\n
        /// </summary>
        u_0x45C = 0x45C,

        /// <summary>
        /// Non-player killers may not interact with that portal!\n
        /// </summary>
        u_0x45D = 0x45D,

        /// <summary>
        /// You do not own a house!
        /// </summary>
        u_0x45E = 0x45E,

        /// <summary>
        /// You do not own a house!
        /// </summary>
        You_do_not_own_a_house_2 = 0x45F,

        /// <summary>
        /// You must purchase Asheron&#39;s Call: Dark Majesty to interact with that portal.\n
        /// </summary>
        u_0x466 = 0x466,

        /// <summary>
        /// You have used all the hooks you are allowed to use for this house.\n
        /// </summary>
        u_0x469 = 0x469,

        /// <summary>
        ///  doesn&#39;t know what to do with that.\n
        /// </summary>
        u_0x46A = 0x46A,

        /// <summary>
        /// You must complete a quest to interact with that portal.\n
        /// </summary>
        u_0x474 = 0x474,

        /// <summary>
        /// You must own a house to use this command.
        /// </summary>
        u_0x47F = 0x47F,

        /// <summary>
        /// You can&#39;t jump from this position
        /// </summary>
        u_0x48 = 0x48,

        /// <summary>
        /// Your monarch does not own a mansion or a villa!
        /// </summary>
        u_0x480 = 0x480,

        /// <summary>
        /// Your monarch does not own a mansion or a villa!
        /// </summary>
        Your_monarch_does_not_own_a_mansion_or_a_villa_2 = 0x481,

        /// <summary>
        /// Your monarch has closed the mansion to the Allegiance.
        /// </summary>
        u_0x482 = 0x482,

        /// <summary>
        /// You must be above level %s to purchase this dwelling.\n
        /// </summary>
        u_0x488 = 0x488,

        /// <summary>
        /// You must be at or below level %s to purchase this dwelling.\n
        /// </summary>
        u_0x489 = 0x489,

        /// <summary>
        /// You must be a monarch to purchase this dwelling.\n
        /// </summary>
        u_0x48A = 0x48A,

        /// <summary>
        /// You must be above allegiance rank %s to purchase this dwelling.\n
        /// </summary>
        u_0x48B = 0x48B,

        /// <summary>
        /// You must be at or below allegiance rank %s to purchase this dwelling.\n
        /// </summary>
        u_0x48C = 0x48C,

        /// <summary>
        /// Your offer of Allegiance has been ignored.
        /// </summary>
        u_0x48E = 0x48E,

        /// <summary>
        /// You are already involved in something!
        /// </summary>
        u_0x48F = 0x48F,

        /// <summary>
        /// You&#39;re too loaded down to jump
        /// </summary>
        u_0x49 = 0x49,

        /// <summary>
        /// You must be a monarch to use this command.
        /// </summary>
        u_0x490 = 0x490,

        /// <summary>
        /// You must specify a character to boot.
        /// </summary>
        u_0x491 = 0x491,

        /// <summary>
        /// You can&#39;t boot yourself!
        /// </summary>
        u_0x492 = 0x492,

        /// <summary>
        /// That character does not exist.
        /// </summary>
        u_0x493 = 0x493,

        /// <summary>
        /// That person is not a member of your Allegiance!
        /// </summary>
        u_0x494 = 0x494,

        /// <summary>
        /// No patron from which to break!
        /// </summary>
        u_0x495 = 0x495,

        /// <summary>
        /// Your Allegiance has been dissolved!\n
        /// </summary>
        u_0x496 = 0x496,

        /// <summary>
        /// Your patron&#39;s Allegiance to you has been broken!\n
        /// </summary>
        u_0x497 = 0x497,

        /// <summary>
        /// You have moved too far!
        /// </summary>
        u_0x498 = 0x498,

        /// <summary>
        /// That is not a valid destination!
        /// </summary>
        u_0x499 = 0x499,

        /// <summary>
        /// You must purchase Asheron&#39;s Call -- Dark Majesty to use this function.
        /// </summary>
        u_0x49A = 0x49A,

        /// <summary>
        /// You fail to link with the lifestone!\n
        /// </summary>
        u_0x49B = 0x49B,

        /// <summary>
        /// You wandered too far to link with the lifestone!\n
        /// </summary>
        u_0x49C = 0x49C,

        /// <summary>
        /// You successfully link with the lifestone!\n
        /// </summary>
        u_0x49D = 0x49D,

        /// <summary>
        /// You must have linked with a lifestone in order to recall to it!\n
        /// </summary>
        u_0x49E = 0x49E,

        /// <summary>
        /// You fail to recall to the lifestone!\n
        /// </summary>
        u_0x49F = 0x49F,

        /// <summary>
        /// Ack! You killed yourself!\n
        /// </summary>
        u_0x4A = 0x4A,

        /// <summary>
        /// You fail to link with the portal!\n
        /// </summary>
        u_0x4A0 = 0x4A0,

        /// <summary>
        /// You successfully link with the portal!\n
        /// </summary>
        u_0x4A1 = 0x4A1,

        /// <summary>
        /// You fail to recall to the portal!\n
        /// </summary>
        u_0x4A2 = 0x4A2,

        /// <summary>
        /// You must have linked with a portal in order to recall to it!\n
        /// </summary>
        u_0x4A3 = 0x4A3,

        /// <summary>
        /// You fail to summon the portal!\n
        /// </summary>
        u_0x4A4 = 0x4A4,

        /// <summary>
        /// You must have linked with a portal in order to summon it!\n
        /// </summary>
        u_0x4A5 = 0x4A5,

        /// <summary>
        /// You fail to teleport!\n
        /// </summary>
        u_0x4A6 = 0x4A6,

        /// <summary>
        /// You have been teleported too recently!\n
        /// </summary>
        u_0x4A7 = 0x4A7,

        /// <summary>
        /// You must be an Advocate to interact with that portal.\n
        /// </summary>
        u_0x4A8 = 0x4A8,

        /// <summary>
        /// Players may not interact with that portal.\n
        /// </summary>
        u_0x4AA = 0x4AA,

        /// <summary>
        /// You are not powerful enough to interact with that portal!\n
        /// </summary>
        u_0x4AB = 0x4AB,

        /// <summary>
        /// You are too powerful to interact with that portal!\n
        /// </summary>
        u_0x4AC = 0x4AC,

        /// <summary>
        /// You cannot recall to that portal!\n
        /// </summary>
        u_0x4AD = 0x4AD,

        /// <summary>
        /// You cannot summon that portal!\n
        /// </summary>
        u_0x4AE = 0x4AE,

        /// <summary>
        /// The lock is already unlocked.
        /// </summary>
        u_0x4AF = 0x4AF,

        /// <summary>
        /// You can&#39;t lock or unlock that!
        /// </summary>
        u_0x4B0 = 0x4B0,

        /// <summary>
        /// You can&#39;t lock or unlock what is open!
        /// </summary>
        u_0x4B1 = 0x4B1,

        /// <summary>
        /// The key doesn&#39;t fit this lock.\n
        /// </summary>
        u_0x4B2 = 0x4B2,

        /// <summary>
        /// The lock has been used too recently.
        /// </summary>
        u_0x4B3 = 0x4B3,

        /// <summary>
        /// You aren&#39;t trained in lockpicking!
        /// </summary>
        u_0x4B4 = 0x4B4,

        /// <summary>
        /// You must specify a character to query.
        /// </summary>
        u_0x4B5 = 0x4B5,

        /// <summary>
        /// Please use the allegiance panel to view your own information.
        /// </summary>
        u_0x4B6 = 0x4B6,

        /// <summary>
        /// You have used that command too recently.
        /// </summary>
        u_0x4B7 = 0x4B7,

        /// <summary>
        /// SendNotice_AbuseReportResponse
        /// </summary>
        u_0x4B8 = 0x4B8,

        /// <summary>
        /// SendNotice_AbuseReportResponse
        /// </summary>
        SendNotice_AbuseReportResponse_2 = 0x4B9,

        /// <summary>
        /// SendNotice_AbuseReportResponse
        /// </summary>
        SendNotice_AbuseReportResponse_3 = 0x4BA,

        /// <summary>
        /// You do not own that salvage tool!\n
        /// </summary>
        u_0x4BD = 0x4BD,

        /// <summary>
        /// You do not own that item!\n
        /// </summary>
        u_0x4BE = 0x4BE,

        /// <summary>
        /// The %s was not suitable for salvaging.
        /// </summary>
        u_0x4BF = 0x4BF,

        /// <summary>
        /// The %s contains the wrong material.
        /// </summary>
        u_0x4C0 = 0x4C0,

        /// <summary>
        /// The material cannot be created.\n
        /// </summary>
        u_0x4C1 = 0x4C1,

        /// <summary>
        /// The list of items you are attempting to salvage is invalid.\n
        /// </summary>
        u_0x4C2 = 0x4C2,

        /// <summary>
        /// You cannot salvage items that you are trading!\n
        /// </summary>
        u_0x4C3 = 0x4C3,

        /// <summary>
        /// You must be a guest in this house to interact with that portal.\n
        /// </summary>
        u_0x4C4 = 0x4C4,

        /// <summary>
        /// Your Allegiance Rank is too low to use that item&#39;s magic.
        /// </summary>
        u_0x4C5 = 0x4C5,

        /// <summary>
        /// You must be %s to use that item&#39;s magic.
        /// </summary>
        u_0x4C6 = 0x4C6,

        /// <summary>
        /// Your Arcane Lore skill is too low to use that item&#39;s magic.
        /// </summary>
        u_0x4C7 = 0x4C7,

        /// <summary>
        /// That item doesn&#39;t have enough Mana.
        /// </summary>
        u_0x4C8 = 0x4C8,

        /// <summary>
        /// Your %s is too low to use that item&#39;s magic.
        /// </summary>
        u_0x4C9 = 0x4C9,

        /// <summary>
        /// Only %s may use that item&#39;s magic.
        /// </summary>
        u_0x4CA = 0x4CA,

        /// <summary>
        /// You must have %s specialized to use that item&#39;s magic.
        /// </summary>
        u_0x4CB = 0x4CB,

        /// <summary>
        /// You have been involved in a player killer battle too recently to do that!\n
        /// </summary>
        u_0x4CC = 0x4CC,

        /// <summary>
        /// %s is too busy to accept gifts right now.\n
        /// </summary>
        s_is_too_busy_to_accept_gifts_right_nown = 0x4CE,

        /// <summary>
        ///  cannot accept stacked objects. Try giving one at a time.\n
        /// </summary>
        u_0x4CF = 0x4CF,

        /// <summary>
        /// Invalid PK status!
        /// </summary>
        u_0x4D = 0x4D,

        /// <summary>
        /// You have failed to alter your skill.\n
        /// </summary>
        u_0x4D0 = 0x4D0,

        /// <summary>
        /// Your %s skill must be trained, not untrained or specialized, in order to be altered in this way!\n
        /// </summary>
        u_0x4D1 = 0x4D1,

        /// <summary>
        /// You do not have enough skill credits to specialize your %s skill.\n
        /// </summary>
        u_0x4D2 = 0x4D2,

        /// <summary>
        /// You have too many available experience points to be able to absorb the experience points from your %s skill. Please spend some of your experience points and try again.\n
        /// </summary>
        u_0x4D3 = 0x4D3,

        /// <summary>
        /// Your %s skill is already untrained!\n
        /// </summary>
        u_0x4D4 = 0x4D4,

        /// <summary>
        /// You are currently wielding items which require a certain level of %s.  Your %s skill cannot be lowered while you are wielding these items.  Please remove these items and try again.\n
        /// </summary>
        u_0x4D5 = 0x4D5,

        /// <summary>
        /// You have succeeded in specializing your %s skill!\n
        /// </summary>
        u_0x4D6 = 0x4D6,

        /// <summary>
        /// You have succeeded in lowering your %s skill from specialized to trained!\n
        /// </summary>
        u_0x4D7 = 0x4D7,

        /// <summary>
        /// You have succeeded in untraining your %s skill!\n
        /// </summary>
        u_0x4D8 = 0x4D8,

        /// <summary>
        /// Although you cannot untrain your %s skill, you have succeeded in recovering all the experience you had invested in it.\n
        /// </summary>
        u_0x4D9 = 0x4D9,

        /// <summary>
        /// You have too many credits invested in specialized skills already! Before you can specialize your %s skill, you will need to unspecialize some other skill.\n
        /// </summary>
        u_0x4DA = 0x4DA,

        /// <summary>
        /// You have failed to alter your attributes.\n
        /// </summary>
        u_0x4DD = 0x4DD,

        /// <summary>
        /// \n
        /// </summary>
        blank_1 = 0x4DE,

        /// <summary>
        /// \n
        /// </summary>
        blank_2 = 0x4DF,

        /// <summary>
        /// You fail to affect %s because you cannot affect anyone!\n
        /// </summary>
        u_0x4E = 0x4E,

        /// <summary>
        /// You are currently wielding items which require a certain level of skill. Your attributes cannot be transferred while you are wielding these items. Please remove these items and try again.\n
        /// </summary>
        u_0x4E0 = 0x4E0,

        /// <summary>
        /// You have succeeded in transferring your attributes!\n
        /// </summary>
        u_0x4E1 = 0x4E1,

        /// <summary>
        /// This hook is a duplicated housing object. You may not add items to a duplicated housing object. Please empty the hook and allow it to reset.\n
        /// </summary>
        u_0x4E2 = 0x4E2,

        /// <summary>
        /// That item is of the wrong type to be placed on this hook.\n
        /// </summary>
        u_0x4E3 = 0x4E3,

        /// <summary>
        /// This chest is a duplicated housing object. You may not add items to a duplicated housing object. Please empty everything -- including backpacks -- out of the chest and allow the chest to reset.\n
        /// </summary>
        u_0x4E4 = 0x4E4,

        /// <summary>
        /// This hook was a duplicated housing object. Since it is now empty, it will be deleted momentarily. Once it is gone, it is safe to use the other, non-duplicated hook that is here.\n
        /// </summary>
        u_0x4E5 = 0x4E5,

        /// <summary>
        /// This chest was a duplicated housing object. Since it is now empty, it will be deleted momentarily. Once it is gone, it is safe to use the other, non-duplicated chest that is here.\n
        /// </summary>
        u_0x4E6 = 0x4E6,

        /// <summary>
        /// You cannot swear allegiance to anyone because you own a monarch-only house. Please abandon your house and try again.\n
        /// </summary>
        u_0x4E7 = 0x4E7,

        /// <summary>
        /// The %s cannot be used while on a hook and only the owner may open the hook.\n
        /// </summary>
        u_0x4E8 = 0x4E8,

        /// <summary>
        /// The %s cannot be used while on a hook, use the &#39;@house hooks on&#39; command to make the hook openable.\n
        /// </summary>
        u_0x4E9 = 0x4E9,

        /// <summary>
        /// The %s can only be used while on a hook.\n
        /// </summary>
        u_0x4EA = 0x4EA,

        /// <summary>
        /// You can&#39;t do that while in the air!
        /// </summary>
        u_0x4EB = 0x4EB,

        /// <summary>
        /// You cannot modify your player killer status while you are recovering from a PK death.\n
        /// </summary>
        u_0x4EC = 0x4EC,

        /// <summary>
        /// Advocates may not change their player killer status!\n
        /// </summary>
        u_0x4ED = 0x4ED,

        /// <summary>
        /// Your level is too low to change your player killer status with this object.\n
        /// </summary>
        u_0x4EE = 0x4EE,

        /// <summary>
        /// Your level is too high to change your player killer status with this object.\n
        /// </summary>
        u_0x4EF = 0x4EF,

        /// <summary>
        /// You fail to affect %s because $s cannot be harmed!\n
        /// </summary>
        u_0x4F = 0x4F,

        /// <summary>
        /// You feel a harsh dissonance, and you sense that an act of killing you have committed recently is interfering with the conversion.\n
        /// </summary>
        u_0x4F0 = 0x4F0,

        /// <summary>
        /// Bael&#39;Zharon&#39;s power flows through you again. You are once more a player killer.\n
        /// </summary>
        u_0x4F1 = 0x4F1,

        /// <summary>
        /// Bael&#39;Zharon has granted you respite after your moment of weakness. You are temporarily no longer a player killer.\n
        /// </summary>
        u_0x4F2 = 0x4F2,

        /// <summary>
        /// Lite Player Killers may not interact with that portal!\n
        /// </summary>
        u_0x4F3 = 0x4F3,

        /// <summary>
        /// %s fails to affect you because $s cannot affect anyone!\n
        /// </summary>
        u_0x4F4 = 0x4F4,

        /// <summary>
        /// %s fails to affect you because you cannot be harmed!\n
        /// </summary>
        u_0x4F5 = 0x4F5,

        /// <summary>
        /// %s fails to affect you because %s is not a player killer!\n
        /// </summary>
        u_0x4F6 = 0x4F6,

        /// <summary>
        ///  fails to affect you because you are not a player killer!\n
        /// </summary>
        u_0x4F7 = 0x4F7,

        /// <summary>
        ///  fails to affect you because you are not the same sort of player killer as 
        /// </summary>
        u_0x4F8 = 0x4F8,

        /// <summary>
        ///  fails to affect you across a house boundary!\n
        /// </summary>
        u_0x4F9 = 0x4F9,

        /// <summary>
        ///  is an invalid target.\n
        /// </summary>
        u_0x4FA = 0x4FA,

        /// <summary>
        /// You are an invalid target for the spell of %s.\n
        /// </summary>
        u_0x4FB = 0x4FB,

        /// <summary>
        /// You aren&#39;t trained in healing!
        /// </summary>
        u_0x4FC = 0x4FC,

        /// <summary>
        /// You don&#39;t own that healing kit!
        /// </summary>
        u_0x4FD = 0x4FD,

        /// <summary>
        /// You can&#39;t heal that!
        /// </summary>
        u_0x4FE = 0x4FE,

        /// <summary>
        ///  is already at full health!
        /// </summary>
        u_0x4FF = 0x4FF,

        /// <summary>
        /// You fail to affect %s because beneficial spells do not affect %s!\n
        /// </summary>
        u_0x50 = 0x50,

        /// <summary>
        /// You aren&#39;t ready to heal!
        /// </summary>
        u_0x500 = 0x500,

        /// <summary>
        /// You can only use Healing Kits on player characters.
        /// </summary>
        u_0x501 = 0x501,

        /// <summary>
        /// The Lifestone&#39;s magic protects you from the attack!\n
        /// </summary>
        u_0x502 = 0x502,

        /// <summary>
        /// The portal&#39;s residual energy protects you from the attack!\n
        /// </summary>
        u_0x503 = 0x503,

        /// <summary>
        /// You are enveloped in a feeling of warmth as you are brought back into the protection of the Light. You are once again a Non-Player Killer.\n
        /// </summary>
        u_0x504 = 0x504,

        /// <summary>
        /// You&#39;re too close to your sanctuary!
        /// </summary>
        u_0x505 = 0x505,

        /// <summary>
        /// You can&#39;t do that -- you&#39;re trading!
        /// </summary>
        u_0x506 = 0x506,

        /// <summary>
        /// Only Non-Player Killers may enter PK Lite. Please see @help pklite for more details about this command.\n
        /// </summary>
        u_0x507 = 0x507,

        /// <summary>
        /// A cold wind touches your heart. You are now a Player Killer Lite.\n
        /// </summary>
        u_0x508 = 0x508,

        /// <summary>
        ///  has no appropriate targets equipped for this spell.\n
        /// </summary>
        u_0x509 = 0x509,

        /// <summary>
        /// You have no appropriate targets equipped for %s&#39;s spell.\n
        /// </summary>
        u_0x50A = 0x50A,

        /// <summary>
        ///  is now an open fellowship; anyone may recruit new members.\n
        /// </summary>
        u_0x50B = 0x50B,

        /// <summary>
        ///  is now a closed fellowship.\n
        /// </summary>
        u_0x50C = 0x50C,

        /// <summary>
        ///  is now the leader of this fellowship.\n
        /// </summary>
        u_0x50D = 0x50D,

        /// <summary>
        /// You have passed leadership of the fellowship to %s\n
        /// </summary>
        u_0x50E = 0x50E,

        /// <summary>
        /// You do not belong to a Fellowship.
        /// </summary>
        u_0x50F = 0x50F,

        /// <summary>
        /// You fail to affect %s because you are not a player killer!\n
        /// </summary>
        u_0x51 = 0x51,

        /// <summary>
        /// You may not hook any more %s on your house.  You already have the maximum number of %s hooked or you are not permitted to hook any on your type of house.\n
        /// </summary>
        u_0x510 = 0x510,

        /// <summary>
        /// You are now using the maximum number of hooks.  You cannot use another hook until you take an item off one of your hooks.\n
        /// </summary>
        u_0x512 = 0x512,

        /// <summary>
        /// You are no longer using the maximum number of hooks.  You may again add items to your hooks.\n
        /// </summary>
        u_0x513 = 0x513,

        /// <summary>
        /// You now have the maximum number of %s hooked.  You cannot hook any additional %s until you remove one or more from your house.\n
        /// </summary>
        u_0x514 = 0x514,

        /// <summary>
        /// You no longer have the maximum number of %s hooked.  You may hook additional %s.\n
        /// </summary>
        u_0x515 = 0x515,

        /// <summary>
        /// You are not permitted to use that hook.\n
        /// </summary>
        u_0x516 = 0x516,

        /// <summary>
        ///  is not close enough to your level.\n
        /// </summary>
        u_0x517 = 0x517,

        /// <summary>
        /// This fellowship is locked; %s cannot be recruited into the fellowship.\n
        /// </summary>
        u_0x518 = 0x518,

        /// <summary>
        /// The fellowship is locked, you were not added to the fellowship.\n
        /// </summary>
        u_0x519 = 0x519,

        /// <summary>
        /// Only the original owner may use that item&#39;s magic.
        /// </summary>
        u_0x51A = 0x51A,

        /// <summary>
        /// You have entered the %s channel.\n
        /// </summary>
        u_0x51B = 0x51B,

        /// <summary>
        /// You have left the %s channel.\n
        /// </summary>
        u_0x51C = 0x51C,

        /// <summary>
        ///  will not receive your message, please use urgent assistance to speak with an in-game representative\n
        /// </summary>
        u_0x51E = 0x51E,

        /// <summary>
        /// Message Blocked: %s
        /// </summary>
        u_0x51F = 0x51F,

        /// <summary>
        /// You fail to affect %s because %s is not a player killer!\n
        /// </summary>
        u_0x52 = 0x52,

        /// <summary>
        /// You cannot add anymore people to the list of players that you can hear.\n
        /// </summary>
        u_0x520 = 0x520,

        /// <summary>
        ///  has been added to the list of people you can hear.\n
        /// </summary>
        u_0x521 = 0x521,

        /// <summary>
        ///  has been removed from the list of people you can hear.\n
        /// </summary>
        u_0x522 = 0x522,

        /// <summary>
        /// You are now deaf to player&#39;s screams.\n
        /// </summary>
        u_0x523 = 0x523,

        /// <summary>
        /// You can hear all players once again.\n
        /// </summary>
        u_0x524 = 0x524,

        /// <summary>
        /// You fail to remove %s from your loud list.\n
        /// </summary>
        u_0x525 = 0x525,

        /// <summary>
        /// You chicken out.
        /// </summary>
        u_0x526 = 0x526,

        /// <summary>
        /// You cannot posssibly succeed.
        /// </summary>
        u_0x527 = 0x527,

        /// <summary>
        /// The fellowship is locked; you cannot open locked fellowships.\n
        /// </summary>
        u_0x528 = 0x528,

        /// <summary>
        /// Trade Complete!
        /// </summary>
        u_0x529 = 0x529,

        /// <summary>
        /// That is not a salvaging tool.
        /// </summary>
        u_0x52A = 0x52A,

        /// <summary>
        /// That person is not available now.
        /// </summary>
        u_0x52B = 0x52B,

        /// <summary>
        /// You are now snooping on %s.\n
        /// </summary>
        u_0x52C = 0x52C,

        /// <summary>
        /// You are no longer snooping on %s.\n
        /// </summary>
        u_0x52D = 0x52D,

        /// <summary>
        /// You fail to snoop on %s.\n
        /// </summary>
        u_0x52E = 0x52E,

        /// <summary>
        /// %s attempted to snoop on you.\n
        /// </summary>
        u_0x52F = 0x52F,

        /// <summary>
        /// You fail to affect %s because you are not the same sort of player killer as %s!\n
        /// </summary>
        u_0x53 = 0x53,

        /// <summary>
        /// %s is already being snooped on, only one person may snoop on another at a time.\n
        /// </summary>
        u_0x530 = 0x530,

        /// <summary>
        /// %s is in limbo and cannot receive your message.\n
        /// </summary>
        u_0x531 = 0x531,

        /// <summary>
        /// You must wait 30 days after purchasing a house before you may purchase another with any character on the same account. This applies to all housing except apartments.\n
        /// </summary>
        u_0x532 = 0x532,

        /// <summary>
        /// You have been booted from your allegiance chat room. Use &quot;@allegiance chat on&quot; to rejoin. (%s).\n
        /// </summary>
        u_0x533 = 0x533,

        /// <summary>
        /// %s has been booted from the allegiance chat room.\n
        /// </summary>
        u_0x534 = 0x534,

        /// <summary>
        /// You do not have the authority within your allegiance to do that.\n
        /// </summary>
        u_0x535 = 0x535,

        /// <summary>
        /// The account of %s is already banned from the allegiance.\n
        /// </summary>
        u_0x536 = 0x536,

        /// <summary>
        /// The account of %s is not banned from the allegiance.\n
        /// </summary>
        u_0x537 = 0x537,

        /// <summary>
        /// The account of %s was not unbanned from the allegiance.\n
        /// </summary>
        u_0x538 = 0x538,

        /// <summary>
        /// The account of %s has been banned from the allegiance.\n
        /// </summary>
        u_0x539 = 0x539,

        /// <summary>
        /// The account of %s is no longer banned from the allegiance.\n
        /// </summary>
        u_0x53A = 0x53A,

        /// <summary>
        /// Banned Characters: 
        /// </summary>
        u_0x53B = 0x53B,

        /// <summary>
        /// %s is banned from the allegiance!\n
        /// </summary>
        u_0x53E = 0x53E,

        /// <summary>
        /// You are banned from %s&#39;s allegiance!\n
        /// </summary>
        u_0x53F = 0x53F,

        /// <summary>
        /// You fail to affect %s because you are acting across a house boundary!\n
        /// </summary>
        u_0x54 = 0x54,

        /// <summary>
        /// You have the maximum number of accounts banned.!\n
        /// </summary>
        u_0x540 = 0x540,

        /// <summary>
        /// %s is now an allegiance officer.\n
        /// </summary>
        u_0x541 = 0x541,

        /// <summary>
        /// An unspecified error occurred while attempting to set %s as an allegiance officer.\n
        /// </summary>
        u_0x542 = 0x542,

        /// <summary>
        /// %s is no longer an allegiance officer.\n
        /// </summary>
        u_0x543 = 0x543,

        /// <summary>
        /// An unspecified error occurred while attempting to remove %s as an allegiance officer.\n
        /// </summary>
        u_0x544 = 0x544,

        /// <summary>
        /// You already have the maximum number of allegiance officers. You must remove some before you add any more.\n
        /// </summary>
        u_0x545 = 0x545,

        /// <summary>
        /// Your allegiance officers have been cleared.\n
        /// </summary>
        u_0x546 = 0x546,

        /// <summary>
        /// You must wait %s before communicating again!\n
        /// </summary>
        u_0x547 = 0x547,

        /// <summary>
        /// You cannot join any chat channels while gagged.\n
        /// </summary>
        u_0x548 = 0x548,

        /// <summary>
        /// Your allegiance officer status has been modified. You now hold the position of: %s.\n
        /// </summary>
        u_0x549 = 0x549,

        /// <summary>
        /// You are no longer an allegiance officer.\n
        /// </summary>
        u_0x54A = 0x54A,

        /// <summary>
        /// %s is already an allegiance officer of that level.\n
        /// </summary>
        u_0x54B = 0x54B,

        /// <summary>
        /// Your allegiance does not have a hometown.\n
        /// </summary>
        u_0x54C = 0x54C,

        /// <summary>
        /// The %s is currently in use.\n
        /// </summary>
        u_0x54D = 0x54D,

        /// <summary>
        /// The hook does not contain a usable item. You cannot open the hook because you do not own the house to which it belongs.\n
        /// </summary>
        u_0x54E = 0x54E,

        /// <summary>
        /// The hook does not contain a usable item. Use the &#39;@house hooks on&#39;command to make the hook openable.\n
        /// </summary>
        u_0x54F = 0x54F,

        /// <summary>
        /// Out of Range!
        /// </summary>
        u_0x550 = 0x550,

        /// <summary>
        /// You are not listening to the %s channel!\n
        /// </summary>
        u_0x551 = 0x551,

        /// <summary>
        /// You must purchase Asheron&#39;s Call -- Throne of Destiny to use this function.
        /// </summary>
        u_0x552 = 0x552,

        /// <summary>
        /// You must purchase Asheron&#39;s Call -- Throne of Destiny to use this item.
        /// </summary>
        u_0x553 = 0x553,

        /// <summary>
        /// You must purchase Asheron&#39;s Call -- Throne of Destiny to use this portal.
        /// </summary>
        u_0x554 = 0x554,

        /// <summary>
        /// You must purchase Asheron&#39;s Call -- Throne of Destiny to access this quest.
        /// </summary>
        u_0x555 = 0x555,

        /// <summary>
        /// You have failed to complete the augmentation.\n
        /// </summary>
        u_0x556 = 0x556,

        /// <summary>
        /// You have used this augmentation too many times already.\n
        /// </summary>
        u_0x557 = 0x557,

        /// <summary>
        /// You have used augmentations of this type too many times already.\n
        /// </summary>
        u_0x558 = 0x558,

        /// <summary>
        /// You do not have enough unspent experience available to purchase this augmentation.\n
        /// </summary>
        u_0x559 = 0x559,

        /// <summary>
        /// %s\n
        /// </summary>
        u_0x55A = 0x55A,

        /// <summary>
        /// Congratulations! You have succeeded in acquiring the %s augmentation.\n
        /// </summary>
        u_0x55B = 0x55B,

        /// <summary>
        /// Although your augmentation will not allow you to untrain your %s skill, you have succeeded in recovering all the experience you had invested in it.\n
        /// </summary>
        u_0x55C = 0x55C,

        /// <summary>
        /// You must exit the Training Academy before that command will be available to you.\n
        /// </summary>
        u_0x55D = 0x55D,

        /// <summary>
        /// {arbitrary string sent by server}
        /// </summary>
        u_0x55E = 0x55E,

        /// <summary>
        /// Only Player Killer characters may use this command!\n
        /// </summary>
        u_0x55F = 0x55F,

        /// <summary>
        /// Only Player Killer Lite characters may use this command!\n
        /// </summary>
        u_0x560 = 0x560,

        /// <summary>
        /// You may only have a maximum of 50 friends at once. If you wish to add more friends, you must first remove some.
        /// </summary>
        u_0x561 = 0x561,

        /// <summary>
        /// %s is already on your friends list!\n
        /// </summary>
        u_0x562 = 0x562,

        /// <summary>
        /// That character is not on your friends list!\n
        /// </summary>
        u_0x563 = 0x563,

        /// <summary>
        /// Only the character who owns the house may use this command.
        /// </summary>
        u_0x564 = 0x564,

        /// <summary>
        /// That allegiance name is invalid because it is empty. Please use the @allegiance name clear command to clear your allegiance name.\n
        /// </summary>
        u_0x565 = 0x565,

        /// <summary>
        /// That allegiance name is too long. Please choose another name.\n
        /// </summary>
        u_0x566 = 0x566,

        /// <summary>
        /// That allegiance name contains illegal characters. Please choose another name using only letters, spaces, - and &#39;.\n
        /// </summary>
        u_0x567 = 0x567,

        /// <summary>
        /// That allegiance name is not appropriate. Please choose another name.\n
        /// </summary>
        u_0x568 = 0x568,

        /// <summary>
        /// That allegiance name is already in use. Please choose another name.\n
        /// </summary>
        u_0x569 = 0x569,

        /// <summary>
        /// You may only change your allegiance name once every 24 hours. You may change your allegiance name again in %s.\n
        /// </summary>
        u_0x56A = 0x56A,

        /// <summary>
        /// Your allegiance name has been cleared.\n
        /// </summary>
        u_0x56B = 0x56B,

        /// <summary>
        /// That is already the name of your allegiance!\n
        /// </summary>
        u_0x56C = 0x56C,

        /// <summary>
        /// %s is the monarch and cannot be promoted or demoted.\n
        /// </summary>
        u_0x56D = 0x56D,

        /// <summary>
        /// That level of allegiance officer is now known as: %s.\n
        /// </summary>
        u_0x56E = 0x56E,

        /// <summary>
        /// That is an invalid officer level.\n
        /// </summary>
        u_0x56F = 0x56F,

        /// <summary>
        /// That allegiance officer title is not appropriate.\n
        /// </summary>
        u_0x570 = 0x570,

        /// <summary>
        /// That allegiance name is too long. Please choose another name.\n
        /// </summary>
        That_allegiance_name_is_too_long_Please_choose_another_namen_2 = 0x571,

        /// <summary>
        /// All of your allegiance officer titles have been cleared.\n
        /// </summary>
        u_0x572 = 0x572,

        /// <summary>
        /// That allegiance title contains illegal characters. Please choose another name using only letters, spaces, - and &#39;.\n
        /// </summary>
        u_0x573 = 0x573,

        /// <summary>
        /// Your allegiance is currently: %s.\n
        /// </summary>
        u_0x574 = 0x574,

        /// <summary>
        /// Your allegiance is now: %s.\n
        /// </summary>
        u_0x575 = 0x575,

        /// <summary>
        /// You may not accept the offer of allegiance from %s because your allegiance is locked.\n
        /// </summary>
        u_0x576 = 0x576,

        /// <summary>
        /// You may not swear allegiance at this time because the allegiance of %s is locked.\n
        /// </summary>
        u_0x577 = 0x577,

        /// <summary>
        /// You have pre-approved %s to join your allegiance.\n
        /// </summary>
        u_0x578 = 0x578,

        /// <summary>
        /// You have not pre-approved any vassals to join your allegiance.\n
        /// </summary>
        u_0x579 = 0x579,

        /// <summary>
        /// %s is already a member of your allegiance!\n
        /// </summary>
        u_0x57A = 0x57A,

        /// <summary>
        /// %s has been pre-approved to join your allegiance.\n
        /// </summary>
        u_0x57B = 0x57B,

        /// <summary>
        /// You have cleared the pre-approved vassal for your allegiance.\n
        /// </summary>
        u_0x57C = 0x57C,

        /// <summary>
        /// That character is already gagged!\n
        /// </summary>
        u_0x57D = 0x57D,

        /// <summary>
        /// That character is not currently gagged!\n
        /// </summary>
        u_0x57E = 0x57E,

        /// <summary>
        /// Your allegiance chat privileges have been temporarily removed by %s. Until they are restored, you may not view or speak in the allegiance chat channel.
        /// </summary>
        u_0x57F = 0x57F,

        /// <summary>
        /// %s is now temporarily unable to view or speak in allegiance chat. The gag will run out in 5 minutes, or %s may be explicitly ungagged before then.
        /// </summary>
        u_0x580 = 0x580,

        /// <summary>
        /// Your allegiance chat privileges have been restored.\n
        /// </summary>
        u_0x581 = 0x581,

        /// <summary>
        /// Your allegiance chat privileges have been restored by %s.
        /// </summary>
        u_0x582 = 0x582,

        /// <summary>
        /// You have restored allegiance chat privileges to %s.
        /// </summary>
        u_0x583 = 0x583,

        /// <summary>
        /// You cannot pick up more of that item!
        /// </summary>
        u_0x584 = 0x584,

        /// <summary>
        /// You are restricted to clothes and armor created for your race.
        /// </summary>
        u_0x585 = 0x585,

        /// <summary>
        /// That item was specifically created for another race.
        /// </summary>
        u_0x586 = 0x586,

        /// <summary>
        /// Olthoi cannot interact with that!\n
        /// </summary>
        u_0x587 = 0x587,

        /// <summary>
        /// Olthoi cannot use regular lifestones! Asheron would not allow it!\n
        /// </summary>
        u_0x588 = 0x588,

        /// <summary>
        /// The vendor looks at you in horror!\n
        /// </summary>
        u_0x589 = 0x589,

        /// <summary>
        /// %s cowers from you!\n
        /// </summary>
        u_0x58A = 0x58A,

        /// <summary>
        /// As a mindless engine of destruction an Olthoi cannot join a fellowship!\n
        /// </summary>
        u_0x58B = 0x58B,

        /// <summary>
        /// The Olthoi only have an allegiance to the Olthoi Queen!\n
        /// </summary>
        u_0x58C = 0x58C,

        /// <summary>
        /// You cannot use that item!\n
        /// </summary>
        u_0x58D = 0x58D,

        /// <summary>
        /// This person will not interact with you!\n
        /// </summary>
        u_0x58E = 0x58E,

        /// <summary>
        /// Only Olthoi may pass through this portal!\n
        /// </summary>
        u_0x58F = 0x58F,

        /// <summary>
        /// Olthoi may not pass through this portal!\n
        /// </summary>
        u_0x590 = 0x590,

        /// <summary>
        /// You may not pass through this portal while Vitae weakens you!\n
        /// </summary>
        u_0x591 = 0x591,

        /// <summary>
        /// This character must be two weeks old or have been created on an account at least two weeks old to use this portal!\n
        /// </summary>
        u_0x592 = 0x592,

        /// <summary>
        /// Olthoi characters can only use Lifestone and PK Arena recalls!\n
        /// </summary>
        u_0x593 = 0x593,

    }

    /// <summary>
    /// The PositionFlags value defines the fields present in the Position structure.
    /// </summary>
    [Flags]
    public enum PositionFlags : uint {
        /// <summary>
        /// velocity vector is present
        /// </summary>
        HasVelocity = 0x0001,

        /// <summary>
        /// placement id is present
        /// </summary>
        HasPlacementID = 0x0002,

        /// <summary>
        /// object is grounded
        /// </summary>
        IsGrounded = 0x0004,

        /// <summary>
        /// orientation quaternion has no w component
        /// </summary>
        OrientationHasNoW = 0x0008,

        /// <summary>
        /// orientation quaternion has no x component
        /// </summary>
        OrientationHasNoX = 0x0010,

        /// <summary>
        /// orientation quaternion has no y component
        /// </summary>
        OrientationHasNoY = 0x0020,

        /// <summary>
        /// orientation quaternion has no z component
        /// </summary>
        OrientationHasNoZ = 0x0040,

    }

    /// <summary>
    /// The OptionPropertyID identifies a specific character option.
    /// </summary>
    public enum OptionPropertyID : int {
        /// <summary>
        /// TODO
        /// </summary>
        AutomaticallyRepeatAttacks = 0x00,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreAllegianceRequests = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreFellowshipRequests = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        ShareFellowshipExperience = 0x0F,

        /// <summary>
        /// TODO
        /// </summary>
        AcceptCorpseLootingPermissions = 0x10,

        /// <summary>
        /// TODO
        /// </summary>
        ShareFellowshipLoot = 0x11,

        /// <summary>
        /// TODO
        /// </summary>
        AutomaticallyAcceptFellowshipRequests = 0x12,

        /// <summary>
        /// TODO
        /// </summary>
        UseChargeAttack = 0x19,

        /// <summary>
        /// TODO
        /// </summary>
        ListenToAllegianceChat = 0x1B,

        /// <summary>
        /// TODO
        /// </summary>
        ListenToGeneralChat = 0x23,

        /// <summary>
        /// TODO
        /// </summary>
        ListenToTradeChat = 0x24,

        /// <summary>
        /// TODO
        /// </summary>
        ListenToLFGChat = 0x25,

        /// <summary>
        /// TODO
        /// </summary>
        ListenToRoleplayingChat = 0x26,

        /// <summary>
        /// TODO
        /// </summary>
        LeadMissleTargets = 0x2A,

        /// <summary>
        /// TODO
        /// </summary>
        UseFastMissles = 0x2B,

    }

    /// <summary>
    /// Height of the attack.  TODO these need to be verified.
    /// </summary>
    public enum AttackHeight : uint {
        /// <summary>
        /// TODO
        /// </summary>
        High = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        Medium = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        Low = 0x03,

    }

    /// <summary>
    /// Container properties of an item
    /// </summary>
    public enum ContainerProperties : uint {
        /// <summary>
        /// TODO
        /// </summary>
        None = 0x00,

        /// <summary>
        /// TODO
        /// </summary>
        Container = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        Foci = 0x02,

    }

    /// <summary>
    /// The objects type information
    /// </summary>
    [Flags]
    public enum ObjectType : uint {
        /// <summary>
        /// TODO
        /// </summary>
        MeleeWeapon = 0x00000001,

        /// <summary>
        /// TODO
        /// </summary>
        Armor = 0x00000002,

        /// <summary>
        /// TODO
        /// </summary>
        Clothing = 0x00000004,

        /// <summary>
        /// TODO
        /// </summary>
        Jewelry = 0x00000008,

        /// <summary>
        /// TODO
        /// </summary>
        Creature = 0x00000010,

        /// <summary>
        /// TODO
        /// </summary>
        Food = 0x00000020,

        /// <summary>
        /// TODO
        /// </summary>
        Money = 0x00000040,

        /// <summary>
        /// TODO
        /// </summary>
        Misc = 0x00000080,

        /// <summary>
        /// TODO
        /// </summary>
        MissileWeapon = 0x00000100,

        /// <summary>
        /// TODO
        /// </summary>
        Container = 0x00000200,

        /// <summary>
        /// TODO
        /// </summary>
        Useless = 0x00000400,

        /// <summary>
        /// TODO
        /// </summary>
        Gem = 0x00000800,

        /// <summary>
        /// TODO
        /// </summary>
        SpellComponents = 0x00001000,

        /// <summary>
        /// TODO
        /// </summary>
        Writable = 0x00002000,

        /// <summary>
        /// TODO
        /// </summary>
        Key = 0x00004000,

        /// <summary>
        /// TODO
        /// </summary>
        Caster = 0x00008000,

        /// <summary>
        /// TODO
        /// </summary>
        Portal = 0x00010000,

        /// <summary>
        /// TODO
        /// </summary>
        Lockable = 0x00020000,

        /// <summary>
        /// TODO
        /// </summary>
        PromissoryNote = 0x00040000,

        /// <summary>
        /// TODO
        /// </summary>
        ManaStone = 0x00080000,

        /// <summary>
        /// TODO
        /// </summary>
        Service = 0x00100000,

        /// <summary>
        /// TODO
        /// </summary>
        MagicWieldable = 0x00200000,

        /// <summary>
        /// TODO
        /// </summary>
        CraftCookingBase = 0x00400000,

        /// <summary>
        /// TODO
        /// </summary>
        CraftAlchemyBase = 0x00800000,

        /// <summary>
        /// TODO
        /// </summary>
        CraftFletchingBase = 0x02000000,

        /// <summary>
        /// TODO
        /// </summary>
        CraftAlchemyIntermediate = 0x04000000,

        /// <summary>
        /// TODO
        /// </summary>
        CraftFletchingIntermediate = 0x08000000,

        /// <summary>
        /// TODO
        /// </summary>
        LifeStone = 0x10000000,

        /// <summary>
        /// TODO
        /// </summary>
        TinkeringTool = 0x20000000,

        /// <summary>
        /// TODO
        /// </summary>
        TinkeringMaterial = 0x40000000,

        /// <summary>
        /// TODO
        /// </summary>
        Gameboard = 0x80000000,

    }

    /// <summary>
    /// The IntPropertyID identifies a specific Character or Object int property.
    /// </summary>
    public enum IntPropertyID : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Undef = 0x0000,

        /// <summary>
        /// TODO
        /// </summary>
        ItemType = 0x0001,

        /// <summary>
        /// TODO
        /// </summary>
        CreatureType = 0x0002,

        /// <summary>
        /// TODO
        /// </summary>
        PaletteTemplate = 0x0003,

        /// <summary>
        /// TODO
        /// </summary>
        ClothingPriority = 0x0004,

        /// <summary>
        /// TODO
        /// </summary>
        EncumbranceVal = 0x0005,

        /// <summary>
        /// TODO
        /// </summary>
        ItemsCapacity = 0x0006,

        /// <summary>
        /// TODO
        /// </summary>
        ContainersCapacity = 0x0007,

        /// <summary>
        /// TODO
        /// </summary>
        Mass = 0x0008,

        /// <summary>
        /// TODO
        /// </summary>
        ValidLocations = 0x0009,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentWieldedLocation = 0x000A,

        /// <summary>
        /// TODO
        /// </summary>
        MaxStackSize = 0x000B,

        /// <summary>
        /// TODO
        /// </summary>
        StackSize = 0x000C,

        /// <summary>
        /// TODO
        /// </summary>
        StackUnitEncumbrance = 0x000D,

        /// <summary>
        /// TODO
        /// </summary>
        StackUnitMass = 0x000E,

        /// <summary>
        /// TODO
        /// </summary>
        StackUnitValue = 0x000F,

        /// <summary>
        /// TODO
        /// </summary>
        ItemUseable = 0x0010,

        /// <summary>
        /// TODO
        /// </summary>
        RareId = 0x0011,

        /// <summary>
        /// TODO
        /// </summary>
        UiEffects = 0x0012,

        /// <summary>
        /// TODO
        /// </summary>
        Value = 0x0013,

        /// <summary>
        /// TODO
        /// </summary>
        CoinValue = 0x0014,

        /// <summary>
        /// TODO
        /// </summary>
        TotalExperience = 0x0015,

        /// <summary>
        /// TODO
        /// </summary>
        AvailableCharacter = 0x0016,

        /// <summary>
        /// TODO
        /// </summary>
        TotalSkillCredits = 0x0017,

        /// <summary>
        /// TODO
        /// </summary>
        AvailableSkillCredits = 0x0018,

        /// <summary>
        /// TODO
        /// </summary>
        Level = 0x0019,

        /// <summary>
        /// TODO
        /// </summary>
        AccountRequirements = 0x001A,

        /// <summary>
        /// TODO
        /// </summary>
        ArmorType = 0x001B,

        /// <summary>
        /// TODO
        /// </summary>
        ArmorLevel = 0x001C,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceCpPool = 0x001D,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceRank = 0x001E,

        /// <summary>
        /// TODO
        /// </summary>
        ChannelsAllowed = 0x001F,

        /// <summary>
        /// TODO
        /// </summary>
        ChannelsActive = 0x0020,

        /// <summary>
        /// TODO
        /// </summary>
        Bonded = 0x0021,

        /// <summary>
        /// TODO
        /// </summary>
        MonarchsRank = 0x0022,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceFollowers = 0x0023,

        /// <summary>
        /// TODO
        /// </summary>
        ResistMagic = 0x0024,

        /// <summary>
        /// TODO
        /// </summary>
        ResistItemAppraisal = 0x0025,

        /// <summary>
        /// TODO
        /// </summary>
        ResistLockpick = 0x0026,

        /// <summary>
        /// TODO
        /// </summary>
        DeprecatedResistRepair = 0x0027,

        /// <summary>
        /// TODO
        /// </summary>
        CombatMode = 0x0028,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentAttackHeight = 0x0029,

        /// <summary>
        /// TODO
        /// </summary>
        CombatCollisions = 0x002A,

        /// <summary>
        /// TODO
        /// </summary>
        NumDeaths = 0x002B,

        /// <summary>
        /// TODO
        /// </summary>
        Damage = 0x002C,

        /// <summary>
        /// TODO
        /// </summary>
        DamageType = 0x002D,

        /// <summary>
        /// TODO
        /// </summary>
        DefaultCombatStyle = 0x002E,

        /// <summary>
        /// TODO
        /// </summary>
        AttackType = 0x002F,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponSkill = 0x0030,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponTime = 0x0031,

        /// <summary>
        /// TODO
        /// </summary>
        AmmoType = 0x0032,

        /// <summary>
        /// TODO
        /// </summary>
        CombatUse = 0x0033,

        /// <summary>
        /// TODO
        /// </summary>
        ParentLocation = 0x0034,

        /// <summary>
        /// TODO
        /// </summary>
        PlacementPosition = 0x0035,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponEncumbrance = 0x0036,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponMass = 0x0037,

        /// <summary>
        /// TODO
        /// </summary>
        ShieldValue = 0x0038,

        /// <summary>
        /// TODO
        /// </summary>
        ShieldEncumbrance = 0x0039,

        /// <summary>
        /// TODO
        /// </summary>
        MissileInventoryLocation = 0x003A,

        /// <summary>
        /// TODO
        /// </summary>
        FullDamageType = 0x003B,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponRange = 0x003C,

        /// <summary>
        /// TODO
        /// </summary>
        AttackersSkill = 0x003D,

        /// <summary>
        /// TODO
        /// </summary>
        DefendersSkill = 0x003E,

        /// <summary>
        /// TODO
        /// </summary>
        AttackersSkillValue = 0x003F,

        /// <summary>
        /// TODO
        /// </summary>
        AttackersClass = 0x0040,

        /// <summary>
        /// TODO
        /// </summary>
        Placement = 0x0041,

        /// <summary>
        /// TODO
        /// </summary>
        CheckpointStatus = 0x0042,

        /// <summary>
        /// TODO
        /// </summary>
        Tolerance = 0x0043,

        /// <summary>
        /// TODO
        /// </summary>
        TargetingTactic = 0x0044,

        /// <summary>
        /// TODO
        /// </summary>
        CombatTactic = 0x0045,

        /// <summary>
        /// TODO
        /// </summary>
        HomesickTargetingTactic = 0x0046,

        /// <summary>
        /// TODO
        /// </summary>
        NumFollowFailures = 0x0047,

        /// <summary>
        /// TODO
        /// </summary>
        FriendType = 0x0048,

        /// <summary>
        /// TODO
        /// </summary>
        FoeType = 0x0049,

        /// <summary>
        /// TODO
        /// </summary>
        MerchandiseItemTypes = 0x004A,

        /// <summary>
        /// TODO
        /// </summary>
        MerchandiseMinValue = 0x004B,

        /// <summary>
        /// TODO
        /// </summary>
        MerchandiseMaxValue = 0x004C,

        /// <summary>
        /// TODO
        /// </summary>
        NumItemsSold = 0x004D,

        /// <summary>
        /// TODO
        /// </summary>
        NumItemsBought = 0x004E,

        /// <summary>
        /// TODO
        /// </summary>
        MoneyIncome = 0x004F,

        /// <summary>
        /// TODO
        /// </summary>
        MoneyOutflow = 0x0050,

        /// <summary>
        /// TODO
        /// </summary>
        MaxGeneratedObjects = 0x0051,

        /// <summary>
        /// TODO
        /// </summary>
        InitGeneratedObjects = 0x0052,

        /// <summary>
        /// TODO
        /// </summary>
        ActivationResponse = 0x0053,

        /// <summary>
        /// TODO
        /// </summary>
        OriginalValue = 0x0054,

        /// <summary>
        /// TODO
        /// </summary>
        NumMoveFailures = 0x0055,

        /// <summary>
        /// TODO
        /// </summary>
        MinLevel = 0x0056,

        /// <summary>
        /// TODO
        /// </summary>
        MaxLevel = 0x0057,

        /// <summary>
        /// TODO
        /// </summary>
        LockpickMod = 0x0058,

        /// <summary>
        /// TODO
        /// </summary>
        BoosterEnum = 0x0059,

        /// <summary>
        /// TODO
        /// </summary>
        BoostValue = 0x005A,

        /// <summary>
        /// TODO
        /// </summary>
        MaxStructure = 0x005B,

        /// <summary>
        /// TODO
        /// </summary>
        Structure = 0x005C,

        /// <summary>
        /// TODO
        /// </summary>
        PhysicsState = 0x005D,

        /// <summary>
        /// TODO
        /// </summary>
        TargetType = 0x005E,

        /// <summary>
        /// TODO
        /// </summary>
        RadarBlipColor = 0x005F,

        /// <summary>
        /// TODO
        /// </summary>
        EncumbranceCapacity = 0x0060,

        /// <summary>
        /// TODO
        /// </summary>
        LoginTimestamp = 0x0061,

        /// <summary>
        /// TODO
        /// </summary>
        CreationTimestamp = 0x0062,

        /// <summary>
        /// TODO
        /// </summary>
        PkLevelModifier = 0x0063,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorType = 0x0064,

        /// <summary>
        /// TODO
        /// </summary>
        AiAllowedCombatStyle = 0x0065,

        /// <summary>
        /// TODO
        /// </summary>
        LogoffTimestamp = 0x0066,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorDestructionType = 0x0067,

        /// <summary>
        /// TODO
        /// </summary>
        ActivationCreateClass = 0x0068,

        /// <summary>
        /// TODO
        /// </summary>
        ItemWorkmanship = 0x0069,

        /// <summary>
        /// TODO
        /// </summary>
        ItemSpellcraft = 0x006A,

        /// <summary>
        /// TODO
        /// </summary>
        ItemCurMana = 0x006B,

        /// <summary>
        /// TODO
        /// </summary>
        ItemMaxMana = 0x006C,

        /// <summary>
        /// TODO
        /// </summary>
        ItemDifficulty = 0x006D,

        /// <summary>
        /// TODO
        /// </summary>
        ItemAllegianceRankLimit = 0x006E,

        /// <summary>
        /// TODO
        /// </summary>
        PortalBitmask = 0x006F,

        /// <summary>
        /// TODO
        /// </summary>
        AdvocateLevel = 0x0070,

        /// <summary>
        /// TODO
        /// </summary>
        Gender = 0x0071,

        /// <summary>
        /// TODO
        /// </summary>
        Attuned = 0x0072,

        /// <summary>
        /// TODO
        /// </summary>
        ItemSkillLevelLimit = 0x0073,

        /// <summary>
        /// TODO
        /// </summary>
        GateLogic = 0x0074,

        /// <summary>
        /// TODO
        /// </summary>
        ItemManaCost = 0x0075,

        /// <summary>
        /// TODO
        /// </summary>
        Logoff = 0x0076,

        /// <summary>
        /// TODO
        /// </summary>
        Active = 0x0077,

        /// <summary>
        /// TODO
        /// </summary>
        AttackHeight = 0x0078,

        /// <summary>
        /// TODO
        /// </summary>
        NumAttackFailures = 0x0079,

        /// <summary>
        /// TODO
        /// </summary>
        AiCpThreshold = 0x007A,

        /// <summary>
        /// TODO
        /// </summary>
        AiAdvancementStrategy = 0x007B,

        /// <summary>
        /// TODO
        /// </summary>
        Version = 0x007C,

        /// <summary>
        /// TODO
        /// </summary>
        Age = 0x007D,

        /// <summary>
        /// TODO
        /// </summary>
        VendorHappyMean = 0x007E,

        /// <summary>
        /// TODO
        /// </summary>
        VendorHappyVariance = 0x007F,

        /// <summary>
        /// TODO
        /// </summary>
        CloakStatus = 0x0080,

        /// <summary>
        /// TODO
        /// </summary>
        VitaeCpPool = 0x0081,

        /// <summary>
        /// TODO
        /// </summary>
        NumServicesSold = 0x0082,

        /// <summary>
        /// TODO
        /// </summary>
        MaterialType = 0x0083,

        /// <summary>
        /// TODO
        /// </summary>
        NumAllegianceBreaks = 0x0084,

        /// <summary>
        /// TODO
        /// </summary>
        ShowableOnRadar = 0x0085,

        /// <summary>
        /// TODO
        /// </summary>
        PlayerKillerStatus = 0x0086,

        /// <summary>
        /// TODO
        /// </summary>
        VendorHappyMaxItems = 0x0087,

        /// <summary>
        /// TODO
        /// </summary>
        ScorePageNum = 0x0088,

        /// <summary>
        /// TODO
        /// </summary>
        ScoreConfigNum = 0x0089,

        /// <summary>
        /// TODO
        /// </summary>
        ScoreNumScores = 0x008A,

        /// <summary>
        /// TODO
        /// </summary>
        DeathLevel = 0x008B,

        /// <summary>
        /// TODO
        /// </summary>
        AiOptions = 0x008C,

        /// <summary>
        /// TODO
        /// </summary>
        OpenToEveryone = 0x008D,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorTimeType = 0x008E,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorStartTime = 0x008F,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorEndTime = 0x0090,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorEndDestructionType = 0x0091,

        /// <summary>
        /// TODO
        /// </summary>
        XpOverride = 0x0092,

        /// <summary>
        /// TODO
        /// </summary>
        NumCrashAndTurns = 0x0093,

        /// <summary>
        /// TODO
        /// </summary>
        ComponentWarningThreshold = 0x0094,

        /// <summary>
        /// TODO
        /// </summary>
        HouseStatus = 0x0095,

        /// <summary>
        /// TODO
        /// </summary>
        HookPlacement = 0x0096,

        /// <summary>
        /// TODO
        /// </summary>
        HookType = 0x0097,

        /// <summary>
        /// TODO
        /// </summary>
        HookItemType = 0x0098,

        /// <summary>
        /// TODO
        /// </summary>
        AiPpThreshold = 0x0099,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorVersion = 0x009A,

        /// <summary>
        /// TODO
        /// </summary>
        HouseType = 0x009B,

        /// <summary>
        /// TODO
        /// </summary>
        PickupEmoteOffset = 0x009C,

        /// <summary>
        /// TODO
        /// </summary>
        WeenieIteration = 0x009D,

        /// <summary>
        /// TODO
        /// </summary>
        WieldRequirements = 0x009E,

        /// <summary>
        /// TODO
        /// </summary>
        WieldSkilltype = 0x009F,

        /// <summary>
        /// TODO
        /// </summary>
        WieldDifficulty = 0x00A0,

        /// <summary>
        /// TODO
        /// </summary>
        HouseMaxHooksUsable = 0x00A1,

        /// <summary>
        /// TODO
        /// </summary>
        HouseCurrentHooksUsable = 0x00A2,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceMinLevel = 0x00A3,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceMaxLevel = 0x00A4,

        /// <summary>
        /// TODO
        /// </summary>
        HouseRelinkHookCount = 0x00A5,

        /// <summary>
        /// TODO
        /// </summary>
        SlayerCreatureType = 0x00A6,

        /// <summary>
        /// TODO
        /// </summary>
        ConfirmationInProgress = 0x00A7,

        /// <summary>
        /// TODO
        /// </summary>
        ConfirmationTypeInProgress = 0x00A8,

        /// <summary>
        /// TODO
        /// </summary>
        TsysMutationData = 0x00A9,

        /// <summary>
        /// TODO
        /// </summary>
        NumItemsInMaterial = 0x00AA,

        /// <summary>
        /// TODO
        /// </summary>
        NumTimesTinkered = 0x00AB,

        /// <summary>
        /// TODO
        /// </summary>
        AppraisalLongDescDecoration = 0x00AC,

        /// <summary>
        /// TODO
        /// </summary>
        AppraisalLockpickSuccessPercent = 0x00AD,

        /// <summary>
        /// TODO
        /// </summary>
        AppraisalPages = 0x00AE,

        /// <summary>
        /// TODO
        /// </summary>
        AppraisalMaxPages = 0x00AF,

        /// <summary>
        /// TODO
        /// </summary>
        AppraisalItemSkill = 0x00B0,

        /// <summary>
        /// TODO
        /// </summary>
        GemCount = 0x00B1,

        /// <summary>
        /// TODO
        /// </summary>
        GemType = 0x00B2,

        /// <summary>
        /// TODO
        /// </summary>
        ImbuedEffect = 0x00B3,

        /// <summary>
        /// TODO
        /// </summary>
        AttackersRawSkillValue = 0x00B4,

        /// <summary>
        /// TODO
        /// </summary>
        ChessRank = 0x00B5,

        /// <summary>
        /// TODO
        /// </summary>
        ChessTotalGames = 0x00B6,

        /// <summary>
        /// TODO
        /// </summary>
        ChessGamesWon = 0x00B7,

        /// <summary>
        /// TODO
        /// </summary>
        ChessGamesLost = 0x00B8,

        /// <summary>
        /// TODO
        /// </summary>
        TypeOfAlteration = 0x00B9,

        /// <summary>
        /// TODO
        /// </summary>
        SkillToBeAltered = 0x00BA,

        /// <summary>
        /// TODO
        /// </summary>
        SkillAlterationCount = 0x00BB,

        /// <summary>
        /// TODO
        /// </summary>
        HeritageGroup = 0x00BC,

        /// <summary>
        /// TODO
        /// </summary>
        TransferFromAttribute = 0x00BD,

        /// <summary>
        /// TODO
        /// </summary>
        TransferToAttribute = 0x00BE,

        /// <summary>
        /// TODO
        /// </summary>
        AttributeTransferCount = 0x00BF,

        /// <summary>
        /// TODO
        /// </summary>
        FakeFishingSkill = 0x00C0,

        /// <summary>
        /// TODO
        /// </summary>
        NumKeys = 0x00C1,

        /// <summary>
        /// TODO
        /// </summary>
        DeathTimestamp = 0x00C2,

        /// <summary>
        /// TODO
        /// </summary>
        PkTimestamp = 0x00C3,

        /// <summary>
        /// TODO
        /// </summary>
        VictimTimestamp = 0x00C4,

        /// <summary>
        /// TODO
        /// </summary>
        HookGroup = 0x00C5,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceSwearTimestamp = 0x00C6,

        /// <summary>
        /// TODO
        /// </summary>
        HousePurchaseTimestamp = 0x00C7,

        /// <summary>
        /// TODO
        /// </summary>
        RedirectableEquippedArmorCount = 0x00C8,

        /// <summary>
        /// TODO
        /// </summary>
        MeleedefenseImbuedEffectTypeCache = 0x00C9,

        /// <summary>
        /// TODO
        /// </summary>
        MissileDefenseImbuedEffectTypeCache = 0x00CA,

        /// <summary>
        /// TODO
        /// </summary>
        MagicDefenseImbuedEffectTypeCache = 0x00CB,

        /// <summary>
        /// TODO
        /// </summary>
        ElementalDamageBonus = 0x00CC,

        /// <summary>
        /// TODO
        /// </summary>
        ImbueAttempts = 0x00CD,

        /// <summary>
        /// TODO
        /// </summary>
        ImbueSuccesses = 0x00CE,

        /// <summary>
        /// TODO
        /// </summary>
        CreatureKills = 0x00CF,

        /// <summary>
        /// TODO
        /// </summary>
        PlayerKillsPk = 0x00D0,

        /// <summary>
        /// TODO
        /// </summary>
        PlayerKillsPkl = 0x00D1,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierOne = 0x00D2,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierTwo = 0x00D3,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierThree = 0x00D4,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierFour = 0x00D5,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierFive = 0x00D6,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationStat = 0x00D7,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationFamilyStat = 0x00D8,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInnateFamily = 0x00D9,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInnateStrength = 0x00DA,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInnateEndurance = 0x00DB,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInnateCoordination = 0x00DC,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInnateQuickness = 0x00DD,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInnateFocus = 0x00DE,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInnateSelf = 0x00DF,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationSpecializeSalvaging = 0x00E0,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationSpecializeItemTinkering = 0x00E1,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationSpecializeArmorTinkering = 0x00E2,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationSpecializeMagicItemTinkering = 0x00E3,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationSpecializeWeaponTinkering = 0x00E4,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationExtraPackSlot = 0x00E5,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationIncreasedCarryingCapacity = 0x00E6,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationLessDeathItemLoss = 0x00E7,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationSpellsRemainPastDeath = 0x00E8,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationCriticalDefense = 0x00E9,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationBonusXp = 0x00EA,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationBonusSalvage = 0x00EB,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationBonusImbueChance = 0x00EC,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationFasterRegen = 0x00ED,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationIncreasedSpellDuration = 0x00EE,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationResistanceFamily = 0x00EF,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationResistanceSlash = 0x00F0,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationResistancePierce = 0x00F1,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationResistanceBlunt = 0x00F2,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationResistanceAcid = 0x00F3,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationResistanceFire = 0x00F4,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationResistanceFrost = 0x00F5,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationResistanceLightning = 0x00F6,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierOneLogin = 0x00F7,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierTwoLogin = 0x00F8,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierThreeLogin = 0x00F9,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierFourLogin = 0x00FA,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierFiveLogin = 0x00FB,

        /// <summary>
        /// TODO
        /// </summary>
        RaresLoginTimestamp = 0x00FC,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierSix = 0x00FD,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierSeven = 0x00FE,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierSixLogin = 0x00FF,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierSevenLogin = 0x0100,

        /// <summary>
        /// TODO
        /// </summary>
        ItemAttributeLimit = 0x0101,

        /// <summary>
        /// TODO
        /// </summary>
        ItemAttributeLevelLimit = 0x0102,

        /// <summary>
        /// TODO
        /// </summary>
        ItemAttribute2ndLimit = 0x0103,

        /// <summary>
        /// TODO
        /// </summary>
        ItemAttribute2ndLevelLimit = 0x0104,

        /// <summary>
        /// TODO
        /// </summary>
        CharacterTitleId = 0x0105,

        /// <summary>
        /// TODO
        /// </summary>
        NumCharacterTitles = 0x0106,

        /// <summary>
        /// TODO
        /// </summary>
        ResistanceModifierType = 0x0107,

        /// <summary>
        /// TODO
        /// </summary>
        FreeTinkersBitfield = 0x0108,

        /// <summary>
        /// TODO
        /// </summary>
        EquipmentSetId = 0x0109,

        /// <summary>
        /// TODO
        /// </summary>
        PetClass = 0x010A,

        /// <summary>
        /// TODO
        /// </summary>
        Lifespan = 0x010B,

        /// <summary>
        /// TODO
        /// </summary>
        RemainingLifespan = 0x010C,

        /// <summary>
        /// TODO
        /// </summary>
        UseCreateQuantity = 0x010D,

        /// <summary>
        /// TODO
        /// </summary>
        WieldRequirements2 = 0x010E,

        /// <summary>
        /// TODO
        /// </summary>
        WieldSkilltype2 = 0x010F,

        /// <summary>
        /// TODO
        /// </summary>
        WieldDifficulty2 = 0x0110,

        /// <summary>
        /// TODO
        /// </summary>
        WieldRequirements3 = 0x0111,

        /// <summary>
        /// TODO
        /// </summary>
        WieldSkilltype3 = 0x0112,

        /// <summary>
        /// TODO
        /// </summary>
        WieldDifficulty3 = 0x0113,

        /// <summary>
        /// TODO
        /// </summary>
        WieldRequirements4 = 0x0114,

        /// <summary>
        /// TODO
        /// </summary>
        WieldSkilltype4 = 0x0115,

        /// <summary>
        /// TODO
        /// </summary>
        WieldDifficulty4 = 0x0116,

        /// <summary>
        /// TODO
        /// </summary>
        Unique = 0x0117,

        /// <summary>
        /// TODO
        /// </summary>
        SharedCooldown = 0x0118,

        /// <summary>
        /// TODO
        /// </summary>
        Faction1Bits = 0x0119,

        /// <summary>
        /// TODO
        /// </summary>
        Faction2Bits = 0x011A,

        /// <summary>
        /// TODO
        /// </summary>
        Faction3Bits = 0x011B,

        /// <summary>
        /// TODO
        /// </summary>
        Hatred1Bits = 0x011C,

        /// <summary>
        /// TODO
        /// </summary>
        Hatred2Bits = 0x011D,

        /// <summary>
        /// TODO
        /// </summary>
        Hatred3Bits = 0x011E,

        /// <summary>
        /// TODO
        /// </summary>
        SocietyRankCelhan = 0x011F,

        /// <summary>
        /// TODO
        /// </summary>
        SocietyRankEldweb = 0x0120,

        /// <summary>
        /// TODO
        /// </summary>
        SocietyRankRadblo = 0x0121,

        /// <summary>
        /// TODO
        /// </summary>
        HearLocalSignals = 0x0122,

        /// <summary>
        /// TODO
        /// </summary>
        HearLocalSignalsRadius = 0x0123,

        /// <summary>
        /// TODO
        /// </summary>
        Cleaving = 0x0124,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationSpecializeGearcraft = 0x0125,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInfusedCreatureMagic = 0x0126,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInfusedItemMagic = 0x0127,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInfusedLifeMagic = 0x0128,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInfusedWarMagic = 0x0129,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationCriticalExpertise = 0x012A,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationCriticalPower = 0x012B,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationSkilledMelee = 0x012C,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationSkilledMissile = 0x012D,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationSkilledMagic = 0x012E,

        /// <summary>
        /// TODO
        /// </summary>
        ImbuedEffect2 = 0x012F,

        /// <summary>
        /// TODO
        /// </summary>
        ImbuedEffect3 = 0x0130,

        /// <summary>
        /// TODO
        /// </summary>
        ImbuedEffect4 = 0x0131,

        /// <summary>
        /// TODO
        /// </summary>
        ImbuedEffect5 = 0x0132,

        /// <summary>
        /// TODO
        /// </summary>
        DamageRating = 0x0133,

        /// <summary>
        /// TODO
        /// </summary>
        DamageResistRating = 0x0134,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationDamageBonus = 0x0135,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationDamageReduction = 0x0136,

        /// <summary>
        /// TODO
        /// </summary>
        ImbueStackingBits = 0x0137,

        /// <summary>
        /// TODO
        /// </summary>
        HealOverTime = 0x0138,

        /// <summary>
        /// TODO
        /// </summary>
        CritRating = 0x0139,

        /// <summary>
        /// TODO
        /// </summary>
        CritDamageRating = 0x013A,

        /// <summary>
        /// TODO
        /// </summary>
        CritResistRating = 0x013B,

        /// <summary>
        /// TODO
        /// </summary>
        CritDamageResistRating = 0x013C,

        /// <summary>
        /// TODO
        /// </summary>
        HealingResistRating = 0x013D,

        /// <summary>
        /// TODO
        /// </summary>
        DamageOverTime = 0x013E,

        /// <summary>
        /// TODO
        /// </summary>
        ItemMaxLevel = 0x013F,

        /// <summary>
        /// TODO
        /// </summary>
        ItemXpStyle = 0x0140,

        /// <summary>
        /// TODO
        /// </summary>
        EquipmentSetExtra = 0x0141,

        /// <summary>
        /// TODO
        /// </summary>
        AetheriaBitfield = 0x0142,

        /// <summary>
        /// TODO
        /// </summary>
        HealingBoostRating = 0x0143,

        /// <summary>
        /// TODO
        /// </summary>
        HeritageSpecificArmor = 0x0144,

        /// <summary>
        /// TODO
        /// </summary>
        AlternateRacialSkills = 0x0145,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationJackOfAllTrades = 0x0146,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationResistanceNether = 0x0147,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInfusedVoidMagic = 0x0148,

        /// <summary>
        /// TODO
        /// </summary>
        WeaknessRating = 0x0149,

        /// <summary>
        /// TODO
        /// </summary>
        NetherOverTime = 0x014A,

        /// <summary>
        /// TODO
        /// </summary>
        NetherResistRating = 0x014B,

        /// <summary>
        /// TODO
        /// </summary>
        LuminanceAward = 0x014C,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugDamageRating = 0x014D,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugDamageReductionRating = 0x014E,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugCritDamageRating = 0x014F,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugCritReductionRating = 0x0150,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugSurgeEffectRating = 0x0151,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugSurgeChanceRating = 0x0152,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugItemManaUsage = 0x0153,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugItemManaGain = 0x0154,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugVitality = 0x0155,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugHealingRating = 0x0156,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugSkilledCraft = 0x0157,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugSkilledSpec = 0x0158,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugNoDestroyCraft = 0x0159,

        /// <summary>
        /// TODO
        /// </summary>
        RestrictInteraction = 0x015A,

        /// <summary>
        /// TODO
        /// </summary>
        OlthoiLootTimestamp = 0x015B,

        /// <summary>
        /// TODO
        /// </summary>
        OlthoiLootStep = 0x015C,

        /// <summary>
        /// TODO
        /// </summary>
        UseCreatesContractId = 0x015D,

        /// <summary>
        /// TODO
        /// </summary>
        DotResistRating = 0x015E,

        /// <summary>
        /// TODO
        /// </summary>
        LifeResistRating = 0x015F,

        /// <summary>
        /// TODO
        /// </summary>
        CloakWeaveProc = 0x0160,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponType = 0x0161,

        /// <summary>
        /// TODO
        /// </summary>
        MeleeMastery = 0x0162,

        /// <summary>
        /// TODO
        /// </summary>
        RangedMastery = 0x0163,

        /// <summary>
        /// TODO
        /// </summary>
        SneakAttackRating = 0x0164,

        /// <summary>
        /// TODO
        /// </summary>
        RecklessnessRating = 0x0165,

        /// <summary>
        /// TODO
        /// </summary>
        DeceptionRating = 0x0166,

        /// <summary>
        /// TODO
        /// </summary>
        CombatPetRange = 0x0167,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponAuraDamage = 0x0168,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponAuraSpeed = 0x0169,

        /// <summary>
        /// TODO
        /// </summary>
        SummoningMastery = 0x016A,

        /// <summary>
        /// TODO
        /// </summary>
        HeartbeatLifespan = 0x016B,

        /// <summary>
        /// TODO
        /// </summary>
        UseLevelRequirement = 0x016C,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugAllSkills = 0x016D,

        /// <summary>
        /// TODO
        /// </summary>
        UseRequiresSkill = 0x016E,

        /// <summary>
        /// TODO
        /// </summary>
        UseRequiresSkillLevel = 0x016F,

        /// <summary>
        /// TODO
        /// </summary>
        UseRequiresSkillSpec = 0x0170,

        /// <summary>
        /// TODO
        /// </summary>
        UseRequiresLevel = 0x0171,

        /// <summary>
        /// TODO
        /// </summary>
        GearDamage = 0x0172,

        /// <summary>
        /// TODO
        /// </summary>
        GearDamageResist = 0x0173,

        /// <summary>
        /// TODO
        /// </summary>
        GearCrit = 0x0174,

        /// <summary>
        /// TODO
        /// </summary>
        GearCritResist = 0x0175,

        /// <summary>
        /// TODO
        /// </summary>
        GearCritDamage = 0x0176,

        /// <summary>
        /// TODO
        /// </summary>
        GearCritDamageResist = 0x0177,

        /// <summary>
        /// TODO
        /// </summary>
        GearHealingBoost = 0x0178,

        /// <summary>
        /// TODO
        /// </summary>
        GearNetherResist = 0x0179,

        /// <summary>
        /// TODO
        /// </summary>
        GearLifeResist = 0x017A,

        /// <summary>
        /// TODO
        /// </summary>
        GearMaxHealth = 0x017B,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown380 = 0x017C,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown381 = 0x017D,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown382 = 0x017E,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown383 = 0x017F,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown384 = 0x0180,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown385 = 0x0181,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown386 = 0x0182,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown387 = 0x0183,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown388 = 0x0184,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown389 = 0x0185,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown390 = 0x0186,

    }

    /// <summary>
    /// The Int64PropertyID identifies a specific Character or Object int64 property.
    /// </summary>
    public enum Int64PropertyID : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Undef = 0x0000,

        /// <summary>
        /// TODO
        /// </summary>
        TotalExperience = 0x0001,

        /// <summary>
        /// TODO
        /// </summary>
        AvailableExperience = 0x0002,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationCost = 0x0003,

        /// <summary>
        /// TODO
        /// </summary>
        ItemTotalXp = 0x0004,

        /// <summary>
        /// TODO
        /// </summary>
        ItemBaseXp = 0x0005,

        /// <summary>
        /// TODO
        /// </summary>
        AvailableLuminance = 0x0006,

        /// <summary>
        /// TODO
        /// </summary>
        MaximumLuminance = 0x0007,

        /// <summary>
        /// TODO
        /// </summary>
        InteractionReqs = 0x0008,

    }

    /// <summary>
    /// The BooleanPropertyID identifies a specific Character or Object boolean property.
    /// </summary>
    public enum BoolPropertyID : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Undef = 0x0000,

        /// <summary>
        /// TODO
        /// </summary>
        Stuck = 0x0001,

        /// <summary>
        /// TODO
        /// </summary>
        Open = 0x0002,

        /// <summary>
        /// TODO
        /// </summary>
        Locked = 0x0003,

        /// <summary>
        /// TODO
        /// </summary>
        RotProof = 0x0004,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceUpdateRequest = 0x0005,

        /// <summary>
        /// TODO
        /// </summary>
        AiUsesMana = 0x0006,

        /// <summary>
        /// TODO
        /// </summary>
        AiUseHumanMagicAnimations = 0x0007,

        /// <summary>
        /// TODO
        /// </summary>
        AllowGive = 0x0008,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentlyAttacking = 0x0009,

        /// <summary>
        /// TODO
        /// </summary>
        AttackerAi = 0x000A,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreCollisions = 0x000B,

        /// <summary>
        /// TODO
        /// </summary>
        ReportCollisions = 0x000C,

        /// <summary>
        /// TODO
        /// </summary>
        Ethereal = 0x000D,

        /// <summary>
        /// TODO
        /// </summary>
        GravityStatus = 0x000E,

        /// <summary>
        /// TODO
        /// </summary>
        LightsStatus = 0x000F,

        /// <summary>
        /// TODO
        /// </summary>
        ScriptedCollision = 0x0010,

        /// <summary>
        /// TODO
        /// </summary>
        Inelastic = 0x0011,

        /// <summary>
        /// TODO
        /// </summary>
        Visibility = 0x0012,

        /// <summary>
        /// TODO
        /// </summary>
        Attackable = 0x0013,

        /// <summary>
        /// TODO
        /// </summary>
        SafeSpellComponents = 0x0014,

        /// <summary>
        /// TODO
        /// </summary>
        AdvocateState = 0x0015,

        /// <summary>
        /// TODO
        /// </summary>
        Inscribable = 0x0016,

        /// <summary>
        /// TODO
        /// </summary>
        DestroyOnSell = 0x0017,

        /// <summary>
        /// TODO
        /// </summary>
        UiHidden = 0x0018,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreHouseBarriers = 0x0019,

        /// <summary>
        /// TODO
        /// </summary>
        HiddenAdmin = 0x001A,

        /// <summary>
        /// TODO
        /// </summary>
        PkWounder = 0x001B,

        /// <summary>
        /// TODO
        /// </summary>
        PkKiller = 0x001C,

        /// <summary>
        /// TODO
        /// </summary>
        NoCorpse = 0x001D,

        /// <summary>
        /// TODO
        /// </summary>
        UnderLifestoneProtection = 0x001E,

        /// <summary>
        /// TODO
        /// </summary>
        ItemManaUpdatePending = 0x001F,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorStatus = 0x0020,

        /// <summary>
        /// TODO
        /// </summary>
        ResetMessagePending = 0x0021,

        /// <summary>
        /// TODO
        /// </summary>
        DefaultOpen = 0x0022,

        /// <summary>
        /// TODO
        /// </summary>
        DefaultLocked = 0x0023,

        /// <summary>
        /// TODO
        /// </summary>
        DefaultOn = 0x0024,

        /// <summary>
        /// TODO
        /// </summary>
        OpenForBusiness = 0x0025,

        /// <summary>
        /// TODO
        /// </summary>
        IsFrozen = 0x0026,

        /// <summary>
        /// TODO
        /// </summary>
        DealMagicalItems = 0x0027,

        /// <summary>
        /// TODO
        /// </summary>
        LogoffImDead = 0x0028,

        /// <summary>
        /// TODO
        /// </summary>
        ReportCollisionsAsEnvironment = 0x0029,

        /// <summary>
        /// TODO
        /// </summary>
        AllowEdgeSlide = 0x002A,

        /// <summary>
        /// TODO
        /// </summary>
        AdvocateQuest = 0x002B,

        /// <summary>
        /// TODO
        /// </summary>
        IsAdmin = 0x002C,

        /// <summary>
        /// TODO
        /// </summary>
        IsArch = 0x002D,

        /// <summary>
        /// TODO
        /// </summary>
        IsSentinel = 0x002E,

        /// <summary>
        /// TODO
        /// </summary>
        IsAdvocate = 0x002F,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentlyPoweringUp = 0x0030,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorEnteredWorld = 0x0031,

        /// <summary>
        /// TODO
        /// </summary>
        NeverFailCasting = 0x0032,

        /// <summary>
        /// TODO
        /// </summary>
        VendorService = 0x0033,

        /// <summary>
        /// TODO
        /// </summary>
        AiImmobile = 0x0034,

        /// <summary>
        /// TODO
        /// </summary>
        DamagedByCollisions = 0x0035,

        /// <summary>
        /// TODO
        /// </summary>
        IsDynamic = 0x0036,

        /// <summary>
        /// TODO
        /// </summary>
        IsHot = 0x0037,

        /// <summary>
        /// TODO
        /// </summary>
        IsAffecting = 0x0038,

        /// <summary>
        /// TODO
        /// </summary>
        AffectsAis = 0x0039,

        /// <summary>
        /// TODO
        /// </summary>
        SpellQueueActive = 0x003A,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorDisabled = 0x003B,

        /// <summary>
        /// TODO
        /// </summary>
        IsAcceptingTells = 0x003C,

        /// <summary>
        /// TODO
        /// </summary>
        LoggingChannel = 0x003D,

        /// <summary>
        /// TODO
        /// </summary>
        OpensAnyLock = 0x003E,

        /// <summary>
        /// TODO
        /// </summary>
        UnlimitedUse = 0x003F,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratedTreasureItem = 0x0040,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreMagicResist = 0x0041,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreMagicArmor = 0x0042,

        /// <summary>
        /// TODO
        /// </summary>
        AiAllowTrade = 0x0043,

        /// <summary>
        /// TODO
        /// </summary>
        SpellComponentsRequired = 0x0044,

        /// <summary>
        /// TODO
        /// </summary>
        IsSellable = 0x0045,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreShieldsBySkill = 0x0046,

        /// <summary>
        /// TODO
        /// </summary>
        NoDraw = 0x0047,

        /// <summary>
        /// TODO
        /// </summary>
        ActivationUntargeted = 0x0048,

        /// <summary>
        /// TODO
        /// </summary>
        HouseHasGottenPriorityBootPos = 0x0049,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorAutomaticDestruction = 0x004A,

        /// <summary>
        /// TODO
        /// </summary>
        HouseHooksVisible = 0x004B,

        /// <summary>
        /// TODO
        /// </summary>
        HouseRequiresMonarch = 0x004C,

        /// <summary>
        /// TODO
        /// </summary>
        HouseHooksEnabled = 0x004D,

        /// <summary>
        /// TODO
        /// </summary>
        HouseNotifiedHudOfHookCount = 0x004E,

        /// <summary>
        /// TODO
        /// </summary>
        AiAcceptEverything = 0x004F,

        /// <summary>
        /// TODO
        /// </summary>
        IgnorePortalRestrictions = 0x0050,

        /// <summary>
        /// TODO
        /// </summary>
        RequiresBackpackSlot = 0x0051,

        /// <summary>
        /// TODO
        /// </summary>
        DontTurnOrMoveWhenGiving = 0x0052,

        /// <summary>
        /// TODO
        /// </summary>
        NpcLooksLikeObject = 0x0053,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreCloIcons = 0x0054,

        /// <summary>
        /// TODO
        /// </summary>
        AppraisalHasAllowedWielder = 0x0055,

        /// <summary>
        /// TODO
        /// </summary>
        ChestRegenOnClose = 0x0056,

        /// <summary>
        /// TODO
        /// </summary>
        LogoffInMinigame = 0x0057,

        /// <summary>
        /// TODO
        /// </summary>
        PortalShowDestination = 0x0058,

        /// <summary>
        /// TODO
        /// </summary>
        PortalIgnoresPkAttackTimer = 0x0059,

        /// <summary>
        /// TODO
        /// </summary>
        NpcInteractsSilently = 0x005A,

        /// <summary>
        /// TODO
        /// </summary>
        Retained = 0x005B,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreAuthor = 0x005C,

        /// <summary>
        /// TODO
        /// </summary>
        Limbo = 0x005D,

        /// <summary>
        /// TODO
        /// </summary>
        AppraisalHasAllowedActivator = 0x005E,

        /// <summary>
        /// TODO
        /// </summary>
        ExistedBeforeAllegianceXpChanges = 0x005F,

        /// <summary>
        /// TODO
        /// </summary>
        IsDeaf = 0x0060,

        /// <summary>
        /// TODO
        /// </summary>
        IsPsr = 0x0061,

        /// <summary>
        /// TODO
        /// </summary>
        Invincible = 0x0062,

        /// <summary>
        /// TODO
        /// </summary>
        Ivoryable = 0x0063,

        /// <summary>
        /// TODO
        /// </summary>
        Dyable = 0x0064,

        /// <summary>
        /// TODO
        /// </summary>
        CanGenerateRare = 0x0065,

        /// <summary>
        /// TODO
        /// </summary>
        CorpseGeneratedRare = 0x0066,

        /// <summary>
        /// TODO
        /// </summary>
        NonProjectileMagicImmune = 0x0067,

        /// <summary>
        /// TODO
        /// </summary>
        ActdReceivedItems = 0x0068,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown105 = 0x0069,

        /// <summary>
        /// TODO
        /// </summary>
        FirstEnterWorldDone = 0x006A,

        /// <summary>
        /// TODO
        /// </summary>
        RecallsDisabled = 0x006B,

        /// <summary>
        /// TODO
        /// </summary>
        RareUsesTimer = 0x006C,

        /// <summary>
        /// TODO
        /// </summary>
        ActdPreorderReceivedItems = 0x006D,

        /// <summary>
        /// TODO
        /// </summary>
        Afk = 0x006E,

        /// <summary>
        /// TODO
        /// </summary>
        IsGagged = 0x006F,

        /// <summary>
        /// TODO
        /// </summary>
        ProcSpellSelfTargeted = 0x0070,

        /// <summary>
        /// TODO
        /// </summary>
        IsAllegianceGagged = 0x0071,

        /// <summary>
        /// TODO
        /// </summary>
        EquipmentSetTriggerPiece = 0x0072,

        /// <summary>
        /// TODO
        /// </summary>
        Uninscribe = 0x0073,

        /// <summary>
        /// TODO
        /// </summary>
        WieldOnUse = 0x0074,

        /// <summary>
        /// TODO
        /// </summary>
        ChestClearedWhenClosed = 0x0075,

        /// <summary>
        /// TODO
        /// </summary>
        NeverAttack = 0x0076,

        /// <summary>
        /// TODO
        /// </summary>
        SuppressGenerateEffect = 0x0077,

        /// <summary>
        /// TODO
        /// </summary>
        TreasureCorpse = 0x0078,

        /// <summary>
        /// TODO
        /// </summary>
        EquipmentSetAddLevel = 0x0079,

        /// <summary>
        /// TODO
        /// </summary>
        BarberActive = 0x007A,

        /// <summary>
        /// TODO
        /// </summary>
        TopLayerPriority = 0x007B,

        /// <summary>
        /// TODO
        /// </summary>
        NoHeldItemShown = 0x007C,

        /// <summary>
        /// TODO
        /// </summary>
        LoginAtLifestone = 0x007D,

        /// <summary>
        /// TODO
        /// </summary>
        OlthoiPk = 0x007E,

        /// <summary>
        /// TODO
        /// </summary>
        Account15Days = 0x007F,

        /// <summary>
        /// TODO
        /// </summary>
        HadNoVitae = 0x0080,

        /// <summary>
        /// TODO
        /// </summary>
        NoOlthoiTalk = 0x0081,

        /// <summary>
        /// TODO
        /// </summary>
        AutowieldLeft = 0x0082,

    }

    /// <summary>
    /// The FloatPropertyID identifies a specific Character or Object float property.
    /// </summary>
    public enum FloatPropertyID : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Undef = 0x0000,

        /// <summary>
        /// TODO
        /// </summary>
        HeartbeatInterval = 0x0001,

        /// <summary>
        /// TODO
        /// </summary>
        HeartbeatTimestamp = 0x0002,

        /// <summary>
        /// TODO
        /// </summary>
        HealthRate = 0x0003,

        /// <summary>
        /// TODO
        /// </summary>
        StaminaRate = 0x0004,

        /// <summary>
        /// TODO
        /// </summary>
        ManaRate = 0x0005,

        /// <summary>
        /// TODO
        /// </summary>
        HealthUponResurrection = 0x0006,

        /// <summary>
        /// TODO
        /// </summary>
        StaminaUponResurrection = 0x0007,

        /// <summary>
        /// TODO
        /// </summary>
        ManaUponResurrection = 0x0008,

        /// <summary>
        /// TODO
        /// </summary>
        StartTime = 0x0009,

        /// <summary>
        /// TODO
        /// </summary>
        StopTime = 0x000A,

        /// <summary>
        /// TODO
        /// </summary>
        ResetInterval = 0x000B,

        /// <summary>
        /// TODO
        /// </summary>
        Shade = 0x000C,

        /// <summary>
        /// TODO
        /// </summary>
        ArmorModVsSlash = 0x000D,

        /// <summary>
        /// TODO
        /// </summary>
        ArmorModVsPierce = 0x000E,

        /// <summary>
        /// TODO
        /// </summary>
        ArmorModVsBludgeon = 0x000F,

        /// <summary>
        /// TODO
        /// </summary>
        ArmorModVsCold = 0x0010,

        /// <summary>
        /// TODO
        /// </summary>
        ArmorModVsFire = 0x0011,

        /// <summary>
        /// TODO
        /// </summary>
        ArmorModVsAcid = 0x0012,

        /// <summary>
        /// TODO
        /// </summary>
        ArmorModVsElectric = 0x0013,

        /// <summary>
        /// TODO
        /// </summary>
        CombatSpeed = 0x0014,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponLength = 0x0015,

        /// <summary>
        /// TODO
        /// </summary>
        DamageVariance = 0x0016,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentPowerMod = 0x0017,

        /// <summary>
        /// TODO
        /// </summary>
        AccuracyMod = 0x0018,

        /// <summary>
        /// TODO
        /// </summary>
        StrengthMod = 0x0019,

        /// <summary>
        /// TODO
        /// </summary>
        MaximumVelocity = 0x001A,

        /// <summary>
        /// TODO
        /// </summary>
        RotationSpeed = 0x001B,

        /// <summary>
        /// TODO
        /// </summary>
        MotionTimestamp = 0x001C,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponDefense = 0x001D,

        /// <summary>
        /// TODO
        /// </summary>
        WimpyLevel = 0x001E,

        /// <summary>
        /// TODO
        /// </summary>
        VisualAwarenessRange = 0x001F,

        /// <summary>
        /// TODO
        /// </summary>
        AuralAwarenessRange = 0x0020,

        /// <summary>
        /// TODO
        /// </summary>
        PerceptionLevel = 0x0021,

        /// <summary>
        /// TODO
        /// </summary>
        PowerupTime = 0x0022,

        /// <summary>
        /// TODO
        /// </summary>
        MaxChargeDistance = 0x0023,

        /// <summary>
        /// TODO
        /// </summary>
        ChargeSpeed = 0x0024,

        /// <summary>
        /// TODO
        /// </summary>
        BuyPrice = 0x0025,

        /// <summary>
        /// TODO
        /// </summary>
        SellPrice = 0x0026,

        /// <summary>
        /// TODO
        /// </summary>
        DefaultScale = 0x0027,

        /// <summary>
        /// TODO
        /// </summary>
        LockpickMod = 0x0028,

        /// <summary>
        /// TODO
        /// </summary>
        RegenerationInterval = 0x0029,

        /// <summary>
        /// TODO
        /// </summary>
        RegenerationTimestamp = 0x002A,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorRadius = 0x002B,

        /// <summary>
        /// TODO
        /// </summary>
        TimeToRot = 0x002C,

        /// <summary>
        /// TODO
        /// </summary>
        DeathTimestamp = 0x002D,

        /// <summary>
        /// TODO
        /// </summary>
        PkTimestamp = 0x002E,

        /// <summary>
        /// TODO
        /// </summary>
        VictimTimestamp = 0x002F,

        /// <summary>
        /// TODO
        /// </summary>
        LoginTimestamp = 0x0030,

        /// <summary>
        /// TODO
        /// </summary>
        CreationTimestamp = 0x0031,

        /// <summary>
        /// TODO
        /// </summary>
        MinimumTimeSincePk = 0x0032,

        /// <summary>
        /// TODO
        /// </summary>
        DeprecatedHousekeepingPriority = 0x0033,

        /// <summary>
        /// TODO
        /// </summary>
        AbuseLoggingTimestamp = 0x0034,

        /// <summary>
        /// TODO
        /// </summary>
        LastPortalTeleportTimestamp = 0x0035,

        /// <summary>
        /// TODO
        /// </summary>
        UseRadius = 0x0036,

        /// <summary>
        /// TODO
        /// </summary>
        HomeRadius = 0x0037,

        /// <summary>
        /// TODO
        /// </summary>
        ReleasedTimestamp = 0x0038,

        /// <summary>
        /// TODO
        /// </summary>
        MinHomeRadius = 0x0039,

        /// <summary>
        /// TODO
        /// </summary>
        Facing = 0x003A,

        /// <summary>
        /// TODO
        /// </summary>
        ResetTimestamp = 0x003B,

        /// <summary>
        /// TODO
        /// </summary>
        LogoffTimestamp = 0x003C,

        /// <summary>
        /// TODO
        /// </summary>
        EconRecoveryInterval = 0x003D,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponOffense = 0x003E,

        /// <summary>
        /// TODO
        /// </summary>
        DamageMod = 0x003F,

        /// <summary>
        /// TODO
        /// </summary>
        ResistSlash = 0x0040,

        /// <summary>
        /// TODO
        /// </summary>
        ResistPierce = 0x0041,

        /// <summary>
        /// TODO
        /// </summary>
        ResistBludgeon = 0x0042,

        /// <summary>
        /// TODO
        /// </summary>
        ResistFire = 0x0043,

        /// <summary>
        /// TODO
        /// </summary>
        ResistCold = 0x0044,

        /// <summary>
        /// TODO
        /// </summary>
        ResistAcid = 0x0045,

        /// <summary>
        /// TODO
        /// </summary>
        ResistElectric = 0x0046,

        /// <summary>
        /// TODO
        /// </summary>
        ResistHealthBoost = 0x0047,

        /// <summary>
        /// TODO
        /// </summary>
        ResistStaminaDrain = 0x0048,

        /// <summary>
        /// TODO
        /// </summary>
        ResistStaminaBoost = 0x0049,

        /// <summary>
        /// TODO
        /// </summary>
        ResistManaDrain = 0x004A,

        /// <summary>
        /// TODO
        /// </summary>
        ResistManaBoost = 0x004B,

        /// <summary>
        /// TODO
        /// </summary>
        Translucency = 0x004C,

        /// <summary>
        /// TODO
        /// </summary>
        PhysicsScriptIntensity = 0x004D,

        /// <summary>
        /// TODO
        /// </summary>
        Friction = 0x004E,

        /// <summary>
        /// TODO
        /// </summary>
        Elasticity = 0x004F,

        /// <summary>
        /// TODO
        /// </summary>
        AiUseMagicDelay = 0x0050,

        /// <summary>
        /// TODO
        /// </summary>
        ItemMinSpellcraftMod = 0x0051,

        /// <summary>
        /// TODO
        /// </summary>
        ItemMaxSpellcraftMod = 0x0052,

        /// <summary>
        /// TODO
        /// </summary>
        ItemRankProbability = 0x0053,

        /// <summary>
        /// TODO
        /// </summary>
        Shade2 = 0x0054,

        /// <summary>
        /// TODO
        /// </summary>
        Shade3 = 0x0055,

        /// <summary>
        /// TODO
        /// </summary>
        Shade4 = 0x0056,

        /// <summary>
        /// TODO
        /// </summary>
        ItemEfficiency = 0x0057,

        /// <summary>
        /// TODO
        /// </summary>
        ItemManaUpdateTimestamp = 0x0058,

        /// <summary>
        /// TODO
        /// </summary>
        SpellGestureSpeedMod = 0x0059,

        /// <summary>
        /// TODO
        /// </summary>
        SpellStanceSpeedMod = 0x005A,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceAppraisalTimestamp = 0x005B,

        /// <summary>
        /// TODO
        /// </summary>
        PowerLevel = 0x005C,

        /// <summary>
        /// TODO
        /// </summary>
        AccuracyLevel = 0x005D,

        /// <summary>
        /// TODO
        /// </summary>
        AttackAngle = 0x005E,

        /// <summary>
        /// TODO
        /// </summary>
        AttackTimestamp = 0x005F,

        /// <summary>
        /// TODO
        /// </summary>
        CheckpointTimestamp = 0x0060,

        /// <summary>
        /// TODO
        /// </summary>
        SoldTimestamp = 0x0061,

        /// <summary>
        /// TODO
        /// </summary>
        UseTimestamp = 0x0062,

        /// <summary>
        /// TODO
        /// </summary>
        UseLockTimestamp = 0x0063,

        /// <summary>
        /// TODO
        /// </summary>
        HealkitMod = 0x0064,

        /// <summary>
        /// TODO
        /// </summary>
        FrozenTimestamp = 0x0065,

        /// <summary>
        /// TODO
        /// </summary>
        HealthRateMod = 0x0066,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceSwearTimestamp = 0x0067,

        /// <summary>
        /// TODO
        /// </summary>
        ObviousRadarRange = 0x0068,

        /// <summary>
        /// TODO
        /// </summary>
        HotspotCycleTime = 0x0069,

        /// <summary>
        /// TODO
        /// </summary>
        HotspotCycleTimeVariance = 0x006A,

        /// <summary>
        /// TODO
        /// </summary>
        SpamTimestamp = 0x006B,

        /// <summary>
        /// TODO
        /// </summary>
        SpamRate = 0x006C,

        /// <summary>
        /// TODO
        /// </summary>
        BondWieldedTreasure = 0x006D,

        /// <summary>
        /// TODO
        /// </summary>
        BulkMod = 0x006E,

        /// <summary>
        /// TODO
        /// </summary>
        SizeMod = 0x006F,

        /// <summary>
        /// TODO
        /// </summary>
        GagTimestamp = 0x0070,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorUpdateTimestamp = 0x0071,

        /// <summary>
        /// TODO
        /// </summary>
        DeathSpamTimestamp = 0x0072,

        /// <summary>
        /// TODO
        /// </summary>
        DeathSpamRate = 0x0073,

        /// <summary>
        /// TODO
        /// </summary>
        WildAttackProbability = 0x0074,

        /// <summary>
        /// TODO
        /// </summary>
        FocusedProbability = 0x0075,

        /// <summary>
        /// TODO
        /// </summary>
        CrashAndTurnProbability = 0x0076,

        /// <summary>
        /// TODO
        /// </summary>
        CrashAndTurnRadius = 0x0077,

        /// <summary>
        /// TODO
        /// </summary>
        CrashAndTurnBias = 0x0078,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorInitialDelay = 0x0079,

        /// <summary>
        /// TODO
        /// </summary>
        AiAcquireHealth = 0x007A,

        /// <summary>
        /// TODO
        /// </summary>
        AiAcquireStamina = 0x007B,

        /// <summary>
        /// TODO
        /// </summary>
        AiAcquireMana = 0x007C,

        /// <summary>
        /// TODO
        /// </summary>
        ResistHealthDrain = 0x007D,

        /// <summary>
        /// TODO
        /// </summary>
        LifestoneProtectionTimestamp = 0x007E,

        /// <summary>
        /// TODO
        /// </summary>
        AiCounteractEnchantment = 0x007F,

        /// <summary>
        /// TODO
        /// </summary>
        AiDispelEnchantment = 0x0080,

        /// <summary>
        /// TODO
        /// </summary>
        TradeTimestamp = 0x0081,

        /// <summary>
        /// TODO
        /// </summary>
        AiTargetedDetectionRadius = 0x0082,

        /// <summary>
        /// TODO
        /// </summary>
        EmotePriority = 0x0083,

        /// <summary>
        /// TODO
        /// </summary>
        LastTeleportStartTimestamp = 0x0084,

        /// <summary>
        /// TODO
        /// </summary>
        EventSpamTimestamp = 0x0085,

        /// <summary>
        /// TODO
        /// </summary>
        EventSpamRate = 0x0086,

        /// <summary>
        /// TODO
        /// </summary>
        InventoryOffset = 0x0087,

        /// <summary>
        /// TODO
        /// </summary>
        CriticalMultiplier = 0x0088,

        /// <summary>
        /// TODO
        /// </summary>
        ManaStoneDestroyChance = 0x0089,

        /// <summary>
        /// TODO
        /// </summary>
        SlayerDamageBonus = 0x008A,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceInfoSpamTimestamp = 0x008B,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceInfoSpamRate = 0x008C,

        /// <summary>
        /// TODO
        /// </summary>
        NextSpellcastTimestamp = 0x008D,

        /// <summary>
        /// TODO
        /// </summary>
        AppraisalRequestedTimestamp = 0x008E,

        /// <summary>
        /// TODO
        /// </summary>
        AppraisalHeartbeatDueTimestamp = 0x008F,

        /// <summary>
        /// TODO
        /// </summary>
        ManaConversionMod = 0x0090,

        /// <summary>
        /// TODO
        /// </summary>
        LastPkAttackTimestamp = 0x0091,

        /// <summary>
        /// TODO
        /// </summary>
        FellowshipUpdateTimestamp = 0x0092,

        /// <summary>
        /// TODO
        /// </summary>
        CriticalFrequency = 0x0093,

        /// <summary>
        /// TODO
        /// </summary>
        LimboStartTimestamp = 0x0094,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponMissileDefense = 0x0095,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponMagicDefense = 0x0096,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreShield = 0x0097,

        /// <summary>
        /// TODO
        /// </summary>
        ElementalDamageMod = 0x0098,

        /// <summary>
        /// TODO
        /// </summary>
        StartMissileAttackTimestamp = 0x0099,

        /// <summary>
        /// TODO
        /// </summary>
        LastRareUsedTimestamp = 0x009A,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreArmor = 0x009B,

        /// <summary>
        /// TODO
        /// </summary>
        ProcSpellRate = 0x009C,

        /// <summary>
        /// TODO
        /// </summary>
        ResistanceModifier = 0x009D,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceGagTimestamp = 0x009E,

        /// <summary>
        /// TODO
        /// </summary>
        AbsorbMagicDamage = 0x009F,

        /// <summary>
        /// TODO
        /// </summary>
        CachedMaxAbsorbMagicDamage = 0x00A0,

        /// <summary>
        /// TODO
        /// </summary>
        GagDuration = 0x00A1,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceGagDuration = 0x00A2,

        /// <summary>
        /// TODO
        /// </summary>
        GlobalXpMod = 0x00A3,

        /// <summary>
        /// TODO
        /// </summary>
        HealingModifier = 0x00A4,

        /// <summary>
        /// TODO
        /// </summary>
        ArmorModVsNether = 0x00A5,

        /// <summary>
        /// TODO
        /// </summary>
        ResistNether = 0x00A6,

        /// <summary>
        /// TODO
        /// </summary>
        CooldownDuration = 0x00A7,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponAuraOffense = 0x00A8,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponAuraDefense = 0x00A9,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponAuraElemental = 0x00AA,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponAuraManaConv = 0x00AB,

    }

    /// <summary>
    /// The StringPropertyID identifies a specific Character or Object string property.
    /// </summary>
    public enum StringPropertyID : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Undef = 0x0000,

        /// <summary>
        /// TODO
        /// </summary>
        Name = 0x0001,

        /// <summary>
        /// TODO
        /// </summary>
        Title = 0x0002,

        /// <summary>
        /// TODO
        /// </summary>
        Sex = 0x0003,

        /// <summary>
        /// TODO
        /// </summary>
        HeritageGroup = 0x0004,

        /// <summary>
        /// TODO
        /// </summary>
        Template = 0x0005,

        /// <summary>
        /// TODO
        /// </summary>
        AttackersName = 0x0006,

        /// <summary>
        /// TODO
        /// </summary>
        Inscription = 0x0007,

        /// <summary>
        /// TODO
        /// </summary>
        ScribeName = 0x0008,

        /// <summary>
        /// TODO
        /// </summary>
        VendorsName = 0x0009,

        /// <summary>
        /// TODO
        /// </summary>
        Fellowship = 0x000A,

        /// <summary>
        /// TODO
        /// </summary>
        MonarchsName = 0x000B,

        /// <summary>
        /// TODO
        /// </summary>
        LockCode = 0x000C,

        /// <summary>
        /// TODO
        /// </summary>
        KeyCode = 0x000D,

        /// <summary>
        /// TODO
        /// </summary>
        Use = 0x000E,

        /// <summary>
        /// TODO
        /// </summary>
        ShortDesc = 0x000F,

        /// <summary>
        /// TODO
        /// </summary>
        LongDesc = 0x0010,

        /// <summary>
        /// TODO
        /// </summary>
        ActivationTalk = 0x0011,

        /// <summary>
        /// TODO
        /// </summary>
        UseMessage = 0x0012,

        /// <summary>
        /// TODO
        /// </summary>
        ItemHeritageGroupRestriction = 0x0013,

        /// <summary>
        /// TODO
        /// </summary>
        PluralName = 0x0014,

        /// <summary>
        /// TODO
        /// </summary>
        MonarchsTitle = 0x0015,

        /// <summary>
        /// TODO
        /// </summary>
        ActivationFailure = 0x0016,

        /// <summary>
        /// TODO
        /// </summary>
        ScribeAccount = 0x0017,

        /// <summary>
        /// TODO
        /// </summary>
        TownName = 0x0018,

        /// <summary>
        /// TODO
        /// </summary>
        CraftsmanName = 0x0019,

        /// <summary>
        /// TODO
        /// </summary>
        UsePkServerError = 0x001A,

        /// <summary>
        /// TODO
        /// </summary>
        ScoreCachedText = 0x001B,

        /// <summary>
        /// TODO
        /// </summary>
        ScoreDefaultEntryFormat = 0x001C,

        /// <summary>
        /// TODO
        /// </summary>
        ScoreFirstEntryFormat = 0x001D,

        /// <summary>
        /// TODO
        /// </summary>
        ScoreLastEntryFormat = 0x001E,

        /// <summary>
        /// TODO
        /// </summary>
        ScoreOnlyEntryFormat = 0x001F,

        /// <summary>
        /// TODO
        /// </summary>
        ScoreNoEntry = 0x0020,

        /// <summary>
        /// TODO
        /// </summary>
        Quest = 0x0021,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorEvent = 0x0022,

        /// <summary>
        /// TODO
        /// </summary>
        PatronsTitle = 0x0023,

        /// <summary>
        /// TODO
        /// </summary>
        HouseOwnerName = 0x0024,

        /// <summary>
        /// TODO
        /// </summary>
        QuestRestriction = 0x0025,

        /// <summary>
        /// TODO
        /// </summary>
        AppraisalPortalDestination = 0x0026,

        /// <summary>
        /// TODO
        /// </summary>
        TinkerName = 0x0027,

        /// <summary>
        /// TODO
        /// </summary>
        ImbuerName = 0x0028,

        /// <summary>
        /// TODO
        /// </summary>
        HouseOwnerAccount = 0x0029,

        /// <summary>
        /// TODO
        /// </summary>
        DisplayName = 0x002A,

        /// <summary>
        /// TODO
        /// </summary>
        DateOfBirth = 0x002B,

        /// <summary>
        /// TODO
        /// </summary>
        ThirdPartyApi = 0x002C,

        /// <summary>
        /// TODO
        /// </summary>
        KillQuest = 0x002D,

        /// <summary>
        /// TODO
        /// </summary>
        Afk = 0x002E,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceName = 0x002F,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationAddQuest = 0x0030,

        /// <summary>
        /// TODO
        /// </summary>
        KillQuest2 = 0x0031,

        /// <summary>
        /// TODO
        /// </summary>
        KillQuest3 = 0x0032,

        /// <summary>
        /// TODO
        /// </summary>
        UseSendsSignal = 0x0033,

        /// <summary>
        /// TODO
        /// </summary>
        GearPlatingName = 0x0034,

    }

    /// <summary>
    /// The DataPropertyId identifies a specific Character or Object data property.
    /// </summary>
    public enum DataPropertyID : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Undef = 0x0000,

        /// <summary>
        /// TODO
        /// </summary>
        Setup = 0x0001,

        /// <summary>
        /// TODO
        /// </summary>
        MotionTable = 0x0002,

        /// <summary>
        /// TODO
        /// </summary>
        SoundTable = 0x0003,

        /// <summary>
        /// TODO
        /// </summary>
        CombatTable = 0x0004,

        /// <summary>
        /// TODO
        /// </summary>
        QualityFilter = 0x0005,

        /// <summary>
        /// TODO
        /// </summary>
        PaletteBase = 0x0006,

        /// <summary>
        /// TODO
        /// </summary>
        ClothingBase = 0x0007,

        /// <summary>
        /// TODO
        /// </summary>
        Icon = 0x0008,

        /// <summary>
        /// TODO
        /// </summary>
        EyesTexture = 0x0009,

        /// <summary>
        /// TODO
        /// </summary>
        NoseTexture = 0x000A,

        /// <summary>
        /// TODO
        /// </summary>
        MouthTexture = 0x000B,

        /// <summary>
        /// TODO
        /// </summary>
        DefaultEyesTexture = 0x000C,

        /// <summary>
        /// TODO
        /// </summary>
        DefaultNoseTexture = 0x000D,

        /// <summary>
        /// TODO
        /// </summary>
        DefaultMouthTexture = 0x000E,

        /// <summary>
        /// TODO
        /// </summary>
        HairPalette = 0x000F,

        /// <summary>
        /// TODO
        /// </summary>
        EyesPalette = 0x0010,

        /// <summary>
        /// TODO
        /// </summary>
        SkinPalette = 0x0011,

        /// <summary>
        /// TODO
        /// </summary>
        HeadObject = 0x0012,

        /// <summary>
        /// TODO
        /// </summary>
        ActivationAnimation = 0x0013,

        /// <summary>
        /// TODO
        /// </summary>
        InitMotion = 0x0014,

        /// <summary>
        /// TODO
        /// </summary>
        ActivationSound = 0x0015,

        /// <summary>
        /// TODO
        /// </summary>
        PhysicsEffectTable = 0x0016,

        /// <summary>
        /// TODO
        /// </summary>
        UseSound = 0x0017,

        /// <summary>
        /// TODO
        /// </summary>
        UseTargetAnimation = 0x0018,

        /// <summary>
        /// TODO
        /// </summary>
        UseTargetSuccessAnimation = 0x0019,

        /// <summary>
        /// TODO
        /// </summary>
        UseTargetFailureAnimation = 0x001A,

        /// <summary>
        /// TODO
        /// </summary>
        UseUserAnimation = 0x001B,

        /// <summary>
        /// TODO
        /// </summary>
        Spell = 0x001C,

        /// <summary>
        /// TODO
        /// </summary>
        SpellComponent = 0x001D,

        /// <summary>
        /// TODO
        /// </summary>
        PhysicsScript = 0x001E,

        /// <summary>
        /// TODO
        /// </summary>
        LinkedPortalOne = 0x001F,

        /// <summary>
        /// TODO
        /// </summary>
        WieldedTreasureType = 0x0020,

        /// <summary>
        /// TODO
        /// </summary>
        UnknownGuessedname = 0x0021,

        /// <summary>
        /// TODO
        /// </summary>
        UnknownGuessedname2 = 0x0022,

        /// <summary>
        /// TODO
        /// </summary>
        DeathTreasureType = 0x0023,

        /// <summary>
        /// TODO
        /// </summary>
        MutateFilter = 0x0024,

        /// <summary>
        /// TODO
        /// </summary>
        ItemSkillLimit = 0x0025,

        /// <summary>
        /// TODO
        /// </summary>
        UseCreateItem = 0x0026,

        /// <summary>
        /// TODO
        /// </summary>
        DeathSpell = 0x0027,

        /// <summary>
        /// TODO
        /// </summary>
        VendorsClassId = 0x0028,

        /// <summary>
        /// TODO
        /// </summary>
        ItemSpecializedOnly = 0x0029,

        /// <summary>
        /// TODO
        /// </summary>
        HouseId = 0x002A,

        /// <summary>
        /// TODO
        /// </summary>
        AccountHouseId = 0x002B,

        /// <summary>
        /// TODO
        /// </summary>
        RestrictionEffect = 0x002C,

        /// <summary>
        /// TODO
        /// </summary>
        CreationMutationFilter = 0x002D,

        /// <summary>
        /// TODO
        /// </summary>
        TsysMutationFilter = 0x002E,

        /// <summary>
        /// TODO
        /// </summary>
        LastPortal = 0x002F,

        /// <summary>
        /// TODO
        /// </summary>
        LinkedPortalTwo = 0x0030,

        /// <summary>
        /// TODO
        /// </summary>
        OriginalPortal = 0x0031,

        /// <summary>
        /// TODO
        /// </summary>
        IconOverlay = 0x0032,

        /// <summary>
        /// TODO
        /// </summary>
        IconOverlaySecondary = 0x0033,

        /// <summary>
        /// TODO
        /// </summary>
        IconUnderlay = 0x0034,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationMutationFilter = 0x0035,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationEffect = 0x0036,

        /// <summary>
        /// TODO
        /// </summary>
        ProcSpell = 0x0037,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationCreateItem = 0x0038,

        /// <summary>
        /// TODO
        /// </summary>
        AlternateCurrency = 0x0039,

        /// <summary>
        /// TODO
        /// </summary>
        BlueSurgeSpell = 0x003A,

        /// <summary>
        /// TODO
        /// </summary>
        YellowSurgeSpell = 0x003B,

        /// <summary>
        /// TODO
        /// </summary>
        RedSurgeSpell = 0x003C,

        /// <summary>
        /// TODO
        /// </summary>
        OlthoiDeathTreasureType = 0x003D,

    }

    /// <summary>
    /// The InstancePropertyID identifies a specific Character or Object instance property.
    /// </summary>
    public enum InstancePropertyID : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Undef = 0x0000,

        /// <summary>
        /// TODO
        /// </summary>
        Owner = 0x0001,

        /// <summary>
        /// TODO
        /// </summary>
        Container = 0x0002,

        /// <summary>
        /// TODO
        /// </summary>
        Wielder = 0x0003,

        /// <summary>
        /// TODO
        /// </summary>
        Freezer = 0x0004,

        /// <summary>
        /// TODO
        /// </summary>
        Viewer = 0x0005,

        /// <summary>
        /// TODO
        /// </summary>
        Generator = 0x0006,

        /// <summary>
        /// TODO
        /// </summary>
        Scribe = 0x0007,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentCombatTarget = 0x0008,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentEnemy = 0x0009,

        /// <summary>
        /// TODO
        /// </summary>
        ProjectileLauncher = 0x000A,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentAttacker = 0x000B,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentDamager = 0x000C,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentFollowTarget = 0x000D,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentAppraisalTarget = 0x000E,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentFellowshipAppraisalTarget = 0x000F,

        /// <summary>
        /// TODO
        /// </summary>
        ActivationTarget = 0x0010,

        /// <summary>
        /// TODO
        /// </summary>
        Creator = 0x0011,

        /// <summary>
        /// TODO
        /// </summary>
        Victim = 0x0012,

        /// <summary>
        /// TODO
        /// </summary>
        Killer = 0x0013,

        /// <summary>
        /// TODO
        /// </summary>
        Vendor = 0x0014,

        /// <summary>
        /// TODO
        /// </summary>
        Customer = 0x0015,

        /// <summary>
        /// TODO
        /// </summary>
        Bonded = 0x0016,

        /// <summary>
        /// TODO
        /// </summary>
        Wounder = 0x0017,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance = 0x0018,

        /// <summary>
        /// TODO
        /// </summary>
        Patron = 0x0019,

        /// <summary>
        /// TODO
        /// </summary>
        Monarch = 0x001A,

        /// <summary>
        /// TODO
        /// </summary>
        CombatTarget = 0x001B,

        /// <summary>
        /// TODO
        /// </summary>
        HealthQueryTarget = 0x001C,

        /// <summary>
        /// TODO
        /// </summary>
        LastUnlocker = 0x001D,

        /// <summary>
        /// TODO
        /// </summary>
        CrashAndTurnTarget = 0x001E,

        /// <summary>
        /// TODO
        /// </summary>
        AllowedActivator = 0x001F,

        /// <summary>
        /// TODO
        /// </summary>
        HouseOwner = 0x0020,

        /// <summary>
        /// TODO
        /// </summary>
        House = 0x0021,

        /// <summary>
        /// TODO
        /// </summary>
        Slumlord = 0x0022,

        /// <summary>
        /// TODO
        /// </summary>
        ManaQueryTarget = 0x0023,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentGame = 0x0024,

        /// <summary>
        /// TODO
        /// </summary>
        RequestedAppraisalTarget = 0x0025,

        /// <summary>
        /// TODO
        /// </summary>
        AllowedWielder = 0x0026,

        /// <summary>
        /// TODO
        /// </summary>
        AssignedTarget = 0x0027,

        /// <summary>
        /// TODO
        /// </summary>
        LimboSource = 0x0028,

        /// <summary>
        /// TODO
        /// </summary>
        Snooper = 0x0029,

        /// <summary>
        /// TODO
        /// </summary>
        TeleportedCharacter = 0x002A,

        /// <summary>
        /// TODO
        /// </summary>
        Pet = 0x002B,

        /// <summary>
        /// TODO
        /// </summary>
        PetOwner = 0x002C,

        /// <summary>
        /// TODO
        /// </summary>
        PetDevice = 0x002D,

    }

    /// <summary>
    /// The PositionPropertyID identifies a specific Character or Object position property.
    /// </summary>
    public enum PositionPropertyID : uint {
        /// <summary>
        /// Last Corpse Location
        /// </summary>
        u_0x0E = 0x0E,

    }

    /// <summary>
    /// The SkillID identifies a specific Character skill.
    /// </summary>
    public enum SkillID : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Axe = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        Bow = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        Crossbow = 0x03,

        /// <summary>
        /// TODO
        /// </summary>
        Dagger = 0x04,

        /// <summary>
        /// TODO
        /// </summary>
        Mace = 0x05,

        /// <summary>
        /// TODO
        /// </summary>
        MeleeDefense = 0x06,

        /// <summary>
        /// TODO
        /// </summary>
        MissileDefense = 0x07,

        /// <summary>
        /// TODO
        /// </summary>
        Sling = 0x08,

        /// <summary>
        /// TODO
        /// </summary>
        Spear = 0x09,

        /// <summary>
        /// TODO
        /// </summary>
        Staff = 0x0A,

        /// <summary>
        /// TODO
        /// </summary>
        Sword = 0x0B,

        /// <summary>
        /// TODO
        /// </summary>
        ThrownWeapons = 0x0C,

        /// <summary>
        /// TODO
        /// </summary>
        UnarmedCombat = 0x0D,

        /// <summary>
        /// TODO
        /// </summary>
        ArcaneLore = 0x0E,

        /// <summary>
        /// TODO
        /// </summary>
        MagicDefense = 0x0F,

        /// <summary>
        /// TODO
        /// </summary>
        ManaConversion = 0x10,

        /// <summary>
        /// TODO
        /// </summary>
        Spellcraft = 0x11,

        /// <summary>
        /// TODO
        /// </summary>
        ItemTinkering = 0x12,

        /// <summary>
        /// TODO
        /// </summary>
        AssessPerson = 0x13,

        /// <summary>
        /// TODO
        /// </summary>
        Deception = 0x14,

        /// <summary>
        /// TODO
        /// </summary>
        Healing = 0x15,

        /// <summary>
        /// TODO
        /// </summary>
        Jump = 0x16,

        /// <summary>
        /// TODO
        /// </summary>
        Lockpick = 0x17,

        /// <summary>
        /// TODO
        /// </summary>
        Run = 0x18,

        /// <summary>
        /// TODO
        /// </summary>
        Awareness = 0x19,

        /// <summary>
        /// TODO
        /// </summary>
        ArmorRepair = 0x1A,

        /// <summary>
        /// TODO
        /// </summary>
        AssessCreature = 0x1B,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponTinkering = 0x1C,

        /// <summary>
        /// TODO
        /// </summary>
        ArmorTinkering = 0x1D,

        /// <summary>
        /// TODO
        /// </summary>
        MagicItemTinkering = 0x1E,

        /// <summary>
        /// TODO
        /// </summary>
        CreatureEnchantment = 0x1F,

        /// <summary>
        /// TODO
        /// </summary>
        ItemEnchantment = 0x20,

        /// <summary>
        /// TODO
        /// </summary>
        LifeMagic = 0x21,

        /// <summary>
        /// TODO
        /// </summary>
        WarMagic = 0x22,

        /// <summary>
        /// TODO
        /// </summary>
        Leadership = 0x23,

        /// <summary>
        /// TODO
        /// </summary>
        Loyalty = 0x24,

        /// <summary>
        /// TODO
        /// </summary>
        Fletching = 0x25,

        /// <summary>
        /// TODO
        /// </summary>
        Alchemy = 0x26,

        /// <summary>
        /// TODO
        /// </summary>
        Cooking = 0x27,

        /// <summary>
        /// TODO
        /// </summary>
        Salvaging = 0x28,

        /// <summary>
        /// TODO
        /// </summary>
        TwoHandedCombat = 0x29,

        /// <summary>
        /// TODO
        /// </summary>
        Gearcraft = 0x2A,

        /// <summary>
        /// TODO
        /// </summary>
        VoidMagic = 0x2B,

        /// <summary>
        /// TODO
        /// </summary>
        HeavyWeapons = 0x2C,

        /// <summary>
        /// TODO
        /// </summary>
        LightWeapons = 0x2D,

        /// <summary>
        /// TODO
        /// </summary>
        FinesseWeapons = 0x2E,

        /// <summary>
        /// TODO
        /// </summary>
        MissleWeapons = 0x2F,

        /// <summary>
        /// TODO
        /// </summary>
        DualWield = 0x31,

        /// <summary>
        /// TODO
        /// </summary>
        Recklessness = 0x32,

        /// <summary>
        /// TODO
        /// </summary>
        SneakAttack = 0x33,

        /// <summary>
        /// TODO
        /// </summary>
        DirtyFighting = 0x34,

        /// <summary>
        /// TODO
        /// </summary>
        Challenge = 0x35,

        /// <summary>
        /// TODO
        /// </summary>
        Summoning = 0x36,

    }

    /// <summary>
    /// The SkillState identifies whether a skill is untrained, trained or specialized.
    /// </summary>
    public enum SkillState : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Untrained = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        Trained = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        Specialized = 0x03,

    }

    /// <summary>
    /// The EmoteType identifies the type of emote action
    /// </summary>
    public enum EmoteType : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Invalid_EmoteType = 0x00,

        /// <summary>
        /// TODO
        /// </summary>
        Invalid_VendorEmoteType = 0x00,

        /// <summary>
        /// TODO
        /// </summary>
        Act_EmoteType = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        AwardXP_EmoteType = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        Give_EmoteType = 0x03,

        /// <summary>
        /// TODO
        /// </summary>
        MoveHome_EmoteType = 0x04,

        /// <summary>
        /// TODO
        /// </summary>
        Motion_EmoteType = 0x05,

        /// <summary>
        /// TODO
        /// </summary>
        Move_EmoteType = 0x06,

        /// <summary>
        /// TODO
        /// </summary>
        PhysScript_EmoteType = 0x07,

        /// <summary>
        /// TODO
        /// </summary>
        Say_EmoteType = 0x08,

        /// <summary>
        /// TODO
        /// </summary>
        Sound_EmoteType = 0x09,

        /// <summary>
        /// TODO
        /// </summary>
        Tell_EmoteType = 0x0A,

        /// <summary>
        /// TODO
        /// </summary>
        Turn_EmoteType = 0x0B,

        /// <summary>
        /// TODO
        /// </summary>
        TurnToTarget_EmoteType = 0x0C,

        /// <summary>
        /// TODO
        /// </summary>
        TextDirect_EmoteType = 0x0D,

        /// <summary>
        /// TODO
        /// </summary>
        CastSpell_EmoteType = 0x0E,

        /// <summary>
        /// TODO
        /// </summary>
        Activate_EmoteType = 0x0F,

        /// <summary>
        /// TODO
        /// </summary>
        WorldBroadcast_EmoteType = 0x10,

        /// <summary>
        /// TODO
        /// </summary>
        LocalBroadcast_EmoteType = 0x11,

        /// <summary>
        /// TODO
        /// </summary>
        DirectBroadcast_EmoteType = 0x12,

        /// <summary>
        /// TODO
        /// </summary>
        CastSpellInstant_EmoteType = 0x13,

        /// <summary>
        /// TODO
        /// </summary>
        UpdateQuest_EmoteType = 0x14,

        /// <summary>
        /// TODO
        /// </summary>
        InqQuest_EmoteType = 0x15,

        /// <summary>
        /// TODO
        /// </summary>
        StampQuest_EmoteType = 0x16,

        /// <summary>
        /// TODO
        /// </summary>
        StartEvent_EmoteType = 0x17,

        /// <summary>
        /// TODO
        /// </summary>
        StopEvent_EmoteType = 0x18,

        /// <summary>
        /// TODO
        /// </summary>
        BLog_EmoteType = 0x19,

        /// <summary>
        /// TODO
        /// </summary>
        AdminSpam_EmoteType = 0x1A,

        /// <summary>
        /// TODO
        /// </summary>
        TeachSpell_EmoteType = 0x1B,

        /// <summary>
        /// TODO
        /// </summary>
        AwardSkillXP_EmoteType = 0x1C,

        /// <summary>
        /// TODO
        /// </summary>
        AwardSkillPoints_EmoteType = 0x1D,

        /// <summary>
        /// TODO
        /// </summary>
        InqQuestSolves_EmoteType = 0x1E,

        /// <summary>
        /// TODO
        /// </summary>
        EraseQuest_EmoteType = 0x1F,

        /// <summary>
        /// TODO
        /// </summary>
        DecrementQuest_EmoteType = 0x20,

        /// <summary>
        /// TODO
        /// </summary>
        IncrementQuest_EmoteType = 0x21,

        /// <summary>
        /// TODO
        /// </summary>
        AddCharacterTitle_EmoteType = 0x22,

        /// <summary>
        /// TODO
        /// </summary>
        InqBoolStat_EmoteType = 0x23,

        /// <summary>
        /// TODO
        /// </summary>
        InqIntStat_EmoteType = 0x24,

        /// <summary>
        /// TODO
        /// </summary>
        InqFloatStat_EmoteType = 0x25,

        /// <summary>
        /// TODO
        /// </summary>
        InqStringStat_EmoteType = 0x26,

        /// <summary>
        /// TODO
        /// </summary>
        InqAttributeStat_EmoteType = 0x27,

        /// <summary>
        /// TODO
        /// </summary>
        InqRawAttributeStat_EmoteType = 0x28,

        /// <summary>
        /// TODO
        /// </summary>
        InqSecondaryAttributeStat_EmoteType = 0x29,

        /// <summary>
        /// TODO
        /// </summary>
        InqRawSecondaryAttributeStat_EmoteType = 0x2A,

        /// <summary>
        /// TODO
        /// </summary>
        InqSkillStat_EmoteType = 0x2B,

        /// <summary>
        /// TODO
        /// </summary>
        InqRawSkillStat_EmoteType = 0x2C,

        /// <summary>
        /// TODO
        /// </summary>
        InqSkillTrained_EmoteType = 0x2D,

        /// <summary>
        /// TODO
        /// </summary>
        InqSkillSpecialized_EmoteType = 0x2E,

        /// <summary>
        /// TODO
        /// </summary>
        AwardTrainingCredits_EmoteType = 0x2F,

        /// <summary>
        /// TODO
        /// </summary>
        InflictVitaePenalty_EmoteType = 0x30,

        /// <summary>
        /// TODO
        /// </summary>
        AwardLevelProportionalXP_EmoteType = 0x31,

        /// <summary>
        /// TODO
        /// </summary>
        AwardLevelProportionalSkillXP_EmoteType = 0x32,

        /// <summary>
        /// TODO
        /// </summary>
        InqEvent_EmoteType = 0x33,

        /// <summary>
        /// TODO
        /// </summary>
        ForceMotion_EmoteType = 0x34,

        /// <summary>
        /// TODO
        /// </summary>
        SetIntStat_EmoteType = 0x35,

        /// <summary>
        /// TODO
        /// </summary>
        IncrementIntStat_EmoteType = 0x36,

        /// <summary>
        /// TODO
        /// </summary>
        DecrementIntStat_EmoteType = 0x37,

        /// <summary>
        /// TODO
        /// </summary>
        CreateTreasure_EmoteType = 0x38,

        /// <summary>
        /// TODO
        /// </summary>
        ResetHomePosition_EmoteType = 0x39,

        /// <summary>
        /// TODO
        /// </summary>
        InqFellowQuest_EmoteType = 0x3A,

        /// <summary>
        /// TODO
        /// </summary>
        InqFellowNum_EmoteType = 0x3B,

        /// <summary>
        /// TODO
        /// </summary>
        UpdateFellowQuest_EmoteType = 0x3C,

        /// <summary>
        /// TODO
        /// </summary>
        StampFellowQuest_EmoteType = 0x3D,

        /// <summary>
        /// TODO
        /// </summary>
        AwardNoShareXP_EmoteType = 0x3E,

        /// <summary>
        /// TODO
        /// </summary>
        SetSanctuaryPosition_EmoteType = 0x3F,

        /// <summary>
        /// TODO
        /// </summary>
        TellFellow_EmoteType = 0x40,

        /// <summary>
        /// TODO
        /// </summary>
        FellowBroadcast_EmoteType = 0x41,

        /// <summary>
        /// TODO
        /// </summary>
        LockFellow_EmoteType = 0x42,

        /// <summary>
        /// TODO
        /// </summary>
        Goto_EmoteType = 0x43,

        /// <summary>
        /// TODO
        /// </summary>
        PopUp_EmoteType = 0x44,

        /// <summary>
        /// TODO
        /// </summary>
        SetBoolStat_EmoteType = 0x45,

        /// <summary>
        /// TODO
        /// </summary>
        SetQuestCompletions_EmoteType = 0x46,

        /// <summary>
        /// TODO
        /// </summary>
        InqNumCharacterTitles_EmoteType = 0x47,

        /// <summary>
        /// TODO
        /// </summary>
        Generate_EmoteType = 0x48,

        /// <summary>
        /// TODO
        /// </summary>
        PetCastSpellOnOwner_EmoteType = 0x49,

        /// <summary>
        /// TODO
        /// </summary>
        TakeItems_EmoteType = 0x4A,

        /// <summary>
        /// TODO
        /// </summary>
        InqYesNo_EmoteType = 0x4B,

        /// <summary>
        /// TODO
        /// </summary>
        InqOwnsItems_EmoteType = 0x4C,

        /// <summary>
        /// TODO
        /// </summary>
        DeleteSelf_EmoteType = 0x4D,

        /// <summary>
        /// TODO
        /// </summary>
        KillSelf_EmoteType = 0x4E,

        /// <summary>
        /// TODO
        /// </summary>
        UpdateMyQuest_EmoteType = 0x4F,

        /// <summary>
        /// TODO
        /// </summary>
        InqMyQuest_EmoteType = 0x50,

        /// <summary>
        /// TODO
        /// </summary>
        StampMyQuest_EmoteType = 0x51,

        /// <summary>
        /// TODO
        /// </summary>
        InqMyQuestSolves_EmoteType = 0x52,

        /// <summary>
        /// TODO
        /// </summary>
        EraseMyQuest_EmoteType = 0x53,

        /// <summary>
        /// TODO
        /// </summary>
        DecrementMyQuest_EmoteType = 0x54,

        /// <summary>
        /// TODO
        /// </summary>
        IncrementMyQuest_EmoteType = 0x55,

        /// <summary>
        /// TODO
        /// </summary>
        SetMyQuestCompletions_EmoteType = 0x56,

        /// <summary>
        /// TODO
        /// </summary>
        MoveToPos_EmoteType = 0x57,

        /// <summary>
        /// TODO
        /// </summary>
        LocalSignal_EmoteType = 0x58,

        /// <summary>
        /// TODO
        /// </summary>
        InqPackSpace_EmoteType = 0x59,

        /// <summary>
        /// TODO
        /// </summary>
        RemoveVitaePenalty_EmoteType = 0x5A,

        /// <summary>
        /// TODO
        /// </summary>
        SetEyeTexture_EmoteType = 0x5B,

        /// <summary>
        /// TODO
        /// </summary>
        SetEyePalette_EmoteType = 0x5C,

        /// <summary>
        /// TODO
        /// </summary>
        SetNoseTexture_EmoteType = 0x5D,

        /// <summary>
        /// TODO
        /// </summary>
        SetNosePalette_EmoteType = 0x5E,

        /// <summary>
        /// TODO
        /// </summary>
        SetMouthTexture_EmoteType = 0x5F,

        /// <summary>
        /// TODO
        /// </summary>
        SetMouthPalette_EmoteType = 0x60,

        /// <summary>
        /// TODO
        /// </summary>
        SetHeadObject_EmoteType = 0x61,

        /// <summary>
        /// TODO
        /// </summary>
        SetHeadPalette_EmoteType = 0x62,

        /// <summary>
        /// TODO
        /// </summary>
        TeleportTarget_EmoteType = 0x63,

        /// <summary>
        /// TODO
        /// </summary>
        TeleportSelf_EmoteType = 0x64,

        /// <summary>
        /// TODO
        /// </summary>
        StartBarber_EmoteType = 0x65,

        /// <summary>
        /// TODO
        /// </summary>
        InqQuestBitsOn_EmoteType = 0x66,

        /// <summary>
        /// TODO
        /// </summary>
        InqQuestBitsOff_EmoteType = 0x67,

        /// <summary>
        /// TODO
        /// </summary>
        InqMyQuestBitsOn_EmoteType = 0x68,

        /// <summary>
        /// TODO
        /// </summary>
        InqMyQuestBitsOff_EmoteType = 0x69,

        /// <summary>
        /// TODO
        /// </summary>
        SetQuestBitsOn_EmoteType = 0x6A,

        /// <summary>
        /// TODO
        /// </summary>
        SetQuestBitsOff_EmoteType = 0x6B,

        /// <summary>
        /// TODO
        /// </summary>
        SetMyQuestBitsOn_EmoteType = 0x6C,

        /// <summary>
        /// TODO
        /// </summary>
        SetMyQuestBitsOff_EmoteType = 0x6D,

        /// <summary>
        /// TODO
        /// </summary>
        UntrainSkill_EmoteType = 0x6E,

        /// <summary>
        /// TODO
        /// </summary>
        SetAltRacialSkills_EmoteType = 0x6F,

        /// <summary>
        /// TODO
        /// </summary>
        SpendLuminance_EmoteType = 0x70,

        /// <summary>
        /// TODO
        /// </summary>
        AwardLuminance_EmoteType = 0x71,

        /// <summary>
        /// TODO
        /// </summary>
        InqInt64Stat_EmoteType = 0x72,

        /// <summary>
        /// TODO
        /// </summary>
        SetInt64Stat_EmoteType = 0x73,

        /// <summary>
        /// TODO
        /// </summary>
        OpenMe_EmoteType = 0x74,

        /// <summary>
        /// TODO
        /// </summary>
        CloseMe_EmoteType = 0x75,

        /// <summary>
        /// TODO
        /// </summary>
        SetFloatStat_EmoteType = 0x76,

        /// <summary>
        /// TODO
        /// </summary>
        AddContract_EmoteType = 0x77,

        /// <summary>
        /// TODO
        /// </summary>
        RemoveContract_EmoteType = 0x78,

        /// <summary>
        /// TODO
        /// </summary>
        InqContractsFull_EmoteType = 0x79,

    }

    /// <summary>
    /// The EmoteCategory identifies the category of an emote.
    /// </summary>
    public enum EmoteCategory : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Invalid_EmoteCategory = 0x00,

        /// <summary>
        /// TODO
        /// </summary>
        Refuse_EmoteCategory = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        Vendor_EmoteCategory = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        Death_EmoteCategory = 0x03,

        /// <summary>
        /// TODO
        /// </summary>
        Portal_EmoteCategory = 0x04,

        /// <summary>
        /// TODO
        /// </summary>
        HeartBeat_EmoteCategory = 0x05,

        /// <summary>
        /// TODO
        /// </summary>
        Give_EmoteCategory = 0x06,

        /// <summary>
        /// TODO
        /// </summary>
        Use_EmoteCategory = 0x07,

        /// <summary>
        /// TODO
        /// </summary>
        Activation_EmoteCategory = 0x08,

        /// <summary>
        /// TODO
        /// </summary>
        Generation_EmoteCategory = 0x09,

        /// <summary>
        /// TODO
        /// </summary>
        PickUp_EmoteCategory = 0x0A,

        /// <summary>
        /// TODO
        /// </summary>
        Drop_EmoteCategory = 0x0B,

        /// <summary>
        /// TODO
        /// </summary>
        QuestSuccess_EmoteCategory = 0x0C,

        /// <summary>
        /// TODO
        /// </summary>
        QuestFailure_EmoteCategory = 0x0D,

        /// <summary>
        /// TODO
        /// </summary>
        Taunt_EmoteCategory = 0x0E,

        /// <summary>
        /// TODO
        /// </summary>
        WoundedTaunt_EmoteCategory = 0x0F,

        /// <summary>
        /// TODO
        /// </summary>
        KillTaunt_EmoteCategory = 0x10,

        /// <summary>
        /// TODO
        /// </summary>
        NewEnemy_EmoteCategory = 0x11,

        /// <summary>
        /// TODO
        /// </summary>
        Scream_EmoteCategory = 0x12,

        /// <summary>
        /// TODO
        /// </summary>
        Homesick_EmoteCategory = 0x13,

        /// <summary>
        /// TODO
        /// </summary>
        ReceiveCritical_EmoteCategory = 0x14,

        /// <summary>
        /// TODO
        /// </summary>
        ResistSpell_EmoteCategory = 0x15,

        /// <summary>
        /// TODO
        /// </summary>
        TestSuccess_EmoteCategory = 0x16,

        /// <summary>
        /// TODO
        /// </summary>
        TestFailure_EmoteCategory = 0x17,

        /// <summary>
        /// TODO
        /// </summary>
        HearChat_EmoteCategory = 0x18,

        /// <summary>
        /// TODO
        /// </summary>
        Wield_EmoteCategory = 0x19,

        /// <summary>
        /// TODO
        /// </summary>
        UnWield_EmoteCategory = 0x1A,

        /// <summary>
        /// TODO
        /// </summary>
        EventSuccess_EmoteCategory = 0x1B,

        /// <summary>
        /// TODO
        /// </summary>
        EventFailure_EmoteCategory = 0x1C,

        /// <summary>
        /// TODO
        /// </summary>
        TestNoQuality_EmoteCategory = 0x1D,

        /// <summary>
        /// TODO
        /// </summary>
        QuestNoFellow_EmoteCategory = 0x1E,

        /// <summary>
        /// TODO
        /// </summary>
        TestNoFellow_EmoteCategory = 0x1F,

        /// <summary>
        /// TODO
        /// </summary>
        GotoSet_EmoteCategory = 0x20,

        /// <summary>
        /// TODO
        /// </summary>
        NumFellowsSuccess_EmoteCategory = 0x21,

        /// <summary>
        /// TODO
        /// </summary>
        NumFellowsFailure_EmoteCategory = 0x22,

        /// <summary>
        /// TODO
        /// </summary>
        NumCharacterTitlesSuccess_EmoteCategory = 0x23,

        /// <summary>
        /// TODO
        /// </summary>
        NumCharacterTitlesFailure_EmoteCategory = 0x24,

        /// <summary>
        /// TODO
        /// </summary>
        ReceiveLocalSignal_EmoteCategory = 0x25,

        /// <summary>
        /// TODO
        /// </summary>
        ReceiveTalkDirect_EmoteCategory = 0x26,

    }

    /// <summary>
    /// The CharacterOptions1 word contains character options.
    /// </summary>
    [Flags]
    public enum CharacterOptions1 : uint {
        /// <summary>
        /// unused (was Automatically Create Shortcuts)
        /// </summary>
        u_0x00000001 = 0x00000001,

        /// <summary>
        /// Automatically Repeat Attacks
        /// </summary>
        u_0x00000002 = 0x00000002,

        /// <summary>
        /// Accept Allegiance Requests (Inverted)
        /// </summary>
        u_0x00000004 = 0x00000004,

        /// <summary>
        /// Accept Fellowship Requests (Inverted)
        /// </summary>
        u_0x00000008 = 0x00000008,

        /// <summary>
        /// unused (was Invert Mouse Look Up/Down)
        /// </summary>
        u_0x00000010 = 0x00000010,

        /// <summary>
        /// unused (was Disable House Restriction Effects)
        /// </summary>
        u_0x00000020 = 0x00000020,

        /// <summary>
        /// Let Other Players Give You Items
        /// </summary>
        u_0x00000040 = 0x00000040,

        /// <summary>
        /// Automatically keep combat targets in view
        /// </summary>
        u_0x00000080 = 0x00000080,

        /// <summary>
        /// Display Tooltips
        /// </summary>
        u_0x00000100 = 0x00000100,

        /// <summary>
        /// Attempt to Deceive Other Players
        /// </summary>
        u_0x00000200 = 0x00000200,

        /// <summary>
        /// Run as Default Movement
        /// </summary>
        u_0x00000400 = 0x00000400,

        /// <summary>
        /// Stay in Chat Mode after sending a Message
        /// </summary>
        u_0x00000800 = 0x00000800,

        /// <summary>
        /// Advanced Combat Interface (No Panel)
        /// </summary>
        u_0x00001000 = 0x00001000,

        /// <summary>
        /// Auto Target
        /// </summary>
        u_0x00002000 = 0x00002000,

        /// <summary>
        /// unused (was Right-click mouselook)
        /// </summary>
        u_0x00004000 = 0x00004000,

        /// <summary>
        /// Vivid Targeting Indicator
        /// </summary>
        u_0x00008000 = 0x00008000,

        /// <summary>
        /// unused (was Disable Most Weather Effects)
        /// </summary>
        u_0x00010000 = 0x00010000,

        /// <summary>
        /// Ignore All Trade Requests
        /// </summary>
        u_0x00020000 = 0x00020000,

        /// <summary>
        /// Share Fellowship Experience
        /// </summary>
        u_0x00040000 = 0x00040000,

        /// <summary>
        /// Accept Corpse-Looting Permissions
        /// </summary>
        u_0x00080000 = 0x00080000,

        /// <summary>
        /// Share Fellowship Loot
        /// </summary>
        u_0x00100000 = 0x00100000,

        /// <summary>
        /// Stretch UI
        /// </summary>
        u_0x00200000 = 0x00200000,

        /// <summary>
        /// Show Coordinates Below The Radar
        /// </summary>
        u_0x00400000 = 0x00400000,

        /// <summary>
        /// Display Spell Durations
        /// </summary>
        u_0x00800000 = 0x00800000,

        /// <summary>
        /// unused (was Play Sounds Only When Active Application)
        /// </summary>
        u_0x01000000 = 0x01000000,

        /// <summary>
        /// Disable House Restriction Effects
        /// </summary>
        u_0x02000000 = 0x02000000,

        /// <summary>
        /// Drag Items open secure Trade
        /// </summary>
        u_0x04000000 = 0x04000000,

        /// <summary>
        /// Show Allegiance Logons
        /// </summary>
        u_0x08000000 = 0x08000000,

        /// <summary>
        /// Use Charge Attack
        /// </summary>
        u_0x10000000 = 0x10000000,

        /// <summary>
        /// Automatically Accept Fellowship Requests
        /// </summary>
        u_0x20000000 = 0x20000000,

        /// <summary>
        /// Listen to Allegiance Chat
        /// </summary>
        u_0x40000000 = 0x40000000,

        /// <summary>
        /// Use Crafting Chance of Success Dialog
        /// </summary>
        u_0x80000000 = 0x80000000,

    }

    /// <summary>
    /// The CharacterOptions2 word contains additional character options.
    /// </summary>
    [Flags]
    public enum CharacterOptions2 : uint {
        /// <summary>
        /// Always Daylight Outdoors
        /// </summary>
        u_0x00000001 = 0x00000001,

        /// <summary>
        /// Allow Others to See Your Date of Birth
        /// </summary>
        u_0x00000002 = 0x00000002,

        /// <summary>
        /// Allow Others to See Your Chess Rank
        /// </summary>
        u_0x00000004 = 0x00000004,

        /// <summary>
        /// Allow Others to See Your Fishing Skill
        /// </summary>
        u_0x00000008 = 0x00000008,

        /// <summary>
        /// Allow Others to See Your Number of Deaths
        /// </summary>
        u_0x00000010 = 0x00000010,

        /// <summary>
        /// Allow Others to See Your Age
        /// </summary>
        u_0x00000020 = 0x00000020,

        /// <summary>
        /// Display Timestamps
        /// </summary>
        u_0x00000040 = 0x00000040,

        /// <summary>
        /// Salvage Multiple Materials at Once
        /// </summary>
        u_0x00000080 = 0x00000080,

        /// <summary>
        /// Listen to General Chat
        /// </summary>
        u_0x00000100 = 0x00000100,

        /// <summary>
        /// Listen to Trade Chat
        /// </summary>
        u_0x00000200 = 0x00000200,

        /// <summary>
        /// Listen to LFG Chat
        /// </summary>
        u_0x00000400 = 0x00000400,

        /// <summary>
        /// Listen to Roleplaying Chat
        /// </summary>
        u_0x00000800 = 0x00000800,

        /// <summary>
        /// Allow Others to See Your Number of Titles
        /// </summary>
        u_0x00002000 = 0x00002000,

        /// <summary>
        /// Use Main Pack as Default for Picking Up Items
        /// </summary>
        u_0x00004000 = 0x00004000,

        /// <summary>
        /// Lead Missle Targets
        /// </summary>
        u_0x00008000 = 0x00008000,

        /// <summary>
        /// Use Fast Missles
        /// </summary>
        u_0x00010000 = 0x00010000,

        /// <summary>
        /// Filter Language
        /// </summary>
        u_0x00020000 = 0x00020000,

        /// <summary>
        /// Confirm use of Rare Gems
        /// </summary>
        u_0x00040000 = 0x00040000,

    }

    /// <summary>
    /// The PropertyType value defines the structure and content of a property.
    /// </summary>
    public enum PropertyType : uint {
        /// <summary>
        /// chat window display mask
        /// </summary>
        u_0x1000007F = 0x1000007F,

        /// <summary>
        /// inactive window opacity
        /// </summary>
        u_0x10000080 = 0x10000080,

        /// <summary>
        /// active window opacity
        /// </summary>
        u_0x10000081 = 0x10000081,

        /// <summary>
        /// chat window position (x)
        /// </summary>
        u_0x10000086 = 0x10000086,

        /// <summary>
        /// chat window position (y)
        /// </summary>
        u_0x10000087 = 0x10000087,

        /// <summary>
        /// chat window size (x)
        /// </summary>
        u_0x10000088 = 0x10000088,

        /// <summary>
        /// chat window size (y)
        /// </summary>
        u_0x10000089 = 0x10000089,

        /// <summary>
        /// chat window enabled
        /// </summary>
        u_0x1000008A = 0x1000008A,

        /// <summary>
        /// a window property list
        /// </summary>
        u_0x1000008B = 0x1000008B,

        /// <summary>
        /// a vector of window property lists
        /// </summary>
        u_0x1000008C = 0x1000008C,

        /// <summary>
        /// chat window title
        /// </summary>
        u_0x1000008D = 0x1000008D,

    }

    /// <summary>
    /// The various options for filtering the spellbook
    /// </summary>
    [Flags]
    public enum SpellBookFilterOptions : uint {
        /// <summary>
        /// TODO
        /// </summary>
        None = 0x00000000,

        /// <summary>
        /// TODO
        /// </summary>
        Creature = 0x00000001,

        /// <summary>
        /// TODO
        /// </summary>
        Item = 0x00000002,

        /// <summary>
        /// TODO
        /// </summary>
        Life = 0x00000004,

        /// <summary>
        /// TODO
        /// </summary>
        War = 0x00000008,

        /// <summary>
        /// TODO
        /// </summary>
        Level1 = 0x00000010,

        /// <summary>
        /// TODO
        /// </summary>
        Level2 = 0x00000020,

        /// <summary>
        /// TODO
        /// </summary>
        Level3 = 0x00000040,

        /// <summary>
        /// TODO
        /// </summary>
        Level4 = 0x00000080,

        /// <summary>
        /// TODO
        /// </summary>
        Level5 = 0x00000100,

        /// <summary>
        /// TODO
        /// </summary>
        Level6 = 0x00000200,

        /// <summary>
        /// TODO
        /// </summary>
        Level7 = 0x00000400,

        /// <summary>
        /// TODO
        /// </summary>
        Level8 = 0x00000800,

        /// <summary>
        /// TODO
        /// </summary>
        Level9 = 0x00001000,

        /// <summary>
        /// TODO
        /// </summary>
        Void = 0x00002000,

    }

    /// <summary>
    /// The EquipMask value describes the equipment slots an item uses.
    /// </summary>
    [Flags]
    public enum EquipMask : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Head = 0x00000001,

        /// <summary>
        /// TODO
        /// </summary>
        ChestUnderwear = 0x00000002,

        /// <summary>
        /// TODO
        /// </summary>
        AbdomenUnderwear = 0x00000004,

        /// <summary>
        /// TODO
        /// </summary>
        UpperArmsUnderwear = 0x00000008,

        /// <summary>
        /// TODO
        /// </summary>
        LowerArmsUnderwear = 0x00000010,

        /// <summary>
        /// TODO
        /// </summary>
        Hands = 0x00000020,

        /// <summary>
        /// TODO
        /// </summary>
        UpperLegsUnderwear = 0x00000040,

        /// <summary>
        /// TODO
        /// </summary>
        LowerLegsUnderwear = 0x00000080,

        /// <summary>
        /// TODO
        /// </summary>
        Feet = 0x00000100,

        /// <summary>
        /// TODO
        /// </summary>
        Chest = 0x00000200,

        /// <summary>
        /// TODO
        /// </summary>
        Abdomen = 0x00000400,

        /// <summary>
        /// TODO
        /// </summary>
        UpperArms = 0x00000800,

        /// <summary>
        /// TODO
        /// </summary>
        LowerArms = 0x00001000,

        /// <summary>
        /// TODO
        /// </summary>
        UpperLegs = 0x00002000,

        /// <summary>
        /// TODO
        /// </summary>
        LowerLegs = 0x00004000,

        /// <summary>
        /// TODO
        /// </summary>
        Necklace = 0x00008000,

        /// <summary>
        /// TODO
        /// </summary>
        RightBracelet = 0x00010000,

        /// <summary>
        /// TODO
        /// </summary>
        LeftBracelet = 0x00020000,

        /// <summary>
        /// TODO
        /// </summary>
        RightRing = 0x00040000,

        /// <summary>
        /// TODO
        /// </summary>
        LeftRing = 0x00080000,

        /// <summary>
        /// TODO
        /// </summary>
        MeleeWeapon = 0x00100000,

        /// <summary>
        /// TODO
        /// </summary>
        Shield = 0x00200000,

        /// <summary>
        /// TODO
        /// </summary>
        MissileWeapon = 0x00400000,

        /// <summary>
        /// TODO
        /// </summary>
        Ammunition = 0x00800000,

        /// <summary>
        /// TODO
        /// </summary>
        Wand = 0x01000000,

    }

    /// <summary>
    /// The type of the friend change event.
    /// </summary>
    [Flags]
    public enum FriendsUpdateType : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Full = 0x0000,

        /// <summary>
        /// TODO
        /// </summary>
        Added = 0x0001,

        /// <summary>
        /// TODO
        /// </summary>
        Removed = 0x0002,

        /// <summary>
        /// TODO
        /// </summary>
        LoginChange = 0x0004,

    }

    /// <summary>
    /// The permission levels that can be given to an allegiance officer
    /// </summary>
    public enum AllegianceOfficerLevel : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Speaker = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        Seneschal = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        Castellan = 0x03,

    }

    /// <summary>
    /// Actions related to /allegiance lock
    /// </summary>
    public enum AllegianceLockAction : uint {
        /// <summary>
        /// TODO
        /// </summary>
        LockedOff = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        LockedOn = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        ToggleLocked = 0x03,

        /// <summary>
        /// TODO
        /// </summary>
        CheckLocked = 0x04,

        /// <summary>
        /// TODO
        /// </summary>
        DisplayBypass = 0x05,

        /// <summary>
        /// TODO
        /// </summary>
        ClearBypass = 0x06,

    }

    /// <summary>
    /// Actions related to /allegiance house
    /// </summary>
    public enum AllegianceHouseAction : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Help = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        GuestOpen = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        GuestClosed = 0x03,

        /// <summary>
        /// TODO
        /// </summary>
        StorageOpen = 0x04,

        /// <summary>
        /// TODO
        /// </summary>
        StorageClosed = 0x05,

    }

    /// <summary>
    /// The AttributeID identifies a specific Character attribute.
    /// </summary>
    public enum AttributeID : uint {
        /// <summary>
        /// Strength Attribute
        /// </summary>
        Strength = 0x01,

        /// <summary>
        /// Endurance Attribute
        /// </summary>
        Endurance = 0x02,

        /// <summary>
        /// Quickness Attribute
        /// </summary>
        Quickness = 0x03,

        /// <summary>
        /// Coordination Attribute
        /// </summary>
        Coordination = 0x04,

        /// <summary>
        /// Focus Attribute
        /// </summary>
        Focus = 0x05,

        /// <summary>
        /// Self Attribute
        /// </summary>
        Self = 0x06,

    }

    /// <summary>
    /// The VitalID identifies a specific Character vital (secondary attribute).
    /// </summary>
    public enum VitalID : uint {
        /// <summary>
        /// TODO
        /// </summary>
        MaximumHealth = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        MaximumStamina = 0x03,

        /// <summary>
        /// TODO
        /// </summary>
        MaximumMana = 0x05,

    }

    /// <summary>
    /// The CurVitalID identifies a specific Character vital (secondary attribute).
    /// </summary>
    public enum CurVitalID : uint {
        /// <summary>
        /// TODO
        /// </summary>
        CurrentHealth = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentStamina = 0x04,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentMana = 0x06,

    }

    /// <summary>
    /// The combat mode for a character or monster.
    /// </summary>
    [Flags]
    public enum CombatMode : uint {
        /// <summary>
        /// TODO
        /// </summary>
        NonCombat = 0x1,

        /// <summary>
        /// TODO
        /// </summary>
        Melee = 0x2,

        /// <summary>
        /// TODO
        /// </summary>
        Missle = 0x4,

        /// <summary>
        /// TODO
        /// </summary>
        Magic = 0x8,

    }

    /// <summary>
    /// The ChatMessageType categorizes chat window messages to control color and filtering.
    /// </summary>
    public enum ChatMessageType : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Default = 0x00,

        /// <summary>
        /// TODO
        /// </summary>
        Speech = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        Tell = 0x03,

        /// <summary>
        /// TODO
        /// </summary>
        OutgoingTell = 0x04,

        /// <summary>
        /// TODO
        /// </summary>
        System = 0x05,

        /// <summary>
        /// TODO
        /// </summary>
        Combat = 0x06,

        /// <summary>
        /// TODO
        /// </summary>
        Magic = 0x07,

        /// <summary>
        /// TODO
        /// </summary>
        Channels = 0x08,

        /// <summary>
        /// TODO
        /// </summary>
        OutgoingChannel = 0x09,

        /// <summary>
        /// TODO
        /// </summary>
        Social = 0x0A,

        /// <summary>
        /// TODO
        /// </summary>
        OutgoingSocial = 0x0B,

        /// <summary>
        /// TODO
        /// </summary>
        Emote = 0x0C,

        /// <summary>
        /// TODO
        /// </summary>
        Advancement = 0x0D,

        /// <summary>
        /// TODO
        /// </summary>
        Abuse = 0x0E,

        /// <summary>
        /// TODO
        /// </summary>
        Help = 0x0F,

        /// <summary>
        /// TODO
        /// </summary>
        Appraisal = 0x10,

        /// <summary>
        /// TODO
        /// </summary>
        Spellcasting = 0x11,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance = 0x12,

        /// <summary>
        /// TODO
        /// </summary>
        Fellowship = 0x13,

        /// <summary>
        /// TODO
        /// </summary>
        WorldBroadcast = 0x14,

        /// <summary>
        /// TODO
        /// </summary>
        CombatEnemy = 0x15,

        /// <summary>
        /// TODO
        /// </summary>
        CombatSelf = 0x16,

        /// <summary>
        /// TODO
        /// </summary>
        Recall = 0x17,

        /// <summary>
        /// TODO
        /// </summary>
        Craft = 0x18,

        /// <summary>
        /// TODO
        /// </summary>
        Salvaging = 0x19,

        /// <summary>
        /// TODO
        /// </summary>
        AdminTell = 0x1F,

    }

    /// <summary>
    /// Flags related to the use of the item.
    /// </summary>
    [Flags]
    public enum ObjectDescriptionFlag : uint {
        /// <summary>
        /// can be opened (false if locked)
        /// </summary>
        Openable = 0x00000001,

        /// <summary>
        /// inscribable
        /// </summary>
        Inscribable = 0x00000002,

        /// <summary>
        /// cannot be picked up
        /// </summary>
        Stuck = 0x00000004,

        /// <summary>
        /// player
        /// </summary>
        Player = 0x00000008,

        /// <summary>
        /// attackable
        /// </summary>
        Attackable = 0x00000010,

        /// <summary>
        /// player killer
        /// </summary>
        PlayerKiller = 0x00000020,

        /// <summary>
        /// hidden admin
        /// </summary>
        HiddenAdmin = 0x00000040,

        /// <summary>
        /// hidden
        /// </summary>
        UiHidden = 0x00000080,

        /// <summary>
        /// book
        /// </summary>
        Book = 0x00000100,

        /// <summary>
        /// merchant
        /// </summary>
        Vendor = 0x00000200,

        /// <summary>
        /// pk altar
        /// </summary>
        PkSwitch = 0x00000400,

        /// <summary>
        /// npk altar
        /// </summary>
        NpkSwitch = 0x00000800,

        /// <summary>
        /// door
        /// </summary>
        Door = 0x00001000,

        /// <summary>
        /// corpse
        /// </summary>
        Corpse = 0x00002000,

        /// <summary>
        /// lifestone
        /// </summary>
        LifeStone = 0x00004000,

        /// <summary>
        /// food
        /// </summary>
        Food = 0x00008000,

        /// <summary>
        /// healing kit
        /// </summary>
        Healer = 0x00010000,

        /// <summary>
        /// lockpick
        /// </summary>
        Lockpick = 0x00020000,

        /// <summary>
        /// portal
        /// </summary>
        Portal = 0x00040000,

        /// <summary>
        /// admin
        /// </summary>
        Admin = 0x00100000,

        /// <summary>
        /// free pk status
        /// </summary>
        FreePkStatus = 0x00200000,

        /// <summary>
        /// immute cell restrictions
        /// </summary>
        ImmuneCellRestrictions = 0x00400000,

        /// <summary>
        /// requires pack slot
        /// </summary>
        RequiresPackSlot = 0x00800000,

        /// <summary>
        /// retained
        /// </summary>
        Retained = 0x01000000,

        /// <summary>
        /// pklite status
        /// </summary>
        PkLiteStatus = 0x02000000,

        /// <summary>
        /// has an extra flags DWORD
        /// </summary>
        IncludesSecondHeader = 0x04000000,

        /// <summary>
        /// bindstone
        /// </summary>
        BindStone = 0x08000000,

        /// <summary>
        /// volatile rare
        /// </summary>
        VolatileRare = 0x10000000,

        /// <summary>
        /// wield on use
        /// </summary>
        WieldOnUse = 0x20000000,

        /// <summary>
        /// wield left
        /// </summary>
        WieldLeft = 0x40000000,

    }

    /// <summary>
    /// The AmmoType value describes the type of ammunition a missile weapon uses.
    /// </summary>
    [Flags]
    public enum AmmoType : ushort {
        /// <summary>
        /// TODO
        /// </summary>
        ThrownWeapon = 0x0000,

        /// <summary>
        /// TODO
        /// </summary>
        Arrow = 0x0001,

        /// <summary>
        /// TODO
        /// </summary>
        Bolt = 0x0002,

        /// <summary>
        /// TODO
        /// </summary>
        Dart = 0x0004,

    }

    /// <summary>
    /// The useablilty flags of the object
    /// </summary>
    [Flags]
    public enum UsableType : uint {
        /// <summary>
        /// source not usable
        /// </summary>
        SourceUnusable = 0x00000001,

        /// <summary>
        /// source self
        /// </summary>
        SourceSelf = 0x00000002,

        /// <summary>
        /// source usable while wielded
        /// </summary>
        SourceWielded = 0x00000004,

        /// <summary>
        /// source usable while contained (owned by player)
        /// </summary>
        SourceContained = 0x00000008,

        /// <summary>
        /// source usable while viewed
        /// </summary>
        SourceViewed = 0x00000010,

        /// <summary>
        /// source usable while remote
        /// </summary>
        SourceRemote = 0x00000020,

        /// <summary>
        /// source don&#39;t approach
        /// </summary>
        SourceNoApproach = 0x00000040,

        /// <summary>
        /// source object self
        /// </summary>
        SourceObjectSelf = 0x00000080,

        /// <summary>
        /// target not usable
        /// </summary>
        TargetUnusable = 0x00010000,

        /// <summary>
        /// target self
        /// </summary>
        TargetSelf = 0x00020000,

        /// <summary>
        /// target usable while wielded
        /// </summary>
        TargetWielded = 0x00040000,

        /// <summary>
        /// target usable while contained (owned by player)
        /// </summary>
        TargetContained = 0x00080000,

        /// <summary>
        /// target usable while viewed
        /// </summary>
        TargetViewed = 0x00100000,

        /// <summary>
        /// target usable while remote
        /// </summary>
        TargetRemote = 0x00200000,

        /// <summary>
        /// target don&#39;t approach
        /// </summary>
        TargetNoApproach = 0x00400000,

        /// <summary>
        /// target object self
        /// </summary>
        TargetObjectSelf = 0x00800000,

    }

    /// <summary>
    /// The CoverageMask value describes what parts of the body an item protects.
    /// </summary>
    [Flags]
    public enum CoverageMask : uint {
        /// <summary>
        /// TODO
        /// </summary>
        UpperLegsUnderwear = 0x00000002,

        /// <summary>
        /// TODO
        /// </summary>
        LowerLegsUnderwear = 0x00000004,

        /// <summary>
        /// TODO
        /// </summary>
        ChestUnderwear = 0x00000008,

        /// <summary>
        /// TODO
        /// </summary>
        AbdomenUnderwear = 0x00000010,

        /// <summary>
        /// TODO
        /// </summary>
        UpperArmsUnderwear = 0x00000020,

        /// <summary>
        /// TODO
        /// </summary>
        LowerArmsUnderwear = 0x00000040,

        /// <summary>
        /// TODO
        /// </summary>
        UpperLegs = 0x00000100,

        /// <summary>
        /// TODO
        /// </summary>
        LowerLegs = 0x00000200,

        /// <summary>
        /// TODO
        /// </summary>
        Chest = 0x00000400,

        /// <summary>
        /// TODO
        /// </summary>
        Abdomen = 0x00000800,

        /// <summary>
        /// TODO
        /// </summary>
        UpperArms = 0x00001000,

        /// <summary>
        /// TODO
        /// </summary>
        LowerArms = 0x00002000,

        /// <summary>
        /// TODO
        /// </summary>
        Head = 0x00004000,

        /// <summary>
        /// TODO
        /// </summary>
        Hands = 0x00008000,

        /// <summary>
        /// TODO
        /// </summary>
        Feet = 0x00010000,

    }

    /// <summary>
    /// The HookType identifies the types of dwelling hooks.
    /// </summary>
    [Flags]
    public enum HookType : ushort {
        /// <summary>
        /// TODO
        /// </summary>
        Floor = 0x0001,

        /// <summary>
        /// TODO
        /// </summary>
        Wall = 0x0002,

        /// <summary>
        /// TODO
        /// </summary>
        Ceiling = 0x0004,

        /// <summary>
        /// TODO
        /// </summary>
        Yard = 0x0008,

        /// <summary>
        /// TODO
        /// </summary>
        Roof = 0x0010,

    }

    /// <summary>
    /// The MaterialType identifies the material an object is made of.
    /// </summary>
    public enum MaterialType : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Ceramic = 0x00000001,

        /// <summary>
        /// TODO
        /// </summary>
        Porcelain = 0x00000002,

        /// <summary>
        /// TODO
        /// </summary>
        Linen = 0x00000004,

        /// <summary>
        /// TODO
        /// </summary>
        Satin = 0x00000005,

        /// <summary>
        /// TODO
        /// </summary>
        Silk = 0x00000006,

        /// <summary>
        /// TODO
        /// </summary>
        Velvet = 0x00000007,

        /// <summary>
        /// TODO
        /// </summary>
        Wool = 0x00000008,

        /// <summary>
        /// TODO
        /// </summary>
        Agate = 0x0000000A,

        /// <summary>
        /// TODO
        /// </summary>
        Amber = 0x0000000B,

        /// <summary>
        /// TODO
        /// </summary>
        Amethyst = 0x0000000C,

        /// <summary>
        /// TODO
        /// </summary>
        Aquamarine = 0x0000000D,

        /// <summary>
        /// TODO
        /// </summary>
        Azurite = 0x0000000E,

        /// <summary>
        /// TODO
        /// </summary>
        BlackGarnet = 0x0000000F,

        /// <summary>
        /// TODO
        /// </summary>
        BlackOpal = 0x00000010,

        /// <summary>
        /// TODO
        /// </summary>
        Bloodstone = 0x00000011,

        /// <summary>
        /// TODO
        /// </summary>
        Carnelian = 0x00000012,

        /// <summary>
        /// TODO
        /// </summary>
        Citrine = 0x00000013,

        /// <summary>
        /// TODO
        /// </summary>
        Diamond = 0x00000014,

        /// <summary>
        /// TODO
        /// </summary>
        Emerald = 0x00000015,

        /// <summary>
        /// TODO
        /// </summary>
        FireOpal = 0x00000016,

        /// <summary>
        /// TODO
        /// </summary>
        GreenGarnet = 0x00000017,

        /// <summary>
        /// TODO
        /// </summary>
        GreenJade = 0x00000018,

        /// <summary>
        /// TODO
        /// </summary>
        Hematite = 0x00000019,

        /// <summary>
        /// TODO
        /// </summary>
        ImperialTopaz = 0x0000001A,

        /// <summary>
        /// TODO
        /// </summary>
        Jet = 0x0000001B,

        /// <summary>
        /// TODO
        /// </summary>
        LapisLazuli = 0x0000001C,

        /// <summary>
        /// TODO
        /// </summary>
        LavenderJade = 0x0000001D,

        /// <summary>
        /// TODO
        /// </summary>
        Malachite = 0x0000001E,

        /// <summary>
        /// TODO
        /// </summary>
        Moonstone = 0x0000001F,

        /// <summary>
        /// TODO
        /// </summary>
        Onyx = 0x00000020,

        /// <summary>
        /// TODO
        /// </summary>
        Opal = 0x00000021,

        /// <summary>
        /// TODO
        /// </summary>
        Peridot = 0x00000022,

        /// <summary>
        /// TODO
        /// </summary>
        RedGarnet = 0x00000023,

        /// <summary>
        /// TODO
        /// </summary>
        RedJade = 0x00000024,

        /// <summary>
        /// TODO
        /// </summary>
        RoseQuartz = 0x00000025,

        /// <summary>
        /// TODO
        /// </summary>
        Ruby = 0x00000026,

        /// <summary>
        /// TODO
        /// </summary>
        Sapphire = 0x00000027,

        /// <summary>
        /// TODO
        /// </summary>
        SmokeyQuartz = 0x00000028,

        /// <summary>
        /// TODO
        /// </summary>
        Sunstone = 0x00000029,

        /// <summary>
        /// TODO
        /// </summary>
        TigerEye = 0x0000002A,

        /// <summary>
        /// TODO
        /// </summary>
        Tourmaline = 0x0000002B,

        /// <summary>
        /// TODO
        /// </summary>
        Turquoise = 0x0000002C,

        /// <summary>
        /// TODO
        /// </summary>
        WhiteJade = 0x0000002D,

        /// <summary>
        /// TODO
        /// </summary>
        WhiteQuartz = 0x0000002E,

        /// <summary>
        /// TODO
        /// </summary>
        WhiteSapphire = 0x0000002F,

        /// <summary>
        /// TODO
        /// </summary>
        YellowGarnet = 0x00000030,

        /// <summary>
        /// TODO
        /// </summary>
        YellowTopaz = 0x00000031,

        /// <summary>
        /// TODO
        /// </summary>
        Zircon = 0x00000032,

        /// <summary>
        /// TODO
        /// </summary>
        Ivory = 0x00000033,

        /// <summary>
        /// TODO
        /// </summary>
        Leather = 0x00000034,

        /// <summary>
        /// TODO
        /// </summary>
        ArmoredilloHide = 0x00000035,

        /// <summary>
        /// TODO
        /// </summary>
        GromnieHide = 0x00000036,

        /// <summary>
        /// TODO
        /// </summary>
        ReedSharkHide = 0x00000037,

        /// <summary>
        /// TODO
        /// </summary>
        Brass = 0x00000039,

        /// <summary>
        /// TODO
        /// </summary>
        Bronze = 0x0000003A,

        /// <summary>
        /// TODO
        /// </summary>
        Copper = 0x0000003B,

        /// <summary>
        /// TODO
        /// </summary>
        Gold = 0x0000003C,

        /// <summary>
        /// TODO
        /// </summary>
        Iron = 0x0000003D,

        /// <summary>
        /// TODO
        /// </summary>
        Pyreal = 0x0000003E,

        /// <summary>
        /// TODO
        /// </summary>
        Silver = 0x0000003F,

        /// <summary>
        /// TODO
        /// </summary>
        Steel = 0x00000040,

        /// <summary>
        /// TODO
        /// </summary>
        Alabaster = 0x00000042,

        /// <summary>
        /// TODO
        /// </summary>
        Granite = 0x00000043,

        /// <summary>
        /// TODO
        /// </summary>
        Marble = 0x00000044,

        /// <summary>
        /// TODO
        /// </summary>
        Obsidian = 0x00000045,

        /// <summary>
        /// TODO
        /// </summary>
        Sandstone = 0x00000046,

        /// <summary>
        /// TODO
        /// </summary>
        Serpentine = 0x00000047,

        /// <summary>
        /// TODO
        /// </summary>
        Ebony = 0x00000049,

        /// <summary>
        /// TODO
        /// </summary>
        Mahogany = 0x0000004A,

        /// <summary>
        /// TODO
        /// </summary>
        Oak = 0x0000004B,

        /// <summary>
        /// TODO
        /// </summary>
        Pine = 0x0000004C,

        /// <summary>
        /// TODO
        /// </summary>
        Teak = 0x0000004D,

    }

    /// <summary>
    /// The ConfirmationType identifies the specific confirmation panel to be displayed.
    /// </summary>
    public enum ConfirmationType : uint {
        /// <summary>
        /// Swear Allegiance Request
        /// </summary>
        SwearAllegiance = 0x01,

        /// <summary>
        /// Alter Skill Confirmation Request
        /// </summary>
        AlterSkill = 0x02,

        /// <summary>
        /// Alter Attribute Confirmation Request
        /// </summary>
        AlterAttribute = 0x03,

        /// <summary>
        /// Fellowship Request
        /// </summary>
        Fellowship = 0x04,

        /// <summary>
        /// Craft Interaction Confirmation Request
        /// </summary>
        Craft = 0x05,

        /// <summary>
        /// Augmentation Confirmation Request
        /// </summary>
        Augmentation = 0x06,

        /// <summary>
        /// Yes/No Confirmation Request
        /// </summary>
        YesNo = 0x07,

    }

    /// <summary>
    /// The EnvrionChangeType identifies the environment option set.
    /// </summary>
    public enum EnvrionChangeType : uint {
        /// <summary>
        /// Removes all overrides
        /// </summary>
        Clear = 0x00,

        /// <summary>
        /// Sets Red Fog
        /// </summary>
        RedFog = 0x01,

        /// <summary>
        /// Sets Blue Fog
        /// </summary>
        BlueFog = 0x02,

        /// <summary>
        /// Sets White Fog
        /// </summary>
        WhiteFog = 0x03,

        /// <summary>
        /// Sets Green Fog
        /// </summary>
        GreenFog = 0x04,

        /// <summary>
        /// Sets Black Fog
        /// </summary>
        BlackFog = 0x05,

        /// <summary>
        /// Sets Black Fog
        /// </summary>
        BlackFog2 = 0x06,

        /// <summary>
        /// Play Roar Sound
        /// </summary>
        RoarSound = 0x65,

        /// <summary>
        /// Play Bell Sound
        /// </summary>
        BellSound = 0x66,

        /// <summary>
        /// Play Chant1 Sound
        /// </summary>
        Chant1Sound = 0x67,

        /// <summary>
        /// Play Chant2 Sound
        /// </summary>
        Chant2Sound = 0x68,

        /// <summary>
        /// Play DarkWhispers1 Sound
        /// </summary>
        DarkWhispers1Sound = 0x69,

        /// <summary>
        /// Play DarkWhispers2 Sound
        /// </summary>
        DarkWhispers2Sound = 0x6A,

        /// <summary>
        /// Play DarkLaugh Sound
        /// </summary>
        DarkLaughSound = 0x6B,

        /// <summary>
        /// Play DarkWind Sound
        /// </summary>
        DarkWindSound = 0x6C,

        /// <summary>
        /// Play DarkSpeech Sound
        /// </summary>
        DarkSpeechSound = 0x6D,

        /// <summary>
        /// Play Drums Sound
        /// </summary>
        DrumsSound = 0x6E,

        /// <summary>
        /// Play GhostSpeak Sound
        /// </summary>
        GhostSpeakSound = 0x6F,

        /// <summary>
        /// Play Breathing Sound
        /// </summary>
        BreathingSound = 0x70,

        /// <summary>
        /// Play Howl Sound
        /// </summary>
        HowlSound = 0x71,

        /// <summary>
        /// Play LostSouls Sound
        /// </summary>
        LostSoulsSound = 0x72,

        /// <summary>
        /// Play Squeal Sound
        /// </summary>
        SquealSound = 0x75,

        /// <summary>
        /// Play Thunder1 Sound
        /// </summary>
        Thunder1Sound = 0x76,

        /// <summary>
        /// Play Thunder2 Sound
        /// </summary>
        Thunder2Sound = 0x77,

        /// <summary>
        /// Play Thunder3 Sound
        /// </summary>
        Thunder3Sound = 0x78,

        /// <summary>
        /// Play Thunder4 Sound
        /// </summary>
        Thunder4Sound = 0x79,

        /// <summary>
        /// Play Thunder5 Sound
        /// </summary>
        Thunder5Sound = 0x7A,

        /// <summary>
        /// Play Thunder6 Sound
        /// </summary>
        Thunder6Sound = 0x7B,

    }

    /// <summary>
    /// The movement type defines the fields for the rest of the message
    /// </summary>
    public enum MovementType : byte {
        /// <summary>
        /// TODO
        /// </summary>
        InterpertedMotionState = 0x00,

        /// <summary>
        /// TODO
        /// </summary>
        MoveToObject = 0x06,

        /// <summary>
        /// TODO
        /// </summary>
        MoveToPosition = 0x07,

        /// <summary>
        /// TODO
        /// </summary>
        TurnToObject = 0x08,

        /// <summary>
        /// TODO
        /// </summary>
        TurnToPosition = 0x09,

    }

    /// <summary>
    /// Additional movement options
    /// </summary>
    public enum MovementOption : byte {
        /// <summary>
        /// TODO
        /// </summary>
        None = 0x00,

        /// <summary>
        /// TODO
        /// </summary>
        StickToObject = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        StandingLongJump = 0x02,

    }

    /// <summary>
    /// Command types
    /// </summary>
    public enum Command : ushort {
        /// <summary>
        /// TODO
        /// </summary>
        Invalid = 0x00,

        /// <summary>
        /// TODO
        /// </summary>
        HoldRun = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        HoldSidestep = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        Ready = 0x03,

        /// <summary>
        /// TODO
        /// </summary>
        Stop = 0x04,

        /// <summary>
        /// TODO
        /// </summary>
        WalkForward = 0x05,

        /// <summary>
        /// TODO
        /// </summary>
        WalkBackwards = 0x06,

        /// <summary>
        /// TODO
        /// </summary>
        RunForward = 0x07,

        /// <summary>
        /// TODO
        /// </summary>
        Fallen = 0x08,

        /// <summary>
        /// TODO
        /// </summary>
        Interpolating = 0x09,

        /// <summary>
        /// TODO
        /// </summary>
        Hover = 0x0A,

        /// <summary>
        /// TODO
        /// </summary>
        On = 0x0B,

        /// <summary>
        /// TODO
        /// </summary>
        Off = 0x0C,

        /// <summary>
        /// TODO
        /// </summary>
        TurnRight = 0x0D,

        /// <summary>
        /// TODO
        /// </summary>
        TurnLeft = 0x0E,

        /// <summary>
        /// TODO
        /// </summary>
        SideStepRight = 0x0F,

        /// <summary>
        /// TODO
        /// </summary>
        SideStepLeft = 0x10,

        /// <summary>
        /// TODO
        /// </summary>
        Dead = 0x11,

        /// <summary>
        /// TODO
        /// </summary>
        Crouch = 0x12,

        /// <summary>
        /// TODO
        /// </summary>
        Sitting = 0x13,

        /// <summary>
        /// TODO
        /// </summary>
        Sleeping = 0x14,

        /// <summary>
        /// TODO
        /// </summary>
        Falling = 0x15,

        /// <summary>
        /// TODO
        /// </summary>
        Reload = 0x16,

        /// <summary>
        /// TODO
        /// </summary>
        Unload = 0x17,

        /// <summary>
        /// TODO
        /// </summary>
        Pickup = 0x18,

        /// <summary>
        /// TODO
        /// </summary>
        StoreInBackpack = 0x19,

        /// <summary>
        /// TODO
        /// </summary>
        Eat = 0x1A,

        /// <summary>
        /// TODO
        /// </summary>
        Drink = 0x1B,

        /// <summary>
        /// TODO
        /// </summary>
        Reading = 0x1C,

        /// <summary>
        /// TODO
        /// </summary>
        JumpCharging = 0x1D,

        /// <summary>
        /// TODO
        /// </summary>
        AimLevel = 0x1E,

        /// <summary>
        /// TODO
        /// </summary>
        AimHigh15 = 0x1F,

        /// <summary>
        /// TODO
        /// </summary>
        AimHigh30 = 0x20,

        /// <summary>
        /// TODO
        /// </summary>
        AimHigh45 = 0x21,

        /// <summary>
        /// TODO
        /// </summary>
        AimHigh60 = 0x22,

        /// <summary>
        /// TODO
        /// </summary>
        AimHigh75 = 0x23,

        /// <summary>
        /// TODO
        /// </summary>
        AimHigh90 = 0x24,

        /// <summary>
        /// TODO
        /// </summary>
        AimLow15 = 0x25,

        /// <summary>
        /// TODO
        /// </summary>
        AimLow30 = 0x26,

        /// <summary>
        /// TODO
        /// </summary>
        AimLow45 = 0x27,

        /// <summary>
        /// TODO
        /// </summary>
        AimLow60 = 0x28,

        /// <summary>
        /// TODO
        /// </summary>
        AimLow75 = 0x29,

        /// <summary>
        /// TODO
        /// </summary>
        AimLow90 = 0x2A,

        /// <summary>
        /// TODO
        /// </summary>
        MagicBlast = 0x2B,

        /// <summary>
        /// TODO
        /// </summary>
        MagicSelfHead = 0x2C,

        /// <summary>
        /// TODO
        /// </summary>
        MagicSelfHeart = 0x2D,

        /// <summary>
        /// TODO
        /// </summary>
        MagicBonus = 0x2E,

        /// <summary>
        /// TODO
        /// </summary>
        MagicClap = 0x2F,

        /// <summary>
        /// TODO
        /// </summary>
        MagicHarm = 0x30,

        /// <summary>
        /// TODO
        /// </summary>
        MagicHeal = 0x31,

        /// <summary>
        /// TODO
        /// </summary>
        MagicThrowMissile = 0x32,

        /// <summary>
        /// TODO
        /// </summary>
        MagicRecoilMissile = 0x33,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPenalty = 0x34,

        /// <summary>
        /// TODO
        /// </summary>
        MagicTransfer = 0x35,

        /// <summary>
        /// TODO
        /// </summary>
        MagicVision = 0x36,

        /// <summary>
        /// TODO
        /// </summary>
        MagicEnchantItem = 0x37,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPortal = 0x38,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPray = 0x39,

        /// <summary>
        /// TODO
        /// </summary>
        StopTurning = 0x3A,

        /// <summary>
        /// TODO
        /// </summary>
        Jump = 0x3B,

        /// <summary>
        /// TODO
        /// </summary>
        HandCombat = 0x3C,

        /// <summary>
        /// TODO
        /// </summary>
        NonCombat = 0x3D,

        /// <summary>
        /// TODO
        /// </summary>
        SwordCombat = 0x3E,

        /// <summary>
        /// TODO
        /// </summary>
        BowCombat = 0x3F,

        /// <summary>
        /// TODO
        /// </summary>
        SwordShieldCombat = 0x40,

        /// <summary>
        /// TODO
        /// </summary>
        CrossbowCombat = 0x41,

        /// <summary>
        /// TODO
        /// </summary>
        UnusedCombat = 0x42,

        /// <summary>
        /// TODO
        /// </summary>
        SlingCombat = 0x43,

        /// <summary>
        /// TODO
        /// </summary>
        TwoHandedSwordCombat = 0x44,

        /// <summary>
        /// TODO
        /// </summary>
        TwoHandedStaffCombat = 0x45,

        /// <summary>
        /// TODO
        /// </summary>
        DualWieldCombat = 0x46,

        /// <summary>
        /// TODO
        /// </summary>
        ThrownWeaponCombat = 0x47,

        /// <summary>
        /// TODO
        /// </summary>
        Graze = 0x48,

        /// <summary>
        /// TODO
        /// </summary>
        Magi = 0x49,

        /// <summary>
        /// TODO
        /// </summary>
        Hop = 0x4A,

        /// <summary>
        /// TODO
        /// </summary>
        Jumpup = 0x4B,

        /// <summary>
        /// TODO
        /// </summary>
        Cheer = 0x4C,

        /// <summary>
        /// TODO
        /// </summary>
        ChestBeat = 0x4D,

        /// <summary>
        /// TODO
        /// </summary>
        TippedLeft = 0x4E,

        /// <summary>
        /// TODO
        /// </summary>
        TippedRight = 0x4F,

        /// <summary>
        /// TODO
        /// </summary>
        FallDown = 0x50,

        /// <summary>
        /// TODO
        /// </summary>
        Twitch1 = 0x51,

        /// <summary>
        /// TODO
        /// </summary>
        Twitch2 = 0x52,

        /// <summary>
        /// TODO
        /// </summary>
        Twitch3 = 0x53,

        /// <summary>
        /// TODO
        /// </summary>
        Twitch4 = 0x54,

        /// <summary>
        /// TODO
        /// </summary>
        StaggerBackward = 0x55,

        /// <summary>
        /// TODO
        /// </summary>
        StaggerForward = 0x56,

        /// <summary>
        /// TODO
        /// </summary>
        Sanctuary = 0x57,

        /// <summary>
        /// TODO
        /// </summary>
        ThrustMed = 0x58,

        /// <summary>
        /// TODO
        /// </summary>
        ThrustLow = 0x59,

        /// <summary>
        /// TODO
        /// </summary>
        ThrustHigh = 0x5A,

        /// <summary>
        /// TODO
        /// </summary>
        SlashHigh = 0x5B,

        /// <summary>
        /// TODO
        /// </summary>
        SlashMed = 0x5C,

        /// <summary>
        /// TODO
        /// </summary>
        SlashLow = 0x5D,

        /// <summary>
        /// TODO
        /// </summary>
        BackhandHigh = 0x5E,

        /// <summary>
        /// TODO
        /// </summary>
        BackhandMed = 0x5F,

        /// <summary>
        /// TODO
        /// </summary>
        BackhandLow = 0x60,

        /// <summary>
        /// TODO
        /// </summary>
        Shoot = 0x61,

        /// <summary>
        /// TODO
        /// </summary>
        AttackHigh1 = 0x62,

        /// <summary>
        /// TODO
        /// </summary>
        AttackMed1 = 0x63,

        /// <summary>
        /// TODO
        /// </summary>
        AttackLow1 = 0x64,

        /// <summary>
        /// TODO
        /// </summary>
        AttackHigh2 = 0x65,

        /// <summary>
        /// TODO
        /// </summary>
        AttackMed2 = 0x66,

        /// <summary>
        /// TODO
        /// </summary>
        AttackLow2 = 0x67,

        /// <summary>
        /// TODO
        /// </summary>
        AttackHigh3 = 0x68,

        /// <summary>
        /// TODO
        /// </summary>
        AttackMed3 = 0x69,

        /// <summary>
        /// TODO
        /// </summary>
        AttackLow3 = 0x6A,

        /// <summary>
        /// TODO
        /// </summary>
        HeadThrow = 0x6B,

        /// <summary>
        /// TODO
        /// </summary>
        FistSlam = 0x6C,

        /// <summary>
        /// TODO
        /// </summary>
        BreatheFlame_ = 0x6D,

        /// <summary>
        /// TODO
        /// </summary>
        SpinAttack = 0x6E,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPowerUp01 = 0x6F,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPowerUp02 = 0x70,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPowerUp03 = 0x71,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPowerUp04 = 0x72,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPowerUp05 = 0x73,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPowerUp06 = 0x74,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPowerUp07 = 0x75,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPowerUp08 = 0x76,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPowerUp09 = 0x77,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPowerUp10 = 0x78,

        /// <summary>
        /// TODO
        /// </summary>
        ShakeFist = 0x79,

        /// <summary>
        /// TODO
        /// </summary>
        Beckon = 0x7A,

        /// <summary>
        /// TODO
        /// </summary>
        BeSeeingYou = 0x7B,

        /// <summary>
        /// TODO
        /// </summary>
        BlowKiss = 0x7C,

        /// <summary>
        /// TODO
        /// </summary>
        BowDeep = 0x7D,

        /// <summary>
        /// TODO
        /// </summary>
        ClapHands = 0x7E,

        /// <summary>
        /// TODO
        /// </summary>
        Cry = 0x7F,

        /// <summary>
        /// TODO
        /// </summary>
        Laugh = 0x80,

        /// <summary>
        /// TODO
        /// </summary>
        MimeEat = 0x81,

        /// <summary>
        /// TODO
        /// </summary>
        MimeDrink = 0x82,

        /// <summary>
        /// TODO
        /// </summary>
        Nod = 0x83,

        /// <summary>
        /// TODO
        /// </summary>
        Point = 0x84,

        /// <summary>
        /// TODO
        /// </summary>
        ShakeHead = 0x85,

        /// <summary>
        /// TODO
        /// </summary>
        Shrug = 0x86,

        /// <summary>
        /// TODO
        /// </summary>
        Wave = 0x87,

        /// <summary>
        /// TODO
        /// </summary>
        Akimbo = 0x88,

        /// <summary>
        /// TODO
        /// </summary>
        HeartyLaugh = 0x89,

        /// <summary>
        /// TODO
        /// </summary>
        Salute = 0x8A,

        /// <summary>
        /// TODO
        /// </summary>
        ScratchHead = 0x8B,

        /// <summary>
        /// TODO
        /// </summary>
        SmackHead = 0x8C,

        /// <summary>
        /// TODO
        /// </summary>
        TapFoot = 0x8D,

        /// <summary>
        /// TODO
        /// </summary>
        WaveHigh = 0x8E,

        /// <summary>
        /// TODO
        /// </summary>
        WaveLow = 0x8F,

        /// <summary>
        /// TODO
        /// </summary>
        YawnStretch = 0x90,

        /// <summary>
        /// TODO
        /// </summary>
        Cringe = 0x91,

        /// <summary>
        /// TODO
        /// </summary>
        Kneel = 0x92,

        /// <summary>
        /// TODO
        /// </summary>
        Plead = 0x93,

        /// <summary>
        /// TODO
        /// </summary>
        Shiver = 0x94,

        /// <summary>
        /// TODO
        /// </summary>
        Shoo = 0x95,

        /// <summary>
        /// TODO
        /// </summary>
        Slouch = 0x96,

        /// <summary>
        /// TODO
        /// </summary>
        Spit = 0x97,

        /// <summary>
        /// TODO
        /// </summary>
        Surrender = 0x98,

        /// <summary>
        /// TODO
        /// </summary>
        Woah = 0x99,

        /// <summary>
        /// TODO
        /// </summary>
        Winded = 0x9A,

        /// <summary>
        /// TODO
        /// </summary>
        YMCA = 0x9B,

        /// <summary>
        /// TODO
        /// </summary>
        EnterGame = 0x9C,

        /// <summary>
        /// TODO
        /// </summary>
        ExitGame = 0x9D,

        /// <summary>
        /// TODO
        /// </summary>
        OnCreation = 0x9E,

        /// <summary>
        /// TODO
        /// </summary>
        OnDestruction = 0x9F,

        /// <summary>
        /// TODO
        /// </summary>
        EnterPortal = 0xA0,

        /// <summary>
        /// TODO
        /// </summary>
        ExitPortal = 0xA1,

        /// <summary>
        /// TODO
        /// </summary>
        Cancel = 0xA2,

        /// <summary>
        /// TODO
        /// </summary>
        UseSelected = 0xA3,

        /// <summary>
        /// TODO
        /// </summary>
        AutosortSelected = 0xA4,

        /// <summary>
        /// TODO
        /// </summary>
        DropSelected = 0xA5,

        /// <summary>
        /// TODO
        /// </summary>
        GiveSelected = 0xA6,

        /// <summary>
        /// TODO
        /// </summary>
        SplitSelected = 0xA7,

        /// <summary>
        /// TODO
        /// </summary>
        ExamineSelected = 0xA8,

        /// <summary>
        /// TODO
        /// </summary>
        CreateShortcutToSelected = 0xA9,

        /// <summary>
        /// TODO
        /// </summary>
        PreviousCompassItem = 0xAA,

        /// <summary>
        /// TODO
        /// </summary>
        NextCompassItem = 0xAB,

        /// <summary>
        /// TODO
        /// </summary>
        ClosestCompassItem = 0xAC,

        /// <summary>
        /// TODO
        /// </summary>
        PreviousSelection = 0xAD,

        /// <summary>
        /// TODO
        /// </summary>
        LastAttacker = 0xAE,

        /// <summary>
        /// TODO
        /// </summary>
        PreviousFellow = 0xAF,

        /// <summary>
        /// TODO
        /// </summary>
        NextFellow = 0xB0,

        /// <summary>
        /// TODO
        /// </summary>
        ToggleCombat = 0xB1,

        /// <summary>
        /// TODO
        /// </summary>
        HighAttack = 0xB2,

        /// <summary>
        /// TODO
        /// </summary>
        MediumAttack = 0xB3,

        /// <summary>
        /// TODO
        /// </summary>
        LowAttack = 0xB4,

        /// <summary>
        /// TODO
        /// </summary>
        EnterChat = 0xB5,

        /// <summary>
        /// TODO
        /// </summary>
        ToggleChat = 0xB6,

        /// <summary>
        /// TODO
        /// </summary>
        SavePosition = 0xB7,

        /// <summary>
        /// TODO
        /// </summary>
        OptionsPanel = 0xB8,

        /// <summary>
        /// TODO
        /// </summary>
        ResetView = 0xB9,

        /// <summary>
        /// TODO
        /// </summary>
        CameraLeftRotate = 0xBA,

        /// <summary>
        /// TODO
        /// </summary>
        CameraRightRotate = 0xBB,

        /// <summary>
        /// TODO
        /// </summary>
        CameraRaise = 0xBC,

        /// <summary>
        /// TODO
        /// </summary>
        CameraLower = 0xBD,

        /// <summary>
        /// TODO
        /// </summary>
        CameraCloser = 0xBE,

        /// <summary>
        /// TODO
        /// </summary>
        CameraFarther = 0xBF,

        /// <summary>
        /// TODO
        /// </summary>
        FloorView = 0xC0,

        /// <summary>
        /// TODO
        /// </summary>
        MouseLook = 0xC1,

        /// <summary>
        /// TODO
        /// </summary>
        PreviousItem = 0xC2,

        /// <summary>
        /// TODO
        /// </summary>
        NextItem = 0xC3,

        /// <summary>
        /// TODO
        /// </summary>
        ClosestItem = 0xC4,

        /// <summary>
        /// TODO
        /// </summary>
        ShiftView = 0xC5,

        /// <summary>
        /// TODO
        /// </summary>
        MapView = 0xC6,

        /// <summary>
        /// TODO
        /// </summary>
        AutoRun = 0xC7,

        /// <summary>
        /// TODO
        /// </summary>
        DecreasePowerSetting = 0xC8,

        /// <summary>
        /// TODO
        /// </summary>
        IncreasePowerSetting = 0xC9,

        /// <summary>
        /// TODO
        /// </summary>
        Pray = 0xCA,

        /// <summary>
        /// TODO
        /// </summary>
        Mock = 0xCB,

        /// <summary>
        /// TODO
        /// </summary>
        Teapot = 0xCC,

        /// <summary>
        /// TODO
        /// </summary>
        SpecialAttack1 = 0xCD,

        /// <summary>
        /// TODO
        /// </summary>
        SpecialAttack2 = 0xCE,

        /// <summary>
        /// TODO
        /// </summary>
        SpecialAttack3 = 0xCF,

        /// <summary>
        /// TODO
        /// </summary>
        MissileAttack1 = 0xD0,

        /// <summary>
        /// TODO
        /// </summary>
        MissileAttack2 = 0xD1,

        /// <summary>
        /// TODO
        /// </summary>
        MissileAttack3 = 0xD2,

        /// <summary>
        /// TODO
        /// </summary>
        CastSpell = 0xD3,

        /// <summary>
        /// TODO
        /// </summary>
        Flatulence = 0xD4,

        /// <summary>
        /// TODO
        /// </summary>
        FirstPersonView = 0xD5,

        /// <summary>
        /// TODO
        /// </summary>
        AllegiancePanel = 0xD6,

        /// <summary>
        /// TODO
        /// </summary>
        FellowshipPanel = 0xD7,

        /// <summary>
        /// TODO
        /// </summary>
        SpellbookPanel = 0xD8,

        /// <summary>
        /// TODO
        /// </summary>
        SpellComponentsPanel = 0xD9,

        /// <summary>
        /// TODO
        /// </summary>
        HousePanel = 0xDA,

        /// <summary>
        /// TODO
        /// </summary>
        AttributesPanel = 0xDB,

        /// <summary>
        /// TODO
        /// </summary>
        SkillsPanel = 0xDC,

        /// <summary>
        /// TODO
        /// </summary>
        MapPanel = 0xDD,

        /// <summary>
        /// TODO
        /// </summary>
        InventoryPanel = 0xDE,

        /// <summary>
        /// TODO
        /// </summary>
        Demonet = 0xDF,

        /// <summary>
        /// TODO
        /// </summary>
        UseMagicStaff = 0xE0,

        /// <summary>
        /// TODO
        /// </summary>
        UseMagicWand = 0xE1,

        /// <summary>
        /// TODO
        /// </summary>
        Blink = 0xE2,

        /// <summary>
        /// TODO
        /// </summary>
        Bite = 0xE3,

        /// <summary>
        /// TODO
        /// </summary>
        TwitchSubstate1 = 0xE4,

        /// <summary>
        /// TODO
        /// </summary>
        TwitchSubstate2 = 0xE5,

        /// <summary>
        /// TODO
        /// </summary>
        TwitchSubstate3 = 0xE6,

        /// <summary>
        /// TODO
        /// </summary>
        CaptureScreenshotToFile = 0xE7,

        /// <summary>
        /// TODO
        /// </summary>
        BowNoAmmo = 0xE8,

        /// <summary>
        /// TODO
        /// </summary>
        CrossBowNoAmmo = 0xE9,

        /// <summary>
        /// TODO
        /// </summary>
        ShakeFistState = 0xEA,

        /// <summary>
        /// TODO
        /// </summary>
        PrayState = 0xEB,

        /// <summary>
        /// TODO
        /// </summary>
        BowDeepState = 0xEC,

        /// <summary>
        /// TODO
        /// </summary>
        ClapHandsState = 0xED,

        /// <summary>
        /// TODO
        /// </summary>
        CrossArmsState = 0xEE,

        /// <summary>
        /// TODO
        /// </summary>
        ShiverState = 0xEF,

        /// <summary>
        /// TODO
        /// </summary>
        PointState = 0xF0,

        /// <summary>
        /// TODO
        /// </summary>
        WaveState = 0xF1,

        /// <summary>
        /// TODO
        /// </summary>
        AkimboState = 0xF2,

        /// <summary>
        /// TODO
        /// </summary>
        SaluteState = 0xF3,

        /// <summary>
        /// TODO
        /// </summary>
        ScratchHeadState = 0xF4,

        /// <summary>
        /// TODO
        /// </summary>
        TapFootState = 0xF5,

        /// <summary>
        /// TODO
        /// </summary>
        LeanState = 0xF6,

        /// <summary>
        /// TODO
        /// </summary>
        KneelState = 0xF7,

        /// <summary>
        /// TODO
        /// </summary>
        PleadState = 0xF8,

        /// <summary>
        /// TODO
        /// </summary>
        ATOYOT = 0xF9,

        /// <summary>
        /// TODO
        /// </summary>
        SlouchState = 0xFA,

        /// <summary>
        /// TODO
        /// </summary>
        SurrenderState = 0xFB,

        /// <summary>
        /// TODO
        /// </summary>
        WoahState = 0xFC,

        /// <summary>
        /// TODO
        /// </summary>
        WindedState = 0xFD,

        /// <summary>
        /// TODO
        /// </summary>
        AutoCreateShortcuts = 0xFE,

        /// <summary>
        /// TODO
        /// </summary>
        AutoRepeatAttacks = 0xFF,

        /// <summary>
        /// TODO
        /// </summary>
        AutoTarget = 0x100,

        /// <summary>
        /// TODO
        /// </summary>
        AdvancedCombatInterface = 0x101,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreAllegianceRequests = 0x102,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreFellowshipRequests = 0x103,

        /// <summary>
        /// TODO
        /// </summary>
        InvertMouseLook = 0x104,

        /// <summary>
        /// TODO
        /// </summary>
        LetPlayersGiveYouItems = 0x105,

        /// <summary>
        /// TODO
        /// </summary>
        AutoTrackCombatTargets = 0x106,

        /// <summary>
        /// TODO
        /// </summary>
        DisplayTooltips = 0x107,

        /// <summary>
        /// TODO
        /// </summary>
        AttemptToDeceivePlayers = 0x108,

        /// <summary>
        /// TODO
        /// </summary>
        RunAsDefaultMovement = 0x109,

        /// <summary>
        /// TODO
        /// </summary>
        StayInChatModeAfterSend = 0x10A,

        /// <summary>
        /// TODO
        /// </summary>
        RightClickToMouseLook = 0x10B,

        /// <summary>
        /// TODO
        /// </summary>
        VividTargetIndicator = 0x10C,

        /// <summary>
        /// TODO
        /// </summary>
        SelectSelf = 0x10D,

        /// <summary>
        /// TODO
        /// </summary>
        SkillHealSelf = 0x10E,

        /// <summary>
        /// TODO
        /// </summary>
        NextMonster = 0x10F,

        /// <summary>
        /// TODO
        /// </summary>
        PreviousMonster = 0x110,

        /// <summary>
        /// TODO
        /// </summary>
        ClosestMonster = 0x111,

        /// <summary>
        /// TODO
        /// </summary>
        NextPlayer = 0x112,

        /// <summary>
        /// TODO
        /// </summary>
        PreviousPlayer = 0x113,

        /// <summary>
        /// TODO
        /// </summary>
        ClosestPlayer = 0x114,

        /// <summary>
        /// TODO
        /// </summary>
        SnowAngelState = 0x115,

        /// <summary>
        /// TODO
        /// </summary>
        WarmHands = 0x116,

        /// <summary>
        /// TODO
        /// </summary>
        CurtseyState = 0x117,

        /// <summary>
        /// TODO
        /// </summary>
        AFKState = 0x118,

        /// <summary>
        /// TODO
        /// </summary>
        MeditateState = 0x119,

        /// <summary>
        /// TODO
        /// </summary>
        TradePanel = 0x11A,

        /// <summary>
        /// TODO
        /// </summary>
        LogOut = 0x11B,

        /// <summary>
        /// TODO
        /// </summary>
        DoubleSlashLow = 0x11C,

        /// <summary>
        /// TODO
        /// </summary>
        DoubleSlashMed = 0x11D,

        /// <summary>
        /// TODO
        /// </summary>
        DoubleSlashHigh = 0x11E,

        /// <summary>
        /// TODO
        /// </summary>
        TripleSlashLow = 0x11F,

        /// <summary>
        /// TODO
        /// </summary>
        TripleSlashMed = 0x120,

        /// <summary>
        /// TODO
        /// </summary>
        TripleSlashHigh = 0x121,

        /// <summary>
        /// TODO
        /// </summary>
        DoubleThrustLow = 0x122,

        /// <summary>
        /// TODO
        /// </summary>
        DoubleThrustMed = 0x123,

        /// <summary>
        /// TODO
        /// </summary>
        DoubleThrustHigh = 0x124,

        /// <summary>
        /// TODO
        /// </summary>
        TripleThrustLow = 0x125,

        /// <summary>
        /// TODO
        /// </summary>
        TripleThrustMed = 0x126,

        /// <summary>
        /// TODO
        /// </summary>
        TripleThrustHigh = 0x127,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPowerUp01Purple = 0x128,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPowerUp02Purple = 0x129,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPowerUp03Purple = 0x12A,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPowerUp04Purple = 0x12B,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPowerUp05Purple = 0x12C,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPowerUp06Purple = 0x12D,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPowerUp07Purple = 0x12E,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPowerUp08Purple = 0x12F,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPowerUp09Purple = 0x130,

        /// <summary>
        /// TODO
        /// </summary>
        MagicPowerUp10Purple = 0x131,

        /// <summary>
        /// TODO
        /// </summary>
        Helper = 0x132,

        /// <summary>
        /// TODO
        /// </summary>
        Pickup5 = 0x133,

        /// <summary>
        /// TODO
        /// </summary>
        Pickup10 = 0x134,

        /// <summary>
        /// TODO
        /// </summary>
        Pickup15 = 0x135,

        /// <summary>
        /// TODO
        /// </summary>
        Pickup20 = 0x136,

        /// <summary>
        /// TODO
        /// </summary>
        HouseRecall = 0x137,

        /// <summary>
        /// TODO
        /// </summary>
        AtlatlCombat = 0x138,

        /// <summary>
        /// TODO
        /// </summary>
        ThrownShieldCombat = 0x139,

        /// <summary>
        /// TODO
        /// </summary>
        SitState = 0x13A,

        /// <summary>
        /// TODO
        /// </summary>
        SitCrossleggedState = 0x13B,

        /// <summary>
        /// TODO
        /// </summary>
        SitBackState = 0x13C,

        /// <summary>
        /// TODO
        /// </summary>
        PointLeftState = 0x13D,

        /// <summary>
        /// TODO
        /// </summary>
        PointRightState = 0x13E,

        /// <summary>
        /// TODO
        /// </summary>
        TalktotheHandState = 0x13F,

        /// <summary>
        /// TODO
        /// </summary>
        PointDownState = 0x140,

        /// <summary>
        /// TODO
        /// </summary>
        DrudgeDanceState = 0x141,

        /// <summary>
        /// TODO
        /// </summary>
        PossumState = 0x142,

        /// <summary>
        /// TODO
        /// </summary>
        ReadState = 0x143,

        /// <summary>
        /// TODO
        /// </summary>
        ThinkerState = 0x144,

        /// <summary>
        /// TODO
        /// </summary>
        HaveASeatState = 0x145,

        /// <summary>
        /// TODO
        /// </summary>
        AtEaseState = 0x146,

        /// <summary>
        /// TODO
        /// </summary>
        NudgeLeft = 0x147,

        /// <summary>
        /// TODO
        /// </summary>
        NudgeRight = 0x148,

        /// <summary>
        /// TODO
        /// </summary>
        PointLeft = 0x149,

        /// <summary>
        /// TODO
        /// </summary>
        PointRight = 0x14A,

        /// <summary>
        /// TODO
        /// </summary>
        PointDown = 0x14B,

        /// <summary>
        /// TODO
        /// </summary>
        Knock = 0x14C,

        /// <summary>
        /// TODO
        /// </summary>
        ScanHorizon = 0x14D,

        /// <summary>
        /// TODO
        /// </summary>
        DrudgeDance = 0x14E,

        /// <summary>
        /// TODO
        /// </summary>
        HaveASeat = 0x14F,

        /// <summary>
        /// TODO
        /// </summary>
        LifestoneRecall = 0x150,

        /// <summary>
        /// TODO
        /// </summary>
        CharacterOptionsPanel = 0x151,

        /// <summary>
        /// TODO
        /// </summary>
        SoundAndGraphicsPanel = 0x152,

        /// <summary>
        /// TODO
        /// </summary>
        HelpfulSpellsPanel = 0x153,

        /// <summary>
        /// TODO
        /// </summary>
        HarmfulSpellsPanel = 0x154,

        /// <summary>
        /// TODO
        /// </summary>
        CharacterInformationPanel = 0x155,

        /// <summary>
        /// TODO
        /// </summary>
        LinkStatusPanel = 0x156,

        /// <summary>
        /// TODO
        /// </summary>
        VitaePanel = 0x157,

        /// <summary>
        /// TODO
        /// </summary>
        ShareFellowshipXP = 0x158,

        /// <summary>
        /// TODO
        /// </summary>
        ShareFellowshipLoot = 0x159,

        /// <summary>
        /// TODO
        /// </summary>
        AcceptCorpseLooting = 0x15A,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreTradeRequests = 0x15B,

        /// <summary>
        /// TODO
        /// </summary>
        DisableWeather = 0x15C,

        /// <summary>
        /// TODO
        /// </summary>
        DisableHouseEffect = 0x15D,

        /// <summary>
        /// TODO
        /// </summary>
        SideBySideVitals = 0x15E,

        /// <summary>
        /// TODO
        /// </summary>
        ShowRadarCoordinates = 0x15F,

        /// <summary>
        /// TODO
        /// </summary>
        ShowSpellDurations = 0x160,

        /// <summary>
        /// TODO
        /// </summary>
        MuteOnLosingFocus = 0x161,

        /// <summary>
        /// TODO
        /// </summary>
        Fishing = 0x162,

        /// <summary>
        /// TODO
        /// </summary>
        MarketplaceRecall = 0x163,

        /// <summary>
        /// TODO
        /// </summary>
        EnterPKLite = 0x164,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceChat = 0x165,

        /// <summary>
        /// TODO
        /// </summary>
        AutomaticallyAcceptFellowshipRequests = 0x166,

        /// <summary>
        /// TODO
        /// </summary>
        Reply = 0x167,

        /// <summary>
        /// TODO
        /// </summary>
        MonarchReply = 0x168,

        /// <summary>
        /// TODO
        /// </summary>
        PatronReply = 0x169,

        /// <summary>
        /// TODO
        /// </summary>
        ToggleCraftingChanceOfSuccessDialog = 0x16A,

        /// <summary>
        /// TODO
        /// </summary>
        UseClosestUnopenedCorpse = 0x16B,

        /// <summary>
        /// TODO
        /// </summary>
        UseNextUnopenedCorpse = 0x16C,

        /// <summary>
        /// TODO
        /// </summary>
        IssueSlashCommand = 0x16D,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceHometownRecall = 0x16E,

        /// <summary>
        /// TODO
        /// </summary>
        PKArenaRecall = 0x16F,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandSlashHigh = 0x170,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandSlashMed = 0x171,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandSlashLow = 0x172,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandThrustHigh = 0x173,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandThrustMed = 0x174,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandThrustLow = 0x175,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandDoubleSlashLow = 0x176,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandDoubleSlashMed = 0x177,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandDoubleSlashHigh = 0x178,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandTripleSlashLow = 0x179,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandTripleSlashMed = 0x17A,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandTripleSlashHigh = 0x17B,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandDoubleThrustLow = 0x17C,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandDoubleThrustMed = 0x17D,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandDoubleThrustHigh = 0x17E,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandTripleThrustLow = 0x17F,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandTripleThrustMed = 0x180,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandTripleThrustHigh = 0x181,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandKick = 0x182,

        /// <summary>
        /// TODO
        /// </summary>
        AttackHigh4 = 0x183,

        /// <summary>
        /// TODO
        /// </summary>
        AttackMed4 = 0x184,

        /// <summary>
        /// TODO
        /// </summary>
        AttackLow4 = 0x185,

        /// <summary>
        /// TODO
        /// </summary>
        AttackHigh5 = 0x186,

        /// <summary>
        /// TODO
        /// </summary>
        AttackMed5 = 0x187,

        /// <summary>
        /// TODO
        /// </summary>
        AttackLow5 = 0x188,

        /// <summary>
        /// TODO
        /// </summary>
        AttackHigh6 = 0x189,

        /// <summary>
        /// TODO
        /// </summary>
        AttackMed6 = 0x18A,

        /// <summary>
        /// TODO
        /// </summary>
        AttackLow6 = 0x18B,

        /// <summary>
        /// TODO
        /// </summary>
        PunchFastHigh = 0x18C,

        /// <summary>
        /// TODO
        /// </summary>
        PunchFastMed = 0x18D,

        /// <summary>
        /// TODO
        /// </summary>
        PunchFastLow = 0x18E,

        /// <summary>
        /// TODO
        /// </summary>
        PunchSlowHigh = 0x18F,

        /// <summary>
        /// TODO
        /// </summary>
        PunchSlowMed = 0x190,

        /// <summary>
        /// TODO
        /// </summary>
        PunchSlowLow = 0x191,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandPunchFastHigh = 0x192,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandPunchFastMed = 0x193,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandPunchFastLow = 0x194,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandPunchSlowHigh = 0x195,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandPunchSlowMed = 0x196,

        /// <summary>
        /// TODO
        /// </summary>
        OffhandPunchSlowLow = 0x197,

    }

    /// <summary>
    /// The stance for a character or monster.
    /// </summary>
    public enum StanceMode : ushort {
        /// <summary>
        /// TODO
        /// </summary>
        HandCombat = 0x3C,

        /// <summary>
        /// TODO
        /// </summary>
        NonCombat = 0x3D,

        /// <summary>
        /// TODO
        /// </summary>
        SwordCombat = 0x3E,

        /// <summary>
        /// TODO
        /// </summary>
        BowCombat = 0x3F,

        /// <summary>
        /// TODO
        /// </summary>
        SwordShieldCombat = 0x40,

        /// <summary>
        /// TODO
        /// </summary>
        CrossbowCombat = 0x41,

        /// <summary>
        /// TODO
        /// </summary>
        UnusedCombat = 0x42,

        /// <summary>
        /// TODO
        /// </summary>
        SlingCombat = 0x43,

        /// <summary>
        /// TODO
        /// </summary>
        TwoHandedSwordCombat = 0x44,

        /// <summary>
        /// TODO
        /// </summary>
        TwoHandedStaffCombat = 0x45,

        /// <summary>
        /// TODO
        /// </summary>
        DualWieldCombat = 0x46,

        /// <summary>
        /// TODO
        /// </summary>
        ThrownWeaponCombat = 0x47,

        /// <summary>
        /// TODO
        /// </summary>
        BowNoAmmo = 0xE8,

        /// <summary>
        /// TODO
        /// </summary>
        CrossBowNoAmmo = 0xE9,

        /// <summary>
        /// TODO
        /// </summary>
        AtlatlCombat = 0x138,

        /// <summary>
        /// TODO
        /// </summary>
        ThrownShieldCombat = 0x139,

    }

    /// <summary>
    /// The movement (forward, side, turn) for a character or monster.
    /// </summary>
    public enum MovementCommand : ushort {
        /// <summary>
        /// TODO
        /// </summary>
        HoldRun = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        HoldSidestep = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        WalkForward = 0x05,

        /// <summary>
        /// TODO
        /// </summary>
        WalkBackwards = 0x06,

        /// <summary>
        /// TODO
        /// </summary>
        RunForward = 0x07,

        /// <summary>
        /// TODO
        /// </summary>
        TurnRight = 0x0D,

        /// <summary>
        /// TODO
        /// </summary>
        TurnLeft = 0x0E,

        /// <summary>
        /// TODO
        /// </summary>
        SideStepRight = 0x0F,

        /// <summary>
        /// TODO
        /// </summary>
        SideStepLeft = 0x10,

    }

    /// <summary>
    /// The type response to a chargen request
    /// </summary>
    public enum CharGenResponseType : uint {
        /// <summary>
        /// TODO
        /// </summary>
        OK = 0x0001,

        /// <summary>
        /// TODO
        /// </summary>
        NameInUse = 0x0003,

        /// <summary>
        /// TODO
        /// </summary>
        NameBanned = 0x0004,

        /// <summary>
        /// TODO
        /// </summary>
        Corrupt = 0x0005,

        /// <summary>
        /// TODO
        /// </summary>
        Corrupt_0x0006 = 0x0006,

        /// <summary>
        /// TODO
        /// </summary>
        AdminPrivilegeDenied = 0x0007,

    }

    /// <summary>
    /// The CharacterErrorType identifies the type of character error that has occured.
    /// </summary>
    public enum CharacterErrorType : uint {
        /// <summary>
        /// ID_CHAR_ERROR_LOGON
        /// </summary>
        Logon = 0x01,

        /// <summary>
        /// ID_CHAR_ERROR_ACCOUNT_LOGON
        /// </summary>
        AccountLogin = 0x03,

        /// <summary>
        /// ID_CHAR_ERROR_SERVER_CRASH
        /// </summary>
        ServerCrash = 0x04,

        /// <summary>
        /// ID_CHAR_ERROR_LOGOFF
        /// </summary>
        Logoff = 0x05,

        /// <summary>
        /// ID_CHAR_ERROR_DELETE
        /// </summary>
        Delete = 0x06,

        /// <summary>
        /// ID_CHAR_ERROR_SERVER_CRASH
        /// </summary>
        ServerCrash2 = 0x08,

        /// <summary>
        /// ID_CHAR_ERROR_ACCOUNT_INVALID
        /// </summary>
        AccountInvalid = 0x09,

        /// <summary>
        /// ID_CHAR_ERROR_ACCOUNT_DOESNT_EXIST
        /// </summary>
        AccountDoesntExist = 0x0A,

        /// <summary>
        /// ID_CHAR_ERROR_ENTER_GAME_GENERIC
        /// </summary>
        EnterGameGeneric = 0x0B,

        /// <summary>
        /// ID_CHAR_ERROR_ENTER_GAME_STRESS_ACCOUNT
        /// </summary>
        EnterGameStressAccount = 0x0C,

        /// <summary>
        /// ID_CHAR_ERROR_ENTER_GAME_CHARACTER_IN_WORLD
        /// </summary>
        EnterGameCharacterInWorld = 0x0D,

        /// <summary>
        /// ID_CHAR_ERROR_ENTER_GAME_PLAYER_ACCOUNT_MISSING
        /// </summary>
        EnterGamePlayerAccountMissing = 0x0E,

        /// <summary>
        /// ID_CHAR_ERROR_ENTER_GAME_CHARACTER_NOT_OWNED
        /// </summary>
        EnterGameCharacterNotOwned = 0x0F,

        /// <summary>
        /// ID_CHAR_ERROR_ENTER_GAME_CHARACTER_IN_WORLD_SERVER
        /// </summary>
        EnterGameCharacterInWorldServer = 0x10,

        /// <summary>
        /// ID_CHAR_ERROR_ENTER_GAME_OLD_CHARACTER
        /// </summary>
        EnterGameOldCharacter = 0x11,

        /// <summary>
        /// ID_CHAR_ERROR_ENTER_GAME_CORRUPT_CHARACTER
        /// </summary>
        EnterGameCorruptCharacter = 0x12,

        /// <summary>
        /// ID_CHAR_ERROR_ENTER_GAME_START_SERVER_DOWN
        /// </summary>
        EnterGameStartServerDown = 0x13,

        /// <summary>
        /// ID_CHAR_ERROR_ENTER_GAME_COULDNT_PLACE_CHARACTER
        /// </summary>
        EnterGameCouldntPlaceCharacter = 0x14,

        /// <summary>
        /// ID_CHAR_ERROR_LOGON_SERVER_FULL
        /// </summary>
        LogonServerFull = 0x15,

        /// <summary>
        /// ID_CHAR_ERROR_ENTER_GAME_CHARACTER_LOCKED
        /// </summary>
        EnterGameCharacterLocked = 0x17,

        /// <summary>
        /// ID_CHAR_ERROR_SUBSCRIPTION_EXPIRED
        /// </summary>
        SubscriptionExpired = 0x18,

    }

    /// <summary>
    /// The state flags for an object
    /// </summary>
    [Flags]
    public enum PhysicsState : uint {
        /// <summary>
        /// TODO
        /// </summary>
        None = 0x00000000,

        /// <summary>
        /// TODO
        /// </summary>
        Static = 0x00000001,

        /// <summary>
        /// TODO
        /// </summary>
        Ethereal = 0x00000004,

        /// <summary>
        /// TODO
        /// </summary>
        ReportCollision = 0x00000008,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreCollision = 0x00000010,

        /// <summary>
        /// TODO
        /// </summary>
        NoDraw = 0x00000020,

        /// <summary>
        /// TODO
        /// </summary>
        Missle = 0x00000040,

        /// <summary>
        /// TODO
        /// </summary>
        Pushable = 0x00000080,

        /// <summary>
        /// TODO
        /// </summary>
        AlignPath = 0x00000100,

        /// <summary>
        /// TODO
        /// </summary>
        PathClipped = 0x00000200,

        /// <summary>
        /// TODO
        /// </summary>
        Gravity = 0x00000400,

        /// <summary>
        /// TODO
        /// </summary>
        LightingOn = 0x00000800,

        /// <summary>
        /// TODO
        /// </summary>
        ParticleEmitter = 0x00001000,

        /// <summary>
        /// TODO
        /// </summary>
        Hidden = 0x00004000,

        /// <summary>
        /// TODO
        /// </summary>
        ScriptedCollision = 0x00008000,

        /// <summary>
        /// TODO
        /// </summary>
        HasPhysicsBsp = 0x00010000,

        /// <summary>
        /// TODO
        /// </summary>
        Inelastic = 0x00020000,

        /// <summary>
        /// TODO
        /// </summary>
        HasDefaultAnim = 0x00040000,

        /// <summary>
        /// TODO
        /// </summary>
        HasDefaultScript = 0x00080000,

        /// <summary>
        /// TODO
        /// </summary>
        Cloaked = 0x00100000,

        /// <summary>
        /// TODO
        /// </summary>
        ReportCollisionAsEnvironment = 0x00200000,

        /// <summary>
        /// TODO
        /// </summary>
        EdgeSlide = 0x00400000,

        /// <summary>
        /// TODO
        /// </summary>
        Sledding = 0x00800000,

        /// <summary>
        /// TODO
        /// </summary>
        Frozen = 0x01000000,

    }

    /// <summary>
    /// The TurbineChatType identifies the type of Turbine Chat message.
    /// </summary>
    public enum TurbineChatType : uint {
        /// <summary>
        /// TODO
        /// </summary>
        ServerToClientMessage = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        ClientToServerMessage = 0x03,

        /// <summary>
        /// TODO
        /// </summary>
        AckClientToServerMessage = 0x05,

    }

    /// <summary>
    /// The ResourceType identifies the dat file to be used.
    /// </summary>
    public enum ResourceType : long {
        /// <summary>
        /// TODO
        /// </summary>
        client_portal = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        client_cell_1 = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        client_local_English = 0x03,

    }

    /// <summary>
    /// The CompressionType identifies the type of data compression used.
    /// </summary>
    public enum CompressionType : byte {
        /// <summary>
        /// TODO
        /// </summary>
        None = 0x00,

        /// <summary>
        /// TODO
        /// </summary>
        ZLib = 0x01,

    }

    /// <summary>
    /// The AttributeMask selects which creature attributes highlighting is applied to.
    /// </summary>
    [Flags]
    public enum AttributeMask : ushort {
        /// <summary>
        /// TODO
        /// </summary>
        Strength = 0x0001,

        /// <summary>
        /// TODO
        /// </summary>
        Endurance = 0x0002,

        /// <summary>
        /// TODO
        /// </summary>
        Quickness = 0x0004,

        /// <summary>
        /// TODO
        /// </summary>
        Coordination = 0x0008,

        /// <summary>
        /// TODO
        /// </summary>
        Focus = 0x0010,

        /// <summary>
        /// TODO
        /// </summary>
        Self = 0x0020,

        /// <summary>
        /// TODO
        /// </summary>
        Health = 0x0040,

        /// <summary>
        /// TODO
        /// </summary>
        Stamina = 0x0080,

        /// <summary>
        /// TODO
        /// </summary>
        Mana = 0x0100,

    }

    /// <summary>
    /// The DamageType identifies the type of damage.
    /// </summary>
    [Flags]
    public enum DamageType : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Slashing = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        Piercing = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        Bludgeoning = 0x04,

        /// <summary>
        /// TODO
        /// </summary>
        Cold = 0x08,

        /// <summary>
        /// TODO
        /// </summary>
        Fire = 0x10,

        /// <summary>
        /// TODO
        /// </summary>
        Acid = 0x20,

        /// <summary>
        /// TODO
        /// </summary>
        Electric = 0x40,

    }

    /// <summary>
    /// The HookAppraisalFlags identifies various properties for an item hooked.
    /// </summary>
    [Flags]
    public enum HookAppraisalFlags : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Inscribable = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        IsHealer = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        IsLockpick = 0x08,

    }

    /// <summary>
    /// The ArmorHighlightMask selects which armor attributes highlighting is applied to.
    /// </summary>
    [Flags]
    public enum ArmorHighlightMask : ushort {
        /// <summary>
        /// TODO
        /// </summary>
        ArmorLevel = 0x0001,

        /// <summary>
        /// TODO
        /// </summary>
        SlashingProtection = 0x0002,

        /// <summary>
        /// TODO
        /// </summary>
        PiercingProtection = 0x0004,

        /// <summary>
        /// TODO
        /// </summary>
        BludgeoningProtection = 0x0008,

        /// <summary>
        /// TODO
        /// </summary>
        ColdProtection = 0x0010,

        /// <summary>
        /// TODO
        /// </summary>
        FireProtection = 0x0020,

        /// <summary>
        /// TODO
        /// </summary>
        AcidProtection = 0x0040,

        /// <summary>
        /// TODO
        /// </summary>
        ElectricalProtection = 0x0080,

    }

    /// <summary>
    /// The ResistHighlightMask selects which wand attributes highlighting is applied to.
    /// </summary>
    [Flags]
    public enum ResistHighlightMask : ushort {
        /// <summary>
        /// TODO
        /// </summary>
        ResistSlash = 0x0001,

        /// <summary>
        /// TODO
        /// </summary>
        ResistPierce = 0x0002,

        /// <summary>
        /// TODO
        /// </summary>
        ResistBludgeon = 0x0004,

        /// <summary>
        /// TODO
        /// </summary>
        ResistFire = 0x0008,

        /// <summary>
        /// TODO
        /// </summary>
        ResistCold = 0x0010,

        /// <summary>
        /// TODO
        /// </summary>
        ResistAcid = 0x0020,

        /// <summary>
        /// TODO
        /// </summary>
        ResistElectric = 0x0040,

        /// <summary>
        /// TODO
        /// </summary>
        ResistHealthBoost = 0x0080,

        /// <summary>
        /// TODO
        /// </summary>
        ResistStaminaDrain = 0x0100,

        /// <summary>
        /// TODO
        /// </summary>
        ResistStaminaBoost = 0x0200,

        /// <summary>
        /// TODO
        /// </summary>
        ResistManaDrain = 0x0400,

        /// <summary>
        /// TODO
        /// </summary>
        ResistManaBoost = 0x0800,

        /// <summary>
        /// TODO
        /// </summary>
        ManaConversionMod = 0x1000,

        /// <summary>
        /// TODO
        /// </summary>
        ElementalDamageMod = 0x2000,

        /// <summary>
        /// TODO
        /// </summary>
        ResistNether = 0x4000,

    }

    /// <summary>
    /// The WeaponHighlightMask selects which weapon attributes highlighting is applied to.
    /// </summary>
    [Flags]
    public enum WeaponHighlightMask : ushort {
        /// <summary>
        /// TODO
        /// </summary>
        AttackSkill = 0x0001,

        /// <summary>
        /// TODO
        /// </summary>
        MeleeDefense = 0x0002,

        /// <summary>
        /// TODO
        /// </summary>
        Speed = 0x0004,

        /// <summary>
        /// TODO
        /// </summary>
        Damage = 0x0008,

        /// <summary>
        /// TODO
        /// </summary>
        DamageVariance = 0x0010,

        /// <summary>
        /// TODO
        /// </summary>
        DamageMod = 0x0020,

    }

    /// <summary>
    /// Additional attack information
    /// </summary>
    [Flags]
    public enum AttackConditionsMask : uint {
        /// <summary>
        /// TODO
        /// </summary>
        CriticalProtectionAugmentation = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        Recklessness = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        SneakAttack = 0x04,

    }

    /// <summary>
    /// The DamageLocation indicates where damage was done.
    /// </summary>
    public enum DamageLocation : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Head = 0x00,

        /// <summary>
        /// TODO
        /// </summary>
        Chest = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        Abdomen = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        UpperArm = 0x03,

        /// <summary>
        /// TODO
        /// </summary>
        LowerArm = 0x04,

        /// <summary>
        /// TODO
        /// </summary>
        Hand = 0x05,

        /// <summary>
        /// TODO
        /// </summary>
        UpperLeg = 0x06,

        /// <summary>
        /// TODO
        /// </summary>
        LowerLeg = 0x07,

        /// <summary>
        /// TODO
        /// </summary>
        Foot = 0x08,

    }

    /// <summary>
    /// The LogTextType indicates the kind of text going to the chat area.
    /// </summary>
    public enum LogTextType : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Default = 0x00,

        /// <summary>
        /// TODO
        /// </summary>
        Speech = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        Tell = 0x03,

        /// <summary>
        /// TODO
        /// </summary>
        SpeechDirectSend = 0x04,

        /// <summary>
        /// TODO
        /// </summary>
        System = 0x05,

        /// <summary>
        /// TODO
        /// </summary>
        Combat = 0x06,

        /// <summary>
        /// TODO
        /// </summary>
        Magic = 0x07,

        /// <summary>
        /// TODO
        /// </summary>
        Channel = 0x08,

        /// <summary>
        /// TODO
        /// </summary>
        ChannelSend = 0x09,

        /// <summary>
        /// TODO
        /// </summary>
        Social = 0x0A,

        /// <summary>
        /// TODO
        /// </summary>
        SocialSend = 0x0B,

        /// <summary>
        /// TODO
        /// </summary>
        Emote = 0x0C,

        /// <summary>
        /// TODO
        /// </summary>
        Advancement = 0x0D,

        /// <summary>
        /// TODO
        /// </summary>
        Abuse = 0x0E,

        /// <summary>
        /// TODO
        /// </summary>
        Help = 0x0F,

        /// <summary>
        /// TODO
        /// </summary>
        Appraisal = 0x10,

        /// <summary>
        /// TODO
        /// </summary>
        Spellcasting = 0x11,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance = 0x12,

        /// <summary>
        /// TODO
        /// </summary>
        Fellowship = 0x13,

        /// <summary>
        /// TODO
        /// </summary>
        WorldBroadcast = 0x14,

        /// <summary>
        /// TODO
        /// </summary>
        CombatEnemy = 0x15,

        /// <summary>
        /// TODO
        /// </summary>
        CombatSelf = 0x16,

        /// <summary>
        /// TODO
        /// </summary>
        Recall = 0x17,

        /// <summary>
        /// TODO
        /// </summary>
        Craft = 0x18,

        /// <summary>
        /// TODO
        /// </summary>
        Salvaging = 0x19,

        /// <summary>
        /// TODO
        /// </summary>
        AdminTell = 0x1F,

    }

    /// <summary>
    /// The EndTradeReason identifies the reason trading was ended.
    /// </summary>
    public enum EndTradeReason : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Normal = 0x00,

        /// <summary>
        /// TODO
        /// </summary>
        EnteredCombat = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        Cancelled = 0x51,

    }

    /// <summary>
    /// The TradeSide identifies the side of the trade window.
    /// </summary>
    public enum TradeSide : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Self = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        Partner = 0x02,

    }

    /// <summary>
    /// The HouseType identifies the type of house.
    /// </summary>
    public enum HouseType : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Cottage = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        Villa = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        Mansion = 0x03,

        /// <summary>
        /// TODO
        /// </summary>
        Apartment = 0x04,

    }

    /// <summary>
    /// Identifies the chess move attempt result.  Negative/0 values are failures.
    /// </summary>
    public enum ChessMoveResult : int {
        /// <summary>
        /// Its not your turn, please wait for your opponents move.
        /// </summary>
        FailureNotYourTurn = -0x03,

        /// <summary>
        /// The selected piece cannot move that direction
        /// </summary>
        FailureInvalidDirection = -0x64,

        /// <summary>
        /// The selected piece cannot move that far
        /// </summary>
        FailureInvalidDistance = -0x65,

        /// <summary>
        /// You tried to move an empty square
        /// </summary>
        FailureMovingEmptySquare = -0x66,

        /// <summary>
        /// The selected piece is not yours
        /// </summary>
        FailureMovingOpponentPiece = -0x67,

        /// <summary>
        /// You cannot move off the board
        /// </summary>
        FailureMovedPieceOffBoard = -0x68,

        /// <summary>
        /// You cannot attack your own pieces
        /// </summary>
        FailureAttackingOwnPiece = -0x69,

        /// <summary>
        /// That move would put you in check
        /// </summary>
        FailureCannotMoveIntoCheck = -0x6A,

        /// <summary>
        /// You can only move through empty squares
        /// </summary>
        FailurePathBlocked = -0x6B,

        /// <summary>
        /// You cannot castle out of check
        /// </summary>
        FailureCastleOutOfCheck = -0x6C,

        /// <summary>
        /// You cannot castle through check
        /// </summary>
        FailureCastleThroughCheck = -0x6D,

        /// <summary>
        /// You cannot castle after moving the King or Rook
        /// </summary>
        FailureCastlePieceMoved = -0x6E,

        /// <summary>
        /// That move is invalid
        /// </summary>
        FailureInvalidMove = 0x0,

        /// <summary>
        /// Successful move.
        /// </summary>
        Success = 0x1,

        /// <summary>
        /// Your opponent is in Check.
        /// </summary>
        OpponentInCheck = 0x400,

        /// <summary>
        /// You have checkmated your opponent!
        /// </summary>
        CheckMatedOpponent = 0x800,

    }

    /// <summary>
    /// Type of fellow update
    /// </summary>
    public enum FellowUpdateType : uint {
        /// <summary>
        /// TODO
        /// </summary>
        FullUpdate = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        UpdateStats = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        UpdateVitals = 0x03,

    }

    /// <summary>
    /// Stage a contract is in.  Values 4+ appear to provide contract specific update messages
    /// </summary>
    public enum ContractStage : uint {
        /// <summary>
        /// TODO
        /// </summary>
        New = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        InProgress = 0x02,

        /// <summary>
        /// If this is set, it looks at the time when repeats to show either Done, Available, or # to Repeat
        /// </summary>
        DoneOrPendingRepeat = 0x03,

    }

    /// <summary>
    /// Gender of a player
    /// </summary>
    public enum Gender : byte {
        /// <summary>
        /// TODO
        /// </summary>
        Invalid = 0x00,

        /// <summary>
        /// TODO
        /// </summary>
        Male = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        Female = 0x02,

    }

    /// <summary>
    /// Heritage of a player
    /// </summary>
    public enum HeritageGroup : byte {
        /// <summary>
        /// TODO
        /// </summary>
        Invalid = 0x00,

        /// <summary>
        /// TODO
        /// </summary>
        Aluvian = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        Gharundim = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        Sho = 0x03,

        /// <summary>
        /// TODO
        /// </summary>
        Viamontian = 0x04,

        /// <summary>
        /// TODO
        /// </summary>
        Shadowbound = 0x05,

        /// <summary>
        /// TODO
        /// </summary>
        Gearknight = 0x06,

        /// <summary>
        /// TODO
        /// </summary>
        Tumerok = 0x07,

        /// <summary>
        /// TODO
        /// </summary>
        Lugian = 0x08,

        /// <summary>
        /// TODO
        /// </summary>
        Empyrean = 0x09,

        /// <summary>
        /// TODO
        /// </summary>
        Penumbraen = 0x0A,

        /// <summary>
        /// TODO
        /// </summary>
        Undead = 0x0B,

        /// <summary>
        /// TODO
        /// </summary>
        Olthoi = 0x0C,

        /// <summary>
        /// TODO
        /// </summary>
        OlthoiAcid = 0x0D,

    }

    /// <summary>
    /// the type of highlight (outline) applied to the object&#39;s icon
    /// </summary>
    public enum IconHighlight : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Invalid = 0x0000,

        /// <summary>
        /// TODO
        /// </summary>
        Magical = 0x0001,

        /// <summary>
        /// TODO
        /// </summary>
        Poisoned = 0x0002,

        /// <summary>
        /// TODO
        /// </summary>
        BoostHealth = 0x0004,

        /// <summary>
        /// TODO
        /// </summary>
        BoostMana = 0x0008,

        /// <summary>
        /// TODO
        /// </summary>
        BoostStamina = 0x0010,

        /// <summary>
        /// TODO
        /// </summary>
        Fire = 0x0020,

        /// <summary>
        /// TODO
        /// </summary>
        Lightning = 0x0040,

        /// <summary>
        /// TODO
        /// </summary>
        Frost = 0x0080,

        /// <summary>
        /// TODO
        /// </summary>
        Acid = 0x0100,

        /// <summary>
        /// TODO
        /// </summary>
        Bludgeoning = 0x0200,

        /// <summary>
        /// TODO
        /// </summary>
        Slashing = 0x0400,

        /// <summary>
        /// TODO
        /// </summary>
        Piercing = 0x0800,

        /// <summary>
        /// TODO
        /// </summary>
        Nether = 0x1000,

    }

    /// <summary>
    /// the type of wieldable item this is
    /// </summary>
    public enum WieldType : byte {
        /// <summary>
        /// TODO
        /// </summary>
        Invalid = 0x00000000,

        /// <summary>
        /// TODO
        /// </summary>
        MeleeWeapon = 0x00000001,

        /// <summary>
        /// TODO
        /// </summary>
        Armor = 0x00000002,

        /// <summary>
        /// TODO
        /// </summary>
        Clothing = 0x00000004,

        /// <summary>
        /// TODO
        /// </summary>
        Jewelry = 0x00000008,

    }

    /// <summary>
    /// The ChatDisplayMask identifies that types of chat that are displayed in each chat window. 
    /// </summary>
    public enum ChatDisplayMask : uint {
        /// <summary>
        /// Gameplay (main chat window only)
        /// </summary>
        Gameplay = 0x03912021,

        /// <summary>
        /// Mandatory (main chat window only, cannot be disabled)
        /// </summary>
        Mandatory = 0x0000c302,

        /// <summary>
        /// TODO
        /// </summary>
        AreaChat = 0x00001004,

        /// <summary>
        /// TODO
        /// </summary>
        Tells = 0x00000018,

        /// <summary>
        /// TODO
        /// </summary>
        Combat = 0x00600040,

        /// <summary>
        /// TODO
        /// </summary>
        Magic = 0x00020080,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance = 0x00040c00,

        /// <summary>
        /// TODO
        /// </summary>
        Fellowship = 0x00080000,

        /// <summary>
        /// TODO
        /// </summary>
        Errors = 0x04000000,

        /// <summary>
        /// TODO
        /// </summary>
        TradeChannel = 0x10000000,

        /// <summary>
        /// TODO
        /// </summary>
        LFGChannel = 0x20000000,

        /// <summary>
        /// TODO
        /// </summary>
        RoleplayChannel = 0x40000000,

    }

    [Flags]
    public enum PhysicsDescriptionFlag {
        None = 0x000000,
        CSetup = 0x000001,
        MTable = 0x000002,
        Velocity = 0x000004,
        Acceleration = 0x000008,
        Omega = 0x000010,
        Parent = 0x000020,
        Children = 0x000040,
        ObjScale = 0x000080,
        Friction = 0x000100,
        Elasticity = 0x000200,
        Timestamps = 0x000400,
        STable = 0x000800,
        PeTable = 0x001000,
        DefaultScript = 0x002000,
        DefaultScriptIntensity = 0x004000,
        Position = 0x008000,
        Movement = 0x010000,
        AnimationFrame = 0x020000,
        Translucency = 0x040000
    }

    public enum RadarBehavior : byte {
        Undefined = 0,
        ShowNever = 1,
        ShowMovement = 2,
        ShowAttacking = 3,
        ShowAlways = 4
    }

    public enum RadarColor : byte {
        Default = 0x00,
        Blue = 0x01,
        Gold = 0x02,
        White = 0x03,
        Purple = 0x04,
        Red = 0x05,
        Pink = 0x06,
        Green = 0x07,
        Yellow = 0x08,
        Cyan = 0x09,
        BrightGreen = 0x10,
        Admin = Cyan,
        Advocate = Pink,
        Creature = Gold,
        LifeStone = Blue,
        NPC = Yellow,
        PlayerKiller = Red,
        Portal = Purple,
        Sentinel = Cyan,
        Vendor = Yellow,
        Fellowship = BrightGreen,
        FellowshipLeader = BrightGreen,
        PKLite = Pink
    }

    public enum SkillTrainingType {
        Unusable = 0,
        Untrained = 1,
        Trained = 2,
        Specialized = 3
    }

    [Flags]
    public enum WeenieHeaderFlag : uint {
        None = 0x00000000,
        PluralName = 0x00000001,
        ItemsCapacity = 0x00000002,
        ContainersCapacity = 0x00000004,
        Value = 0x00000008,
        Usable = 0x00000010, // Usability
        UseRadius = 0x00000020,
        Monarch = 0x00000040,
        UiEffects = 0x00000080,
        AmmoType = 0x00000100,
        CombatUse = 0x00000200,
        Uses = 0x00000400,
        MaxUses = 0x00000800,
        StackSize = 0x00001000,
        MaxStackSize = 0x00002000,
        Container = 0x00004000,
        Wielder = 0x00008000,
        ValidEquipLocations = 0x00010000,
        CurrentlyWieldedLocation = 0x00020000, // Location
        Coverage = 0x00040000,
        TargetType = 0x00080000,
        RadarBlipColor = 0x00100000,
        Burden = 0x00200000,
        Spell = 0x00400000,
        RadarBehavior = 0x00800000,
        Workmanship = 0x01000000,
        Owner = 0x02000000,
        HouseRestrictions = 0x04000000,
        PhysicsScript = 0x08000000,
        HookableOn = 0x10000000,
        HookType = 0x20000000,
        IconOverlay = 0x40000000,
        MaterialType = 0x80000000
    }

    [Flags]
    public enum WeenieHeaderFlag2 : uint {
        None = 0x00,
        IconUnderlay = 0x01,
        Cooldown = 0x02,
        CooldownDuration = 0x04,
        PetOwner = 0x08
    }
}
