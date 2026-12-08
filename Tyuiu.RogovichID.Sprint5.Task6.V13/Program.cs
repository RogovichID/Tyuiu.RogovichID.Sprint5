using System;
using System.IO;
using Tyuiu.RogovichID.Sprint5.Task6.V13.Lib;

namespace Tyuiu.RogovichID.Sprint5.Task6.V13
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Рогович И.Д. | ИБКС6-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Обработка текстовых файлов                                       *");
            Console.WriteLine("* Задание #6                                                              *");
            Console.WriteLine("* Вариант #13                                                             *");
            Console.WriteLine("* Выполнил: Рогович И.Д. | ИБКС6-26-1                                    *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан текстовый файл с набором символов.                                 *");
            Console.WriteLine("* Найти количество удвоенных букв cc в заданной строке.                  *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                       *");
            Console.WriteLine("***************************************************************************");

            string path = Path.Combine(
                @"C:\DataSprint5",
                "InPutDataFileTask6V13.txt"
            );

            Console.WriteLine("Путь к файлу: " + path);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            int result = ds.LoadFromDataFile(path);

            Console.WriteLine("Количество удвоенных букв cc = " + result);

            Console.WriteLine("***************************************************************************");

            Console.ReadKey();
        }
    }
}