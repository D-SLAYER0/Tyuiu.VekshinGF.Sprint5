using Tyuiu.VekshinGF.Sprint5.Task6.V2.Lib;
namespace Tyuiu.VekshinGF.Sprint5.Task6.V2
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
            Console.WriteLine("* Тема: Обработка текстовых файлов                                        *");
            Console.WriteLine("* Задание #6                                                              *");
            Console.WriteLine("* Вариант #2                                                              *");
            Console.WriteLine("* Выполнил: Векшин Г. Ф. | Группа                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл C:\\DataSprint5\\InPutDataFileTask6V2.txt в котором есть          *");
            Console.WriteLine("* набор символьных данных. Найти количество русских букв в заданной       *");
            Console.WriteLine("* строке.                                                                 *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            // Формируем путь к файлу без ручного использования слэшей с помощью Path.Combine
            string path = Path.Combine(Path.GetPathRoot(Environment.SystemDirectory), "DataSprint5", "InPutDataFileTask6V2.txt");

            // Выводим путь к исходному файлу в консоль
            Console.WriteLine("Данные находятся в файле: " + path);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            // Вызываем метод подсчёта русских букв и выводим результат на экран
            int res = ds.LoadFromDataFile(path);
            Console.WriteLine(res);

            // Ожидаем нажатия клавиши перед закрытием консоли
            Console.ReadKey();
        }
    }
}
