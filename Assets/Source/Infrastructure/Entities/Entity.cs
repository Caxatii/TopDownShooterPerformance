using System;
using System.Collections.Generic;
using System.Linq;
using ContractInterfaces.Infrastructure.Entities;
using UnityEngine;

namespace Infrastructure.Entities
{
    public class Entity : MonoBehaviour
    {
        [field: SerializeField] public int Id { get; private set; }
        
        private bool _initialized;
        
        public Transform Transform { get; private set; }
        
        [SerializeReference] private Dictionary<Type, IEntityComponent> _components;

        [ContextMenu("Collect Components")]
        private void OnValidate()
        {
            _components = GetComponents<IEntityComponent>()
                .ToDictionary(
                    component => component.GetBindType(),
                    component => component);

            Transform = transform;
        }

        [ContextMenu("Print Components")]
        private void PrintComponents()
        {
            foreach (var keyValuePair in _components)
            {
                Debug.Log($"{keyValuePair.Key}: {_components[keyValuePair.Key]}");
            }
        }
        
        public void Initialize(int id)
        {
            if(_initialized)
                throw new InvalidOperationException("Entity is already initialized");
            
            if(_components == null)
                OnValidate();
            
            _initialized = true;
            Id = id;
        }

        public bool HasComponent<T>() where T : IEntityComponent
        {
            return HasComponent(typeof(T));
        }

        public bool HasComponent(Type type)
        {
            return _components.ContainsKey(type);
        }
        
        public new T GetComponent<T>() where T : IEntityComponent
        {
            return (T)GetComponent(typeof(T));
        }

        public new IEntityComponent GetComponent(Type type)
        {
            return _components[type];
        }

        public bool TryGetComponent(Type type, out IEntityComponent component)
        {
            return _components.TryGetValue(type, out component);
        }

        public new bool TryGetComponent<T>(out T component) where T : IEntityComponent
        {
            if(TryGetComponent(typeof(T), out IEntityComponent entityComponent))
               component = (T)entityComponent;
            else
                component = default;
            
            return component != null;
        }
    }
}