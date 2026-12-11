using Tyuiu.VekshinGF.Sprint5.Task0.V27.Lib;
namespace Tyuiu.VekshinGF.Sprint5.Task0.V27.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            int x = 3;

            string result = ds.SaveToFileTextData(x);
            string filePath = Path.Combine(Path.GetTempPath(), "OutPutFileTask0.txt");

            Assert.IsTrue(File.Exists(filePath));

            string content = File.ReadAllText(filePath);
            Assert.AreEqual("1024.000", content);
        }
    }
}
