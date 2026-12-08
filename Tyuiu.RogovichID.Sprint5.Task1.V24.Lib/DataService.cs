
using System;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;


namespace Tyuiu.RogovichID.Sprint5.Task1.V24.Lib
{
    public class DataService : ISprint5Task1V24
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask1.txt");

            using (StreamWriter writer = new StreamWriter(path))
            {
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

                    writer.WriteLine(
                        x.ToString() + "; " +
                        result.ToString("F2", CultureInfo.InvariantCulture)
                    );
                }
            }

            return path;
        }
    }
}
