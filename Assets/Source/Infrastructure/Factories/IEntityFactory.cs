using Infrastructure.Entities;
using UnityEngine;

namespace Infrastructure.Factories
{
    public interface IEntityFactory
    {
        public Entity Create(int id, Entity prefab, Vector2 position);
    }
}