using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RogovichID.Sprint5.Task1.V24.Lib;

namespace Tyuiu.RogovichID.Sprint5.Task1.V24.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidResult()
        {
            DataService service = new DataService();

            string result = service.SaveToFileTextData(-5, 5);

            Assert.IsNotNull(result);
            Assert.IsTrue(result.Length > 0);
        }

        [TestMethod]
        public void CheckFileExists()
        {
            DataService service = new DataService();

            service.SaveToFileTextData(-5, 5);

            string path = System.IO.Path.Combine(
                System.IO.Path.GetTempPath(),
                "OutPutFileTask1.txt"
            );

            Assert.IsTrue(System.IO.File.Exists(path));
        }
    }
}