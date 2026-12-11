using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.VekshinGF.Sprint5.Task0.V27.Lib
{
    public class DataService : ISprint5Task0V27
    {
        public string SaveToFileTextData(int x)
        {
            // Вычисление y = (x - 1)^(3x + 1)
            double основание = x - 1;
            double показатель = 3 * x + 1;
            double result = Math.Pow(основание, показатель);

            // Округление до 3 знаков после запятой
            result = Math.Round(result, 3);

            // Формирование пути через Path.Combine + Path.GetTempPath
            string directory = Path.GetTempPath();
            string fileName = "OutPutFileTask0.txt";
            string filePath = Path.Combine(directory, fileName);

            
            File.WriteAllText(filePath, result.ToString());

            
            return result.ToString();
        }
    }
}
