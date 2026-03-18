using System;

namespace Practice7_TriangleHeight
{
    internal class Program
    {
        // Задание 7. Вычислить высоту треугольника, опущенную на сторону a
        static void Main(string[] args)
        {

            Console.Write("Введите сторону a треугольника: ");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введите сторону b треугольника: ");
            double b = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введите сторону c треугольника: ");
            double c = Convert.ToDouble(Console.ReadLine());

            // Проверка существования треугольника
            if (a + b <= c || a + c <= b || b + c <= a)
            {
                Console.WriteLine("Ошибка: треугольник с такими сторонами не существует.");
                return;
            }

            // Вычисляем полупериметр данного треугольника 
            double p = (a + b + c) / 2;

            // Вычисляем площадь треугольника по формуле Герона
            double S = Math.Sqrt(p * (p - a) * (p - b) * (p - c));

            // Вычисляем высоту опущенную на сторону треугольника
            double hA = (2 * S) / a;

            Console.WriteLine($"\nВысота, опущенная на сторону a: h = {hA:F4}");
        }
    }
}

