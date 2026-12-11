using Tyuiu.VekshinGF.Sprint5.Task4.V8.Lib;
namespace Tyuiu.VekshinGF.Sprint5.Task4.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            // Создаём временный файл в системной папке Temp
            string path = Path.GetTempFileName();
            File.WriteAllText(path, "2");

            DataService ds = new DataService();
            double res = ds.LoadFromDataFile(path);

            // Для x = 2: (2^2 / sin(2)) + 3 = (4 / 0.909297...) + 3 = 4.399 + 3 = 7.399
            double wait = 7.399;

            // Удаляем временный файл после теста
            File.Delete(path);

            Assert.AreEqual(wait, res);
        }
    }
}
