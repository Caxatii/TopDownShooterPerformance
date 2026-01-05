using System;

namespace Library.Reactive
{
    public interface IReactiveValue<out T> where T : struct
    {
        T Value { get; }
        event Action<T> Changed;
    }
}