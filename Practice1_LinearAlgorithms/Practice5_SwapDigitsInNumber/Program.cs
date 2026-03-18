using System;
namespace Practice5_SwapDigitsInNumber
{
    internal class Program
    {
        //11. Дано четырехзначное число.Найти число, образуемое при
        //перестановке первой и второй, третьей и четвертой цифр заданного числа.

            static void Main(string[] args)
            {
                Console.Write("Введите четырёхзначное число: ");
                int inputNumber = int.Parse(Console.ReadLine()!);

                if (inputNumber < 1000 || inputNumber > 9999)
                {
                    Console.WriteLine("Вы ввели недопустимое число! Число должно быть четырёхзначным.");
                    return;
                }

                int digit1 = inputNumber / 1000;            // первая цифра тысячи
                int digit2 = (inputNumber / 100) % 10;      // вторая сотни
                int digit3 = (inputNumber / 10) % 10;       // третья десятки 
                int digit4 = inputNumber % 10;              // четвёртая единицы

                int result = digit2 * 1000 + digit1 * 100 + digit4 * 10 + digit3;

                Console.WriteLine($"Исходное число: {inputNumber}");
                Console.WriteLine($"После перестановки первой и второй, третьей и четвертой цифр данного числа: {result}");
            }  
    }
}
