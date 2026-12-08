using Tyuiu.RogovichID.Sprint5.Task3.V2.Lib;
using System;
using System.IO;

namespace Tyuiu.RogovichID.Sprint5.Task3.V2
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Рогович И.Д. | ИБКС6-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Потоковый метод записи данных в бинарный файл                     *");
            Console.WriteLine("* Задание #3                                                              *");
            Console.WriteLine("* Вариант #2                                                              *");
            Console.WriteLine("* Выполнил: Рогович И.Д. | ИБКС6-26-1                                    *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дано выражение y = e^x / x.                                            *");
            Console.WriteLine("* Вычислить его значение при x = 3.                                      *");
            Console.WriteLine("* Результат сохранить в бинарный файл OutPutFileTask3.bin.              *");
            Console.WriteLine("* Вывести результат на консоль.                                         *");
            Console.WriteLine("* Округлить до трех знаков после запятой.                                *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                       *");
            Console.WriteLine("***************************************************************************");

            int x = 3;

            Console.WriteLine("x = " + x);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string res = ds.SaveToFileTextData(x);

            double result;

            using (BinaryReader reader = new BinaryReader(File.OpenRead(res)))
            {
                result = reader.ReadDouble();
            }

            Console.WriteLine("Результат записан в бинарный файл.");
            Console.WriteLine("Путь к файлу: " + res);
            Console.WriteLine("Значение y = " + result.ToString("F3"));

            Console.ReadKey();
        }
    }
}