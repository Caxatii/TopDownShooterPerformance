using System;
using ContractInterfaces.Infrastructure.Entities;
using Library.Callbacks;
using UnityEngine;

namespace Presentation.Components.Projectiles
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class HitProjectile : MonoBehaviour, IEntityComponent
    {
        [SerializeField] private float _autoCallbackTime;
        [SerializeField] private Rigidbody2D _rigidbody;

        private float _time;
        
        private Callback<(Collision2D, Vector2)> _hitCallback;
        
        public event Action<HitProjectile, Collision2D> Hit;

        private void OnValidate()
        {
            _rigidbody ??= GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            if(_time < 0)
                return;

            _time += Time.deltaTime;
            
            if (_time > _autoCallbackTime)
            {
                OnCollisionEnter2D(null);
                _time = -1;
            }
        }

        public Type GetBindType()
        {
            return typeof(HitProjectile);
        }

        public void Throw(float force, Callback<(Collision2D, Vector2)> callback = null)
        {
            _time = 0;
            _rigidbody.linearVelocity = Vector3.zero;
            _hitCallback = callback;
            _rigidbody.AddForce(transform.up * force, ForceMode2D.Impulse);
        }
        
        private void OnCollisionEnter2D(Collision2D other)
        {
            _hitCallback?.Invoke((other, transform.position));
            Hit?.Invoke(this, other);

            _hitCallback = null;
        }
    }
}