using System.IO;
using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.ZubkovaMG.Sprint5.Task6.V18.Lib
{
    public class DataService : ISprint5Task6V18
    {
        public int LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            int count = 0;

            MatchCollection matches = Regex.Matches(text, @"\d+");
            foreach (Match match in matches)
            {
                if (match.Length == 1)
                {
                    count++;
                }
            }

            return count;
        }
    }
}





