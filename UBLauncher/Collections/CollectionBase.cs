using Caliburn.Micro;
using SQLiteNetExtensionsAsync.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLauncher.Lib;
using UBLauncher.Models;

namespace UBLauncher.Collections {
    public class CollectionBase<T> where T : ModelBase, new() {
        public readonly BindableCollection<T> Items = new BindableCollection<T>();

        public CollectionBase() {

        }

        public async Task Load() {
            var dbItems = await Database.db.GetAllWithChildrenAsync<T>();
            Items.Clear();
            foreach (var dbItem in dbItems)
                dbItem.Init();
            Items.AddRange(dbItems);
            Sort();
        }

        public async Task<T> Add(T item) {
            Items.Add(item);
            Sort();
            item.SavePrep();
            await Database.db.InsertAsync(item);
            return item;
        }

        public async Task<IEnumerable<T>> AddRange(IEnumerable<T> items) {
            Items.AddRange(items);
            Sort();
            foreach (var item in items)
                item.SavePrep();
            await Database.db.InsertAllAsync(items);
            return items;
        }

        public async Task<T> Update(T item) {
            Sort();
            item.SavePrep();
            await Database.db.UpdateAsync(item);
            return item;
        }

        public async Task<T> Upsert(T item) {
            if (item.Id == 0)
                await Add(item);
            else
                await Update(item);
            return item;
        }

        public virtual async Task Remove(T item) {
            Items.Remove(item);
            var id = item.Id;
            item.Dispose();
            await Database.db.DeleteAsync<T>(id);
        }

        public virtual void Sort() {
            Items.Sort((c1, c2) => c1.CompareTo(c2));
        }
    }
}
