using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UtilityBelt.Lib.Navigation {
    public class PriorityQueue<T> {
        private List<Tuple<T, double>> elements = new List<Tuple<T, double>>();

        public int Count {
            get { return elements.Count; }
        }

        public void Enqueue(T item, double priority) {
            elements.Add(new Tuple<T, double>(item, priority));
        }

        public T Dequeue() {
            int bestIndex = 0;

            for (int i = 0; i < elements.Count; i++) {
                if (elements[i].Item2 < elements[bestIndex].Item2) {
                    bestIndex = i;
                }
            }

            T bestItem = elements[bestIndex].Item1;
            elements.RemoveAt(bestIndex);
            return bestItem;
        }
    }
}
