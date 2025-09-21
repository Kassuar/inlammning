using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inlammning
{

    public class Warrior : Player
    {
        public Warrior(string name)
            : base(name, "Warrior", 120, 12, 0)
        {
        }
    }
}
