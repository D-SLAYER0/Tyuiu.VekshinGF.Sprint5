using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.VekshinGF.Sprint5.Task7.V21.Lib
{
    public class DataService : ISprint5Task7V21
    {
        public string LoadDataAndSave(string path)
        {
            string text = File.ReadAllText(path);

            // Удаляем все знаки препинания. 
            // Регулярное выражение \p{P} находит любые знаки пунктуации (точки, запятые, тире и т.д.)
            string cleanText = Regex.Replace(text, @"\p{P}", "");

            //Формируем путь к выходному файлу в системной папке Temp
            string outPath = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V21.txt");

            //Сохраняем результат
            File.WriteAllText(outPath, cleanText);

            // Возвращаем путь к созданному файлу
            return outPath;
        }
    }
}
