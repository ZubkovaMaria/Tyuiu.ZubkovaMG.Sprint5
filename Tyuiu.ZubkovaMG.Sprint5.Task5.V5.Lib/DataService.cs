using System;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.ZubkovaMG.Sprint5.Task5.V5.Lib
{
    public class DataService : ISprint5Task5V5
    {
        public double LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            string[] tokens = text.Split(new char[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            double min = double.MaxValue;
            double max = double.MinValue;
            bool foundInt = false;

            foreach (string token in tokens)
            {
                string normalized = token.Trim().Replace(',', '.');
                if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double number))
                {
                    if (number % 1 == 0)
                    {
                        if (number < min) min = number;
                        if (number > max) max = number;
                        foundInt = true;
                    }
                }
            }

            if (!foundInt)
            {
                return 0;
            }

            return Math.Round(max - min, 3);
        }
    }
}





