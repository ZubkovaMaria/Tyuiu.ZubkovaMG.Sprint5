using System;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.ZubkovaMG.Sprint5.Task4.V26.Lib
{
    public class DataService : ISprint5Task4V26
    {
        public double LoadFromDataFile(string path)
        {
            string strX = File.ReadAllText(path).Trim();
            double x = double.Parse(strX.Replace(',', '.'), CultureInfo.InvariantCulture);

            double res = (Math.Pow(x, 3) + Math.Sin(x)) * Math.Cos(x);
            return Math.Round(res, 3);
        }
    }
}





