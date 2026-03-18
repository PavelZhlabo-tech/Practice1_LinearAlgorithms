using System;

namespace Practice8_z3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // x = 1.3 — число с плавающей точкой
            double x = 1.3;

            // Проверка области определения sqrt(1 - x^2)
            if (1 - x * x < 0)
            {
                Console.WriteLine("Ошибка: выражение sqrt(1 - x^2) не определено.");
                return;
            }

            // Проверка области определения ln(7x)
            if (7 * x <= 0)
            {
                Console.WriteLine("Ошибка: ln(7x) не определён.");
                return;
            }

            // Вычисление функции
            double y = 2 * Math.Atan(Math.Sqrt(1 - x * x)) + Math.Log(7 * x) / (1 + Math.Exp(x));

            Console.WriteLine($"Результат: y значения функции = {y}");
        }
    }
}

