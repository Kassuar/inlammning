using System;
using System.Numerics;
using System.Threading;
using static System.Net.Mime.MediaTypeNames;

namespace inlammning
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {

                Console.WriteLine("\n=== Instructions ===");
                Console.WriteLine("Welcome to The Great Adventures of Greed!");
                Console.WriteLine();
                Console.WriteLine("1) First, create your hero by choosing a name and a class (Mage or Warrior).");
                Console.WriteLine("2) When your hero is ready, press [3] in the main menu to start your adventure.");
                Console.WriteLine("3) You can view your player's stats anytime in the main menu by pressing [2].");
                Console.WriteLine("4) Defeat enemies to earn gold. Reach 100 gold to win!");
                Console.WriteLine("   But be careful – if your HP reaches 0, it's Game Over.");
                Console.WriteLine();


                // Player starts as null because no hero exists yet.
                // It will be set to Mage or Warrior once the user creates a hero in the menu.

                Player? player = null;

                string[] enemyNames = { "Rat", "Goblin", "Orc", "Skeleton", "Bandit" };

                bool running = true;

                while (running)
                {
                    Console.WriteLine("\n===== Main Menu =====");
                    Console.WriteLine("[1] Create player");
                    Console.WriteLine("[2] Show player's stats");
                    Console.WriteLine("[3] Go on adventures");
                    Console.WriteLine("[4] Quit game");

                    string menuInput = Console.ReadLine()!;
                    switch (menuInput)
                    {
                        case "1":
                            string heroName;
                            do
                            {
                                Console.Write("Enter hero name: ");
                                heroName = Console.ReadLine()!;
                            } while (string.IsNullOrWhiteSpace(heroName));


                            Console.WriteLine("Choose player type:");
                            Console.WriteLine("[1] Mage");
                            Console.WriteLine("[2] Warrior");

                            string classChoice = Console.ReadLine()!;
                            switch (classChoice)
                            {
                                case "1":
                                    player = new Mage(heroName);
                                    break;
                                case "2":
                                    player = new Warrior(heroName);
                                    break;
                                default:
                                    Console.WriteLine("Invalid class choice.");
                                    break;
                            }
                            break;

                        case "2":
                            if (player != null)
                                player.ShowInfo();
                            else
                                Console.WriteLine("You have not created a hero yet.");
                            break;

                        case "3":
                            if (player == null)
                            {
                                Console.WriteLine("You need to create a hero first.");
                            }
                            else
                            {
                                StartAdventure(player, enemyNames, ref running);
                            }
                            break;

                        case "4":
                            running = false;
                            break;

                        default:
                            Console.WriteLine("Invalid choice, try again.");
                            break;
                    }
                }
            }

            static void StartAdventure(Player player, string[] enemyNames, ref bool running)
            {
                Enemy enemy = CreateRandomEnemy(enemyNames);
                Console.WriteLine($"\nA {enemy.Name} appears!");

                bool inbattle = true;

                while (inbattle && player.HP > 0 && enemy.HP > 0)
                {
                    Console.WriteLine("\n=== Battle ===");
                    Console.WriteLine($"Your HP: {player.HP}/{player.MaxHP} | {enemy.Name} HP: {enemy.HP}");
                    Console.WriteLine("[1] Attack");
                    Console.WriteLine("[2] Run away (return to main menu)");
                    Console.WriteLine("[3] End journey");
                    Console.Write("Choice: ");

                    string b = Console.ReadLine()!;

                    switch (b)
                    {
                        case "1":
                            player.Attack(enemy);

                            if (enemy.HP <= 0)
                            {
                                Console.WriteLine($"{player.Name} defeated {enemy.Name}!");
                                inbattle = false;
                            }
                            else
                            {
                                enemy.Attack(player);
                            }

                            if (player.HP <= 0)
                            {
                                Console.WriteLine("Game Over.");
                                running = false;
                                inbattle = false;
                            }

                            if (player.Gold >= 100)
                            {
                                Console.WriteLine("You won! You got all gold.");
                                running = false;
                                inbattle = false;
                            }
                            break;

                        case "2":
                            Console.WriteLine("You chose to run away. Exiting to postbattle menu");
                            inbattle = false;
                            break;

                        case "3":
                            Console.WriteLine("End of your journey. Farewell, hero!");
                            running = false;
                            inbattle = false;
                            break;

                        default:
                            Console.WriteLine("Invalid choice in battle!");
                            break;
                    }
                }

                if (player.HP > 0 && running)
                {
                    bool postBattle = true;
                    while (postBattle)
                    {
                        Console.WriteLine("\n=== After the battle ===");
                        Console.WriteLine("[1] Show player stats");
                        Console.WriteLine("[2] Rest (restore to full HP)");
                        Console.WriteLine("[3] Continue adventure (start new adventure)");
                        Console.Write("Choice: ");
                        string postChoice = Console.ReadLine()!;

                        switch (postChoice)
                        {
                            case "1":
                                player.ShowInfo();
                                break;

                            case "2":
                                player.Rest();
                                break;

                            case "3":
                                StartAdventure(player, enemyNames, ref running);
                                postBattle = false;
                                break;

                            default:
                                Console.WriteLine("Invalid choice, try again.");
                                break;
                        }
                    }
                }
            }

            static Enemy CreateRandomEnemy(string[] enemyNames)
            {
                Random random = new Random();
                string name = enemyNames[random.Next(enemyNames.Length)];

                switch (name)
                {
                    case "Rat":
                        return new Enemy("Rat", 20, 5, 5);
                    case "Goblin":
                        return new Enemy("Goblin", 30, 7, 10);
                    case "Orc":
                        return new Enemy("Orc", 50, 10, 15);
                    case "Skeleton":
                        return new Enemy("Skeleton", 70, 12, 20);
                    default:
                        return new Enemy("Bandit", 100, 15, 50);
                }
            }
        }
    }

}
    
