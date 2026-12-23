using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KonevkaAS.Sprint6.Task1.V3.Lib
{
    public class DataService : ISprint6Task1V3
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 2 * x - 0.5;
                double y;

                if (Math.Abs(denominator) < 1e-9)
                {
                    y = 0;
                }
                else
                {
                    y = Math.Round(5 - 3 * x + (1 + Math.Sin(x)) / denominator, 2);
                }

                valueArray[count] = y;
                count++;
            }

            return valueArray;
        }
    }
}
