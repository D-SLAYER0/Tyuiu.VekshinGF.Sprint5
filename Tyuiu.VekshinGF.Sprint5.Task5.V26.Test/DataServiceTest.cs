using Tyuiu.VekshinGF.Sprint5.Task5.V26.Lib;
namespace Tyuiu.VekshinGF.Sprint5.Task5.V26.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            // Создаём временный файл с уникальным именем в системной папке Temp
            string path = Path.GetTempFileName();

            // Записываем в файл тестовый набор чисел:
            // целые числа (5 и -2) должны игнорироваться, а вещественные (3.5 и -1.25) учитываться
            File.WriteAllText(path, "5 3.5 -2 -1.25");

            // Создаём экземпляр сервиса и вызываем метод чтения и расчёта
            DataService ds = new DataService();
            double res = ds.LoadFromDataFile(path);

            // Ожидаемый результат: сумма положительных (3.5) минус сумма отрицательных (-1.25) = 4.75
            double wait = 4.75;

            // Удаляем временный файл после завершения проверки
            File.Delete(path);

            // Сравниваем ожидаемое значение с полученным
            Assert.AreEqual(wait, res);
        }
    }
}
