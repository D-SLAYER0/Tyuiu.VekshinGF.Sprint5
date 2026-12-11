using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.VekshinGF.Sprint5.Task3.V26.Lib
{
    public class DataService : ISprint5Task3V26
    {
        public string SaveToFileTextData(int x)
        {
            // Вычисление F(x) = 0.7x³ + 1.52x²
            double result = 0.7 * Math.Pow(x, 3) + 1.52 * Math.Pow(x, 2);

            // Округление до 3 знаков после запятой
            result = Math.Round(result, 3);

            // Формируем путь через Path.Combine + Path.GetTempPath
            string directory = Path.GetTempPath();
            string fileName = "OutPutFileTask3.bin";
            string filePath = Path.Combine(directory, fileName);

            // Запись в бинарный файл через BinaryWriter
            using (BinaryWriter writer = new BinaryWriter(File.Open(filePath, FileMode.Create)))
            {
                writer.Write(result);
            }

            // Возвращаем строку для вывода на консоль
            return result.ToString();
        }
    }
}
