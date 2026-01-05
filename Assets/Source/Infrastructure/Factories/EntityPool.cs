using System;
using ContractInterfaces.Domain.Factories;
using Infrastructure.Entities;
using Library.Storages;
using UnityEngine;
using UnityEngine.Pool;

namespace Infrastructure.Factories
{
    public class EntityPool
    {
        private Entity _prefab;
        private ObjectPool<Entity> _pool;
        private IEntityFactory _entityFactory;
        private IIdFactory _idFactory;
        private IIdStorage _activeEntitiesStorage;

        public event Action<int> Created;
        public event Action<int> Spawned;
        
        public EntityPool(Entity prefab, IEntityFactory entityFactory, IIdFactory idFactory, IIdStorage activeEntitiesStorage)
        {
            _entityFactory = entityFactory;
            _prefab = prefab;
            _idFactory = idFactory;
            _activeEntitiesStorage = activeEntitiesStorage;

            _pool = new ObjectPool<Entity>(Create, OnGet, OnRelease);
        }

        public int CountActive => 
            _pool.CountActive;
        
        public Entity Spawn(Vector2 position)
        {
            var entity = _pool.Get();
            entity.transform.position = position;
            entity.transform.rotation = Quaternion.identity;
            Spawned?.Invoke(entity.Id);
            _activeEntitiesStorage.Add(entity.Id);
            return entity;
        }

        public void Release(Entity entity)
        {
            _pool.Release(entity);
            _activeEntitiesStorage.Remove(entity.Id);
        }
        
        private Entity Create()
        {
            int id = _idFactory.Create();
            var entity = _entityFactory.Create(id, _prefab, Vector2.zero);
            Created?.Invoke(id);
            return entity;
        }

        private void OnGet(Entity entity)
        {
            entity.gameObject.SetActive(true);
        }

        private void OnRelease(Entity entity)
        {
            entity.gameObject.SetActive(false);
        }
    }
}