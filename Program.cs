using System;

namespace TurnBaseCombatGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int playerHealth = 25;
            int enemyHealth = 25;

            Random random = new Random();
            

            Console.WriteLine("Welcome to the Dungeon");

            while (playerHealth > 0 && enemyHealth > 0)
            {
                Console.WriteLine($"Plater healt: {playerHealth} -- Enemy health: {enemyHealth}");
                Console.WriteLine("Select 'a' to attack or 'h' to heal");
                string input = Console.ReadLine();
                int healAmount = random.Next(3, 5);

                //player turn
                int playerAttack = random.Next(5, 10);
                if (input == "a")
                {
                    enemyHealth -= playerAttack;
                    Console.WriteLine($"You caused {playerAttack} damage.");
                }
                else
                {
                    playerHealth += healAmount;
                    Console.WriteLine($"You healed {healAmount} health.");
                }

                //enemy turn
                int enemyAttack = random.Next(5, 10);
                int enemyChoice = random.Next(0, 2); //0 = attack, 1 = heal

                if (enemyChoice == 0)
                {
                    playerHealth -= enemyAttack;
                    Console.WriteLine($"Enemy caused {enemyAttack} damage.\n");
                }
                else
                {
                    enemyHealth += healAmount;
                    Console.WriteLine($"Enemy healed {healAmount} health.\n");
                }

            }

            if (playerHealth <= 0)
            {
                Console.WriteLine("You have been defeated!");
            }
            else
            {
                Console.WriteLine("You are victorious!");
            }
        }
    }
}
