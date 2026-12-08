using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace testing_project_for_programming_number_idk_1
{
    internal class Program
    {
        static void Main(string[] args)

        {
            decimal FirstNumber;
            decimal SecondNumber;
            while (true)
            {
                Console.Clear();
                string Continue = "please press anything for continue";
                Console.WriteLine("what is ur number input?");
                Console.WriteLine("please type ur First Number");
                while (!decimal.TryParse(Console.ReadLine(), out FirstNumber))
                {
                    Console.WriteLine("Please enter a number, not text!");
                }

                Console.WriteLine("please type ur Second Number");
                while (!decimal.TryParse(Console.ReadLine(), out SecondNumber))
                {
                    Console.WriteLine("Please enter a number, not text!");
                }
                Console.WriteLine("what you wanna do with it, type the operation code for operatig operation, S for sum, M for minus, Mul for Multiply, D for Deviding");
                string OperationInput = Console.ReadLine();
                if (OperationInput == "S")
                {
                    Console.WriteLine(FirstNumber + SecondNumber);
                    Console.WriteLine(Continue);
                    Console.ReadLine();
                }
                else if (OperationInput == "M")
                {
                    Console.WriteLine(FirstNumber - SecondNumber);
                    Console.WriteLine(Continue);
                    Console.ReadLine();

                }
                else if (OperationInput == "Mul")
                {
                    Console.WriteLine(FirstNumber * SecondNumber);
                    Console.WriteLine(Continue);
                    Console.ReadLine();

                }
                else if (OperationInput == "D")
                {
                    Console.WriteLine(FirstNumber / SecondNumber);
                    Console.WriteLine(Continue);
                    Console.ReadLine();

                }
                    
                        
            }
                
        }
    }
 }
