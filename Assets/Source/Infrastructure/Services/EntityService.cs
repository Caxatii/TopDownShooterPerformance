using System.Collections.Generic;
using ContractInterfaces.Infrastructure.Services;
using Infrastructure.Entities;
using Library.Storages;

namespace Infrastructure.Services
{
    public class EntityService : IEntityService
    {
        private readonly IReadonlyStorage<Entity> _storage;
        private readonly Dictionary<int, int> _entitiesInstances = new();

        public EntityService(IStorageLocator storage)
        {
            _storage = storage.GetOrCreateReadOnly<Entity>();
        }

        public int GetIdFromInstance(int instanceId)
        {
            SyncInstances();

            return _entitiesInstances.GetValueOrDefault(instanceId, -1);
        }

        private void SyncInstances()
        {
            if(_storage.ReadAll.Count == _entitiesInstances.Count)
                return;
            
            _entitiesInstances.Clear();

            foreach (var entity in _storage.ReadAll) 
                _entitiesInstances.Add(_storage.Get(entity).gameObject.GetInstanceID(), entity);
        }
    }
}