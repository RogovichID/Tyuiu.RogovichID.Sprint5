using System;
using System.Globalization;
using Tyuiu.RogovichID.Sprint5.Task1.V24.Lib;

namespace Tyuiu.RogovichID.Sprint5.Task1.V24
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Рогович И.Д. | ИБКС6-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Класс File. Запись набора данных в текстовый файл                 *");
            Console.WriteLine("* Задание #1                                                              *");
            Console.WriteLine("* Вариант #24                                                             *");
            Console.WriteLine("* Выполнил: Рогович И.Д. | ИБКС6-26-1                                    *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Протабулировать функцию на диапазоне [-5; 5] с шагом 1.                 *");
            Console.WriteLine("* При делении на ноль вернуть значение 0. Записать результат в файл.     *");
            Console.WriteLine("* Округлить значения до двух знаков после запятой.                       *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int startValue = -5;
            int stopValue = 5;

            Console.WriteLine("Начало диапазона: " + startValue);
            Console.WriteLine("Конец диапазона: " + stopValue);
            Console.WriteLine("Шаг: 1");

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string path = ds.SaveToFileTextData(startValue, stopValue);

            string[] lines = System.IO.File.ReadAllLines(path);

            for (int i = 0; i < lines.Length; i++)
            {
                Console.WriteLine("F(" + (startValue + i) + ") = " + lines[i]);
            }

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("Файл сохранен: " + path);

            Console.ReadKey();
        }
    }
}
