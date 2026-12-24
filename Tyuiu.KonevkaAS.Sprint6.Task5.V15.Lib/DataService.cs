using System.Security.Cryptography.X509Certificates;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KonevkaAS.Sprint6.Task5.V15.Lib
{
    public class DataService : ISprint6Task5V15
    {
        public int len = 0;
        public double[] LoadFromDataFile(string path)
        {
            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    len++;
                }
            }

            string fileData = File.ReadAllText(path);
            string[] values = fileData.Split(new char[] { ';', '\r', '\n', ' ' }, StringSplitOptions.RemoveEmptyEntries);

            List<double> result = new List<double>();

            foreach (string item in values)
            {
                double number = Convert.ToDouble(item);
                if (number >= 2 && number <= 7)
                {
                    result.Add(number);
                }
            }

            return result.ToArray();

        }
    }
}
