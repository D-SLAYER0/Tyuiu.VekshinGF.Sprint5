using Tyuiu.VekshinGF.Sprint5.Task2.V15.Lib;
namespace Tyuiu.VekshinGF.Sprint5.Task2.V15.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        

        [TestMethod]
        public void SaveToFileTextData_ValidMatrix_FileCreated()
        {
            // Arrange
            DataService ds = new DataService();
            int[,] matrix = {
                { 6, 1, 7 },
                { 1, 8, 5 },
                { 6, 6, 4 }
            };
            string filePath = Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv");

            // Удаляем файл если существует, чтобы избежать конфликтов с другими тестами
            if (File.Exists(filePath))
            {
                try { File.Delete(filePath); } catch { }
            }

            // Act
            ds.SaveToFileTextData(matrix);

            // Assert
            Assert.IsTrue(File.Exists(filePath));

            string fileContent = File.ReadAllText(filePath);
            Assert.AreEqual("6; 0; 0\n0; 8; 0\n6; 6; 4", fileContent);
        }

        [TestMethod]
        public void SaveToFileTextData_AllOddElements_AllReplacedWithZero()
        {
            // Arrange
            DataService ds = new DataService();
            int[,] matrix = {
                { 1, 3, 5 },
                { 7, 9, 11 },
                { 13, 15, 17 }
            };

            string expected = "0; 0; 0\n0; 0; 0\n0; 0; 0";

            // Act
            string result = ds.SaveToFileTextData(matrix);

            // Assert
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void SaveToFileTextData_AllEvenElements_NoChanges()
        {
            // Arrange
            DataService ds = new DataService();
            int[,] matrix = {
                { 2, 4, 6 },
                { 8, 10, 12 },
                { 14, 16, 18 }
            };

            string expected = "2; 4; 6\n8; 10; 12\n14; 16; 18";

            // Act
            string result = ds.SaveToFileTextData(matrix);

            // Assert
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void SaveToFileTextData_NegativeOddElements_ReplacedWithZero()
        {
            // Arrange
            DataService ds = new DataService();
            int[,] matrix = {
                { -1, 2, -3 },
                { 4, -5, 6 },
                { -7, 8, -9 }
            };

            string expected = "0; 2; 0\n4; 0; 6\n0; 8; 0";

            // Act
            string result = ds.SaveToFileTextData(matrix);

            // Assert
            Assert.AreEqual(expected, result);
        }
        }
    }
}
