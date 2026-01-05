namespace Library.Storages
{
    public interface IStorageLocator
    {
        public IStorageLocator Register<T>(IStorage<T> storage);
        public IStorage<T> Get<T>();
        public IStorage<T> GetOrCreate<T>();
        public IReadonlyStorage<T> GetReadOnly<T>();
        public IReadonlyStorage<T> GetOrCreateReadOnly<T>();
    }
}