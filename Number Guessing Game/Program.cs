using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace Number_Guessing_Game
{
    public static class Number
    {
        private static Random rnd;
        private static int num;
        public static int Create_number()
        {
            rnd = new Random();
            int number  = rnd.Next(1,100);
            num = number;
            return number;
        }
        public static bool Is_Correct(int input)
        {
            return input == num;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            bool status = false;
            while(true)
            {
                int number = Number.Create_number();
                Console.Clear();
                Console.ResetColor();
                Console.WriteLine(number);
                Console.WriteLine("<-- Number Guessing Game -->");
                Console.WriteLine("----------------------------------");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Rule: In each round of the game, you have 6 chances to make a guess.");
                Console.ResetColor();
                Console.WriteLine("------------------------------------------------------------------------");
                Console.WriteLine("START !");
                for (int i =1 ; i <= 6; i++)
                {
                    Console.ResetColor();
                    Console.Write($"Guess #{i}:");
                    int input = int.Parse(Console.ReadLine());
                    if (Number.Is_Correct(input))
                    {
                        status = true;
                        break;
                    }else if(input<number)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        Console.WriteLine("The number is larger!");
                    }else if(input > number)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        Console.WriteLine("Your input is larger.");
                    }
                }
                if (status)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"You win \n number is : {number}");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"You Lose \n number is : {number}");
                }
                Console.ResetColor();
                Console.Write("press any key to play again");
                Console.ReadKey();
            }
        }
    }
}
