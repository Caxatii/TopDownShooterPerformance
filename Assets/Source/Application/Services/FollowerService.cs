using ContractInterfaces.Infrastructure.Services;
using UnityEngine;

namespace Application.Services
{
    public class FollowerService
    {
        private int _targetId;
        private IPositionService _positionService;

        public FollowerService(IPositionService positionService)
        {
            _positionService = positionService;
        }

        public void SetTarget(int targetId)
        {
            _targetId = targetId;
        }

        public Vector2 GetFollowDirection(int id)
        {
            return (_positionService.GetPosition(_targetId) - _positionService.GetPosition(id)).normalized;
        }
    }
}