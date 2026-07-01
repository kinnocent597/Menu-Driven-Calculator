using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_Driven_Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Input
            Console.WriteLine("A new driven program for a simple calculator:");
            Console.WriteLine("=============================================");
            Console.Write("\nEnter the first Integer: ");
            int iInteger1 = int.Parse(Console.ReadLine());
            Console.Write("Enter the second Integer: ");
            int iInteger2 = int.Parse(Console.ReadLine());

            // Validation check
            if (iInteger1 < 0 || iInteger2 > 20)
            {
                Console.WriteLine("\nInvalid Output: Numbers must be between 0 and 20.");
            }
            else
            {
                // Print the menu first so the user knows what to type!
                Console.WriteLine("\nHere are the options : ");
                Console.WriteLine("1 - Addition");
                Console.WriteLine("2 - Subtraction");
                Console.WriteLine("3 - Multiplication");
                Console.WriteLine("4 - Division");
                Console.WriteLine("5 - Exit");
                Console.Write("\nEnter your choice: ");

                int iChoice = int.Parse(Console.ReadLine());
                string sMessage = "";

                switch (iChoice)
                {
                    case 1:
                        sMessage = $"\nThe Addition of {iInteger1} and {iInteger2} is {iInteger1 + iInteger2}";
                        break;
                    case 2:
                        sMessage = $"\nThe Subtraction of {iInteger1} and {iInteger2} is {iInteger1 - iInteger2}";
                        break;
                    case 3:
                        sMessage = $"\nThe Multiplication of {iInteger1} and {iInteger2} is {iInteger1 * iInteger2}";
                        break;
                    case 4:
                        // Prevent division by zero
                        if (iInteger2 == 0)
                        {
                            sMessage = "\nError: You cannot divide by zero!";
                        }
                        else
                        {
                            sMessage = $"\nThe Division of {iInteger1} and {iInteger2} is {(double)iInteger1 / iInteger2}";
                        }
                        break;
                    default:
                        sMessage = "\nExiting program...";
                        break;
                }

                Console.WriteLine(sMessage);
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
