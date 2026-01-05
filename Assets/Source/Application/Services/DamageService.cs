using ContractInterfaces.Infrastructure.Entities;
using ContractInterfaces.Infrastructure.Services;
using Domain.DataTransfer;
using Domain.Models;
using Infrastructure.Entities;
using Library.Storages;

namespace Domain.Services
{
    public class DamageService : IDamageService
    {
        private IReadonlyStorage<Health> _healthStorage;
        private IReadonlyStorage<Entity> _entityStorage;

        public DamageService(IStorageLocator locator)
        {
            _healthStorage = locator.GetOrCreateReadOnly<Health>();
            _entityStorage = locator.GetOrCreateReadOnly<Entity>();
        } 

        public void ApplyDamage(int targetId, WeaponSettings weapon)
        {
            if(_healthStorage.Has(targetId) == false)
                return;
            
            var health = _healthStorage.Get(targetId);
            health.Damage(weapon.Damage);

            CallbackToEntity(targetId);
        }

        private void CallbackToEntity(int targetId)
        {
            if(_entityStorage.Has(targetId) == false)
                return;
                
            var entity = _entityStorage.Get(targetId);
            
            if (entity.TryGetComponent(out IDamageView damageView))
            {
                damageView.ShowDamage();
            }
        }
    }
}