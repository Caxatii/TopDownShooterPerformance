using System;
using Application.Factories;
using Application.Services;
using Application.UseCases;
using ContractInterfaces.Domain.Factories;
using ContractInterfaces.Infrastructure.Services;
using Domain.Models;
using Infrastructure.Entities;
using Infrastructure.Factories;
using Library.Storages;
using UnityEngine;
using VContainer;
using Random = UnityEngine.Random;

namespace CompositionRoot
{
    public class EnemySpawnerBehaviour : MonoBehaviour
    {
        [SerializeField] private int _maxEnemies = 5;
        [SerializeField] private float _enemyHealth;
        [SerializeField] private float _spawnRadius;
        [SerializeField] private Entity _enemyPrefab;
        
        [Inject] private IPositionService _positionService;
        [Inject] private IStorageLocator _storageLocator;
        [Inject] private IEntityFactory _factory;
        [Inject] private IIdFactory _idFactory;
        [Inject] private IIdLocator _idLocator;

        private IReadonlyStorage<Entity> _entityStorage;
        
        private AwaitDieUseCase _awaitDieUseCase;
        private FollowerService _followerService;
        private EnemyFactory _enemyFactory;
        private ResetEntity _resetEntity;
        private EntityPool _pool;

        private void Awake()
        {
            _resetEntity = new ResetEntity(_storageLocator);
            _entityStorage = _storageLocator.GetOrCreateReadOnly<Entity>();
            
            IReadonlyStorage<Health> storage = _storageLocator.GetOrCreateReadOnly<Health>();
            
            _awaitDieUseCase = new AwaitDieUseCase(storage);
            _followerService = new FollowerService(_positionService);
            
            _pool = new EntityPool(_enemyPrefab, _factory, _idFactory, 
                _idLocator.GetOrCreate(GameTags.ActiveEntities));

            CreateEnemyFactory();
            
            _pool.Created += _enemyFactory.Create;
            _pool.Spawned += OnSpawned;
        }

        private void OnDestroy()
        {
            _pool.Created -= _enemyFactory.Create;
            _pool.Spawned -= OnSpawned;
        }
        
        public void SetMaxEnemies(float maxEnemies)
        {
            _maxEnemies = (int)maxEnemies;
        }
        
        public void Spawn()
        {
            if(_pool.CountActive >= _maxEnemies)
                return;

            _pool.Spawn(_positionService.GetPosition(0) + Random.insideUnitCircle.normalized * _spawnRadius);
        }

        private void CreateEnemyFactory()
        {
            _enemyFactory = 
                new EnemyFactory(new IdStorage(),
                    _storageLocator.GetOrCreate<Health>(),
                    _storageLocator.GetOrCreate<Func<int, Vector2>>());

            _enemyFactory
                .WithHealthFactory(() => new Health(_enemyHealth))
                .WithInputReaderFactory(_followerService.GetFollowDirection);
        }

        private void OnSpawned(int id)
        {
            _resetEntity.Reset(id);
            _awaitDieUseCase.AddCallback(id, ReleaseEnemy);
        }

        private void ReleaseEnemy(int id)
        {
            _pool.Release(_entityStorage.Get(id));
        }
    }
}