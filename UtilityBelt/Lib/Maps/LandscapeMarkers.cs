using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using UBCommon.Lib.Data;

namespace UtilityBelt.Lib.Maps {
    class LandscapeMarkers {
        public enum MarkerType {
            Unknown = 0,
            Town,
            Lifestone,
            Vendor,
            NPC,
            Portal,
            Outpost,
            Dungeon
        }

        internal class MarkerDisplayOptions {
            public double MinLabelZoomLevel = 0.0;
            public double MaxLabelZoomLevel = 1.0;
            public double MinMarkerZoomLevel = 0.0;
            public double MaxMarkerZoomLevel = 1.0;
            public int Icon;
        }

        public readonly Dictionary<MarkerType, MarkerDisplayOptions> DisplayOptions = new Dictionary<MarkerType, MarkerDisplayOptions>();

        public class Marker {
            public int Id { get; private set; }
            public string Name { get; set; }
            public MarkerType Type { get; set; }
            public double NS { get; set; }
            public double EW { get; set; }
            public double DestNS { get; set; }
            public double DestEW { get; set; }
            public uint DestLandcell { get; set; }
            public Marker(int id) {
                Id = id;
            }
        }

        private int _id = 0;

        public LandscapeMarkers() {
            try {
                SetupDisplayOptions();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void SetupDisplayOptions() {
            DisplayOptions.Add(MarkerType.Unknown, new MarkerDisplayOptions() {
                MinMarkerZoomLevel = 0,
                MinLabelZoomLevel = 0,
                Icon = 100667504
            });
            DisplayOptions.Add(MarkerType.Town, new MarkerDisplayOptions() {
                MinMarkerZoomLevel = 0,
                MinLabelZoomLevel = 0,
                Icon = 100667518
            });
            DisplayOptions.Add(MarkerType.Outpost, new MarkerDisplayOptions() {
                MinMarkerZoomLevel = 0.1,
                MinLabelZoomLevel = 0.25,
                Icon = 100671984
            });
            DisplayOptions.Add(MarkerType.Portal, new MarkerDisplayOptions() {
                MinMarkerZoomLevel = 0.1,
                MinLabelZoomLevel = 0.32,
                Icon = 100667499
            });
            DisplayOptions.Add(MarkerType.Dungeon, new MarkerDisplayOptions() {
                MinMarkerZoomLevel = 0.1,
                MinLabelZoomLevel = 0.32,
                Icon = 0x06005B57
            });
            DisplayOptions.Add(MarkerType.Lifestone, new MarkerDisplayOptions() {
                MinMarkerZoomLevel = 0.24,
                MinLabelZoomLevel = 0.4,
                Icon = 0x060024E1
            });
            DisplayOptions.Add(MarkerType.NPC, new MarkerDisplayOptions() {
                MinMarkerZoomLevel = 0.4,
                MinLabelZoomLevel = 0.8,
                Icon = 100667446
            });
            DisplayOptions.Add(MarkerType.Vendor, new MarkerDisplayOptions() {
                MinMarkerZoomLevel = 0.4,
                MinLabelZoomLevel = 0.8,
                Icon = 100672159
            });
        }

        internal List<Marker> LoadFromContentStore(EmuContentStore contentStore) {
            var markers = new List<Marker>();
            foreach (var portal in contentStore.Portals) {
                if (portal.TravelType != UBCommon.Enums.PortalTravelType.LandscapeToLandscape && portal.TravelType != UBCommon.Enums.PortalTravelType.LandscapeToDungeon) 
                    continue;

                var id = ++_id;
                markers.Add(new Marker(id) {
                    Type = MarkerType.Portal,
                    Name = portal.Name,
                    NS = Geometry.LandblockToNS(portal.Frame.Landblock, portal.Frame.LocalY),
                    EW = Geometry.LandblockToEW(portal.Frame.Landblock, portal.Frame.LocalX),
                    DestEW = Geometry.LandblockToEW(portal.Destination.Landblock, portal.Destination.LocalX),
                    DestNS = Geometry.LandblockToNS(portal.Destination.Landblock, portal.Destination.LocalY),
                    DestLandcell = portal.Destination.Landblock,
                });
            }

            return markers;
        }
    }
}
