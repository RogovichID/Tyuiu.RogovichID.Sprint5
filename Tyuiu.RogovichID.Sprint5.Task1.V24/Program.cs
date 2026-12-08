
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
            Console.WriteLine("* Дана функция F(x). Протабулировать ее на диапазоне [-5; 5] с шагом 1.   *");
            Console.WriteLine("* При делении на ноль вернуть значение 0. Записать результат в файл.     *");
            Console.WriteLine("* Значения округлить до двух знаков после запятой.                       *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int startValue = -5;
            int stopValue = 5;

            Console.WriteLine("Начало диапазона: " + startValue);
            Console.WriteLine("Конец диапазона: " + stopValue);
            Console.WriteLine("Шаг: 1");
            Console.WriteLine("F(x) = 3*cos(x)/(4*x-0.5) + sin(x) - 5*x - 2");

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("|    X    |    F(X)    |");
            Console.WriteLine("-------------------------");

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 4 * x - 0.5;
                double result;

                if (denominator == 0)
                {
                    result = 0;
                }
                else
                {
                    result = (3 * Math.Cos(x) / denominator)
                             + Math.Sin(x) - 5 * x - 2;
                }

                Console.WriteLine("| {0,5}   | {1,9} |",
                    x,
                    result.ToString("F2", CultureInfo.InvariantCulture));
            }

            string path = ds.SaveToFileTextData(startValue, stopValue);

            Console.WriteLine("-------------------------");
            Console.WriteLine("Данные успешно записаны в файл:");
            Console.WriteLine(path);

            Console.ReadKey();
        }
    }
}
