using System.Collections.Generic;
using Domain.Models;
using Library.Storages;

namespace Application.Systems
{
    public class WeaponReloadService
    {
        private IReadonlyStorage<Arsenal> _arsenalsStorage;

        public WeaponReloadService(IReadonlyStorage<Arsenal> arsenalsStorage)
        {
            _arsenalsStorage = arsenalsStorage;
        }

        public void PassTime(int id, float deltaTime)
        {
            if(_arsenalsStorage.Has(id) == false)
                return;
            
            IReadOnlyList<Weapon> arsenal = _arsenalsStorage.Get(id).ReadAll;
            
            foreach (var weapon in arsenal) 
                weapon.PassTime(deltaTime);
        }
    }
}