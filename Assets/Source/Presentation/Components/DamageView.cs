using System;
using System.Threading;
using ContractInterfaces.Infrastructure.Entities;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Presentation.View
{
    public class DamageView : MonoBehaviour, IDamageView
    {
        [SerializeField] private float _duration = 1.0f;
        [SerializeField] private Color _damageColor;
        [SerializeField] private SpriteRenderer _renderer;
        
        private bool _isShowingDamage;
        private Color _defaultColor;
        private CancellationToken _tokenOnDestroy;

        private void Awake()
        {
            _defaultColor = _renderer.color;
            _tokenOnDestroy = gameObject.GetCancellationTokenOnDestroy();
        }

        public void ShowDamage()
        {
            if(_isShowingDamage)
                return;
            
            ShowDamageAsync().Forget();
        }

        private async UniTaskVoid ShowDamageAsync()
        {
            _isShowingDamage = true;
            
            float time = 0;
            float halfDuration = _duration / 2;

            while (time < halfDuration)
            {
                time += Time.deltaTime;
                _renderer.color = Color.Lerp(_defaultColor, _damageColor, time / halfDuration);
                await UniTask.Yield(_tokenOnDestroy);
            }

            time = 0;
            
            while (time < halfDuration)
            {
                time += Time.deltaTime;
                _renderer.color = Color.Lerp(_damageColor, _defaultColor, time / halfDuration);
                await UniTask.Yield(_tokenOnDestroy);
            }

            _isShowingDamage = false;
        }
    }
}