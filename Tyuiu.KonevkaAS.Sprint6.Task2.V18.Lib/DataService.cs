using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KonevkaAS.Sprint6.Task2.V18.Lib
{
    public class DataService : ISprint6Task2V18
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 4 * x - 0.5;
                double y;

                if (Math.Abs(denominator) < 1e-9)
                {
                    y = 0;
                }
                else
                {
                    y = Math.Round((3 * Math.Cos(x)) / denominator + Math.Sin(x) - 5 * x - 2, 2);
                }

                valueArray[count] = y;
                count++;
            }

            return valueArray;
        }
    }
}
