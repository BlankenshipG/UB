using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBNetworking.Messages {
    [Serializable]
    public class NavMeshGenRequest {
        public uint Landblock { get; set; }
        public string DataDirectory { get; set; }

        public NavMeshGenRequest() { }

        public NavMeshGenRequest(uint landblock, string dataDirectory) {
            Landblock = landblock;
            DataDirectory = dataDirectory;
        }
    }
}
