using System;

namespace Practice1_LinearAlgorithms
{
    internal class Program
    {
        //11. вычисления площади поверхности цилиндра.
        //Вычисление площади поверхности цилиндра.
        //Введите исходные данные:
        //Радиус основания (см)  5.5
        //Высота цилиндра(см)  7
        //Площадь поверхности цилиндра: 431.97 кв.см.
        static void Main(string[] args)
        {
            Console.WriteLine("Программа для вычисления площади поверхности цилиндра");

            // Ввод данных
            Console.Write("Введите радиус основания (см) цилиндра: ");
            double radius = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введите высоту (см) цилиндра: ");
            double height = double.Parse(Console.ReadLine());

            // Формула площади поверхности цилиндра:
            // S = 2 * π * r * (r + h)
            double surfaceArea = 2 * Math.PI * radius * (radius + height);

            // Вывод результата с точностью 2 знака
            Console.WriteLine($"Площадь поверхности цилиндра: {surfaceArea:F2} кв.см.");

        }
    }
}
