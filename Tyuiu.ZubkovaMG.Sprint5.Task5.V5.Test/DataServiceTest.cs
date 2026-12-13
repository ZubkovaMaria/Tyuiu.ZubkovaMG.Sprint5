using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.ZubkovaMG.Sprint5.Task5.V5.Lib;

namespace Tyuiu.ZubkovaMG.Sprint5.Task5.V5.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = Path.GetTempFileName();
            File.WriteAllText(path, "10 3.14 -5 8.2 20");

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            Assert.AreEqual(true, fileExists);

            DataService ds = new DataService();
            double res = ds.LoadFromDataFile(path);
            Assert.AreEqual(25, res);

            File.Delete(path);
        }
    }
}





