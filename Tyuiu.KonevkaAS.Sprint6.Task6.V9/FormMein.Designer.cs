namespace Tyuiu.KonevkaAS.Sprint6.Task6.V9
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
            panel1 = new Panel();
            groupBox1 = new GroupBox();
            Save_KAS = new Button();
            openFile_KAS = new Button();
            Reference_KAS = new Button();
            panel2 = new Panel();
            groupBox2 = new GroupBox();
            OpenFilePath = new Label();
            TextBoxLoadFromFile = new TextBox();
            panel3 = new Panel();
            groupBox3 = new GroupBox();
            groupBoxOutPutData = new TextBox();
            OpenFileDialogTask = new OpenFileDialog();
            toolTip = new ToolTip(components);
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            groupBox2.SuspendLayout();
            panel3.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(Save_KAS);
            panel1.Controls.Add(openFile_KAS);
            panel1.Controls.Add(Reference_KAS);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(882, 166);
            panel1.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Location = new Point(0, 89);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(882, 77);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // Save_KAS
            // 
            Save_KAS.Location = new Point(119, 12);
            Save_KAS.Name = "Save_KAS";
            Save_KAS.Size = new Size(94, 68);
            Save_KAS.TabIndex = 2;
            Save_KAS.Text = "Преобразовать";
            Save_KAS.UseVisualStyleBackColor = true;
            Save_KAS.Click += Save_KAS_Click;
            // 
            // openFile_KAS
            // 
            openFile_KAS.FlatStyle = FlatStyle.Flat;
            openFile_KAS.Location = new Point(12, 12);
            openFile_KAS.Name = "openFile_KAS";
            openFile_KAS.Size = new Size(101, 68);
            openFile_KAS.TabIndex = 1;
            openFile_KAS.Text = "Открыть";
            toolTip.SetToolTip(openFile_KAS, "Открыть файл\r\nВыберите нужный файл для отбработки\r\n");
            openFile_KAS.UseVisualStyleBackColor = true;
            openFile_KAS.Click += openFile_KAS_Click;
            // 
            // Reference_KAS
            // 
            Reference_KAS.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Reference_KAS.Location = new Point(758, 12);
            Reference_KAS.Name = "Reference_KAS";
            Reference_KAS.Size = new Size(112, 68);
            Reference_KAS.TabIndex = 0;
            Reference_KAS.Text = "Информация";
            toolTip.SetToolTip(Reference_KAS, "Сведения о программе");
            Reference_KAS.UseVisualStyleBackColor = true;
            Reference_KAS.Click += Reference_KAS_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(groupBox2);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 166);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(10);
            panel2.Size = new Size(437, 347);
            panel2.TabIndex = 1;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(OpenFilePath);
            groupBox2.Controls.Add(TextBoxLoadFromFile);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(10, 10);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(417, 327);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод";
            // 
            // OpenFilePath
            // 
            OpenFilePath.AutoSize = true;
            OpenFilePath.Location = new Point(53, 0);
            OpenFilePath.Name = "OpenFilePath";
            OpenFilePath.Size = new Size(0, 20);
            OpenFilePath.TabIndex = 1;
            // 
            // TextBoxLoadFromFile
            // 
            TextBoxLoadFromFile.Dock = DockStyle.Fill;
            TextBoxLoadFromFile.Location = new Point(3, 23);
            TextBoxLoadFromFile.Multiline = true;
            TextBoxLoadFromFile.Name = "TextBoxLoadFromFile";
            TextBoxLoadFromFile.ScrollBars = ScrollBars.Vertical;
            TextBoxLoadFromFile.Size = new Size(411, 301);
            TextBoxLoadFromFile.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.Controls.Add(groupBox3);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(437, 166);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(10);
            panel3.Size = new Size(445, 347);
            panel3.TabIndex = 2;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(groupBoxOutPutData);
            groupBox3.Dock = DockStyle.Fill;
            groupBox3.Location = new Point(10, 10);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(425, 327);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Вывод";
            // 
            // groupBoxOutPutData
            // 
            groupBoxOutPutData.Dock = DockStyle.Fill;
            groupBoxOutPutData.Location = new Point(3, 23);
            groupBoxOutPutData.Multiline = true;
            groupBoxOutPutData.Name = "groupBoxOutPutData";
            groupBoxOutPutData.ScrollBars = ScrollBars.Vertical;
            groupBoxOutPutData.Size = new Size(419, 301);
            groupBoxOutPutData.TabIndex = 0;
            // 
            // OpenFileDialogTask
            // 
            OpenFileDialogTask.FileName = "FileName";
            OpenFileDialogTask.FileOk += openFileDialogTask_FileOk;
            // 
            // toolTip
            // 
            toolTip.ToolTipIcon = ToolTipIcon.Info;
            toolTip.ToolTipTitle = "Подсказка";
            // 
            // FormMein
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 513);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            MinimumSize = new Size(900, 560);
            Name = "FormMein";
            Text = "Спринт 6 | Таск 6 | Вариант 9 | Коневка А С";
            TopMost = true;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            panel3.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private GroupBox groupBox1;
        private Button Save_KAS;
        private Button openFile_KAS;
        private Button Reference_KAS;
        private Panel panel2;
        private Panel panel3;
        private OpenFileDialog OpenFileDialogTask;
        private ToolTip toolTip;
        private GroupBox groupBox2;
        private TextBox TextBoxLoadFromFile;
        private GroupBox groupBox3;
        private TextBox groupBoxOutPutData;
        private Label OpenFilePath;
    }
}
