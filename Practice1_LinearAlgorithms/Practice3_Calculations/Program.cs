using System;

namespace Practice3_Calculations
{
    internal class Program
    {
    //Задание 3
    //Напишите программу расчета по двум формулам.Предварительно
    //подготовьте тестовые примеры (результат вычисления по первой формуле
    //должен в большинстве вариантов совпадать со второй).
        static void Main(string[] args)
        {
            Console.WriteLine("Расчёт значений z1 и z2 по формулам");

            Console.Write("Введите значение переменной m: ");
            double m = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введите значение переменной n: ");
            double n = Double.Parse(Console.ReadLine());

            // Считаем числитель для формулы с z1
            double z1Numerator = (m - 1) * Math.Sqrt(m) - (n - 1) * Math.Sqrt(n);

            // Рассчитываем знаменатель для формулы с z1
            double z1Denominator = Math.Sqrt(Math.Pow(m, 3) * n) + n * m + Math.Pow(m, 2) - m;

            double z1 = z1Numerator / z1Denominator;

            // Формула z2
            double z2 = (Math.Sqrt(m) - Math.Sqrt(n)) / m;

            Console.WriteLine("\nРезультаты вычислений:");
            Console.WriteLine($"z1 = {z1:F5}");
            Console.WriteLine($"z2 = {z2:F5}");
        }
    }
}

