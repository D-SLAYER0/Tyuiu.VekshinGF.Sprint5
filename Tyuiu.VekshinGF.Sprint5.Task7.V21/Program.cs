using Tyuiu.VekshinGF.Sprint5.Task7.V21.Lib;
namespace Tyuiu.VekshinGF.Sprint5.Task7.V21
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Векшин Г. Ф. | Группа";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Обработка текстовых файлов                                        *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #21                                                             *");
            Console.WriteLine("* Выполнил: Векшин Г. Ф. | Группа                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл C:\\DataSprint5\\InPutDataFileTask7V21.txt в котором есть         *");
            Console.WriteLine("* набор символьных данных. Удалить все знаки препинания из файла.         *");
            Console.WriteLine("* Полученный результат сохранить в файл OutPutDataFileTask7V21.txt.       *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            // Формируем путь к исходному файлу без ручного использования слэшей
            string path = Path.Combine(Path.GetPathRoot(Environment.SystemDirectory), "DataSprint5", "InPutDataFileTask7V21.txt");

            Console.WriteLine("Данные находятся в файле: " + path);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            // Вызываем метод и получаем путь к сохраненному файлу
            string res = ds.LoadDataAndSave(path);

            Console.WriteLine("Файл успешно обработан и сохранен по пути:");
            Console.WriteLine(res);

            Console.ReadKey();
        }
    }
}
