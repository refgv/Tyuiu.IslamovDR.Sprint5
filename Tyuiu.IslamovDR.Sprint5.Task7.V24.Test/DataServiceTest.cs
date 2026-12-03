using Tyuiu.IslamovDR.Sprint5.Task7.V24.Lib;

namespace Tyuiu.IslamovDR.Sprint5.Task7.V24.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadDataAndSave()
        {
            DataService ds = new DataService();
            string inputPath = Path.GetTempFileName();
            try
            {
                File.WriteAllText(inputPath, "Привет, World! Это тест 123.");
                string outPath = ds.LoadDataAndSave(inputPath);

                Assert.IsTrue(File.Exists(outPath));
                Assert.AreEqual("слово, World! слово слово 123.", File.ReadAllText(outPath));
            }
            finally
            {
                if (File.Exists(inputPath))
                {
                    File.Delete(inputPath);
                }
            }
        }
    }
}
