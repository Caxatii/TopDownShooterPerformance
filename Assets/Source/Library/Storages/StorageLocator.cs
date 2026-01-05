using System;
using System.Collections.Generic;

namespace Library.Storages
{
    public class StorageLocator : IStorageLocator
    {
        private Dictionary<Type, IStorage> _storages = new ();
        
        public IStorageLocator Register<T>(IStorage<T> storage)
        {
            _storages.Add(typeof(T), storage);
            return this;
        }

        public IStorage<T> Get<T>()
        {
            return _storages[typeof(T)] as IStorage<T>;
        }

        public IStorage<T> GetOrCreate<T>()
        {
            TryCreate<T>();

            return Get<T>();
        }

        public IReadonlyStorage<T> GetReadOnly<T>()
        {
            return _storages[typeof(T)] as IReadonlyStorage<T>;
        }

        public IReadonlyStorage<T> GetOrCreateReadOnly<T>()
        {
            TryCreate<T>();

            return GetReadOnly<T>();
        }

        private void TryCreate<T>()
        {
            if(_storages.ContainsKey(typeof(T)) == false)
                Register(new Storage<T>());
        }
    }
}