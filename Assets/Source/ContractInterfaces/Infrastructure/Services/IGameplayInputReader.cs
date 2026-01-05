using UnityEngine;

namespace ContractInterfaces.Infrastructure.Services
{
    public interface IGameplayInputReader : IInputReader
    {
        public Vector2 Move { get; }
    }
}