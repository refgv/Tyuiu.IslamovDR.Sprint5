using Tyuiu.IslamovDR.Sprint5.Task7.V24.Lib;

namespace Tyuiu.IslamovDR.Sprint5.Task7.V24
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Исламов Д. Р. | СМАРТб-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                 *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #24                                                             *");
            Console.WriteLine("* Выполнил: Исламов Даниил Радикович | СМАРТб-26-1                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл С:\\DataSprint5\\InPutDataFileTask7V24.txt с набором символьных  *");
            Console.WriteLine("* данных. Заменить все русские слова на слово \"слово\".                    *");
            Console.WriteLine("* Полученный результат сохранить в файл OutPutDataFileTask7V24.txt.       *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = Path.Combine(@"C:\", "DataSprint5", "InPutDataFileTask7V24.txt");
            Console.WriteLine("Данные находятся в файле: " + path);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            if (File.Exists(path))
            {
                string outPath = ds.LoadDataAndSave(path);
                Console.WriteLine("Результат сохранен в файл: " + outPath);
                Console.WriteLine("Содержимое:\n" + File.ReadAllText(outPath));
            }
            else
            {
                Console.WriteLine("Файл не найден. Поместите файл в " + path);
            }

            Console.ReadLine();
        }
    }
}
