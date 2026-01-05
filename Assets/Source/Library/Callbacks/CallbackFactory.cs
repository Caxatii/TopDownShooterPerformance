namespace Library.Callbacks
{
    public class CallbackFactory<T> : ACallbackFactory<Callback<T>.Builder<T>>
    {
        public ICallbackBuilder<T> Empty()
        {
            return GetFirstFreeBuilder();
        }
    }
    
    public class CallbackFactory : ACallbackFactory<Callback.Builder>
    {
        public ICallbackBuilder Empty()
        {
            return GetFirstFreeBuilder();
        }
    }
}