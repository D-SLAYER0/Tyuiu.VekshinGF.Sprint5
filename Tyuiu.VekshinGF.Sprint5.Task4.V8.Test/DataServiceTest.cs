using Tyuiu.VekshinGF.Sprint5.Task4.V8.Lib;
namespace Tyuiu.VekshinGF.Sprint5.Task4.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = Path.GetTempFileName();
            File.WriteAllText(path, "2");

            DataService ds = new DataService();
            double res = ds.LoadFromDataFile(path);

            double wait = 7.399;

            File.Delete(path);
            Assert.AreEqual(wait, res);
        }
    }
}
