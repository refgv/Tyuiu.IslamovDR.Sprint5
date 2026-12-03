using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.IslamovDR.Sprint5.Task5.V8.Lib
{
    public class DataService : ISprint5Task5V8
    {
        public double LoadFromDataFile(string path)
        {
            string content = File.ReadAllText(path);
            string[] tokens = content.Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            double minReal = double.MaxValue;
            double minAny = double.MaxValue;
            bool foundReal = false;

            foreach (string token in tokens)
            {
                string normalized = token.Trim().Replace(',', '.');
                if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
                {
                    if (val < minAny)
                    {
                        minAny = val;
                    }

                    if (normalized.Contains('.') || val % 1 != 0)
                    {
                        if (val < minReal)
                        {
                            minReal = val;
                            foundReal = true;
                        }
                    }
                }
            }

            double result = foundReal ? minReal : minAny;
            return Math.Round(result, 3);
        }
    }
}
