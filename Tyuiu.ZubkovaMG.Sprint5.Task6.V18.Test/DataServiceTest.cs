using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.ZubkovaMG.Sprint5.Task6.V18.Lib;

namespace Tyuiu.ZubkovaMG.Sprint5.Task6.V18.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = Path.GetTempFileName();
            File.WriteAllText(path, "1 23 5, 100 7.");

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            Assert.AreEqual(true, fileExists);

            DataService ds = new DataService();
            int res = ds.LoadFromDataFile(path);
            Assert.AreEqual(3, res);

            File.Delete(path);
        }
    }
}





