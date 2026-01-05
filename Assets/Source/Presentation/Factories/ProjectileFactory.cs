using System;
using Library.Callbacks;
using UnityEngine;
using UnityEngine.Pool;
using Object = UnityEngine.Object;

namespace Presentation.Factories
{
    public class ProjectileFactory<T> where T : MonoBehaviour
    {
        private readonly T _prefab;
        private readonly ObjectPool<T> _pool;

        public ProjectileFactory(T prefab)
        {
            _prefab = prefab;
            _pool = new ObjectPool<T>(CreateObject, OnGet, OnRelease);
        }

        public T Spawn(Vector2 position, Vector2 rotation, ICallbackBuilder callbackBuilder)
        {
            T instance = _pool.Get();
            instance.transform.position = position;
            instance.transform.up = rotation;
            
            callbackBuilder.OnDispose(() => Release(instance));
            
            return instance;
        }

        public void Release(T projectile)
        {
            _pool.Release(projectile);
        }

        private T CreateObject()
        {
            return Object.Instantiate(_prefab);
        }

        private void OnRelease(T projectile)
        {
            projectile.gameObject.SetActive(false);
        }

        private void OnGet(T projectile)
        {
            projectile.gameObject.SetActive(true);
        }
    }
}