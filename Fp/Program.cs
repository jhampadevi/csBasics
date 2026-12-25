using System.Threading;
using System.Runtime.InteropServices; // for time sleep


namespace Fp
{
    internal class Program
    {
        static void print(string s)
        {
            Console.WriteLine(s);
        }

        class Player
        {
            public string name;
            public int health = 100;
            public void takeDamage(int damage, int defense)
            {
                int actualDamage = Math.Max(0, damage - defense);
                health = Math.Max(0, health - actualDamage);
                print($"{name} defended for {defense} and now has {health} HP left.");


            }
            public void dealDamage(int damage)
            {
                //Console.WriteLine();
                if (damage == 13)
                {
                    print($"{name}'s CRITICAL HIT!!");
                }
                print($"{name} dealt {damage}");


            }
            public void weapons(string[] weapons)
            {
                print($"Your weapons are: {string.Join(",", weapons)}");
            }
        }

        static void Main(string[] args)
        {
            Player hero = new Player();
            hero.name = "Hero";

            Player enemy = new Player();
            enemy.name = "Spear Goblin";

            /* Looping damage and health with random*/
            Random rand = new Random();
            while (hero.health > 0 && enemy.health > 0)
            {
                int heroDamage = rand.Next(0, 14);
                int enemyDamage = rand.Next(0, 14);
                int heroDefense = rand.Next(0, 14);
                int enemyDefense = rand.Next(0, 14);
                hero.dealDamage(heroDamage);
                enemy.dealDamage(enemyDamage);
                hero.takeDamage(enemyDamage, heroDefense);
                enemy.takeDamage(heroDamage, enemyDefense);
                if (hero.health > 0 && enemy.health <= 0)
                {
                    print("Hero wins!");

                }
                else if (enemy.health > 0 && hero.health <= 0)
                {
                    print("Enemy Wins!");

                }
                else if (enemy.health == 0 && hero.health == 0)
                {
                    print("It's a tie!");

                }
                //Thread.Sleep(5000);
            }

            //shii
            /*Yet to integrate string[] weapons = { "axe", "machate", "gun", "spade", "baton" };

            Random rand = new Random();
            int defense = rand.Next(0,13);
            while (hero.health > 0 && enemy.health > 0)
            {

            }
            */
        }
    }

}
