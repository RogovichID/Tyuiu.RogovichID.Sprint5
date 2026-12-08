using tyuiu.cources.programming.interfaces.Sprint5;
using System;
using System.IO;

namespace Tyuiu.RogovichID.Sprint5.Task5.V22.Lib
{
    public class DataService : ISprint5Task5V22
    {
        public double LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);

            string[] values = text.Split(
                new char[] { ' ', '\n', '\r', '\t', ',', ';' },
                StringSplitOptions.RemoveEmptyEntries
            );

            int min = int.MaxValue;
            bool found = false;

            foreach (string value in values)
            {
                int number;

                if (int.TryParse(value, out number))
                {
                    if (number % 4 == 0 && number < min)
                    {
                        min = number;
                        found = true;
                    }
                }
            }

            if (!found)
            {
                throw new InvalidOperationException(
                    "В файле нет чисел, которые делятся на 4."
                );
            }

            return Math.Round((double)min, 3);
        }
    }
}
