using System;
using UnityEngine;

namespace ContractInterfaces.Infrastructure.Entities
{
    public interface IMovement : IEntityComponent
    {
        Type IEntityComponent.GetBindType()
        {
            return typeof(IMovement);
        }

        public void Move(Vector2 direction);
    }
}