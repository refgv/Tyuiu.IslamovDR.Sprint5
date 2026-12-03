using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.IslamovDR.Sprint5.Task7.V24.Lib
{
    public class DataService : ISprint5Task7V24
    {
        public string LoadDataAndSave(string path)
        {
            string pathSaveFile = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V24.txt");
            if (File.Exists(pathSaveFile))
            {
                File.Delete(pathSaveFile);
            }

            string text = File.ReadAllText(path);
            string result = Regex.Replace(text, @"[А-Яа-яЁё]+", "слово");
            File.WriteAllText(pathSaveFile, result);

            return pathSaveFile;
        }
    }
}
