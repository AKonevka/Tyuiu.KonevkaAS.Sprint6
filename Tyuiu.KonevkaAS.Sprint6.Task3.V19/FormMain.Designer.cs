namespace Tyuiu.KonevkaAS.Sprint6.Task3.V19
{
    partial class formMein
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
            groupBox1 = new GroupBox();
            Grid_KAS = new DataGridView();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            Result_KAS = new TextBox();
            label3 = new Label();
            Execution_KAS = new Button();
            reference_KAS = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Grid_KAS).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(Grid_KAS);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(620, 402);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // Grid_KAS
            // 
            Grid_KAS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Grid_KAS.Location = new Point(281, 26);
            Grid_KAS.Name = "Grid_KAS";
            Grid_KAS.RowHeadersWidth = 51;
            Grid_KAS.Size = new Size(314, 355);
            Grid_KAS.TabIndex = 2;
            Grid_KAS.CellContentClick += Grid_KAS_CellContentClick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(9, 73);
            label2.Name = "label2";
            label2.Size = new Size(225, 40);
            label2.TabIndex = 1;
            label2.Text = "Отсортировать по\r\nвозростанию в пятом столбце ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 37);
            label1.Name = "label1";
            label1.Size = new Size(153, 20);
            label1.TabIndex = 0;
            label1.Text = "Дана матрица 5 на 5";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(Result_KAS);
            groupBox2.Controls.Add(label3);
            groupBox2.Location = new Point(653, 29);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(250, 125);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Вывод данных";
            // 
            // Result_KAS
            // 
            Result_KAS.Location = new Point(6, 56);
            Result_KAS.Name = "Result_KAS";
            Result_KAS.Size = new Size(146, 27);
            Result_KAS.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 23);
            label3.Name = "label3";
            label3.Size = new Size(78, 20);
            label3.TabIndex = 0;
            label3.Text = "Результат:";
            // 
            // Execution_KAS
            // 
            Execution_KAS.Location = new Point(820, 395);
            Execution_KAS.Name = "Execution_KAS";
            Execution_KAS.Size = new Size(111, 29);
            Execution_KAS.TabIndex = 2;
            Execution_KAS.Text = "Выполнить";
            Execution_KAS.UseVisualStyleBackColor = true;
            Execution_KAS.Click += button1_Click;
            // 
            // reference_KAS
            // 
            reference_KAS.Location = new Point(694, 395);
            reference_KAS.Name = "reference_KAS";
            reference_KAS.Size = new Size(94, 29);
            reference_KAS.TabIndex = 3;
            reference_KAS.Text = "?";
            reference_KAS.UseVisualStyleBackColor = true;
            reference_KAS.Click += Answer_Click;
            // 
            // formMein
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(943, 450);
            Controls.Add(reference_KAS);
            Controls.Add(Execution_KAS);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "formMein";
            StartPosition = FormStartPosition.Manual;
            Text = "Спринт 6 | Таск 3 | Вариант 19 | Коневка А С";
            Load += formMein_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Grid_KAS).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private DataGridView Grid_KAS;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private Label label3;
        private TextBox Result_KAS;
        private Button Execution_KAS;
        private Button reference_KAS;
    }
}
