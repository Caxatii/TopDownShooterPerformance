using System;

namespace Library.Callbacks
{
    public interface ICallbackBuilder
    {
        public ICallbackBuilder Empty();
        public ICallbackBuilder Append(Action callback);
        public ICallbackBuilder OnDispose(Action cancel);
        public Callback GetInstance();
        public void Clear();
    }
    
    public interface ICallbackBuilder<T> : ICallbackBuilder
    {
        public ICallbackBuilder<T> Empty();
        public ICallbackBuilder<T> Append(Action callback);
        public ICallbackBuilder<T> Append(Action<T> callback);
        public ICallbackBuilder<T> OnDispose(Action cancel);
        public Callback<T> GetInstance();
        public void Clear();
    }
}