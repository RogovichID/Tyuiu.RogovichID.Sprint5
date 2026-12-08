using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
using System.Globalization;

namespace Tyuiu.RogovichID.Sprint5.Task0.V26.Lib
{
    public class DataService : ISprint5Task0V26
    {
        public string SaveToFileTextData(int x)
        {
            double res = 0.7 * Math.Pow(x, 3) + 1.52 * Math.Pow(x, 2);

            res = Math.Round(res, 3);

            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask0.txt");

            File.WriteAllText(path, res.ToString(CultureInfo.GetCultureInfo("ru-RU")));

            return path;
        }
    }
}