using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Interfaces;

namespace UBScript.Interfaces {
    public class Vector3 : IVector3 {
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }
    }
}
