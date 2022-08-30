using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Interfaces;

namespace UBScript.Lib {
    public class Trade : IDisposable {
        private readonly ScriptManager _manager;
        private readonly ILogger _log;

        /// <summary>
        /// Check if a trade is currently going on.
        /// </summary>
        public bool Exists { get; private set; }

        /// <summary>
        /// The id of your current trade partner
        /// </summary>
        public uint PartnerId { get; private set; }

        /// <summary>
        /// The ids of the items on your side of the trade window. (these are the items you are trading away)
        /// </summary>
        public List<uint> YourItemIds { get; } = new List<uint>();

        /// <summary>
        /// The ids of the items on your partner's side of the trade window. (these are the items you will be recieving)
        /// </summary>
        public List<uint> PartnerItemIds { get; } = new List<uint>();

        public Trade(ScriptManager manager, ILogger logger) {
            _manager = manager;
            _log = logger;

            _manager.MessageHandler.Trade_AcceptTrade_S2C += MessageHandler_Trade_AcceptTrade_S2C;
            _manager.MessageHandler.Trade_AddToTrade_S2C += MessageHandler_Trade_AddToTrade_S2C;
            _manager.MessageHandler.Trade_ClearTradeAcceptance_S2C += MessageHandler_Trade_ClearTradeAcceptance_S2C;
            _manager.MessageHandler.Trade_CloseTrade_S2C += MessageHandler_Trade_CloseTrade_S2C;
            _manager.MessageHandler.Trade_DeclineTrade_S2C += MessageHandler_Trade_DeclineTrade_S2C;
            _manager.MessageHandler.Trade_OpenTrade_S2C += MessageHandler_Trade_OpenTrade_S2C;
            _manager.MessageHandler.Trade_RegisterTrade_S2C += MessageHandler_Trade_RegisterTrade_S2C;
            _manager.MessageHandler.Trade_RemoveFromTrade_S2C += MessageHandler_Trade_RemoveFromTrade_S2C;
            _manager.MessageHandler.Trade_ResetTrade_S2C += MessageHandler_Trade_ResetTrade_S2C;
            _manager.MessageHandler.Trade_TradeFailure_S2C += MessageHandler_Trade_TradeFailure_S2C;
        }

        private void MessageHandler_Trade_TradeFailure_S2C(object sender, UBCommon.HandlerEventArgs.Trade_TradeFailure_S2C_EventArgs e) {
            
        }

        private void MessageHandler_Trade_ResetTrade_S2C(object sender, UBCommon.HandlerEventArgs.Trade_ResetTrade_S2C_EventArgs e) {
            
        }

        private void MessageHandler_Trade_RemoveFromTrade_S2C(object sender, UBCommon.HandlerEventArgs.Trade_RemoveFromTrade_S2C_EventArgs e) {
            
        }

        private void MessageHandler_Trade_RegisterTrade_S2C(object sender, UBCommon.HandlerEventArgs.Trade_RegisterTrade_S2C_EventArgs e) {
            
        }

        private void MessageHandler_Trade_OpenTrade_S2C(object sender, UBCommon.HandlerEventArgs.Trade_OpenTrade_S2C_EventArgs e) {
            
        }

        private void MessageHandler_Trade_DeclineTrade_S2C(object sender, UBCommon.HandlerEventArgs.Trade_DeclineTrade_S2C_EventArgs e) {
            
        }

        private void MessageHandler_Trade_CloseTrade_S2C(object sender, UBCommon.HandlerEventArgs.Trade_CloseTrade_S2C_EventArgs e) {
            
        }

        private void MessageHandler_Trade_ClearTradeAcceptance_S2C(object sender, UBCommon.HandlerEventArgs.Trade_ClearTradeAcceptance_S2C_EventArgs e) {
            
        }

        private void MessageHandler_Trade_AddToTrade_S2C(object sender, UBCommon.HandlerEventArgs.Trade_AddToTrade_S2C_EventArgs e) {
            
        }

        private void MessageHandler_Trade_AcceptTrade_S2C(object sender, UBCommon.HandlerEventArgs.Trade_AcceptTrade_S2C_EventArgs e) {
            
        }

        public void Dispose() {
            _manager.MessageHandler.Trade_AcceptTrade_S2C -= MessageHandler_Trade_AcceptTrade_S2C;
            _manager.MessageHandler.Trade_AddToTrade_S2C -= MessageHandler_Trade_AddToTrade_S2C;
            _manager.MessageHandler.Trade_ClearTradeAcceptance_S2C -= MessageHandler_Trade_ClearTradeAcceptance_S2C;
            _manager.MessageHandler.Trade_CloseTrade_S2C -= MessageHandler_Trade_CloseTrade_S2C;
            _manager.MessageHandler.Trade_DeclineTrade_S2C -= MessageHandler_Trade_DeclineTrade_S2C;
            _manager.MessageHandler.Trade_OpenTrade_S2C -= MessageHandler_Trade_OpenTrade_S2C;
            _manager.MessageHandler.Trade_RegisterTrade_S2C -= MessageHandler_Trade_RegisterTrade_S2C;
            _manager.MessageHandler.Trade_RemoveFromTrade_S2C -= MessageHandler_Trade_RemoveFromTrade_S2C;
            _manager.MessageHandler.Trade_ResetTrade_S2C -= MessageHandler_Trade_ResetTrade_S2C;
            _manager.MessageHandler.Trade_TradeFailure_S2C -= MessageHandler_Trade_TradeFailure_S2C;
        }
    }
}
