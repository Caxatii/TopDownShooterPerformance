using System;

namespace Domain.DataTransfer
{
    [Serializable]
    public class WeaponSettings
    {
        public float Damage;
        public float Range;
        public float Speed;
        public float ReloadTime;
        public float KnockbackForce;
        public int ProjectileCount;
    }
    
    [Serializable]
    public class ExplosionSettings : WeaponSettings
    {
        public float Height;
        public float ExplosionRadius;
    }
}