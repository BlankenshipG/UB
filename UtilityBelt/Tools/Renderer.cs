using Microsoft.DirectX;
using Microsoft.DirectX.Direct3D;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using UBLoader.Lib.Settings;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Renderer;

namespace UtilityBelt.Tools {
    [Name("Renderer")]
    [Summary("Renderer stuff")]
    public class Renderer : ToolBase {
        private static Guid IID_IDirect3DDevice9 = new Guid("{D0223B96-BF7A-43fd-92BD-A43B0D82B9EB}");
        private Device d3Ddevice;
        private IntPtr unmanagedD3dPtr;
        private List<Primitive> _primitives = new List<Primitive>();

        #region commands
        #region /ub drawsphere
        [Summary("Draws a test sphere at the players current position")]
        [Usage("/ub drawsphere")]
        [CommandPattern("drawsphere", @"^$")]
        public void DoPos(string _, Match _1) {
            CreateSphere(0.25f, Color.FromArgb(100, Color.Magenta), Coordinates.Me);
        }
        #endregion
        #endregion commands

        public Renderer(UtilityBeltPlugin ub, string name) : base(ub, name) {

        }

        public override void Init() {
            base.Init();
            object a = UB.Core.Decal.Underlying.GetD3DDevice(ref IID_IDirect3DDevice9);
            Marshal.QueryInterface(Marshal.GetIUnknownForObject(a), ref IID_IDirect3DDevice9, out unmanagedD3dPtr);
            d3Ddevice = new Device(unmanagedD3dPtr);

            UB.Core.RenderFrame += Core_RenderFrame;
            UB.Core.WindowMessage += Core_WindowMessage;
        }

        public Sphere CreateSphere(float radius, Color color, Coordinates coords) {
            var sphere = new Sphere(radius, 2, color, coords);
            AddPrimitive(sphere);
            return sphere;
        }

        public void AddPrimitive(Primitive primitive) {
            primitive.Initialize(d3Ddevice);
            _primitives.Add(primitive);
        }

        internal void RemovePrimitive(Primitive primitive) {
            _primitives.Remove(primitive);
        }

        #region rendering
        private void Core_RenderFrame(object sender, EventArgs e) {
            try {
                d3Ddevice.RenderState.FillMode = FillMode.Solid;
                //d3Ddevice.RenderState.FillMode = FillMode.WireFrame; 
                using (var stateBlock = new StateBlock(d3Ddevice, StateBlockType.All)) {
                    stateBlock.Capture();

                    Setup3d();

                    d3Ddevice.Transform.View = Camera.GetD3DViewTransform();

                    var myPos = PhysicsObject.GetPosition(UB.Core.CharacterFilter.Id);

                    foreach (var primitive in _primitives) {
                        /*
                        bool isClose = false;
                        if (primitive.TrianglePointList.Count > 0) {
                            foreach (var i in primitive.TrianglePointList) {
                                var dist = Math.Sqrt(Math.Pow(primitive.TrianglePointList[0].X - myPos.X, 2) + Math.Pow(primitive.TrianglePointList[0].Y - myPos.Z, 2) + Math.Pow(primitive.TrianglePointList[0].Z - myPos.Y, 2));
                                if (dist < 40) {
                                    isClose = true;
                                    break;
                                }
                            }
                            if (!isClose)
                                continue;
                        }
                        if (primitive.LinePointList.Count > 0) {
                            foreach (var i in primitive.TrianglePointList) {
                                var dist = Math.Sqrt(Math.Pow(primitive.LinePointList[0].X - myPos.X, 2) + Math.Pow(primitive.LinePointList[0].Y - myPos.Z, 2));
                                if (dist < 40) {
                                    isClose = true;
                                    break;
                                }
                            }
                            if (!isClose)
                                continue;
                        }

                        if (isClose)
                            primitive.Render(1f, d3Ddevice);
                        */
                        primitive.Render(1f, d3Ddevice);
                    }

                    stateBlock.Apply();
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void Setup3d() {
            d3Ddevice.RenderState.CullMode = Cull.None;
            d3Ddevice.RenderState.Clipping = true;
            d3Ddevice.RenderState.ZBufferEnable = true;
            d3Ddevice.RenderState.ZBufferWriteEnable = true;
            d3Ddevice.RenderState.ZBufferFunction = Compare.LessEqual;
            d3Ddevice.RenderState.AlphaFunction = Compare.GreaterEqual;
            d3Ddevice.RenderState.Lighting = false;
            d3Ddevice.RenderState.FogEnable = false;
            d3Ddevice.RenderState.AlphaBlendEnable = true;
            d3Ddevice.RenderState.SourceBlend = Blend.SourceAlpha;
            d3Ddevice.RenderState.DestinationBlend = Blend.InvSourceAlpha;
            d3Ddevice.SetTexture(0, null);
            d3Ddevice.RenderState.DitherEnable = true;
            d3Ddevice.RenderState.AmbientMaterialSource = ColorSource.Material;
            d3Ddevice.RenderState.AlphaBlendEnable = true;
            d3Ddevice.SetTextureStageState(0, TextureStageStates.AlphaOperation, 4);
            d3Ddevice.ClipPlanes.DisableAll();
            d3Ddevice.RenderState.DiffuseMaterialSource = ColorSource.Material;
            d3Ddevice.RenderState.AlphaTestEnable = false;
        }
        #endregion rendering

        #region object picking
        private void Core_WindowMessage(object sender, Decal.Adapter.WindowMessageEventArgs e) {
            if (e.Msg != 0x0201 /*WM_LBUTTONDOWN*/)
                return;

            //TestIntersection(e.LParam & 0xFFFF, (e.LParam >> 16) & 0xFFFF);
        }

        // http://www.rastertek.com/dx11tut47.html
        private void TestIntersection(int mouseX, int mouseY) {
            Matrix inverseWorldMatrix;
            Vector3 direction, origin, rayOrigin, rayDirection;
            bool intersect;

            // Move the mouse cursor coordinates into the -1 to +1 range.
            var pointX = ((2.0f * (float)mouseX) / (float)d3Ddevice.Viewport.Width) - 1.0f;
            var pointY = (((2.0f * (float)mouseY) / (float)d3Ddevice.Viewport.Height) - 1.0f) * -1.0f;

            // Adjust the points using the projection matrix to account for the aspect ratio of the viewport.
            pointX /= d3Ddevice.Transform.Projection.M11;
            pointY /= d3Ddevice.Transform.Projection.M22;

            // Get the inverse of the view matrix
            var inverseViewMatrix = d3Ddevice.Transform.View;
            inverseViewMatrix.Invert();

            // Calculate the direction of the picking ray in view space.
            direction.X = (pointX * inverseViewMatrix.M11) + (pointY * inverseViewMatrix.M21) + inverseViewMatrix.M31;
            direction.Y = (pointX * inverseViewMatrix.M12) + (pointY * inverseViewMatrix.M22) + inverseViewMatrix.M32;
            direction.Z = (pointX * inverseViewMatrix.M13) + (pointY * inverseViewMatrix.M23) + inverseViewMatrix.M33;

            // Get the origin of the picking ray which is the position of the camera.
            var cf = Camera.GetFrame();
            origin = new Vector3(cf.x, cf.z, cf.y);

            foreach (var primitive in _primitives) {
                if (!(primitive is Sphere sphere))
                    break;

                // Now get the inverse of the translated world matrix.
                inverseWorldMatrix = sphere.World;
                inverseWorldMatrix.Invert();

                // Now transform the ray origin and the ray direction from view space to world space.
                rayOrigin = origin;
                rayOrigin.TransformCoordinate(inverseWorldMatrix);

                rayDirection = direction;
                rayDirection.TransformNormal(inverseWorldMatrix);

                // Normalize the ray direction.
                rayDirection.Normalize();

                // Now perform the ray-sphere intersection test.
                intersect = RaySphereIntersect(rayOrigin, rayDirection, sphere.Radius);

                if (intersect == true) {
                    Logger.WriteToChat($"Left click @ {mouseX},{mouseY} hit sphere");
                    sphere.SetColor(Color.Red);
                }
                else {
                    sphere.SetColor(Color.Magenta);
                }
            }

            return;
        }
        private bool RaySphereIntersect(Vector3 rayOrigin, Vector3 rayDirection, float radius) {
            float a, b, c, discriminant;

            // Calculate the a, b, and c coefficients.
            a = (rayDirection.X * rayDirection.X) + (rayDirection.Y * rayDirection.Y) + (rayDirection.Z * rayDirection.Z);
            b = ((rayDirection.X * rayOrigin.X) + (rayDirection.Y * rayOrigin.Y) + (rayDirection.Z * rayOrigin.Z)) * 2.0f;
            c = ((rayOrigin.X * rayOrigin.X) + (rayOrigin.Y * rayOrigin.Y) + (rayOrigin.Z * rayOrigin.Z)) - (radius * radius);

            // Find the discriminant.
            discriminant = (b * b) - (4 * a * c);

            // if discriminant is negative the picking ray missed the sphere, otherwise it intersected the sphere.
            if (discriminant < 0.0f) {
                return false;
            }

            return true;
        }
        #endregion object picking

        #region Helpers
        public static Vector3 CalculateTriSurfaceNormal(Vector3 a, Vector3 b, Vector3 c) {
            Vector3 normal = new Vector3();
            Vector3 u = new Vector3();
            Vector3 v = new Vector3();

            u.X = b.X - a.X;
            u.Y = b.Y - a.Y;
            u.Z = b.Z - a.Z;

            v.X = c.X - a.X;
            v.Y = c.Y - a.Y;
            v.Z = c.Z - a.Z;

            normal.X = u.Y * v.Z - u.Z * v.Y;
            normal.Y = u.Z * v.X - u.X * v.Z;
            normal.Z = u.X * v.Y - u.Y * v.X;

            return normal;
        }
        #endregion

        protected override void Dispose(bool disposing) {
            UB.Core.RenderFrame -= Core_RenderFrame;
            UB.Core.WindowMessage -= Core_WindowMessage;
            _primitives.Clear();
        }
    }
}
