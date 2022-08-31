using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon.Enums;
using UBCommon.HandlerEventArgs;
using UBScript.Interfaces;

namespace UBScript.Interfaces {
    public class Vendor : IDisposable {
        private readonly ScriptManager _manager;
        private readonly ILogger _log;

        /// <summary>
        /// Raised when a vendor window is opened.
        /// </summary>
        public event EventHandler<System.EventArgs> OnOpened;

        /// <summary>
        /// Raised when a vendor window is closed.
        /// </summary>
        public event EventHandler<System.EventArgs> OnClosed;

        /// <summary>
        /// Returns true if a vendor window is open
        /// </summary>
        public bool IsOpen { get; private set; }

        /// <summary>
        /// The objectId of the currently opened vendor
        /// </summary>
        public uint VendorId { get; private set; }

        /// <summary>
        /// The lowest value item this vendor will buy
        /// </summary>
        public uint MinBuyValue { get; private set; }

        /// <summary>
        /// The maximum value item this vendor will buy
        /// </summary>
        public uint MaxBuyValue { get; private set; }

        /// <summary>
        /// Magic ?? (I think this is a flag for if the vendor sells magical items, why do we care?)
        /// </summary>
        public uint Magic { get; private set; }

        /// <summary>
        /// This vendor's buy price modifier. (for items the vendor is buying) (rate * itemValue)
        /// </summary>
        public float BuyPriceModifier { get; private set; }

        /// <summary>
        /// This vendor's sell price modifier. (for items the vendor is selling) (rate * itemValue)
        /// </summary>
        public float SellPriceModifier { get; private set; }

        /// <summary>
        /// The weenie class id of the currency this vendor accepts
        /// </summary>
        public uint CurrencyType { get; private set; }

        /// <summary>
        /// The amount of vendor currency the current character has
        /// </summary>
        public uint PlayerCurrencyAmount { get; private set; }

        /// <summary>
        /// The name of the currency this vendor accepts
        /// </summary>
        public string CurrencyName { get; private set; }

        /// <summary>
        /// The type of items this vendor will buy
        /// </summary>
        public ObjectType Category { get; private set; }

        public Vendor(ScriptManager manager, ILogger logger) {
            _manager = manager;
            _log = logger;

            _manager.MessageHandler.Vendor_VendorInfo_S2C += MessageHandler_Vendor_VendorInfo_S2C;
        }

        private void MessageHandler_Vendor_VendorInfo_S2C(object sender, Vendor_VendorInfo_S2C_EventArgs e) {
            var vendor = _manager.GameState.WorldState.GetWeenie(e.Data.merchantID);
            if (vendor == null)
                return;

            if (VendorId != e.Data.merchantID) {
                IsOpen = false;
                VendorId = 0;
                OnClosed?.Invoke(this, System.EventArgs.Empty);
            }

            VendorId = e.Data.merchantID;
            MinBuyValue = e.Data.vendorProfile.minValue;
            MaxBuyValue = e.Data.vendorProfile.maxValue;
            Magic = e.Data.vendorProfile.magic;
            BuyPriceModifier = e.Data.vendorProfile.buyPrice;
            SellPriceModifier = e.Data.vendorProfile.sellPrice;
            CurrencyType = e.Data.vendorProfile.tradeID;
            PlayerCurrencyAmount = e.Data.vendorProfile.tradeNum;
            CurrencyName = e.Data.vendorProfile.tradeName;
            Category = e.Data.vendorProfile.itemTypes;

            if (!IsOpen) {
                IsOpen = true;
                _manager.GameState.CharacterState.Weenie.OnPositionChanged += Weenie_OnPositionChanged;
                OnOpened?.Invoke(this, System.EventArgs.Empty);
            }
        }

        private void Weenie_OnPositionChanged(object sender, EventArgs.ServerPositionChangedEventArgs e) {
            var vendor = _manager.GameState.WorldState.GetWeenie(VendorId);

            if (vendor == null || _manager.GameState.CharacterState.Weenie.DistanceTo(VendorId) > vendor.Value(FloatPropertyID.UseRadius)) {
                _manager.GameState.CharacterState.Weenie.OnPositionChanged -= Weenie_OnPositionChanged;

                IsOpen = false;
                VendorId = 0;

                OnClosed?.Invoke(this, System.EventArgs.Empty);
            }
        }

        public void Dispose() {
            _manager.MessageHandler.Vendor_VendorInfo_S2C -= MessageHandler_Vendor_VendorInfo_S2C;
            _manager.GameState.CharacterState.Weenie.OnPositionChanged -= Weenie_OnPositionChanged;
        }
    }
}
