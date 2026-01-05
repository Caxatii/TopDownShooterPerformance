using System;
using ContractInterfaces.Domain.Factories;
using Library.Storages;

namespace Domain.Factories
{
    public class IdFactory : IIdFactory
    {
        private readonly IIdStorage _idStorage;

        public IdFactory(IIdStorage idStorage)
        {
            _idStorage = idStorage;
        }

        public int Create()
        {
            for (int i = 0; i < int.MaxValue; i++)
            {
                if(_idStorage.Has(i))
                    continue;
                
                _idStorage.Add(i);
                return i;
            }
            
            throw new Exception("No available ID found");
        }
    }
}