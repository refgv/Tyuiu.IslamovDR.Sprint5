using Tyuiu.IslamovDR.Sprint5.Task1.V3.Lib;

namespace Tyuiu.IslamovDR.Sprint5.Task1.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            DataService ds = new DataService();
            string path = ds.SaveToFileTextData(-5, 5);

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);

            string[] lines = File.ReadAllLines(path);
            Assert.HasCount(11, lines);
        }
    }
}
