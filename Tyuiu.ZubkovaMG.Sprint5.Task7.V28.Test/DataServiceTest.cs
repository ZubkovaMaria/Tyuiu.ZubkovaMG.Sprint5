using Tyuiu.ZubkovaMG.Sprint5.Task7.V28.Lib;

namespace Tyuiu.ZubkovaMG.Sprint5.Task7.V28.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedLoadDataAndSaveValid()
        {
            string tempPath = Path.Combine(Path.GetTempPath(), "InPutDataFileTask7V28.txt");
            File.WriteAllText(tempPath, "a   b    c d  e");

            DataService ds = new DataService();
            string resPath = ds.LoadDataAndSave(tempPath);

            Assert.IsTrue(File.Exists(resPath));
            string actual = File.ReadAllText(resPath).TrimEnd('\r', '\n');
            Assert.AreEqual("a b c d e", actual);
        }
    }
}