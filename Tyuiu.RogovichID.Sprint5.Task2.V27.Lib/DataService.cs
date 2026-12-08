using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.RogovichID.Sprint5.Task2.V27.Lib
{
    public class DataService: ISprint5Task2V27
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] % 2 != 0)
                    {
                        matrix[i, j] = 0;
                    }
                }
            }

            string path = Path.Combine(
                Path.GetTempPath(),
                "OutPutFileTask2.csv"
            );

            using (StreamWriter writer = new StreamWriter(path))
            {
                for (int i = 0; i < rows; i++)
                {
                    string[] row = new string[cols];

                    for (int j = 0; j < cols; j++)
                    {
                        row[j] = matrix[i, j].ToString();
                    }

                    writer.WriteLine(string.Join(";", row));
                }
            }

            return path;
        }
    }
}