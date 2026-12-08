using Tyuiu.RogovichID.Sprint5.Task0.V26.Lib;

namespace Tyuiu.RogovichID.Sprint5.Task0.V26
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Рогович И.Д. | ИБКС6-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Класс File. Запись данных в текстовый файл                        *");
            Console.WriteLine("* Задание #0                                                              *");
            Console.WriteLine("* Вариант #26                                                             *");
            Console.WriteLine("* Выполнил: Рогович И.Д. | ИБКС6-26-1                                    *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дано выражение F(x) = 0.7x^3 + 1.52x^2.                                *");
            Console.WriteLine("* Вычислить значение при x = 2.                                          *");
            Console.WriteLine("* Сохранить результат в файл OutPutFileTask0.txt.                        *");
            Console.WriteLine("* Округлить до трех знаков после запятой.                                *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                       *");
            Console.WriteLine("***************************************************************************");

            int x = 2;

            Console.WriteLine("x = " + x);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string res = ds.SaveToFileTextData(x);

            Console.WriteLine("Результат записан в файл.");
            Console.WriteLine("Путь к файлу: " + res);
            Console.WriteLine("Значение F(x) = " + System.IO.File.ReadAllText(res));

            Console.ReadKey();
        }
    }
}