using System;
using System.IO;
using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.RogovichID.Sprint5.Task1.V24.Lib
{
    public class DataService : ISprint5Task1V24
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                "OutPutFileTask1.txt"
            );

            using (StreamWriter writer = new StreamWriter(path))
            {
                for (int x = startValue; x <= stopValue; x++)
                {
                    double result;

                    if (4 * x - 0.5 == 0)
                    {
                        result = 0;
                    }
                    else
                    {
                        result = (3 * Math.Cos(x) / (4 * x - 0.5))
                                 + Math.Sin(x)
                                 - 5 * Math.Pow(x, 2)
                                 - 2;
                    }

                    result = Math.Round(result, 2);

                    writer.WriteLine(
                        x.ToString() + "\t" +
                        result.ToString("F2", CultureInfo.InvariantCulture)
                    );
                }
            }

            return path;
        }
    }
}