using Tyuiu.KonevkaAS.Sprint6.Task4.V8.Lib;
namespace Tyuiu.KonevkaAS.Sprint6.Task4.V8
{
    public partial class FormMein : Form
    {
    

        DataService ds = new DataService();
        public FormMein()
        {
            InitializeComponent();
        }

        private void Reference_KAS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент группы ПИНб-26-1 Коневка Алексей Станиславович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Execution_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(Start_KAS.Text);
                int stopStep = Convert.ToInt32(Stop_KAS.Text);

                int len = ds.GetMassFunction(startStep, stopStep).Length;

                double[] valueArray;
                valueArray = new double[len];

                valueArray = ds.GetMassFunction(startStep, stopStep);

                this.chartFunction.ChartAreas[0].AxisX.Title = "Ось X";
                this.chartFunction.ChartAreas[0].AxisY.Title = "Ось Y";

                outputText_KAS.Text = "";

                chartFunction.Series[0].Points.Clear();
                for (int i = 0; i <= len - 1; i++)
                {
                    this.chartFunction.Series[0].Points.AddXY(startStep, valueArray[i]);
                    outputText_KAS.AppendText(valueArray[i] + Environment.NewLine);
                    startStep++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные");
            }
        }

        private void Save_KAS_Click(object sender, EventArgs e)
        {
            try
            {
                string path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask4.txt";
                File.WriteAllText(path, outputText_KAS.Text);

                DialogResult dialogResult = MessageBox.Show("Файл " + path + "сохранён успешно!\n Открыть его?", "Сообщение", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (dialogResult == DialogResult.Yes);
                {
                    System.Diagnostics.Process txt = new System.Diagnostics.Process();
                    txt.StartInfo.FileName = "notepad.exe";
                    txt.StartInfo.Arguments = path;
                    txt.Start();
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные");
            }
        }
    }
}
