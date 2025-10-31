using PerfectSquareLib;
using System;


namespace PerfectSquareApp
{
    public static class SquareUtils
    {
        // Возвращает true, если n — полный квадрат (n >= 0)
        public static bool IsPerfectSquare(long n)
        {
            if (n < 0) return false; // отрицательные числа не являются полными квадратами
            // Используем Math.Sqrt с приведением к long для проверки
            long root = (long)Math.Floor(Math.Sqrt(n));
            return root * root == n;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите натуральное число n: ");
            string input = Console.ReadLine();
            if (!long.TryParse(input, out long n) || n < 1)
            {
                Console.WriteLine("Ошибка: введите натуральное число (целое, >=1).");
                return;
            }

            bool isSquare = SquareUtils.IsPerfectSquare(n);
            if (isSquare)
                Console.WriteLine($"{n} является полным квадратом.");
            else
                Console.WriteLine($"{n} НЕ является полным квадратом.");
        }
    }
}
