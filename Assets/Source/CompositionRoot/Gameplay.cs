using Infrastructure.Services;
using Library.Storages;
using UnityEngine;
using VContainer;

namespace CompositionRoot
{
    public class Gameplay : MonoBehaviour
    {
        [SerializeField] private float _spawnInterval = 1.0f;
        [SerializeField] private EnemySpawnerBehaviour _spawnerBehaviour;
        
        [Inject] private IIdLocator _idLocator;
        [Inject] private IStorageLocator _storageLocator;
        
        private TimerService _timer = new();

        private void Start()
        {
            _timer.Start(_spawnInterval, _spawnerBehaviour.Spawn);
        }

        public void SetSpawnRate(float spawnRate)
        {
            _spawnInterval = 1 / spawnRate;
            _timer.Stop();
            _timer.Start(_spawnInterval, _spawnerBehaviour.Spawn);
        }
    }
}