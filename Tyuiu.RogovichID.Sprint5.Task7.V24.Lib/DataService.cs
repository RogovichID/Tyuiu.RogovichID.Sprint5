using tyuiu.cources.programming.interfaces.Sprint5;
using System;
using System.IO;
using System.Text.RegularExpressions;

namespace Tyuiu.RogovichID.Sprint5.Task7.V24
{
    public class DataService : ISprint5Task7V24
    {
        public string LoadDataAndSave(string path)
        {
            string text = File.ReadAllText(path);

            text = Regex.Replace(text, @"\b[А-Яа-яЁё]+\b", "слово");

            string outPath = Path.Combine(
                Path.GetTempPath(),
                "OutPutDataFileTask7V24.txt"
            );

            File.WriteAllText(outPath, text);

            return outPath;
        }
    }
}
