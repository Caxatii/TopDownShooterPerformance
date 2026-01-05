using Domain.Models;
using Library.Storages;

namespace Application.Services
{
    public class ResetEntity
    {
        private IReadonlyStorage<Health> _storage;

        public ResetEntity(IStorageLocator storage)
        {
            _storage = storage.GetOrCreateReadOnly<Health>();
        }

        public void Reset(int id)
        {
            if(_storage.Has(id) == false)
                return;
            
            _storage.Get(id).Reset();
        }
    }
}