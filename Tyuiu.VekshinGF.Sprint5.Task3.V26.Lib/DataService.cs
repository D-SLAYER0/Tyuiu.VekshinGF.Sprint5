using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.VekshinGF.Sprint5.Task3.V26.Lib
{
    public class DataService : ISprint5Task3V26
    {
        public string SaveToFileTextData(int x)
        {
            // F(x) = 0.7x³ + 1.52x²
            double result = 0.7 * Math.Pow(x, 3) + 1.52 * Math.Pow(x, 2);
            result = Math.Round(result, 3);

            string directory = Path.GetTempPath();
            string fileName = "OutPutFileTask3.bin";
            string filePath = Path.Combine(directory, fileName);

            // double → массив байт
            byte[] bytes = BitConverter.GetBytes(result);

            // Запись в бинарный файл
            using (BinaryWriter writer = new BinaryWriter(File.Open(filePath, FileMode.Create)))
            {
                writer.Write(bytes);
            }

            // Возвращаем Base64-строку массива байт
            return Convert.ToBase64String(bytes);
        }
    }
}
