using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.VekshinGF.Sprint5.Task2.V15.Lib
{
    public class DataService : ISprint5Task2V15
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            string directory = Path.GetTempPath();
            string fileName = "OutPutFileTask2.csv";
            string filePath = Path.Combine(directory, fileName);

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    // Проверяем на нечетность и заменяем на 0
                    if (matrix[i, j] % 2 != 0)
                    {
                        matrix[i, j] = 0;
                    }

                    // Формируем строку CSV (разделитель точка с запятой)
                    if (j > 0)
                    {
                        sb.Append("; ");
                    }
                    sb.Append(matrix[i, j]);
                }

                // Используем \n вместо AppendLine() для Unix-стиля переноса
                if (i < matrix.GetLength(0) - 1)
                {
                    sb.Append("\n");
                }
            }

            string result = sb.ToString();

            // Записываем в файл с FileShare.ReadWrite для совместного доступа
            byte[] bytes = Encoding.UTF8.GetBytes(result);
            using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
            {
                fs.Write(bytes, 0, bytes.Length);
            }

            return result;
        }
    }
}
