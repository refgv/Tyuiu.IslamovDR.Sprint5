using Tyuiu.IslamovDR.Sprint5.Task5.V8.Lib;

namespace Tyuiu.IslamovDR.Sprint5.Task5.V8.Test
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
                File.WriteAllText(path, "12 -10 3.14159 -2.3456 7 0.5");
                double res = ds.LoadFromDataFile(path);
                double wait = -2.346;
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
