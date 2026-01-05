using System;
using ContractInterfaces.Infrastructure.Entities;
using UnityEngine;
using UnityEngine.Jobs;

namespace Presentation.Components.Movement
{
    public class TransformMovement : MonoBehaviour, IMovement
    {
        private Transform _transform;

        private void Awake()
        {
            _transform = transform;
        }

        public void Move(Vector2 direction)
        {
            _transform.Translate(direction * Time.deltaTime, Space.World);
            _transform.up = direction;
        }
    }
}