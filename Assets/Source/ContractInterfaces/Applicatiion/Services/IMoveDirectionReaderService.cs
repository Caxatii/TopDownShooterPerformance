using UnityEngine;

namespace ContractInterfaces.Applicatiion.Services
{
    public interface IMoveDirectionReaderService
    {
        public Vector2 ReadMove(int id);
    }
}