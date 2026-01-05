using Domain.DataTransfer;

namespace Domain.Services
{
    public interface IDamageService
    {
        public void ApplyDamage(int targetId, WeaponSettings weapon);
    }
}