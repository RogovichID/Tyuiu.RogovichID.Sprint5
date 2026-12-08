using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace Tyuiu.RogovichID.Sprint5.Task1.V24.Lib
{
    public class DataService
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            StringBuilder result = new StringBuilder();

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 4 * x - 0.5;
                double y;

                if (Math.Abs(denominator) < 0.000001)
                {
                    y = 0;
                }
                else
                {
                    y = (3 * Math.Cos(x) / denominator)
                        + Math.Sin(x) - 5 * Math.Pow(x, 2) - 2;
                }

                y = Math.Round(y, 2);

                result.AppendLine(
                    x.ToString() + "\t" +
                    y.ToString("F2", CultureInfo.GetCultureInfo("ru-RU"))
                );
            }

            string path = Path.Combine(
                Path.GetTempPath(),
                "OutPutFileTask1.txt"
            );

            File.WriteAllText(path, result.ToString());

            return result.ToString();
        }
    }
}