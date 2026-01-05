using System;
using Domain.DataTransfer;
using Library.Storages;
using UnityEditor;

namespace Domain.Models
{
    public class Weapon
    {
        private Action<Weapon> _usedCallback;
        private float _reloadTime;
        
        public Weapon(WeaponSettings settings, int ownerId, Action<Weapon> usedCallback, IIdFilter filter = null)
        {
            Settings = settings;
            // OwnerId = ownerId;
            _usedCallback = usedCallback;
            Filter = filter;
        }

        public float ReloadTime
        {
            get => _reloadTime;
            private set => _reloadTime = Math.Max(0, value);
        }

        public bool IsReady => 
            _reloadTime <= 0;

        // public int OwnerId { get; }
        
        public IIdFilter Filter { get; private set; }

        public WeaponSettings Settings { get; private set; }

        public void Use()
        {
            if (IsReady == false) 
                return;
            
            ReloadTime = Settings.ReloadTime;
            _usedCallback?.Invoke(this);
        }

        public void PassTime(float deltaTime)
        {
            ReloadTime -= deltaTime;
        }
    }
}