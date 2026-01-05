using System;

namespace Domain.Models
{
    public class Health
    {
        private float _maxValue;

        public Health(float maxValue)
        {
            _maxValue = maxValue;
            Value = _maxValue;
        }

        public float Value { get; private set; }

        public event Action Died;
        
        public void Damage(float amount)
        {
            EnsurePositive(amount);
            
            Value = Math.Max(0, Value - amount);
            
            if (Value == 0)
                Died?.Invoke();
        }

        public void Reset()
        {
            Value = _maxValue;
        }
        
        private void EnsurePositive(float amount)
        {
            if(amount < 0)
                throw new ArgumentException("Amount must be positive.");
        }
    }
}