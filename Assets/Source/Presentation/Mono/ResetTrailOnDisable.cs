using System;
using UnityEngine;

namespace Presentation.Mono
{
    public class ResetTrailOnDisable : MonoBehaviour
    {
        [SerializeField] private TrailRenderer _trailRenderer;

        private void OnDisable()
        {
            _trailRenderer.Clear();
        }
    }
}