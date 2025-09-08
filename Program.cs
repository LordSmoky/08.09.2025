using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ConsoleApplication1
{
    class Program
    {
        static void Operations (double first, double second, string opperender)
        {
            switch (opperender)
            {
                case "A":
                    Console.WriteLine("Результат:");
                    Console.WriteLine(first + second);
                    break;
                case "S":
                    Console.WriteLine("Результат:");
                    Console.WriteLine(first - second);
                    break;
                case "M":
                    Console.WriteLine("Результат:");
                    Console.WriteLine(first * second);
                    break;
                case "D":
                    Console.WriteLine("Результат:");
                    Console.WriteLine(first / second);
                    break;
            }

        }

        static void Main(string[] args)
        {
            do
            {
                Console.WriteLine("Введите опреацию: А - сложение, S - разность, M - умножение, D - деление");
                string operrender = Console.ReadLine();
                Console.WriteLine("Введите первое число");
                double first_number = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Введите второе число");
                double second_number = Convert.ToDouble(Console.ReadLine());

                Operations(first_number, second_number, operrender);
                Console.WriteLine("Введите exit для выхода");
            }
            while (Console.ReadLine() != "exit");
            
        }

       
    }
}
