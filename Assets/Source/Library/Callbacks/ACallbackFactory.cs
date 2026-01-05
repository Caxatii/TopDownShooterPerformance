using System;
using System.Collections.Generic;

namespace Library.Callbacks
{
    public abstract class ACallbackFactory<T> where T : ICallbackBuilder, new()
    {
        private T[] _builders = new T[64];
        private Stack<int> _freeIds = new();

        public ACallbackFactory()
        {
            for (int i = _builders.Length - 1; i >= 0; i--)
            {
                _freeIds.Push(i);
            }
        }
        
        protected T GetFirstFreeBuilder()
        {
            if (_freeIds.Count == 0)
                Resize();
            
            int index = _freeIds.Pop();
            T builder = GetOrCreate(index);

            builder.OnDispose(() => _freeIds.Push(index));
            
            return builder;
        }

        private void Resize()
        {
            int buildersLength = _builders.Length;
            Array.Resize(ref _builders, buildersLength * 2);

            for (int i = buildersLength - 1; i >= 0; i--) 
                _freeIds.Push(buildersLength + i);
        }

        protected T GetOrCreate(int index)
        {
            if(_builders[index] == null)
            {
                var builder = new T();
                _builders[index] = builder;
                builder.Empty();
            }

            _builders[index].Clear();
            return _builders[index];
        }
    }
}