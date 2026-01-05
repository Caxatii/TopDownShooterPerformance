using UnityEngine;

namespace Source.Application.Services
{
    public interface IKnockbackService
    {
        public void ApplyKnockback(int targetId, float force, Vector2 direction);
    }
}