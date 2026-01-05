using ContractInterfaces.Applicatiion.Services;
using Infrastructure.Entities;
using Library.Storages;
using UnityEngine;

namespace Source.Application.Services
{
    public class KnockbackService : IKnockbackService
    {
        private readonly IMovementService _movementService;

        public KnockbackService(IMovementService movementService)
        {
            _movementService = movementService;
        }

        public void ApplyKnockback(int targetId, float force, Vector2 direction)
        {
            _movementService.Move(targetId, force * direction);
        }
    }
}