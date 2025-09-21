using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inlammning

{
    using System;
    using System.Security.Cryptography.X509Certificates;
    using System.Xml;

    public abstract class Player
    {
        public string Name { get; private set; }
        public string ClassType { get; protected set; }

        public int MaxHP { get; protected set; }
        public int HP { get; protected set; }
        public int AttackPower { get; protected set; }
        public int Gold { get; protected set; }

        public Player(string name, string classType, int maxhp, int attackPower, int gold)
        {
            Name = name;
            ClassType = classType;
            HP = maxhp;
            MaxHP = maxhp;
            AttackPower = attackPower;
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
        public void Attack(Enemy enemy)
        {


            Console.WriteLine($"{Name} attacked {enemy.Name} and did  {AttackPower} damage");
            enemy.TakeDamage(AttackPower);

            if (enemy.HP <= 0 && enemy.Gold > 0)
            {
                int loot = enemy.DropGold();
                Gold += loot;

                Console.WriteLine($"{Name} defated {enemy.Name} and looted {loot} ");

            }

        }



        public void Rest()
        {
            HP = MaxHP;


            Console.WriteLine($"Your Hp has been restored to {HP}/{MaxHP} HP");
        }





        public void ShowInfo()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Type: {ClassType}");
            Console.WriteLine($"HP: {HP}");
            Console.WriteLine($"Attack: {AttackPower}");
            Console.WriteLine($"Gold: {Gold}");
        }
    }

}


