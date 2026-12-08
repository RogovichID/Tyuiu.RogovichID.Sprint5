using tyuiu.cources.programming.interfaces.Sprint5;
using System;
using System.IO;

namespace Tyuiu.RogovichID.Sprint5.Task6.V13.Lib
{
    public class DataService : ISprint5Task6V13
    {
        public int LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);

            int count = 0;

            for (int i = 0; i < text.Length - 1; i++)
            {
                char first = char.ToLower(text[i]);
                char second = char.ToLower(text[i + 1]);

                bool firstC = first == 'c' || first == '\u0441';
                bool secondC = second == 'c' || second == '\u0441';

                if (firstC && secondC)
                {
                    count++;
                }
            }

            return count;
        }
    }
}