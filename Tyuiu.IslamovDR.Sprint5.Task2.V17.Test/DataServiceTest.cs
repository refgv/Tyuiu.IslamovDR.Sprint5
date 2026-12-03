using Tyuiu.IslamovDR.Sprint5.Task2.V17.Lib;

namespace Tyuiu.IslamovDR.Sprint5.Task2.V17.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[3, 3]
            {
                { 2, 1, 7 },
                { 1, 2, 4 },
                { 2, 3, 4 }
            };

            string path = ds.SaveToFileTextData(matrix);

            FileInfo fileInfo = new FileInfo(path);
            Assert.IsTrue(fileInfo.Exists);

            string[] lines = File.ReadAllLines(path);
            CollectionAssert.AreEqual(new[] { "2;0;0", "0;2;4", "2;0;4" }, lines);
        }
    }
}
