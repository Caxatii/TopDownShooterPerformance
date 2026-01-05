using System.Collections.Generic;

namespace Library.Storages
{
    public class Storage<T> : IStorage<T>, IReadonlyStorage<T>
    {
        private readonly Dictionary<int, T> _items = new ();

        public IReadOnlyCollection<int> ReadAll => 
            _items.Keys;

        public bool Has(int id) => 
            _items.ContainsKey(id);

        public T Get(int id) => 
            _items[id];

        public bool TryGet(int id, out T value) => 
            _items.TryGetValue(id, out value);

        public void Add(int id, T item) => 
            _items.Add(id, item);

        public void Remove(int id) => 
            _items.Remove(id);
    }
}