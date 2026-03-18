using System;


namespace Practice2_DigitTasks
{
    internal class Program
    {
        //11. Дано трёхзначное число.Найти произведение его первой и последней цифр.
        static void Main(string[] args)
        {
            Console.WriteLine("Вычисление произведения первой и последней цифр трёхзначного числа");

            Console.Write("Введите трёхзначное число: ");
            int number = Convert.ToInt32(Console.ReadLine());

            // Вычисляем первую цифру (сотни)
            int firstDigit = number / 100;

            // Вычисляем последнюю цифру (единицы)
            int endDigit = number % 10;

            // Рассчитывем произведение
            int product = firstDigit * endDigit;

            Console.WriteLine($"Произведение: {product}");
            
        }
    }
}
