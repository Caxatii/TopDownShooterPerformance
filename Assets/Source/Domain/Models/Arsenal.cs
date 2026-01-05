using System.Collections.Generic;
using System.Linq;

namespace Domain.Models
{
    public class Arsenal
    {
        private List<Weapon> _weapons = new ();

        public IReadOnlyList<Weapon> ReadAll => 
            _weapons;
        
        public IEnumerable<Weapon> ReadActive()
        {
            foreach (Weapon weapon in _weapons)
                yield return weapon;
        }

        public void Add(Weapon weapon)
        {
            _weapons.Add(weapon);
        }
    }
}