using System;

namespace Practice6_FunctionTask
{

    internal class Program
    {
        // Задание 6. Вычислить значение функции для заданного значения аргумента
        static void Main(string[] args)
        {
            Console.Write("Введите значение x: ");
            double x = Convert.ToDouble(Console.ReadLine());

            // Проверяем область определения sqrt(1 - x^2)
            if (1 - x * x < 0)
            {
                Console.WriteLine("Ошибка: выражение sqrt(1 - x^2) не определено при данном x.");
                return;
            }

            // Проверяем область определения ln(7x)
            if (7 * x <= 0)
            {
                Console.WriteLine("Ошибка: ln(7x) не определён (аргумент ≤ 0).");
                return;
            }

            // Вычисление значения функции
            double y = 2 * Math.Atan(Math.Sqrt(1 - x * x)) + Math.Log(7 * x) / (1 + Math.Exp(x));

            Console.WriteLine($"\nЗначение функции y = {y}");
        }
    }
}
