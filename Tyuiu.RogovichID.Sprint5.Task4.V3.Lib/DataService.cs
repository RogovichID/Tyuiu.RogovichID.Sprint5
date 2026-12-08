using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;

namespace Tyuiu.RogovichID.Sprint5.Task4.V3.Lib
{
    public class DataService: ISprint5Task4V3
    {
        public double LoadFromDataFile(string path)
        {
            string str = File.ReadAllText(path);

            double x = Convert.ToDouble(str.Replace(',', '.'),
                System.Globalization.CultureInfo.InvariantCulture);

            double y = (Math.Sin(x) + 4) / x - 1.25 * x;

            return Math.Round(y, 3);
        }
    }
}
