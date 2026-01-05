using System;
using System.Threading;
using ContractInterfaces.Infrastructure.Entities;
using Cysharp.Threading.Tasks;
using Library.Callbacks;
using UnityEngine;

namespace Presentation.Components.Projectiles
{
    public class ThrowProjectile : MonoBehaviour, IEntityComponent
    {
        private Vector2 _startPosition;
        private Callback<Vector2> _fellCallback;
        private float _speed;
        private float _height;
        private Vector2 _endPosition;
        private float _time;
        public event Action<Vector2, ThrowProjectile> Fell;
        
        public Type GetBindType()
        {
            return typeof(ThrowProjectile);
        }

        private void Update()
        {
            if(_time < 0)
                return;
            
            if (_time < 1)
            {
                float y = GetParabolicHeight(_height, _endPosition, _startPosition, _time);
                float x = Mathf.Lerp(_startPosition.x, _endPosition.x, _time);
                
                transform.position = new Vector3(x, y, transform.position.z);
                
                _time += Time.deltaTime * _speed;
                return;
            }
            
            _fellCallback?.Invoke(_endPosition);
            Fell?.Invoke(_endPosition, this);
            _time = -1;
        }

        public void Throw(float speed, float height, Vector2 endPosition, Callback<Vector2> callback = null)
        {
            _time = 0;
            _endPosition = endPosition;
            _height = height;
            _speed = speed;
            _startPosition = transform.position;
            _fellCallback = callback;
            // FellAsync(speed, height, endPosition).Forget();
        }
        
        private async UniTaskVoid FellAsync(float speed, float height, Vector2 endPosition)
        {
            Vector2 startPosition = transform.position;
            float time = 0;

            while (time < 1)
            {
                await UniTask.Yield(gameObject.GetCancellationTokenOnDestroy());
                
                float y = GetParabolicHeight(height, endPosition, startPosition, time);
                float x = Mathf.Lerp(startPosition.x, endPosition.x, time);
                
                transform.position = new Vector3(x, y, transform.position.z);
                
                time += Time.deltaTime * speed;
            }
            
            _fellCallback?.Invoke(endPosition);
            Fell?.Invoke(endPosition, this);
        }

        private static float GetParabolicHeight(float height, Vector2 endPosition, Vector2 startPosition, float time)
        {
            return startPosition.y + (endPosition.y - startPosition.y) * time + height * (1 - 4 * (time - 0.5f) * (time - 0.5f));
        }
    }
}