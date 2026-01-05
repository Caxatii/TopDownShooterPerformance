using System;
using Library.Callbacks;
using UnityEngine;

namespace Presentation.Factories
{
    public interface IGrenadeFactory
    {
        public void Spawn(
            float speed,
            float height,
            Vector2 endPosition,
            Vector2 position,
            ICallbackBuilder<Vector2> callback);
    }
}