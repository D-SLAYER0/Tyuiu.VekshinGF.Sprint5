using Tyuiu.VekshinGF.Sprint5.Task3.V26.Lib;
namespace Tyuiu.VekshinGF.Sprint5.Task3.V26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Векшин Г. Ф. | ПИНб-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Работа с файлами                                                  *");
            Console.WriteLine("* Задание #3                                                              *");
            Console.WriteLine("* Вариант #26                                                             *");
            Console.WriteLine("* Выполнил: Векшин Г. Ф. | ПИНб-26-1                                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дано выражение F(x) = 0.7x³ + 1.52x², вычислить его значение при x = 2,*");
            Console.WriteLine("* результат сохранить в бинарный файл OutPutFileTask3.bin и вывести       *");
            Console.WriteLine("* на консоль. Округлить до трёх знаков после запятой.                     *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int x = 2;
            Console.WriteLine("x = " + x);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            // Метод возвращает string (Base64), а не byte[]!
            string result = ds.SaveToFileTextData(x);
            Console.WriteLine("Результат (Base64): " + result);

            // Для вывода числового значения — читаем из бинарного файла
            string filePath = Path.Combine(Path.GetTempPath(), "OutPutFileTask3.bin");
            byte[] fileBytes = File.ReadAllBytes(filePath);
            double value = BitConverter.ToDouble(fileBytes, 0);
            Console.WriteLine("F(" + x + ") = " + value);

            Console.WriteLine("Результат сохранён в файл: " + filePath);

            Console.ReadLine();
        }
    }
}
