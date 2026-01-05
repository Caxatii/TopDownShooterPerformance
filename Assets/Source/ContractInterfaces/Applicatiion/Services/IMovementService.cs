using UnityEngine;

namespace ContractInterfaces.Applicatiion.Services
{
    public interface IMovementService
    {
        public void Move(int id, Vector2 direction);
    }
}