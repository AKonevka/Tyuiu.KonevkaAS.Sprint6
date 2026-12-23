using System.ComponentModel;
using Tyuiu.KonevkaAS.Sprint6.Task3.V19.Lib;
namespace Tyuiu.KonevkaAS.Sprint6.Task3.V19
{
    public partial class formMein : Form
    {
        DataService ds = new DataService();
        int[,] mtr = new int[5, 5]
{
    {   4,  32, -20,  27,  21 },
    {  17,  15,  -1,  -2,  -1 },
    {  -3,  18,  12, -10,  29 },
    {   7, -15,   2,  -8,  12 },
    { -10,  25,   5,  27,  21 }
};

        public formMein()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Result_KAS.Text = Convert.ToString(ds.Calculate(mtr));
        }

        private void Answer_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент группы ПИНб-26-1 Коневка Алексей Станиславович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void formMein_Load(object sender, EventArgs e)
        {
            int[,] mtrx = ds.Calculate(mtr);
            int rows = mtrx.GetUpperBound(0) + 1;
            int columns = mtrx.Length / rows;

            Grid_KAS.ColumnCount = columns;
            Grid_KAS.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                Grid_KAS.Columns[i].Width = 35;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Grid_KAS.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
            }
        }

        private void Grid_KAS_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
