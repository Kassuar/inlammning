using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inlammning
{
    public class Enemy
    {

        public int HP { get; private set; }

        public string Name { get; private set; }
        public int Gold { get; set; }

        public int AttackPower { get; private set; }


        public Enemy(string name, int hp, int attackpower, int gold)
        {
            Name = name;
            HP = hp;

            AttackPower = attackpower;
            Gold = gold;
        }



        public int TakeDamage(int dmg)
        {
            HP -= dmg;

            if (HP <= 0)
            {
                Console.WriteLine($"{Name} has died");
            }
            else
            {
                Console.WriteLine($"{Name} has {HP} hp left ");
            }
            return HP;
        }
        public void Attack(Player player)
        {


            Console.WriteLine($"{Name} attacked {player.Name} and did {AttackPower} damage");
            int newhp = player.TakeDamage(AttackPower);

        }

        public int DropGold()
        {
            int loot = Gold;
            Gold = 0;
            return loot;
        }


    }

}