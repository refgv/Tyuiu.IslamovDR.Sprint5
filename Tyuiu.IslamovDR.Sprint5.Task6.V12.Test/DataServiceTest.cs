using Tyuiu.IslamovDR.Sprint5.Task6.V12.Lib;

namespace Tyuiu.IslamovDR.Sprint5.Task6.V12.Test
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
                File.WriteAllText(path, "Длинная осенняя антенна на крыше.");
                int res = ds.LoadFromDataFile(path);
                int wait = 3;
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
