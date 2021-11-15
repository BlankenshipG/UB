using ACE.DatLoader.Entity;
using ACE.DatLoader.FileTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Environment = ACE.DatLoader.FileTypes.Environment;

namespace UBNetServer.Lib {
    class ObjExporter {
        public List<Vector3> Vertices { get; } = new List<Vector3>();
        public List<List<int>> Polygons { get; } = new List<List<int>>();

        private List<Frame> frames;
        private uint landblock;

        public ObjExporter(uint landblock) {
            this.landblock = landblock;
        }

        public void LoadLandblockInfo() {
            var frames = new List<Frame>();
            var cellFileIndex = (landblock >> 16 << 16) | 0x0000FFFE;
            Program.Log($"Loading landblockInfo: {cellFileIndex:X8}");
            var landblockInfo = Program.CellDat.ReadFromDat<LandblockInfo>(cellFileIndex);

            for (var i = 0; i < landblockInfo.NumCells; i++) {
                EnvCell cell = Program.CellDat.ReadFromDat<EnvCell>((uint)((landblockInfo.Id >> 16 << 16) + 0x00000100 + i));
                var tempFrames = frames.ToList();
                tempFrames.Add(cell.Position);

                LoadEnvironment(cell.EnvironmentId, tempFrames, cell.CellStructure);

                if (cell.StaticObjects != null && cell.StaticObjects.Count > 0) {
                    foreach (var staticObject in cell.StaticObjects) {
                        var sFrames = frames.ToList();
                        sFrames.Add(staticObject.Frame);
                        if ((staticObject.Id & 0x02000000) != 0) {
                            LoadSetup(staticObject.Id, sFrames);
                        }
                        else {
                            LoadGfxObj(staticObject.Id, sFrames);
                        }
                    }
                }
            }
        }

        private void LoadGfxObj(uint cellFileIndex, List<Frame> frames) {
            var gfxObj = Program.PortalDat.ReadFromDat<GfxObj>(cellFileIndex);
            
            // i dont know why, but seems like we should skip BPOL type
            // looking at 0x02000001 human setup model BPOL is extra weird triangles
            if (gfxObj.DrawingBSP.RootNode.Type != "BPOL") {
                SetTransform(frames);
                foreach (var pkv in gfxObj.PhysicsPolygons) {
                    AddPolygon(pkv.Value.VertexIds.Select(v => gfxObj.VertexArray.Vertices[(ushort)v].Origin).ToList());
                }
                ClearTransform();
            }
        }

        private void LoadSetup(uint cellFileIndex, List<Frame> frames) {
            //Program.Log($"Loading setup: {cellFileIndex:X8}");
            var setupModel = Program.PortalDat.ReadFromDat<SetupModel>(cellFileIndex);

            // physics draw priority is child part physics polys, then cylspheres, then spheres?
            var hasPhysicsPolys = false;
            foreach (var partId in setupModel.Parts) {
                var gfxObj = Program.PortalDat.ReadFromDat<GfxObj>(partId);
                if (gfxObj.PhysicsPolygons != null && gfxObj.PhysicsPolygons.Count > 0) {
                    hasPhysicsPolys = true;
                    break;
                }
            }

            if (!hasPhysicsPolys && setupModel.CylSpheres != null && setupModel.CylSpheres.Count > 0) {
                foreach (var cSphere in setupModel.CylSpheres) {
                    List<List<Vector3>> polys = GetCylSpherePolygons(cSphere.Origin, cSphere.Height, cSphere.Radius);
                    foreach (var poly in polys) {
                        SetTransform(frames);
                        AddPolygon(poly);
                        ClearTransform();
                    }
                }
            }
            else if (!hasPhysicsPolys && setupModel.Spheres != null && setupModel.Spheres.Count > 0) {
                foreach (var sphere in setupModel.Spheres) {
                    List<List<Vector3>> polys = GetSpherePolygons(sphere.Origin, sphere.Radius);
                    foreach (var poly in polys) {
                        SetTransform(frames);
                        AddPolygon(poly);
                        ClearTransform();
                    }
                }
            }

            // draw all the child parts
            for (var i = 0; i < setupModel.Parts.Count; i++) {
                // always use PlacementFrames[0] ?
                var tempFrames = frames.ToList(); // clone
                tempFrames.Insert(0, setupModel.PlacementFrames[0].AnimFrame.Frames[i]);
                LoadGfxObj(setupModel.Parts[i], tempFrames);
            }
        }

        private void LoadEnvironment(uint cellFileIndex, List<Frame> frames, int envCellIndex = -1) {

            var environment = Program.PortalDat.ReadFromDat<Environment>(cellFileIndex);

            if (environment.Id == 0x0D0000CA)
                return;

            if (envCellIndex >= 0) {
                //var polys = DrawPhysics ? environment.Cells[(uint)envCellIndex].PhysicsPolygons : environment.Cells[(uint)envCellIndex].Polygons;
                var polys = environment.Cells[(uint)envCellIndex].PhysicsPolygons;
                SetTransform(frames);
                foreach (var poly in polys.Values) {
                    AddPolygon(poly.VertexIds.Select(v => environment.Cells[(uint)envCellIndex].VertexArray.Vertices[(ushort)v].Origin).ToList());
                }
                ClearTransform();
            }
            else {
                foreach (var envCell in environment.Cells.Values) {
                    SetTransform(frames);
                    foreach (var poly in envCell.PhysicsPolygons.Values) {
                        AddPolygon(poly.VertexIds.Select(v => envCell.VertexArray.Vertices[(ushort)v].Origin).ToList());
                    }
                    ClearTransform();
                }
            }
        }

        public void AddPolygon(List<Vector3> vertices) {
            var poly = new List<int>();
            for (var i = 0; i < vertices.Count; i++) {
                var vertice = vertices[i];

                foreach (var frame in frames) {
                    vertice = Transform(vertice, frame.Orientation);
                    vertice += frame.Origin;
                }

                vertice = new Vector3() {
                    X = -vertice.X,
                    Y = vertice.Z,
                    Z = -vertice.Y
                };

                var index = Vertices.IndexOf(vertice);
                if (index != -1) {
                    // obj face indexes start at 1
                    poly.Add(index + 1);
                }
                else {
                    Vertices.Add(vertice);
                    poly.Add(Vertices.Count);
                }
            }
            Polygons.Add(poly);
        }

        internal void SetTransform(List<Frame> frames) {
            this.frames = frames.ToList();
        }

        internal void ClearTransform() {
            frames.Clear();
        }

        public string ToObjString() {
            var outStr = new StringBuilder();

            foreach (var vertex in Vertices) {
                outStr.Append($"v {vertex.X} {vertex.Y} {vertex.Z}\n");
            }

            foreach (var polygon in Polygons) {
                outStr.Append("f ");
                var rp = polygon.ToList();
                rp.Reverse();
                foreach (var indice in rp) {
                    outStr.Append($"{indice} ");
                }
                outStr.Append("\n");
            }

            return outStr.ToString();
        }
        public static List<List<Vector3>> GetCylSpherePolygons(Vector3 origin, float height, float radius) {
            return new List<List<Vector3>>();
        }

        public static List<List<Vector3>> GetSpherePolygons(Vector3 origin, float radius) {
            return new List<List<Vector3>>();
        }

        public static Vector3 Transform(Vector3 value, Quaternion rotation) {
            float x2 = rotation.X + rotation.X;
            float y2 = rotation.Y + rotation.Y;
            float z2 = rotation.Z + rotation.Z;

            float wx2 = rotation.W * x2;
            float wy2 = rotation.W * y2;
            float wz2 = rotation.W * z2;
            float xx2 = rotation.X * x2;
            float xy2 = rotation.X * y2;
            float xz2 = rotation.X * z2;
            float yy2 = rotation.Y * y2;
            float yz2 = rotation.Y * z2;
            float zz2 = rotation.Z * z2;

            return new Vector3(
                value.X * (1.0f - yy2 - zz2) + value.Y * (xy2 - wz2) + value.Z * (xz2 + wy2),
                value.X * (xy2 + wz2) + value.Y * (1.0f - xx2 - zz2) + value.Z * (yz2 - wx2),
                value.X * (xz2 - wy2) + value.Y * (yz2 + wx2) + value.Z * (1.0f - xx2 - yy2));
        }
    }
}
