using System.Collections.Generic;
using Application.Systems;
using Application.UseCases;
using ContractInterfaces.Applicatiion.Services;
using ContractInterfaces.Domain.Factories;
using ContractInterfaces.Infrastructure.Services;
using ContractInterfaces.Presentation.Factories;
using Domain.DataTransfer;
using Domain.Models;
using Domain.Services;
using Library.Storages;
using Presentation.Components.Projectiles;
using Presentation.Factories;
using Source.Application.Services;
using UnityEngine;
using VContainer;

namespace CompositionRoot
{
    public class WeaponBehaviour : MonoBehaviour
    {
        [SerializeField] private WeaponSettings _shotgun;
        [SerializeField] private ExplosionSettings _grenadeLauncher;
        [SerializeField] private HitProjectile _bulletPrefab;
        [SerializeField] private ThrowProjectile _grenadePrefab;

        [Inject] private IPositionService _positionService;
        [Inject] private IEntityService _entityService;
        [Inject] private IDamageService _damageService;
        [Inject] private IStorageLocator _storageLocator;
        [Inject] private IMovementService _movementService;
        
        private int _ownerId = 0;
        
        private WeaponReloadService _reloadService;
        private WeaponUseService _weaponUseService;
        private KnockbackService _knockbackService;

        private HitWeaponUseCase _hitWeaponUseCase;
        private GrenadeWeaponUseCase _grenadeWeaponUseCase;
        
        private IBulletFactory _bulletFactory;
        private IGrenadeFactory _grenadeFactory;

        private IIdFilter _filter;

        private void Awake()
        {
            _filter = new IdFilter(false);
            _filter.Add(_ownerId);
            
            CreateServices();
            CreateFactories();
            CreateWeapons();
        }

        private void Update()
        {
            _reloadService.PassTime(_ownerId, Time.deltaTime);
            _weaponUseService.Use(_ownerId);
        }

        public void SetShotgunRate(float rate)
        {
            _shotgun.ReloadTime = 1 / rate;
        }

        public void SetGrenadeRate(float rate)
        {
            _grenadeLauncher.ReloadTime = 1 / rate;
        }

        public void SetShotgunSpawnCount(float count)
        {
            _shotgun.ProjectileCount = (int)count;
        }

        public void SetGrenadeSpawnCount(float count)
        {
            _grenadeLauncher.ProjectileCount = (int)count;
        }

        private void CreateWeapons()
        {
            var arsenal = new Arsenal();
            arsenal.Add(CreateGrenadeLauncher());
            arsenal.Add(CreateShotgun());
            
            _storageLocator.GetOrCreate<Arsenal>().Add(_ownerId, arsenal);
        }

        private void CreateFactories()
        {
            _bulletFactory = new BulletFactory(_bulletPrefab);
            _grenadeFactory = new GrenadeFactory(_grenadePrefab);

            _hitWeaponUseCase = new HitWeaponUseCase(_bulletFactory, _positionService, _entityService, _damageService, _knockbackService);
            _grenadeWeaponUseCase = new GrenadeWeaponUseCase(_positionService, _damageService, _grenadeFactory, _knockbackService);
        }

        private void CreateServices()
        {
            var arsenalStorage = _storageLocator.GetOrCreateReadOnly<Arsenal>();
            
            _reloadService = new WeaponReloadService(arsenalStorage);
            _weaponUseService = new WeaponUseService(arsenalStorage, _positionService);
            _knockbackService = new KnockbackService(_movementService);
        }

        private Weapon CreateGrenadeLauncher()
        {
            return new Weapon(_grenadeLauncher,
                _ownerId,
                weapon => _grenadeWeaponUseCase.Use(_ownerId, weapon),
                _filter);
        }

        private Weapon CreateShotgun()
        {
            return new Weapon(_shotgun,
                _ownerId,
                weapon => _hitWeaponUseCase.Use(_ownerId, weapon),
                _filter);
        }
    }
}