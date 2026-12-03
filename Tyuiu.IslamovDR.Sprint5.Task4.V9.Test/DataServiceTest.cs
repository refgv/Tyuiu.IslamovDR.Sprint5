using Tyuiu.IslamovDR.Sprint5.Task4.V9.Lib;

namespace Tyuiu.IslamovDR.Sprint5.Task4.V9.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, "1.5");
                double res = ds.LoadFromDataFile(path);
                double wait = Math.Round((1.0 / Math.Sin(1.5)) + Math.Pow(1.5, 2), 3);
                Assert.AreEqual(wait, res);
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }
    }
}
