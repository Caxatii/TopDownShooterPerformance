using System.Collections.Generic;

namespace Library.Storages
{
    public class IdStorage : IIdStorage
    {
        private HashSet<int> _ids = new();

        public IReadOnlyCollection<int> ReadAll => 
            _ids;
        
        public bool Has(int id) => 
            _ids.Contains(id);

        public void Add(int id) => 
            _ids.Add(id);

        public void Remove(int id) => 
            _ids.Remove(id);
    }
}