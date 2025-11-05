using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace пр12._1
{
  
    
        class Calculator
        {
            public double a;
            public double b;
            public static double Add(double a, double b) { return a + b; }

            public static double Subtract(double a, double b) { return a - b; }

            public static double Multiply(double a, double b) { return a * b; }

            public static double Device(double a, double b)
            {
                if (b == 0)
                {
                    Console.WriteLine("Деление на ноль невозможно!");
                    return 0;
                }
                else
                {
                    return a / b;
                }
            }
        }

        internal class Program
        {
            static void Main(string[] args)
            {
                double a = 7;
                double b = 52;
                Console.WriteLine($"{a}+{b}={Calculator.Add(a, b)}");
                Console.WriteLine($"{a}-{b}={Calculator.Subtract(a, b)}");
                Console.WriteLine($"{a}*{b}={Calculator.Multiply(a, b)}");
                Console.WriteLine($"{a}/{b}={Calculator.Device(a, b)}");
                Console.ReadLine();
            }
        }

    }

    

