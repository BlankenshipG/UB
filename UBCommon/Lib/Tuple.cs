namespace UBCommon.Lib {
    public class Tuple<T, T1> {
        public T Item1 { get; }
        public T1 Item2 { get; }

        public Tuple(T item1, T1 item2) {
            Item1 = item1;
            Item2 = item2;
        }

        static Tuple<T, T1> Create(T item1, T1 item2) {
            return new Tuple<T, T1>(item1, item2);
        }
    }
}