using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KonevkaAS.Sprint6.Task3.V19.Lib
{
    public class DataService : ISprint6Task3V19
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetUpperBound(0) + 1;
            int columns = matrix.Length / rows;

            // Копируем элементы 5-го столбца (индекс 4) в одномерный массив
            int[] colArray = new int[rows];
            for (int i = 0; i < rows; i++)
            {
                colArray[i] = matrix[i, 4];
            }

            // Сортируем одномерный массив по возрастанию
            Array.Sort(colArray);

            // Записываем отсортированные значения обратно в 5-й столбец
            for (int i = 0; i < rows; i++)
            {
                matrix[i, 4] = colArray[i];
            }

            return matrix;
        }
    }
}
