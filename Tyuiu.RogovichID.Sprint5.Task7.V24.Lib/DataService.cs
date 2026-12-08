using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
using System.Text.RegularExpressions;

namespace Tyuiu.RogovichID.Sprint5.Task7.V24.Lib
{
    public class DataService : ISprint5Task7V24
    {
        public string LoadDataAndSave(string path)
        {
            string text = File.ReadAllText(path);

            text = Regex.Replace(text, @"[А-Яа-яЁё]+", "слово");
            string directory = Path.GetDirectoryName(path) ?? Path.GetTempPath();

            string resultPath = Path.Combine(
                directory,
                "OutPutDataFileTask7V24.txt"
            );

            File.WriteAllText(resultPath, text);

            return resultPath;
        }
    }
}
