using System;
using System.Collections.Generic;
using ContractInterfaces.Infrastructure.Services;
using ContractInterfaces.Presentation.Factories;
using Domain.Models;
using Domain.Services;
using Library.Callbacks;
using Source.Application.Services;
using UnityEngine;

namespace Application.UseCases
{
    public class HitWeaponUseCase
    {
        private CallbackFactory<(Collision2D other, Vector2 hitPoint)> _callbackFactory = new();
        
        private IDamageService _damageService;
        private IEntityService _entityService;
        private IPositionService _positionService;
        private IBulletFactory _bulletFactory;
        private IKnockbackService _knockbackService;

        public HitWeaponUseCase(
            IBulletFactory bulletFactory,
            IPositionService positionService,
            IEntityService entityService,
            IDamageService damageService, 
            IKnockbackService knockbackService)
        {
            _bulletFactory = bulletFactory;
            _positionService = positionService;
            _entityService = entityService;
            _damageService = damageService;
            _knockbackService = knockbackService;
        }

        public void Use(int ownerId, Weapon weapon)
        {
            Vector2 ownerPosition = _positionService.GetPosition(ownerId);
            
            IReadOnlyList<int> ids = 
                _positionService.GetIdsInRangeOrderByDistance(ownerPosition, weapon.Settings.Range, weapon.Filter);
            
            if(ids.Count == 0)
                return;
            
            for (int i = 0; i < weapon.Settings.ProjectileCount; i++)
            {
                var callback = _callbackFactory.Empty()
                    .Append(hitCallback => OnHit(hitCallback.other, hitCallback.hitPoint, weapon));
                
                Vector2 lookRotation = GetDirection(ownerId, ids[i % ids.Count]);

                _bulletFactory.Spawn(
                    weapon.Settings.Speed,
                    ownerPosition,
                    lookRotation,
                    callback);
            }
        }

        private Vector3 GetDirection(int ownerId, int targetId)
        {
            Vector2 ownerPos = _positionService.GetPosition(ownerId);
            Vector2 targetPos = _positionService.GetPosition(targetId);
            return (targetPos - ownerPos).normalized;
        }

        private void OnHit(Collision2D collision, Vector2 hitPosition, Weapon weapon)
        {
            if(collision == null)
                return;
            
            int id = _entityService.GetIdFromInstance(collision.gameObject.GetInstanceID());
            
            if(id <= 0)
                return;
            
            _damageService.ApplyDamage(id, weapon.Settings);
            
            _knockbackService.ApplyKnockback(id,
                weapon.Settings.KnockbackForce,
                (_positionService.GetPosition(id) - hitPosition).normalized);
        }
    }
}