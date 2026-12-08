using tyuiu.cources.programming.interfaces.Sprint5;
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace Tyuiu.RogovichID.Sprint5.Task5.V22.Lib
{
    public class DataService: ISprint5Task5V22
    {
        public double LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);

            MatchCollection matches = Regex.Matches(text, @"-?\d+");

            int[] numbers = matches
                .Cast<Match>()
                .Select(x => int.Parse(x.Value))
                .ToArray();

            int result = numbers
                .Where(x => x % 4 == 0)
                .Min();

            return Math.Round(result, 3);
        }
    }
}
