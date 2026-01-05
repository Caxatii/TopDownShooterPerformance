using System.Collections.Generic;

namespace Library.Storages
{
    public interface IStorage
    {
        public IReadOnlyCollection<int> ReadAll { get; }
        
        public bool Has(int id);
    }

    public interface IReadonlyStorage<out T> : IStorage
    {
        public T Get(int id);
    }
    
    public interface IStorage<in T> : IStorage
    {
        public void Add(int id, T item);
        public void Remove(int id);
    }
}