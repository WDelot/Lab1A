using System;

namespace Lab1_Functions_Closures
{
    // Виконав: Дубров Денис, студент групи ІПЗ-41/1
    // Варіант: 7
    internal class Program
    {
        static double Factorial(int n)
        {
            double result = 1.0;
            for (int i = 2; i <= n; i++)
                result *= i;
            return result;
        }

        // Зовнішня функція, що створює замикання (closure)
        static Action Outer(double x, double y, double z)
        {
            // Анонімна функція (лямбда-вираз) для обчислення b[x, y, z]
            Func<double, double, double, double> b = (double curX, double curY, double curZ) =>
            {
                return 1.0
                    - (curX + curY) / Math.Pow(Math.Abs(curX), 0.34)
                    + Math.Pow(curY, 2) / Factorial(3)
                    + Math.Pow(curX, 3) / Factorial(5)
                    + Math.Exp(curX - curY) / (curZ + curY);
            };

            // Вкладена функція (замикання), яка запам'ятовує x, y, z та функцію b
            return () =>
            {
                double bVal = b(x, y, z);
                double part1 = y - Math.Sqrt(Math.Abs(x * x - bVal));
                double part2 = (y - x * x) / (z + 4.0 * y * y);
                double inside = part1 * part2;

                // Для уникнення NaN при логарифмі/дробовому степені від від'ємних значень:
                // |inside|^(2/3) гарантовано невід'ємне, а для ln перевіряємо знак
                string aStr;
                if (inside > 0)
                {
                    double a = Math.Log(Math.Pow(inside, 2.0 / 3.0));
                    aStr = $"{a:F6}";
                }
                else
                {
                    double aAbs = Math.Log(Math.Pow(Math.Abs(inside), 2.0 / 3.0));
                    aStr = $"NaN (ln не визначено для <= 0; для модуля: {aAbs:F6})";
                }

                Console.WriteLine($"x = {x,6:F2} | y = {y,5:F2} | z = {z,6:F4} | b = {bVal,12:F4} | a = {aStr}");
                x += 1.0; // зміна захопленої змінної x (крок Δx = 1)
            };
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Лабораторна робота №1 (Варіант 7) — Дубров Денис, група ІПЗ-41/1");
            Console.WriteLine("Одновимірне табулювання функції з використанням замикання та анонімної функції\n");

            const int variant = 7;
            double xStart = 1.23 * variant; // 8.61
            double y = 4.6 * variant;       // 32.2
            double z = 36.6 / variant;      // ~5.2286
            double dx = 1.0;
            int steps = 10;                 // Xk = Xп + 10

            Console.WriteLine($"Вхідні дані: варіант = {variant}, Xп = {xStart:F2}, Xк = {xStart + 10:F2}, Y = {y:F2}, Z = {z:F4}, Δx = {dx}");
            Console.WriteLine(new string('-', 95));

            Action ft = Outer(xStart, y, z);
            for (int i = 0; i <= steps; i++)
            {
                ft();
            }
        }
    }
}
