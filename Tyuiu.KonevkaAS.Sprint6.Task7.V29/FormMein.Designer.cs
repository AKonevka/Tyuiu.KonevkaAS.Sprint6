namespace Tyuiu.KonevkaAS.Sprint6.Task7.V29
{
    partial class FormMein
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMein));
            panelTop_KAS = new Panel();
            Info_KAS = new Button();
            Save_KAS = new Button();
            execution_KAS = new Button();
            OpenFile_KAS = new Button();
            panelCenter_KAS = new Panel();
            Condition_KAS = new GroupBox();
            label_KAS = new Label();
            panelDown_KAS = new TableLayoutPanel();
            panelLeft_KAS = new GroupBox();
            dataGridViewInMatrix_KAS = new DataGridView();
            panelRight_KAS = new GroupBox();
            dataGridViewOutMatrix_KAS = new DataGridView();
            openFileDialogTask = new OpenFileDialog();
            toolTipButton = new ToolTip(components);
            saveFileDialogMatrix = new SaveFileDialog();
            panelTop_KAS.SuspendLayout();
            panelCenter_KAS.SuspendLayout();
            Condition_KAS.SuspendLayout();
            panelDown_KAS.SuspendLayout();
            panelLeft_KAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInMatrix_KAS).BeginInit();
            panelRight_KAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutMatrix_KAS).BeginInit();
            SuspendLayout();
            // 
            // panelTop_KAS
            // 
            panelTop_KAS.Controls.Add(Info_KAS);
            panelTop_KAS.Controls.Add(Save_KAS);
            panelTop_KAS.Controls.Add(execution_KAS);
            panelTop_KAS.Controls.Add(OpenFile_KAS);
            panelTop_KAS.Dock = DockStyle.Top;
            panelTop_KAS.Location = new Point(0, 0);
            panelTop_KAS.Name = "panelTop_KAS";
            panelTop_KAS.Size = new Size(888, 103);
            panelTop_KAS.TabIndex = 0;
            // 
            // Info_KAS
            // 
            Info_KAS.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Info_KAS.BackColor = Color.DarkBlue;
            Info_KAS.Cursor = Cursors.Hand;
            Info_KAS.FlatStyle = FlatStyle.Flat;
            Info_KAS.Image = (Image)resources.GetObject("Info_KAS.Image");
            Info_KAS.Location = new Point(767, 6);
            Info_KAS.Name = "Info_KAS";
            Info_KAS.Padding = new Padding(20);
            Info_KAS.Size = new Size(109, 79);
            Info_KAS.TabIndex = 3;
            toolTipButton.SetToolTip(Info_KAS, "Сведения о программе");
            Info_KAS.UseVisualStyleBackColor = false;
            Info_KAS.Click += Info_KAS_Click;
            Info_KAS.MouseEnter += Info_KAS_MouseEnter;
            // 
            // Save_KAS
            // 
            Save_KAS.BackColor = Color.DarkBlue;
            Save_KAS.Cursor = Cursors.Hand;
            Save_KAS.Enabled = false;
            Save_KAS.FlatStyle = FlatStyle.Flat;
            Save_KAS.Image = (Image)resources.GetObject("Save_KAS.Image");
            Save_KAS.Location = new Point(240, 6);
            Save_KAS.Name = "Save_KAS";
            Save_KAS.Padding = new Padding(20);
            Save_KAS.Size = new Size(108, 79);
            Save_KAS.TabIndex = 2;
            toolTipButton.SetToolTip(Save_KAS, "Сохранить обработанные данные");
            Save_KAS.UseVisualStyleBackColor = false;
            Save_KAS.Click += Save_KAS_Click;
            Save_KAS.MouseEnter += Save_KAS_MouseEnter;
            // 
            // execution_KAS
            // 
            execution_KAS.BackColor = Color.DarkBlue;
            execution_KAS.Cursor = Cursors.Hand;
            execution_KAS.Enabled = false;
            execution_KAS.FlatStyle = FlatStyle.Flat;
            execution_KAS.Image = (Image)resources.GetObject("execution_KAS.Image");
            execution_KAS.Location = new Point(125, 6);
            execution_KAS.Name = "execution_KAS";
            execution_KAS.Padding = new Padding(20);
            execution_KAS.Size = new Size(109, 79);
            execution_KAS.TabIndex = 1;
            toolTipButton.SetToolTip(execution_KAS, "Выполнить обработку данных");
            execution_KAS.UseVisualStyleBackColor = false;
            execution_KAS.Click += execution_KAS_Click;
            execution_KAS.MouseEnter += execution_KAS_MouseEnter;
            // 
            // OpenFile_KAS
            // 
            OpenFile_KAS.BackColor = Color.DarkBlue;
            OpenFile_KAS.Cursor = Cursors.Hand;
            OpenFile_KAS.FlatStyle = FlatStyle.Flat;
            OpenFile_KAS.Image = (Image)resources.GetObject("OpenFile_KAS.Image");
            OpenFile_KAS.Location = new Point(12, 6);
            OpenFile_KAS.Name = "OpenFile_KAS";
            OpenFile_KAS.Padding = new Padding(20);
            OpenFile_KAS.Size = new Size(107, 79);
            OpenFile_KAS.TabIndex = 0;
            toolTipButton.SetToolTip(OpenFile_KAS, "Открыть файл для обработки данных");
            OpenFile_KAS.UseVisualStyleBackColor = false;
            OpenFile_KAS.Click += OpenFile_KAS_Click;
            OpenFile_KAS.MouseEnter += OpenFile_KAS_MouseEnter;
            // 
            // panelCenter_KAS
            // 
            panelCenter_KAS.Controls.Add(Condition_KAS);
            panelCenter_KAS.Dock = DockStyle.Top;
            panelCenter_KAS.Location = new Point(0, 103);
            panelCenter_KAS.Name = "panelCenter_KAS";
            panelCenter_KAS.Padding = new Padding(10);
            panelCenter_KAS.Size = new Size(888, 115);
            panelCenter_KAS.TabIndex = 1;
            // 
            // Condition_KAS
            // 
            Condition_KAS.Controls.Add(label_KAS);
            Condition_KAS.Dock = DockStyle.Fill;
            Condition_KAS.Location = new Point(10, 10);
            Condition_KAS.Name = "Condition_KAS";
            Condition_KAS.Size = new Size(868, 95);
            Condition_KAS.TabIndex = 0;
            Condition_KAS.TabStop = false;
            Condition_KAS.Text = "Условие";
            // 
            // label_KAS
            // 
            label_KAS.Dock = DockStyle.Fill;
            label_KAS.Location = new Point(3, 23);
            label_KAS.Name = "label_KAS";
            label_KAS.Size = new Size(862, 69);
            label_KAS.TabIndex = 0;
            label_KAS.Text = resources.GetString("label_KAS.Text");
            // 
            // panelDown_KAS
            // 
            panelDown_KAS.ColumnCount = 2;
            panelDown_KAS.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panelDown_KAS.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panelDown_KAS.Controls.Add(panelLeft_KAS, 0, 0);
            panelDown_KAS.Controls.Add(panelRight_KAS, 1, 0);
            panelDown_KAS.Dock = DockStyle.Fill;
            panelDown_KAS.Location = new Point(0, 218);
            panelDown_KAS.Name = "panelDown_KAS";
            panelDown_KAS.Padding = new Padding(10);
            panelDown_KAS.RowCount = 1;
            panelDown_KAS.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelDown_KAS.Size = new Size(888, 298);
            panelDown_KAS.TabIndex = 2;
            // 
            // panelLeft_KAS
            // 
            panelLeft_KAS.Controls.Add(dataGridViewInMatrix_KAS);
            panelLeft_KAS.Dock = DockStyle.Fill;
            panelLeft_KAS.Location = new Point(13, 13);
            panelLeft_KAS.Name = "panelLeft_KAS";
            panelLeft_KAS.Size = new Size(428, 272);
            panelLeft_KAS.TabIndex = 0;
            panelLeft_KAS.TabStop = false;
            panelLeft_KAS.Text = "Ввод:";
            panelLeft_KAS.Enter += panelLeft_KAS_Enter;
            // 
            // dataGridViewInMatrix_KAS
            // 
            dataGridViewInMatrix_KAS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewInMatrix_KAS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInMatrix_KAS.Dock = DockStyle.Fill;
            dataGridViewInMatrix_KAS.Location = new Point(3, 23);
            dataGridViewInMatrix_KAS.Name = "dataGridViewInMatrix_KAS";
            dataGridViewInMatrix_KAS.RowHeadersWidth = 51;
            dataGridViewInMatrix_KAS.Size = new Size(422, 246);
            dataGridViewInMatrix_KAS.TabIndex = 0;
            dataGridViewInMatrix_KAS.CellContentClick += dataGridViewInMatrix_KAS_CellContentClick;
            // 
            // panelRight_KAS
            // 
            panelRight_KAS.Controls.Add(dataGridViewOutMatrix_KAS);
            panelRight_KAS.Dock = DockStyle.Fill;
            panelRight_KAS.Location = new Point(447, 13);
            panelRight_KAS.Name = "panelRight_KAS";
            panelRight_KAS.Size = new Size(428, 272);
            panelRight_KAS.TabIndex = 1;
            panelRight_KAS.TabStop = false;
            panelRight_KAS.Text = "Вывод:";
            // 
            // dataGridViewOutMatrix_KAS
            // 
            dataGridViewOutMatrix_KAS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOutMatrix_KAS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOutMatrix_KAS.Dock = DockStyle.Fill;
            dataGridViewOutMatrix_KAS.Location = new Point(3, 23);
            dataGridViewOutMatrix_KAS.Name = "dataGridViewOutMatrix_KAS";
            dataGridViewOutMatrix_KAS.RowHeadersWidth = 51;
            dataGridViewOutMatrix_KAS.Size = new Size(422, 246);
            dataGridViewOutMatrix_KAS.TabIndex = 0;
            // 
            // openFileDialogTask
            // 
            openFileDialogTask.FileName = "openFileDialogTask";
            // 
            // toolTipButton
            // 
            toolTipButton.IsBalloon = true;
            toolTipButton.ToolTipIcon = ToolTipIcon.Info;
            toolTipButton.ToolTipTitle = "Подсказка";
            // 
            // FormMein
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(888, 516);
            Controls.Add(panelDown_KAS);
            Controls.Add(panelCenter_KAS);
            Controls.Add(panelTop_KAS);
            MinimumSize = new Size(906, 563);
            Name = "FormMein";
            Text = "Спринт 6 | Таск 7 | Вариант 29 | Коневка А С";
            WindowState = FormWindowState.Maximized;
            panelTop_KAS.ResumeLayout(false);
            panelCenter_KAS.ResumeLayout(false);
            Condition_KAS.ResumeLayout(false);
            panelDown_KAS.ResumeLayout(false);
            panelLeft_KAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewInMatrix_KAS).EndInit();
            panelRight_KAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutMatrix_KAS).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop_KAS;
        private Panel panelCenter_KAS;
        private TableLayoutPanel panelDown_KAS;
        private Button Info_KAS;
        private Button Save_KAS;
        private Button execution_KAS;
        private Button OpenFile_KAS;
        private GroupBox Condition_KAS;
        private Label label_KAS;
        private GroupBox panelLeft_KAS;
        private GroupBox panelRight_KAS;
        private DataGridView dataGridViewInMatrix_KAS;
        private DataGridView dataGridViewOutMatrix_KAS;
        private OpenFileDialog openFileDialogTask;
        private ToolTip toolTipButton;
        private SaveFileDialog saveFileDialogMatrix;
    }
}
