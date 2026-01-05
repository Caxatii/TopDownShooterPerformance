using System.Collections.Generic;

namespace Library.Storages
{
    public class IdLocator : IIdLocator
    {
        private Dictionary<object, IIdStorage> _idStorages = new ();
        
        public IIdLocator Register(object tag)
        {
            _idStorages.Add(tag, new IdStorage());
            return this;
        }

        public IIdStorage Get(object tag)
        {
            return _idStorages[tag];
        }

        public IIdStorage GetOrCreate(object tag)
        {
            if(_idStorages.ContainsKey(tag) == false)
                Register(tag);
            
            return Get(tag);
        }
    }
}