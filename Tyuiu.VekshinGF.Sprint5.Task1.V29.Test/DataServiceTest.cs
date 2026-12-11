using Tyuiu.VekshinGF.Sprint5.Task1.V29.Lib;

namespace Tyuiu.VekshinGF.Sprint5.Task1.V29.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            // Arrange
            DataService ds = new DataService();
            int startValue = -5;
            int stopValue = 5;

            string expected = "-5\t-12.18" + Environment.NewLine +
                              "-4\t16.03" + Environment.NewLine +
                              "-3\t18.87" + Environment.NewLine +
                              "-2\t4.96" + Environment.NewLine +
                              "-1\t-9.99" + Environment.NewLine +
                              "0\t-2" + Environment.NewLine +
                              "1\t2.16" + Environment.NewLine +
                              "2\t-7.54" + Environment.NewLine +
                              "3\t-22.76" + Environment.NewLine +
                              "4\t-20.45" + Environment.NewLine +
                              "5\t7.77" + Environment.NewLine;

            // Act
            string result = ds.SaveToFileTextData(startValue, stopValue);

            // Assert
            Assert.AreEqual(expected, result);
        }
        
        public void SaveToFileTextData_ValidData_FileCreated()
        {
            // Arrange
            DataService ds = new DataService();
            int startValue = -5;
            int stopValue = 5;
            string filePath = Path.Combine(Path.GetTempPath(), "OutPutFileTask1.txt");

            // Act
            ds.SaveToFileTextData(startValue, stopValue);

            // Assert
            Assert.IsTrue(File.Exists(filePath));

            string fileContent = File.ReadAllText(filePath);
            Assert.IsTrue(fileContent.Contains("-5\t-12.18"));
            Assert.IsTrue(fileContent.Contains("5\t7.77"));
        }
    }
}
