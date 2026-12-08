using Tyuiu.RogovichID.Sprint5.Task0.V26.Lib;
using System.IO;

namespace Tyuiu.RogovichID.Sprint5.Task0.V26.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            DataService ds = new DataService();

            int x = 2;

            string res = ds.SaveToFileTextData(x);

            string wait = "11.680";

            string result = File.ReadAllText(res);

            Assert.AreEqual(wait, result);
        }
    }
}