using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.VekshinGF.Sprint5.Task0.V27.Lib
{
    public class DataService : ISprint5Task0V27
    {
        public string SaveToFileTextData(int x)
        {
            double baseValue = x - 1;
            double exponent = 3 * x + 1;
            double result = Math.Pow(baseValue, exponent);

            string directory = Path.GetTempPath();
            string fileName = "OutPutFileTask0.txt";
            string filePath = Path.Combine(directory, fileName);

            // Используем инвариантную культуру (точка как разделитель)
            string formatted = result.ToString("F3", CultureInfo.InvariantCulture);

            File.WriteAllText(filePath, formatted);

            return formatted;
        }
    }
}
