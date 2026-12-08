using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RogovichID.Sprint5.Task7.V24.Lib;
using System.IO;

namespace Tyuiu.RogovichID.Sprint5.Task7.V24.Test
{
    [TestClass]
    public class DataServiceTest
    {
        private readonly ISprint5Task7V24 ds = new DataService();

        [TestMethod]
        public void ValidLoadDataAndSave()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                "InputTest.txt"
            );

            File.WriteAllText(path, "Привет мир Hello 123");

            string result = ds.LoadDataAndSave(path);

            Assert.AreEqual(
                "слово слово Hello 123",
                File.ReadAllText(result)
            );

            File.Delete(path);
            File.Delete(result);
        }
    }
}