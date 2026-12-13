using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.ZubkovaMG.Sprint5.Task4.V26.Lib;

namespace Tyuiu.ZubkovaMG.Sprint5.Task4.V26.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = Path.GetTempFileName();
            File.WriteAllText(path, "1");

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            Assert.AreEqual(true, fileExists);

            DataService ds = new DataService();
            double res = ds.LoadFromDataFile(path);
            Assert.AreEqual(0.995, res);

            File.Delete(path);
        }
    }
}





