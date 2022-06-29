using Microsoft.DirectX;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace UtilityBelt.Lib.Renderer {
    public static class Camera {
        public static Frame GetFrame() {
            return Frame.Get(UtilityBeltPlugin.Instance.Host.Actions.Underlying.SmartboxPtr() + 0x08);
        }

        public static Matrix GetD3DViewTransform() {
            var cameraFrame = GetFrame();

            // build a new temporary matrix from cameraFrame, just to get our translation
            // (swapping y/z, which converts from ac coords to d3d coords system)
            var m = new Matrix() {
                M11 = cameraFrame.m11,
                M12 = cameraFrame.m13,
                M13 = cameraFrame.m12,
                M21 = cameraFrame.m21,
                M22 = cameraFrame.m23,
                M23 = cameraFrame.m22,
                M31 = cameraFrame.m31,
                M32 = cameraFrame.m33,
                M33 = cameraFrame.m32,
                M41 = cameraFrame.x,
                M42 = cameraFrame.z,
                M43 = cameraFrame.y,
                M44 = 1
            };

            // if we invert the matrix above, we get a good M41,M42,M43 for translation
            m.Invert();

            // (convert from row major to column major)
            var viewTransform = new Matrix() {
                M11 = cameraFrame.m11,
                M12 = cameraFrame.m31,
                M13 = cameraFrame.m21,
                M14 = 0,
                M21 = cameraFrame.m13,
                M22 = cameraFrame.m33,
                M23 = cameraFrame.m23,
                M24 = 0,
                M31 = cameraFrame.m12,
                M32 = cameraFrame.m32,
                M33 = cameraFrame.m22,
                M34 = 0,
                M41 = m.M41,
                M42 = m.M43,
                M43 = m.M42,
                M44 = 1
            };

            return viewTransform;
        }
    }
}
