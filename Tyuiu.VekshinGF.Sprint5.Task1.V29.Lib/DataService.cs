using System.Globalization;
using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.VekshinGF.Sprint5.Task1.V29.Lib
{
    public class DataService : ISprint5Task1V29
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string directory = Path.GetTempPath();
            string fileName = "OutPutFileTask1.txt";
            string filePath = Path.Combine(directory, fileName);

            StringBuilder sb = new StringBuilder();

            for (int x = startValue; x <= stopValue; x += 1)
            {
                double denominator = x + 1.2;
                double f;

                // Проверка деления на ноль
                if (denominator == 0)
                {
                    f = 0;
                }
                else
                {
                    f = Math.Sin(x) / denominator + Math.Cos(x) * 7 * x - 2;
                }

                // Округление до 2 знаков после запятой
                f = Math.Round(f, 2);

                // Используем инвариантную культуру для точки вместо запятой
                string fStr = f.ToString(CultureInfo.InvariantCulture);
                string line = x + "\t" + fStr;
                sb.AppendLine(line);

                // Записываем в файл
                File.AppendAllText(filePath, line + "\r\n");
            }

            return sb.ToString();
        }
    }
}
