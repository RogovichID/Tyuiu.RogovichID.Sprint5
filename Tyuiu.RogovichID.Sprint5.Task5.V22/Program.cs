using System;
using System.IO;
using Tyuiu.RogovichID.Sprint5.Task5.V22.Lib;

namespace Tyuiu.RogovichID.Sprint5.Task5.V22
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Рогович И.Д. | ИБКС6-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Чтение набора данных из текстового файла                          *");
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #22                                                             *");
            Console.WriteLine("* Выполнил: Рогович И.Д. | ИБКС6-26-1                                    *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл с набором целых чисел.                                        *");
            Console.WriteLine("* Найти минимальное число, которое делится на 4.                         *");
            Console.WriteLine("* Результат вывести на консоль.                                          *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                       *");
            Console.WriteLine("***************************************************************************");

            string path = Path.Combine(
                @"C:\DataSprint5",
                "InPutDataFileTask5V22.txt"
            );

            Console.WriteLine("Путь к файлу: " + path);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            double result = ds.LoadFromDataFile(path);

            Console.WriteLine("Минимальное число, делящееся на 4 = " + result);

            Console.WriteLine("***************************************************************************");

            Console.ReadKey();
        }
    }
}