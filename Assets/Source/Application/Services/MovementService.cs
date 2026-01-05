using ContractInterfaces.Applicatiion.Services;
using ContractInterfaces.Infrastructure.Entities;
using Infrastructure.Entities;
using Library.Storages;
using UnityEngine;

namespace Application.Services
{
    public class MovementService : IMovementService
    {
        private readonly IReadonlyStorage<Entity> _storage;

        public MovementService(IStorageLocator storage)
        {
            _storage = storage.GetOrCreateReadOnly<Entity>();
        }

        public void Move(int id, Vector2 direction)
        {
            if(_storage.Has(id) == false)
                return;
            
            var entity = _storage.Get(id);
            
            if(entity.TryGetComponent(out IMovement movementComponent) == false)
                return;
            
            movementComponent.Move(direction);
        }
    }
}