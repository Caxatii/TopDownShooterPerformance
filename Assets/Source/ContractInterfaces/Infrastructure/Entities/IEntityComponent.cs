using System;

namespace ContractInterfaces.Infrastructure.Entities
{
    public interface IEntityComponent
    {
        public Type GetBindType();
    }
}