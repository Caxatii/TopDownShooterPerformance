using System.Collections.Generic;
using Library.Storages;
using UnityEngine;

namespace ContractInterfaces.Infrastructure.Services
{
    public interface IPositionService
    {
        public IReadOnlyList<int> GetIdsInRange(Vector2 position, float range, IIdFilter filter = null);
        public Vector2 GetPosition(int id);
        public IReadOnlyList<int> GetIdsInRangeOrderByDistance(Vector2 position, float range, IIdFilter filter = null);
    }
}