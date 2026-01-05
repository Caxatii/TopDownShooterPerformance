using System;
using Domain.Models;
using Library.Storages;
using UnityEngine;

namespace Application.Factories
{
    public class EnemyFactory
    {
        private readonly IIdStorage _idStorage;
        private readonly IStorage<Func<int, Vector2>> _directionStorage;
        private readonly IStorage<Health> _healthStorage;

        private Func<Health> _getHealth;
        private Func<int, Vector2> _getInputReader;
        
        public EnemyFactory(
            IIdStorage idStorage,
            IStorage<Health> healthStorage,
            IStorage<Func<int, Vector2>> directionStorage)
        {
            _idStorage = idStorage;
            _directionStorage = directionStorage;
            _healthStorage = healthStorage;
        }

        public EnemyFactory WithHealthFactory(Func<Health> getHealth)
        {
            _getHealth = getHealth;
            return this;
        }
        
        public EnemyFactory WithInputReaderFactory(Func<int, Vector2> getInputReader)
        {
            _getInputReader = getInputReader;
            return this;
        }
        
        public void Create(int id)
        {
            _idStorage.Add(id);
            _directionStorage.Add(id, _getInputReader);
            _healthStorage.Add(id, _getHealth());
        }
    }
}