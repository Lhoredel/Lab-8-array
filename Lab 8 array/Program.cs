using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_8_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] passwords = new string[4];

            Console.WriteLine("Enter 4 passwords:");

            for (int i = 0; i < passwords.Length; i++)
            {
                Console.Write($"Password #{i + 1}: ");
                passwords[i] = Console.ReadLine();
            }

            Console.WriteLine("\n--- Password Validation ---");

            foreach (string password in passwords)
            {
                bool hasMinLength = password.Length >= 6;
                bool hasUppercase = false;

                foreach (char c in password)
                {
                    if (char.IsUpper(c))
                    {
                        hasUppercase = true;
                        break;
                    }
                }

                if (hasMinLength && hasUppercase)
                {
                    Console.WriteLine($"\"{password}\" → Valid");
                }
                else
                {
                    Console.WriteLine($"\"{password}\" → Invalid");
                }
            }

            Console.WriteLine("\nProgram ended. Press any key to exit...");
            Console.ReadKey();
        }
    }
    }
// This program prompts the user to enter 4 passwords, checks each password for validity based on length and uppercase letters, and displays the results.
