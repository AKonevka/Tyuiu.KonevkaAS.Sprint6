using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KonevkaAS.Sprint6.Task7.V29.Lib
{
    public class DataService : ISprint6Task7V29
    {
        public int[,] GetMatrix(string path)
        {
            {
                string fileData = File.ReadAllText(path);
                fileData = fileData.Replace('\n', '\r');
                string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

                int rows = lines.Length;
                int columns = lines[0].Split(';').Length;

                int[,] arrayValues = new int[rows, columns];

                // Заполняем двумерный массив данными из файла
                for (int r = 0; r < rows; r++)
                {
                    string[] lineValues = lines[r].Split(';');
                    for (int c = 0; c < columns; c++)
                    {
                        arrayValues[r, c] = Convert.ToInt32(lineValues[c]);
                    }
                }

                // Изменяем в пятой строке (индекс 4) значения от -5 до 10 на 99
                int targetRow = 4;
                if (rows > targetRow)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        if (arrayValues[targetRow, c] >= -5 && arrayValues[targetRow, c] <= 10)
                        {
                            arrayValues[targetRow, c] = 99;
                        }
                    }
                }

                return arrayValues;
            }
        }
    }
}
