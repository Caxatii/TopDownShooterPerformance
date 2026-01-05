namespace Library.Storages
{
    public interface IIdLocator
    {
        public IIdLocator Register(object tag);
        public IIdStorage Get(object tag);
        public IIdStorage GetOrCreate(object tag);
    }
}