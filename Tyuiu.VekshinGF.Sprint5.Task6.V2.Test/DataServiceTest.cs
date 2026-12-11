using Tyuiu.VekshinGF.Sprint5.Task6.V2.Lib;

namespace Tyuiu.VekshinGF.Sprint5.Task6.V2.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            // Создаём временный файл с уникальным именем в системной папке Temp (без ручных слэшей)
            string path = Path.GetTempFileName();

            // Записываем в файл тестовую строку (русских букв: П, р, и, в, е, т, ё — всего 7)
            File.WriteAllText(path, "Привет123 Hello! ё");

            // Создаём объект сервиса и вызываем тестируемый метод
            DataService ds = new DataService();
            int res = ds.LoadFromDataFile(path);

            // Ожидаемое количество русских букв
            int wait = 7;

            // Удаляем временный файл после завершения проверки
            File.Delete(path);

            // Сравниваем ожидаемый результат с фактическим
            Assert.AreEqual(wait, res);
        }
    }
}
