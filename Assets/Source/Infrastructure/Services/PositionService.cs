using System.Collections.Generic;
using System.Linq;
using System.Text;
using ContractInterfaces.Infrastructure.Services;
using Infrastructure.Entities;
using Library.Storages;
using UnityEngine;

namespace Infrastructure.Services
{
    public class PositionService : IPositionService
    {
        private readonly List<int> _idHash = new();
        private readonly List<int> _sortedIdHash = new();

        private readonly IIdStorage _activeEntities;
        private readonly IReadonlyStorage<Entity> _storage;

        public PositionService(IReadonlyStorage<Entity> storage, IIdStorage activeEntities)
        {
            _storage = storage;
            _activeEntities = activeEntities;
        }

        public IReadOnlyList<int> GetIdsInRangeOrderByDistance(Vector2 position, float range, IIdFilter filter = null)
        {
            _idHash.Clear();

            FillHashByDistance(position, range);

            IOrderedEnumerable<int> ordered = _idHash.OrderBy(x => Vector2.Distance(position, GetPosition(x)));

            _sortedIdHash.Clear();
            _sortedIdHash.AddRange(ordered);
            
            if(filter != null)
                return filter.Filter(_sortedIdHash);
            
            return _sortedIdHash;
        }

        public IReadOnlyList<int> GetIdsInRange(Vector2 position, float range, IIdFilter filter = null)
        {
            _idHash.Clear();

            FillHashByDistance(position, range);
            
            if(filter != null)
                return filter.Filter(_idHash);
            
            return _idHash;
        }

        public Vector2 GetPosition(int id)
        {
            if(_storage.Has(id) == false)
                return Vector2.zero;
            
            Entity entity = _storage.Get(id);
            return entity.Transform.position;
        }

        private void FillHashByDistance(Vector2 position, float range)
        {
            foreach (int id in _activeEntities.ReadAll)
            {
                Entity entity = _storage.Get(id);
                
                if(Vector2.Distance(entity.Transform.position, position) > range)
                    continue;
                
                _idHash.Add(id);
            }
        }
    }
}