using System;
using ContractInterfaces.Applicatiion.Services;
using Library.Storages;
using UnityEngine;

namespace Application.Services
{
    public class MoveDirectionReaderService : IMoveDirectionReaderService
    {
        private readonly IReadonlyStorage<Func<int, Vector2>> _storage;

        public MoveDirectionReaderService(IStorageLocator storage)
        {
            _storage = storage.GetOrCreateReadOnly<Func<int, Vector2>>();
        }

        public Vector2 ReadMove(int id)
        {
            if(_storage.Has(id) == false)
                return Vector2.zero;
            
            return _storage.Get(id)(id);
        }
    }
}