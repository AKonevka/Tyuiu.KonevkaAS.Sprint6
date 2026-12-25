using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KonevkaAS.Sprint6.Task6.V9.Lib
{
    public class DataService : ISprint6Task6V9
    {
        public string CollectTextFromFile(string path)
        {
            List<string> lastWords = new List<string>();

            // Считываем все строки из файла
            string[] lines = File.ReadAllLines(path);

            foreach (string line in lines)
            {
                // Разбиваем строку на слова, игнорируя лишние пробелы и табуляции
                string[] words = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                // Если в строке есть хотя бы одно слово, берем последнее
                if (words.Length > 0)
                {
                    lastWords.Add(words[words.Length - 1]);
                }
            }

            // Объединяем последние слова всех строк через пробел
            return string.Join(" ", lastWords);
        }
    }
}
