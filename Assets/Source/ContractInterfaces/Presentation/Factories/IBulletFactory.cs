using System;
using Library.Callbacks;
using UnityEngine;

namespace ContractInterfaces.Presentation.Factories
{
    public interface IBulletFactory
    {
        public void Spawn(float speed, Vector2 position, Vector2 rotation, ICallbackBuilder<(Collision2D, Vector2)> callback);
    }
}