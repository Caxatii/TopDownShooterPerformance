using System;
using System.Collections.Generic;
using ContractInterfaces.Infrastructure.Services;
using Domain.DataTransfer;
using Domain.Models;
using Domain.Services;
using Library.Callbacks;
using Presentation.Factories;
using Source.Application.Services;
using UnityEngine;

namespace Application.UseCases
{
    public class GrenadeWeaponUseCase
    {
        private CallbackFactory<Vector2> _callbackFactory = new();
        
        private IDamageService _damageService;
        private IPositionService _positionService;
        private IGrenadeFactory _grenadeFactory;
        private IKnockbackService _knockbackService;

        public GrenadeWeaponUseCase(
            IPositionService positionService,
            IDamageService damageService, 
            IGrenadeFactory grenadeFactory, 
            IKnockbackService knockbackService)
        {
            _positionService = positionService;
            _damageService = damageService;
            _grenadeFactory = grenadeFactory;
            _knockbackService = knockbackService;
        }

        public void Use(int ownerId, Weapon weapon)
        {
            float height = weapon.Settings.Range;
                
            if (weapon.Settings is ExplosionSettings explosionSettings) 
                height = explosionSettings.Height;
            
            Vector2 ownerPosition = _positionService.GetPosition(ownerId);
            
            IReadOnlyList<int> ids = 
                _positionService.GetIdsInRange(ownerPosition, weapon.Settings.Range, weapon.Filter);
                
            if(ids.Count == 0)
                return;
            
            for (int i = 0; i < weapon.Settings.ProjectileCount; i++)
            {
                var callback = _callbackFactory.Empty()
                    .Append(p => OnGrenadeFell(p, weapon));

                _grenadeFactory.Spawn(weapon.Settings.Speed,
                    height,
                    _positionService.GetPosition(ids[i % ids.Count]),
                    ownerPosition,
                    callback
                );
            }
        }

        private void OnGrenadeFell(Vector2 point, Weapon weapon)
        {
            float explosionRadius = weapon.Settings.Range;
            
            if (weapon.Settings is ExplosionSettings explosionSettings) 
                explosionRadius = explosionSettings.ExplosionRadius;

            IReadOnlyList<int> ids = 
                _positionService.GetIdsInRange(point, explosionRadius, weapon.Filter);
            
            if(ids.Count == 0)
                return;

            foreach (int id in ids)
            {
                _damageService.ApplyDamage(id, weapon.Settings);
                
                _knockbackService.ApplyKnockback(
                    id,
                    weapon.Settings.KnockbackForce,
                    point - _positionService.GetPosition(id).normalized);
            }
        }
    }
}