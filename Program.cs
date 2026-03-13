using System;
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите целое число n:");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите делитель d:");
            int d = int.Parse(Console.ReadLine());

            if (n % d == 0)
            {
                Console.WriteLine($"{n} делится на {d} без остатка.");
            }
            else
            {
                Console.WriteLine($"{n} не делится на {d} без остатка.");
            }

            Console.ReadKey();
        }
    }
