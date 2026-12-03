using Tyuiu.IslamovDR.Sprint5.Task3.V11.Lib;

namespace Tyuiu.IslamovDR.Sprint5.Task3.V11.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            DataService ds = new DataService();
            string path = ds.SaveToFileTextData(3);

            FileInfo fileInfo = new FileInfo(path);
            Assert.IsTrue(fileInfo.Exists);

            using (BinaryReader reader = new BinaryReader(File.Open(path, FileMode.Open)))
            {
                double val = reader.ReadDouble();
                Assert.AreEqual(-2.556, val);
            }
        }
    }
}
