using Tyuiu.VekshinGF.Sprint5.Task5.V26.Lib;
namespace Tyuiu.VekshinGF.Sprint5.Task5.V26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            // Оформляем заголовок окна и стандартную шапку консольного приложения
            Console.Title = "Спринт #5 | Выполнил: Векшин Г. Ф. | Группа";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Чтение набора данных из текстового файла                          *");
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #26                                                             *");
            Console.WriteLine("* Выполнил: Векшин Г. Ф. | Группа                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл C:\\DataSprint5\\InPutDataFileTask5V26.txt в котором есть         *");
            Console.WriteLine("* набор значений. Найти разницу между суммой всех положительных и         *");
            Console.WriteLine("* отрицательных вещественных чисел в файле. Результат округлить до 3      *");
            Console.WriteLine("* знаков после запятой. Полученный результат вывести на консоль.          *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            // Формируем путь к файлу без ручного использования слэшей через Path.Combine
            string path = Path.Combine(Path.GetPathRoot(Environment.SystemDirectory), "DataSprint5", "InPutDataFileTask5V26.txt");

            // Выводим путь к исходному файлу на экран
            Console.WriteLine("Данные находятся в файле: " + path);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            // Вызываем метод вычисления и выводим итоговый результат в консоль
            double res = ds.LoadFromDataFile(path);
            Console.WriteLine(res);

            // Ожидаем нажатия любой клавиши перед закрытием консоли
            Console.ReadKey();
        }
    }
}
