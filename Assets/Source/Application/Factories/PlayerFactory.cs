using System;
using Infrastructure.Entities;
using Infrastructure.Factories;
using Library.Storages;
using UnityEngine;

namespace Application.Factories
{
    public class PlayerFactory
    {
        private readonly IIdStorage _idStorage;
        private readonly IEntityFactory _entityFactory;
        private readonly IStorage<Func<int, Vector2>> _directionStorage;

        public PlayerFactory(IIdStorage idStorage, IEntityFactory entityFactory, IStorage<Func<int, Vector2>> directionStorage)
        {
            _idStorage = idStorage;
            _entityFactory = entityFactory;
            _directionStorage = directionStorage;
        }

        public void Create(int id, Entity prefab, Vector2 position, Func<Vector2> inputReader)
        {
            _idStorage.Add(id);
            _directionStorage.Add(id, (_) => inputReader());

            _entityFactory.Create(id, prefab, position);
        }
    }
}