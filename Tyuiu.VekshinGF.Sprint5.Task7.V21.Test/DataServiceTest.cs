using Tyuiu.VekshinGF.Sprint5.Task7.V21.Lib;
namespace Tyuiu.VekshinGF.Sprint5.Task7.V21.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            // Создаем временный файл (без ручного прописывания путей)
            string path = Path.GetTempFileName();

            // Записываем тестовую строку со знаками препинания
            // (запятая, восклицательный знак, вопросительный знак)
            File.WriteAllText(path, "Привет, мир! Как дела?");

            DataService ds = new DataService();

            // Вызываем метод, который должен удалить пунктуацию и вернуть путь к новому файлу
            string resPath = ds.LoadDataAndSave(path);

            // Читаем то, что метод сохранил в выходной файл
            string actualText = File.ReadAllText(resPath);

            // Ожидаемый результат: строка без знаков препинания
            string wait = "Привет мир Как дела";

            // Удаляем временные файлы, чтобы не засорять систему
            File.Delete(path);
            File.Delete(resPath);

            // Проверяем, совпадает ли полученный текст с ожидаемым
            Assert.AreEqual(wait, actualText);
        }
    }
}
