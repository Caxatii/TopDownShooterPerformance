using ContractInterfaces.Infrastructure.Services;
using UnityEngine;

namespace Infrastructure.Services
{
    public class GameplayInputReader : IGameplayInputReader
    {
        private InputActions _actions = new();

        public Vector2 Move => 
            _actions.Player.Move.ReadValue<Vector2>();
        
        public void Activate()
        {
            _actions.Player.Enable();
        }

        public void Deactivate()
        {
            _actions.Player.Disable();
        }
    }
}