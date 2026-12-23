using Tyuiu.KonevkaAS.Sprint6.Task0.V26.Lib;
namespace Tyuiu.KonevkaAS.Sprint6.Task0.V26

{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void execute_KAS_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                output_KAS.Text = Convert.ToString(ds.Calculate(Convert.ToInt32(textBoxVarX_KAS.Text)));
            }
            catch
            {
                MessageBox.Show("Введены неверные данные");
            }

        }

        private void textBoxVarX_KAS_TextChanged(object sender, EventArgs e)
        {

        }

        private void output_KAS_TextChanged(object sender, EventArgs e)
        {


        }

        private void textBoxVarX_KAS_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {

        }

        private void textBoxVarX_KAS_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 || e.KeyChar >= 58) && (e.KeyChar != '.') && (e.KeyChar != 8))
            {
                e.Handled = true;
            }

        }

        private void Button_KAS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 0 выполнил студет группы ПИНб-26-1 Коневка Алексей Станиславович");
        }
    }
}
