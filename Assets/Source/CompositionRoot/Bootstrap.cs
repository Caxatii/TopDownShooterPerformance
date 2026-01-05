using System;
using Application.Factories;
using ContractInterfaces.Applicatiion.Systems;
using ContractInterfaces.Domain.Factories;
using ContractInterfaces.Infrastructure.Services;
using Infrastructure.Entities;
using Infrastructure.Factories;
using Infrastructure.Services;
using Library.Storages;
using Unity.Cinemachine;
using UnityEngine;
using VContainer;

namespace CompositionRoot
{
    public class Bootstrap : MonoBehaviour
    {
        [SerializeField] private Entity _playerPrefab;
        [SerializeField] private CinemachineCamera _camera;
        
        [Inject] private IMovementSystem _movementSystem;
        [Inject] private IStorageLocator _storageLocator;
        [Inject] private IEntityFactory _entityFactory;
        [Inject] private IIdFactory _idFactory;
        
        private IGameplayInputReader _inputReader;

        private PlayerFactory _factory;

        private void Awake()
        {
            _inputReader = new GameplayInputReader();
            _inputReader.Activate();
            
            _factory = new PlayerFactory(new IdStorage(), _entityFactory,
                _storageLocator.GetOrCreate<Func<int, Vector2>>());

            int id = _idFactory.Create();
            
            _factory.Create(id, _playerPrefab, Vector3.zero, () => _inputReader.Move);
            _camera.Target.TrackingTarget = _storageLocator.GetOrCreateReadOnly<Entity>().Get(id).transform;
        }
        
        private void Update()
        {
            _movementSystem.Move();
        }
    }
}