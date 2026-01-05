using ContractInterfaces.Applicatiion.Services;
using ContractInterfaces.Applicatiion.Systems;
using Library.Storages;

namespace Application.Systems
{
    public class MovementSystem : IMovementSystem
    {
        private readonly IIdStorage _idStorage;
        private readonly IMovementService _movementService;
        private readonly IMoveDirectionReaderService _directionReaderService;

        public MovementSystem(
            IMoveDirectionReaderService directionReaderService,
            IMovementService movementService,
            IIdStorage idStorage)
        {
            _directionReaderService = directionReaderService;
            _movementService = movementService;
            _idStorage = idStorage;
        }

        public void Move()
        {
            foreach (var id in _idStorage.ReadAll)
            {
                _movementService.Move(id, _directionReaderService.ReadMove(id));
            }
        }
    }
}