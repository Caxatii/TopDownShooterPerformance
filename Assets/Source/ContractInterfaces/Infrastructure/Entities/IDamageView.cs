using System;

namespace ContractInterfaces.Infrastructure.Entities
{
    public interface IDamageView : IEntityComponent
    {
        Type IEntityComponent.GetBindType()
        {
            return typeof(IDamageView);
        }
        
        public void ShowDamage();
    }
}