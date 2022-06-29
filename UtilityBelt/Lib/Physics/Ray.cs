using Microsoft.DirectX;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UtilityBelt.Lib.Physics {
    public class Ray {
        public Vector3 Origin { get; set; } = new Vector3();
        public Vector3 Length { get; set; } = new Vector3();
        public Vector3 Direction { get => Vector3.Normalize(Length); }

        public Ray(Vector3 origin, Vector3 length) {
            Origin = origin;
            Length = length;
        }
    }
}
