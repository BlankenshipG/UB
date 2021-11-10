using Microsoft.DirectX.Direct3D;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UtilityBelt.Lib.Renderer {
    public abstract class Renderable {
        public abstract void Initialize(Device device);
        public abstract void Update(float frameTime);
        public abstract void Render(float frameTime, Device device);
    }
}
