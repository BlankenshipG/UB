using System;
using VirindiViewService.Controls;
using UtilityBelt.Lib;
using VirindiViewService;
using System.Collections.Generic;
using System.Drawing;
using UtilityBelt.Service.Lib.Settings;
using System.Linq;
using ObjectClass = Decal.Adapter.Wrappers.ObjectClass;
using Decal.Adapter.Wrappers;
using UtilityBelt.Lib.Expressions;

namespace UtilityBelt.Views {
    public class MiniRemoteViewH : MiniRemoteView {
        
        public MiniRemoteViewH(UtilityBeltPlugin ub) : base(ub) {
            // The base constructor already called CreateFromXMLResource with the vertical XML
            // We need to reload with the horizontal XML instead
            // First dispose the existing view
            if (view != null) {
                view.Dispose();
                view = null;
            }
            
            // Load the horizontal XML layout instead
            CreateFromXMLResource("UtilityBelt.Views.MiniRemoteViewH.xml");
        }
        
        // All other functionality is inherited from MiniRemoteView
        // This class just provides a different XML layout
    }
}
