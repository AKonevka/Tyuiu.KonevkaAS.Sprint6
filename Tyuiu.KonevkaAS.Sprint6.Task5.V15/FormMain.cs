using Tyuiu.KonevkaAS.Sprint6.Task5.V15.Lib;
namespace Tyuiu.KonevkaAS.Sprint6.Task4.V15
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();
        string path = @"C:\DataSprint6\InPutDataFileTask5V15.txt";
        public FormMain()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнил студент группы ПИНб-26-1 Коневка Алексей Станиславович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Answer_KAS_Click(object sender, EventArgs e)
        {
            dataGridView_KAS.ColumnCount = 2;
            dataGridView_KAS.Columns[0].Width = 20;
            dataGridView_KAS.Columns[1].Width = 50;

            this.chart_KAS.ChartAreas[0].AxisX.Title = "Ось X";
            this.chart_KAS.ChartAreas[0].AxisY.Title = "Ось Y";

            chart_KAS.Series[0].Points.Clear();

            double[] numsMass = new double[ds.len];

            numsMass = ds.LoadFromDataFile(path);

            for (int i = 0; i < numsMass.Length; i++)
            {
                dataGridView_KAS.Rows.Add(Convert.ToString(i), Convert.ToString(numsMass[i]));
                chart_KAS.Series[0].Points.AddXY(i, numsMass[i]);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            System.Diagnostics.Process txt = new System.Diagnostics.Process();
            txt.StartInfo.FileName = "notepad.exe";
            txt.StartInfo.Arguments = path;
            txt.Start();
        }
    }
}
