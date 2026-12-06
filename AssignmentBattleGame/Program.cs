using System;

namespace AssignmentBattleGame
{
    class Program
    {
        static void Main(string[] args)
        {
            GameManager gameManager = GameManager.GetInstance();
            string textToEnter = "Welcome to Adventure Killers!";
            Console.WriteLine(String.Format("{0," + ((Console.WindowWidth / 2) + (textToEnter.Length / 2)) + "}", textToEnter));
            Console.WriteLine("\n\n\nA game of skill and strategy \nWhere you choose 4 roles and fight 1 enemy to the end. \nChoose your characters wisely and defeat the enemy to win!");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine();
            }
            Console.WriteLine("Press any key to start the game...");
            Console.ReadKey();
            Console.Clear();
            while (true)
            {
                Console.Clear();
                int Choice = Decision();
                if (Choice == 1)
                {
                    gameManager.StartGame();
                }
                else if (Choice == 2)
                {
                    gameManager.ViewDescription();
                }
                else
                {
                    gameManager.TestJson();
                    Exit();
                }

            }
        }
        static void Exit()
        {
            Console.WriteLine("Thank you for playing Adventure Killers! \nPress any key to exit...");
            Console.ReadKey();
            Environment.Exit(0);
        }
        static int Decision()
        {   //Finds how many Players the user wants to versus 1 being comp and max 8 players (includes User)
            bool Converted;
            int Total;
            do
            {
                Console.WriteLine("Choose your option: \nType 1 to begin your Quest\nType 2 to view Roles\nType 3 to Quit\nEnter your choice here:");
                Converted = Int32.TryParse(Console.ReadLine(), out Total);
                Console.Clear();
                Console.WriteLine(!(Total > 0 && Total < 4) ? "Please write a number between 1 and 3" : "Respectable Option accepted");

            } while (!Converted || !(Total > 0 && Total < 4));
            Thread.Sleep(700);
            Console.Clear();
            return Total;
        }
    }
}