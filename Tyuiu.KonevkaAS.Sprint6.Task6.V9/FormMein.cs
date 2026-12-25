using Tyuiu.KonevkaAS.Sprint6.Task6.V9.Lib;
namespace Tyuiu.KonevkaAS.Sprint6.Task6.V9
{
    public partial class FormMein : Form
    {
        DataService ds = new DataService();
        string openFilePath;
        public FormMein()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void openFile_KAS_Click(object sender, EventArgs e)
        {
            OpenFileDialogTask.ShowDialog();
            openFilePath = OpenFileDialogTask.FileName;
            TextBoxLoadFromFile.Text = File.ReadAllText(openFilePath);
            groupBoxOutPutData.Text = groupBoxOutPutData.Text + " " + OpenFileDialogTask.FileName;
            Save_KAS.Enabled = true;
        }

        private void Save_KAS_Click(object sender, EventArgs e)
        {
            string str = "";
            groupBoxOutPutData.Text = ds.CollectTextFromFile(openFilePath);
        }

        private void Reference_KAS_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }

        private void openFileDialogTask_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }
    }
}
