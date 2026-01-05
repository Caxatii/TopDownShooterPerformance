using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Library.Storages
{
    public class IdFilter : IIdFilter
    {
        private List<int> _hash = new ();
        private HashSet<int> _filter = new();

        private bool _includeMode;

        public IdFilter(bool includeMode)
        {
            _includeMode = includeMode;
        }

        public void Add(int id)
        {
            _filter.Add(id);
        }

        public IReadOnlyList<int> Filter(IReadOnlyCollection<int> ids)
        {
            _hash.Clear();

            foreach (int id in ids)
            {
                if (_includeMode)
                    IncludeBehaviour(id);
                else 
                    ExcludeBehaviour(id);
            }
            
            return _hash;
        }

        private void IncludeBehaviour(int id)
        {
            if(_filter.Contains(id))
                _hash.Add(id);
        }

        private void ExcludeBehaviour(int id)
        {
            if(_filter.Contains(id) == false)
                _hash.Add(id);
        }
    }
}