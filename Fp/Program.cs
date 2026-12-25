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

        static void Main(string[] args) //main method
        {
            /* Type casting
            double x = 10.001;
            Console.WriteLine("The value of double x is: " + x);
            //type casting
            int y = (int)x; //explicit conversion from double to int

            // or also use Convert.ToInt32(x); //explicit conversion from double to int
            int z = Convert.ToInt32(x); 

            Console.WriteLine("The value of double x is: " + y);
            Console.WriteLine("The value of double x is (with convert.ToInt32(x): " + y);

            int a = 10;
            double b = Convert.ToDouble(a) + 0.1;
            Console.WriteLine($"The value for a is {a} converted to double is {b}.");
            Console.ReadKey(); // Wait for user input before closing the console window
            */

            /* Read Inputs 
            Console.WriteLine("Enter your name please: ");
            string name = Console.ReadLine();
            Console.WriteLine($"Hello {name}!");
            int age = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Your age is {age}.");
            */


            /* for loop 
            int bear = 0;
            for (int i = 0; i < 10; i++)
            {
                bear = bear + 1;
                Console.WriteLine(bear);
                Console.ReadKey();
            }
            */


            /* Math functions 
            double a = 0;
            double b = 5;
            
            Console.WriteLine(Math.Max(a,b));
            Console.WriteLine(Math.Pow(a,b));
            */
            /* Hypotenuse(to find how close the enemy is) Unity also has vector function for this. Anyway just use math functions Math.Sqrt(a*a + b*b);
              this is 'a' square + 'b' square.
            double a = 3;
            double b = 4;
            double c = Math.Sqrt(a * a + b * b);   // 5
            Console.WriteLine(c);
            */



            /* FOR, If-Else, Random,
            Random rand = new Random();
            for (int i = 1; i < 10; i++)
            {
            
                int num;
                // if (rand.NextDouble() < 0.5) // this generates number beteween 0 to <1 could also be 0.102 or 0.999 but if the generated value is less than the mid ceiling i.e, 0.5 generate the number six.
                if (rand.NextDouble()*100 < 40) // if random number from 0 to 100 is less than 40, generate number 6. 40% chance.
                {
                    num = 6;
                }
                else
                {
                    num =  rand.Next(1, 7);
                }
            
                Console.WriteLine(num);
            }
            */
            /*While loop

            Console.WriteLine("Wassyoname?");
            String name = Console.ReadLine();
            while (name == "")
            //while ( 1 == 1) infinite loop
            {
            
                Console.WriteLine("Wassyoname?");
                name = Console.ReadLine();
            }
            Console.WriteLine($"Hello {name}");
            */


            /* String methods 
            string name = "  AlexAA  ";
            Console.WriteLine(name.Length);              // 8, counts every character including spaces
            Console.WriteLine(name.Trim());              // "AlexAA", removes spaces at the start and end
            Console.WriteLine(name.ToUpper());           // "  ALEXAA  "
            Console.WriteLine(name.ToLower());
            Console.WriteLine(name.Contains("A") || name.Contains("x")); // if name contains A or x prints true
            Console.WriteLine(name.Replace("A", "a"));   // "  alex  " // replaces A with a
            */

            /* number guessing game 
            Console.WriteLine("Guess the number between 1 to 10");
            double guessNum =Convert.ToDouble(Console.ReadLine());
            Random rand = new Random();
            int randomNumber = rand.Next(1, 11);
            while (guessNum != randomNumber)
            {
                if (guessNum > 10 || guessNum < 1)
                {
                    Console.WriteLine($"{guessNum} is wayyyy far or less than 10. ");
                }
                Console.WriteLine("Guess the number between 1 to 10");
                guessNum = Convert.ToDouble(Console.ReadLine());
            
            }
            Console.WriteLine("Correct guess the number was " + randomNumber);
            */


            /* Arrays 
            // Single dimension.
            int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, };
            Console.WriteLine(arr[5]);
            
            // Multi Dimensional Array ',' specifies multi dimension. Each dimension has same number of Rows and Cols
            int[,] arrM = {{ 1, 2, 3 },
                            { 4, 5, 6 } };
            // Horizontal -> Row and Vertical = Column; print garda (rowIndex,columnIndex);
            Console.WriteLine(arrM[0, 1]);
            
            //Jagged Array -> Array bhitra arko array, where each array can be of diff Rows and Cols size
            int[][] level = {
                new int [] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22 } ,
                new int[] { 10, 11, 12, 13, 14, 15, 16} ,
                new int[] { 5, 6, 7 } , 
                new int [] { 8, 9 }
            };
            Console.WriteLine(level[0][7]); 
            Console.WriteLine(level[3][1]); 
            
            */

            /* Method / Function.

            static string Greet (string name)  //Datatype methods use args
            {
                return $"Hello {name}";
            }
            Console.WriteLine("Wassyoname?");
            String name = Console.ReadLine();
            while (name == "")
            {
                Console.WriteLine("Wassyoname?");
                name = Console.ReadLine();
            
            }
            
            Console.WriteLine(Greet(name));
            Console.WriteLine(Greet("Gilitch"));
            Console.WriteLine(Greet("Pilitch"));
            
            static void Greet (String name)  // Void doesn't Return anything
            {
                Console.WriteLine("Hello, " + name);
            }
            Greet("Gilitch");
            Greet("Pilitch");
            Greet("Filitch");
            
            */

            /* Method overloading
            //Method overloading means having two or more methods with the same name that take different inputs.
            //C# picks the right one based on what you pass in.
            
            static int Add(int a, int b)
            {
                return a + b;
            }
            
            static double Add(double a, double b)
            {
                return a + b;
            }
            
            static int Add(int a, int b, int c)
            {
                return a + b + c;
            }
            
            Console.WriteLine(Add(2, 3));          // uses the first one, prints 5
            Console.WriteLine(Add(2.5, 3.5));      // uses the second one, prints 6
            Console.WriteLine(Add(1, 2, 3));       // uses the third one, prints 6
            */

            /* params keyword
                        //params lets a method accept any number of inputs of the same type,
                        //without having to write a separate version for each count.
            
            
            static int Sum(params int[] numbers)
            {
                int total = 0;
                foreach (int n in numbers)
                {
                    total += n;
                }
                return total;
            }

            Console.WriteLine(Sum(1, 2));           // 3
            Console.WriteLine(Sum(1, 2, 3, 4));     // 10
            Console.WriteLine(Sum(5));
            */

            /* Exception handling 
            int[] scores = { 10, 55, 89, 20 };
            try
            {
                Console.WriteLine("Pick a position (0 to 3) to display score: ");
                int position = int.Parse(Console.ReadLine() ?? ""); // it's like using Convert.ToInt32 but simpler.

                Console.WriteLine($"Score: {scores[position]}");
            }
            catch (FormatException)
            {
                print("String can not be taken. Try using Number");
            }
            catch (IndexOutOfRangeException)
            {
                print("The position is out of range. Try 0 to 3.");
            }
            catch (ArgumentNullException)
            {
                print("NULL INPUT!!");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Something else went wrong: {e.Message}");
            }
            Console.WriteLine("Press any key to close...");
            Console.ReadKey();
        
        */

            /* Conditional operators 
            // syntax condition? valueIfTrue : valueIfFalse.

            int age = 10;
            string check = age >= 18 ? "Grown" : "Minor";
            print(check);

            // In games, it's handy for things like string label = isPaused ? "Resume" : "Pause"; on a button.
            */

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
                enemy.takeDamage(heroDamage,enemyDefense);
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
            

            //string[] weapons = { "axe", "machate", "gun", "spade", "baton" };

            //Random rand = new Random();
            //int defense = rand.Next(0,13);
            //while (hero.health > 0 && enemy.health > 0)
            //{

            //}
        }

    }
}