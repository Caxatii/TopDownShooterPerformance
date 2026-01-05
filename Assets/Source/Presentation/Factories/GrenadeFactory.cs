using System;
using Library.Callbacks;
using Presentation.Components.Projectiles;
using UnityEngine;

namespace Presentation.Factories
{
    public class GrenadeFactory : IGrenadeFactory
    {
        private ProjectileFactory<ThrowProjectile> _factory;
        
        public GrenadeFactory(ThrowProjectile prefab)
        {
            _factory = new ProjectileFactory<ThrowProjectile>(prefab);
        }

        public void Spawn(
            float speed,
            float height,
            Vector2 endPosition,
            Vector2 position,
            ICallbackBuilder<Vector2> callback)
        {
            var instance = callback.GetInstance();
            var grenade = _factory.Spawn(position, Vector2.up, callback);
            
            callback.Append(() => instance.Dispose());
            grenade.Throw(speed, height, endPosition, instance);
        }
    }
}