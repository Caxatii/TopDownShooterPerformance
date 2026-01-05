using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Infrastructure.Services
{
    public class TimerService : IDisposable
    {
        private CancellationTokenSource _cancellationTokenSource = new();

        public void Start(float duration, Action callback)
        {
            StartAsync(duration, callback).Forget();
        }

        public void Stop()
        {
            _cancellationTokenSource.Cancel();
            _cancellationTokenSource = new CancellationTokenSource();
        }

        private async UniTaskVoid StartAsync(float duration, Action callback)
        {
            while (_cancellationTokenSource.IsCancellationRequested == false)
            {
                await UniTask.WaitForSeconds(duration, cancellationToken: _cancellationTokenSource.Token);
                callback?.Invoke();
            }
        }

        public void Dispose()
        {
            _cancellationTokenSource?.Dispose();
        }
    }
}