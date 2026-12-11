using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.VekshinGF.Sprint5.Task6.V2.Lib
{
    public class DataService : ISprint5Task6V2
    {
        public int LoadFromDataFile(string path)
        {
            // Считываем всё содержимое текстового файла в строку
            string text = File.ReadAllText(path);

            // Инициализируем счётчик русских букв
            int count = 0;

            // Проходим по каждому символу в считанной строке
            foreach (char c in text)
            {
                // Проверяем, входит ли символ в диапазон русских букв (от 'А' до 'я', а также 'Ё' и 'ё')
                if ((c >= 'А' && c <= 'я') || c == 'Ё' || c == 'ё')
                {
                    count++;
                }
            }

            // Возвращаем общее количество найденных русских букв
            return count;
        }
    }
}
