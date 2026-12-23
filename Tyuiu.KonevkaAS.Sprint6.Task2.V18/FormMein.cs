using System.Linq.Expressions;
using Tyuiu.KonevkaAS.Sprint6.Task2.V18.Lib;
namespace Tyuiu.KonevkaAS.Sprint6.Task2.V18
{
    public partial class FormMein : Form
    {
        DataService ds = new DataService();
        public FormMein()
        {
            InitializeComponent();
        }

        private void FormMein_Load(object sender, EventArgs e)
        {

        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Exacution_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(Start_KAS.Text);
                int stopStep = Convert.ToInt32(Stop_KAS.Text);

                int len = ds.GetMassFunction(startStep, stopStep).Length;

                double[] valueArray;
                valueArray = new double[len];

                valueArray = ds.GetMassFunction(startStep, stopStep);

                this.chart_KAS.Titles.Add("График функции sin(x)");

                this.chart_KAS.ChartAreas[0].AxisX.Title = "Ось X";
                this.chart_KAS.ChartAreas[0].AxisY.Title = "Ось Y";

                for (int i = 0; i < len; i++)
                {
                    this.dataGridView_KAS.Rows.Add(Convert.ToString(startStep), Convert.ToString(valueArray[i]));
                    this.chart_KAS.Series[0].Points.AddXY(startStep, valueArray[i]);

                    startStep++;
                }


            }
            catch
            {
                MessageBox.Show("Введены неверные данные");
            }

        }

        private void Answer_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнил студент группы ПИНб-26-1 Коневка Алексей Станиславович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Exacution_MouseEnter(object sender, EventArgs e)
        {
            Exacution.BackColor = Color.Red;
        }

        private void Exacution_MouseLeave(object sender, EventArgs e)
        {
            Exacution.BackColor = Color.Blue;
        }

        private void Exacution_MouseDown(object sender, MouseEventArgs e)
        {
            Exacution.BackColor = Color.Green;
        }
    }
}
