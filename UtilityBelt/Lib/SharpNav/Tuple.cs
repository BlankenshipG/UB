// Copyright (c) 2013-2015 Robert Rouhani <robert.rouhani@gmail.com> and other contributors (see CONTRIBUTORS file).
// Licensed under the MIT License - https://raw.github.com/Robmaister/SharpNav/master/LICENSE

using SharpNav.Geometry;
using System;

namespace SharpNav {
    internal class Tuple<T1, T2> {
        private readonly T1 t1;
        private readonly T2 t2;

        public T1 Item1 { get => t1; }
        public T2 Item2 { get => t2; }

        public Tuple(T1 t1, T2 t2) {
            this.t1 = t1;
            this.t2 = t2;
        }

        internal static Tuple<T1, T2> Create(T1 p, T2 area) {
            return new Tuple<T1, T2>(p, area);
        }
    }
}