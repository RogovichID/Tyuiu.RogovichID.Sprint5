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
            Console.WriteLine("* Дана функция F(x) = 3cos(x)/(4x-0.5) + sin(x) - 5x^2 - 2.              *");
            Console.WriteLine("* Выполнить табулирование на диапазоне [-5; 5] с шагом 1.                *");
            Console.WriteLine("* При делении на ноль вернуть значение 0.                                *");
            Console.WriteLine("* Результат сохранить в OutPutFileTask1.txt.                             *");
            Console.WriteLine("* Округлить до двух знаков после запятой.                                *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                       *");
            Console.WriteLine("***************************************************************************");

            int startValue = -5;
            int stopValue = 5;

            Console.WriteLine("Начало диапазона = " + startValue);
            Console.WriteLine("Конец диапазона = " + stopValue);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string res = ds.SaveToFileTextData(startValue, stopValue);

            Console.WriteLine("Результат записан в файл.");
            Console.WriteLine("Путь к файлу: " + res);
            Console.WriteLine();
            Console.WriteLine("Таблица значений функции:");
            Console.WriteLine(File.ReadAllText(res));

            Console.ReadKey();
        }
    }
}