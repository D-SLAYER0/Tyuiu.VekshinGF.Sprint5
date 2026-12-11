using Tyuiu.VekshinGF.Sprint5.Task3.V26.Lib;
namespace Tyuiu.VekshinGF.Sprint5.Task3.V26.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        private string GetFilePath()
        {
            return Path.Combine(Path.GetTempPath(), "OutPutFileTask3.bin");
        }

        private void DeleteFileIfExists()
        {
            string filePath = GetFilePath();
            if (File.Exists(filePath))
            {
                for (int i = 0; i < 5; i++)
                {
                    try
                    {
                        File.Delete(filePath);
                        break;
                    }
                    catch (IOException)
                    {
                        Thread.Sleep(300);
                    }
                }
            }
        }


        [TestMethod]
        public void SaveToFileTextData_XEqualsOne_ReturnsCorrectResult()
        {
            // Arrange
            DataService ds = new DataService();
            int x = 1;

            // F(1) = 0.7*1 + 1.52*1 = 2.22
            string expected = "2.22";

            // Act
            string result = ds.SaveToFileTextData(x);

            // Assert
            Assert.AreEqual(expected, result);
        }
    }
}
