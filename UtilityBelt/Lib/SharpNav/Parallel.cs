// Copyright (c) 2013-2015 Robert Rouhani <robert.rouhani@gmail.com> and other contributors (see CONTRIBUTORS file).
// Licensed under the MIT License - https://raw.github.com/Robmaister/SharpNav/master/LICENSE

using SharpNav.Geometry;
using System;
using System.Collections.Generic;

namespace SharpNav {
    internal class Parallel {
        internal static void ForEach(IEnumerable<object> tris, Action<object> p) {
            foreach (var t in tris)
                p(t);
        }

        internal static void For(int v, int length, Action<int> p) {
            for (; v < length; v++)
                p(v);
        }
    }
}