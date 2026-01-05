namespace Library.Storages
{
    public interface IIdStorage : IStorage
    {
        public void Add(int id);
        
        public void Remove(int id);
    }
}