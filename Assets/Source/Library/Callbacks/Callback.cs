using System;
using System.Collections.Generic;

namespace Library.Callbacks
{
    public class Callback : IDisposable
    {
        protected List<Action> Cancel = new();
        protected List<Action> CallbackAction = new();
        
        public void Invoke()
        {
            foreach (Action action in CallbackAction) 
                action();
        }

        public void Dispose()
        {
            foreach (Action action in Cancel) 
                action();
        }

        public class Builder : ICallbackBuilder
        {
            private Callback _callback;

            public ICallbackBuilder Empty()
            {
                _callback = new Callback();
                return this;
            }
            
            public ICallbackBuilder Append(Action callback)
            {
                _callback.CallbackAction.Add(callback);
                return this;
            }

            public ICallbackBuilder OnDispose(Action cancel)
            {
                _callback.Cancel.Add(cancel);
                return this;
            }

            public Callback GetInstance()
            {
                return _callback;
            }

            public void Clear()
            {
                _callback.CallbackAction.Clear();
                _callback.Cancel.Clear();
            }
        }
    }
    
    public class Callback<T> : Callback
    {
        private List<Action<T>> _callback = new();
        
        public void Invoke(T data)
        {
            foreach (Action<T> action in _callback) 
                action(data);

            Invoke();
        }

        public class Builder<T> : ICallbackBuilder<T>
        {
            private Callback<T> _callback;

            public ICallbackBuilder<T> Empty()
            {
                _callback = new Callback<T>();
                return this;
            }

            ICallbackBuilder ICallbackBuilder.Append(Action callback)
            {
                return Append(callback);
            }

            ICallbackBuilder ICallbackBuilder.OnDispose(Action cancel)
            {
                return OnDispose(cancel);
            }

            ICallbackBuilder ICallbackBuilder.Empty()
            {
                return Empty();
            }

            Callback ICallbackBuilder.GetInstance()
            {
                return GetInstance();
            }

            void ICallbackBuilder.Clear()
            {
                _callback._callback.Clear();
                _callback.CallbackAction.Clear();
                _callback.Cancel.Clear();
            }

            void ICallbackBuilder<T>.Clear()
            {
                _callback._callback = null;
                _callback.CallbackAction = null;
                _callback.Cancel = null;
            }

            public ICallbackBuilder<T> Append(Action callback)
            {
                _callback.CallbackAction.Add(callback);
                return this;
            }

            public ICallbackBuilder<T> Append(Action<T> callback)
            {
                _callback._callback.Add(callback);
                return this;
            }

            public ICallbackBuilder<T> OnDispose(Action cancel)
            {
                _callback.Cancel.Add(cancel);
                return this;
            }

            public Callback<T> GetInstance()
            {
                return _callback;
            }
        }
    }
}