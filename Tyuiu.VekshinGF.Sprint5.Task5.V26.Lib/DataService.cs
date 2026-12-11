using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.VekshinGF.Sprint5.Task5.V26.Lib
{
    public class DataService : ISprint5Task5V26
    {
        public double LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);

            // Разбиваем текст на отдельные элементы по пробелам, табуляции и переносам строк
            string[] tokens = text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            // Переменные для хранения суммы положительных и отрицательных вещественных чисел
            double sumPos = 0;
            double sumNeg = 0;

            // Перебираем каждый строковый элемент из массива
            foreach (string token in tokens)
            {
                // Заменяем запятую на точку для корректного преобразования в число независимо от настроек системы
                string normalized = token.Replace(',', '.');

                // Пытаемся преобразовать строку в число типа double
                if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double number))
                {
                    // Проверяем, что число является вещественным (имеет дробную часть, то есть остаток от деления на 1 не равен 0)
                    if (number % 1 != 0)
                    {
                        // Округляем вещественное число до 3 знаков после запятой
                        double roundedNum = Math.Round(number, 3);

                        // Распределяем число в сумму положительных или отрицательных чисел
                        if (roundedNum > 0)
                        {
                            sumPos += roundedNum;
                        }
                        else if (roundedNum < 0)
                        {
                            sumNeg += roundedNum;
                        }
                    }
                }
            }

            // Вычисляем разницу между суммой положительных и отрицательных чисел
            double res = sumPos - sumNeg;

            // Округляем итоговый результат до 3 знаков после запятой и возвращаем его
            return Math.Round(res, 3);
        }
    }
}
