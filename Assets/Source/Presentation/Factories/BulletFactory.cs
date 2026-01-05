using ContractInterfaces.Presentation.Factories;
using Library.Callbacks;
using Presentation.Components.Projectiles;
using UnityEngine;

namespace Presentation.Factories
{
    public class BulletFactory : IBulletFactory
    {
        private ProjectileFactory<HitProjectile> _factory;
        
        public BulletFactory(HitProjectile prefab)
        {
            _factory = new ProjectileFactory<HitProjectile>(prefab);
        }

        public void Spawn(float speed, Vector2 position, Vector2 rotation, ICallbackBuilder<(Collision2D, Vector2)> callback)
        {
            var callbackInstance = callback.GetInstance();
            HitProjectile bullet = _factory.Spawn(position, rotation, callback);
            
            callback.Append(() => callbackInstance.Dispose());

            bullet.Throw(speed, callbackInstance);
        }
    }
}