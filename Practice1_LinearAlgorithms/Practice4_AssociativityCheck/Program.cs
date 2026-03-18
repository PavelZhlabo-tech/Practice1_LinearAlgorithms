using System;

namespace Practice4_AssociativityCheck
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите значение переменной a: ");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введите значение переменной b: ");
            double b = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введите значение переменной c: ");
            double c = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine($"Значение выражения: ({a:F4}+({b:F4}+{c:F4})) = ({a:F4}+{c:F4}+{b:F4})");

        }
    }
}

