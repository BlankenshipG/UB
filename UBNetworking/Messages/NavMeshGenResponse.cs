using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBNetworking.Lib;

namespace UBNetworking.Messages {
    [Serializable]
    public class NavMeshGenResponse {
        public uint Landblock { get; set; }
        public string DataDirectory { get; set; }
        public List<List<int>> PhysicsPolygons { get; set; } = new List<List<int>>();
        public List<Vec3> Vertices { get; set; } = new List<Vec3>();

        public NavMeshGenResponse() { }

        public NavMeshGenResponse(uint landblock, string dataDirectory, List<List<int>> physicsPolygons, List<Vec3> vertices) {
            Landblock = landblock;
            DataDirectory = dataDirectory;
            PhysicsPolygons = physicsPolygons;
            Vertices = vertices;
        }
    }
}
