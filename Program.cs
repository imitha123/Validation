using System;
using System.Text.RegularExpressions;
using static System.Console;

namespace Validation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Write("SuperBot: Please enter your name >> ");
            WriteLine();
            string name = ReadLine();

            while (true)
            {
                 
                if (String.IsNullOrWhiteSpace(name) || name.Length < 3 || !Regex.IsMatch(name, @"^[a-zA-Z]+$"))
                {
                  
                    while (String.IsNullOrWhiteSpace(name) || name.Length < 3 || !Regex.IsMatch(name, @"^[a-zA-Z]+$"))
                    {
                        Write("SuperBot: Incorrect! The conditions of the name should be: \n\t1)Name can't be empty \n\t2)Name should be more than two characters long \n\t3)Name should only be letters and no numbers ");
                        WriteLine();
                        WriteLine();
                        Write("\tPlease Re-enter your name >>");
                        name = ReadLine();
                        WriteLine();
                    }
                }
                

                    break;

            }
        }
    }
}
