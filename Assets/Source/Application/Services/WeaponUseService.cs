using System.Collections.Generic;
using ContractInterfaces.Infrastructure.Services;
using Domain.Models;
using Library.Storages;

namespace Application.Systems
{
    public class WeaponUseService
    {
        private IPositionService _positionService;
        private IReadonlyStorage<Arsenal> _weapons;

        public WeaponUseService(IReadonlyStorage<Arsenal> weapons, IPositionService positionService)
        {
            _weapons = weapons;
            _positionService = positionService;
        }

        public void Use(int id)
        {
            if(_weapons.Has(id) == false)
                return;

            Arsenal arsenal = _weapons.Get(id);
            
            foreach (Weapon weapon in arsenal.ReadActive())
            {
                if(weapon.IsReady == false)
                    continue;

                var ownerPosition = _positionService.GetPosition(id);
                var targets = _positionService.GetIdsInRange(ownerPosition, weapon.Settings.Range, weapon.Filter);
                
                if(targets.Count == 0)
                    continue;
                
                weapon.Use();
            }
        }
    }
}