using Infrastructure.Entities;
using Library.Storages;
using UnityEngine;

namespace Infrastructure.Factories
{
    public class EntityFactory : IEntityFactory
    {
        private readonly IStorage<Entity> _storage;

        public EntityFactory(IStorageLocator storage)
        {
            _storage = storage.GetOrCreate<Entity>();
        }

        public Entity Create(int id, Entity prefab, Vector2 position)
        {
            var entity = Object.Instantiate(prefab, position, Quaternion.identity);
            
            _storage.Add(id, entity);
            entity.Initialize(id);
            
            return entity;
        }
    }
}