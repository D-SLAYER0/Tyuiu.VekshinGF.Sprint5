using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.VekshinGF.Sprint5.Task4.V8.Lib
{
    public class DataService : ISprint5Task5V8
    {
        public double LoadFromDataFile(string path)
        {
            string strX = File.ReadAllText(path).Trim();
            double x = double.Parse(strX.Replace(',', '.'), CultureInfo.InvariantCulture);

            double res = (Math.Pow(x, 2) / Math.Sin(x)) + 3;
            return Math.Round(res, 3);
        }
    }
}
