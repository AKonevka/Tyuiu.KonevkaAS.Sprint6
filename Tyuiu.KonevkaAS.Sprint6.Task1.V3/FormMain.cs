using Tyuiu.KonevkaAS.Sprint6.Task1.V3.Lib;

namespace Tyuiu.KonevkaAS.Sprint6.Task1.V3
{
    public partial class FormMain_KAS : Form
    {
        public FormMain_KAS()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void Stop_KAS_TextChanged(object sender, EventArgs e)
        {

        }

        private void execute_KAS_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(Start_KAS.Text);
                int stopStep = Convert.ToInt32(Stop_KAS.Text);

                string strline;

                int len = ds.GetMassFunction(startStep, stopStep).Length;

                double[] valueArray;
                valueArray = new double[len];

                valueArray = ds.GetMassFunction(startStep, stopStep);
                dataOutput_KAS.Text = "";
                dataOutput_KAS.AppendText("+---------+---------+" + Environment.NewLine);
                dataOutput_KAS.AppendText("+|   X    +   f(x) |+" + Environment.NewLine);
                dataOutput_KAS.AppendText("+---------+---------+" + Environment.NewLine);

                for (int i = 0; i < len - 1; i++)
                {
                    strline = String.Format("|{0,5:d}    |   {1, 5:f2}   |", startStep, valueArray[i]);
                    dataOutput_KAS.AppendText(strline + Environment.NewLine);
                    startStep++;
                }
                dataOutput_KAS.AppendText("+---------+---------+" + Environment.NewLine);

            }
            catch
            {
                MessageBox.Show("Введены неверные данные");
            }
        }

        private void dataOutput_KAS_TextChanged(object sender, EventArgs e)
        {

        }

        private void Reference_KAS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнил студент группы ПИНб-26-1 Коневка Алексей Станиславович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
