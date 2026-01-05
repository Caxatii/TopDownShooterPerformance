using System.Collections.Generic;

namespace Library.Storages
{
    public interface IIdFilter
    {
        public void Add(int id);
        public IReadOnlyList<int> Filter(IReadOnlyCollection<int> ids);
    }
}