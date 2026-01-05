using System;
using System.Collections.Generic;
using Domain.Models;
using Library.Callbacks;
using Library.Storages;

namespace Application.UseCases
{
    public class AwaitDieUseCase
    {
        private CallbackFactory<int> _callbackFactory = new();
        private IReadonlyStorage<Health> _storage;

        public AwaitDieUseCase(IReadonlyStorage<Health> storage)
        {
            _storage = storage;
        }

        public void AddCallback(int id, Action<int> callback)
        {
            if (_storage.Has(id) == false)
                return;

            Health health = _storage.Get(id);

            ICallbackBuilder<int> callbackBuilder = _callbackFactory.Empty();
            Callback<int> instance = callbackBuilder.GetInstance();
            
            Action dieCallback = () => instance.Invoke(id);

            callbackBuilder
                .Append(callback)
                .Append(instance.Dispose)
                .OnDispose(() => health.Died -= dieCallback);
            
            health.Died += dieCallback;
        }
    }
}