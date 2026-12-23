namespace Tyuiu.KonevkaAS.Sprint6.Task0.V26
{
    partial class FormMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            Task_KAS = new PictureBox();
            execute_KAS = new Button();
            Exercise_KAS = new Label();
            groupBox1 = new GroupBox();
            output_KAS = new TextBox();
            ResultText_KAS = new Label();
            Button_KAS = new Button();
            TesktextBoxVarX_KAS = new Label();
            textBoxVarX_KAS = new TextBox();
            ((System.ComponentModel.ISupportInitialize)Task_KAS).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // Task_KAS
            // 
            Task_KAS.Image = (Image)resources.GetObject("Task_KAS.Image");
            Task_KAS.Location = new Point(543, 44);
            Task_KAS.Name = "Task_KAS";
            Task_KAS.Size = new Size(125, 62);
            Task_KAS.TabIndex = 2;
            Task_KAS.TabStop = false;
            // 
            // execute_KAS
            // 
            execute_KAS.Location = new Point(623, 376);
            execute_KAS.Name = "execute_KAS";
            execute_KAS.Size = new Size(113, 29);
            execute_KAS.TabIndex = 3;
            execute_KAS.Text = "Выполнить";
            execute_KAS.UseVisualStyleBackColor = true;
            execute_KAS.Click += execute_KAS_Click;
            // 
            // Exercise_KAS
            // 
            Exercise_KAS.AutoSize = true;
            Exercise_KAS.Location = new Point(37, 64);
            Exercise_KAS.Name = "Exercise_KAS";
            Exercise_KAS.Size = new Size(376, 60);
            Exercise_KAS.TabIndex = 4;
            Exercise_KAS.Text = "Дано выражение вычислить его значение при x = 3,\r\nрезультат вывести в TextBox.\r\nОкруглить до трёх знаков после запятой";
            Exercise_KAS.Click += label1_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(output_KAS);
            groupBox1.Controls.Add(ResultText_KAS);
            groupBox1.Location = new Point(529, 244);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(250, 126);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Вывод данных";
            // 
            // output_KAS
            // 
            output_KAS.Location = new Point(6, 46);
            output_KAS.Name = "output_KAS";
            output_KAS.ReadOnly = true;
            output_KAS.Size = new Size(125, 27);
            output_KAS.TabIndex = 1;
            output_KAS.TextChanged += output_KAS_TextChanged;
            // 
            // ResultText_KAS
            // 
            ResultText_KAS.AutoSize = true;
            ResultText_KAS.Location = new Point(19, 23);
            ResultText_KAS.Name = "ResultText_KAS";
            ResultText_KAS.RightToLeft = RightToLeft.Yes;
            ResultText_KAS.Size = new Size(75, 20);
            ResultText_KAS.TabIndex = 0;
            ResultText_KAS.Text = "Результат";
            ResultText_KAS.Click += label2_Click;
            // 
            // Button_KAS
            // 
            Button_KAS.FlatStyle = FlatStyle.Flat;
            Button_KAS.Location = new Point(586, 376);
            Button_KAS.Name = "Button_KAS";
            Button_KAS.Size = new Size(31, 29);
            Button_KAS.TabIndex = 6;
            Button_KAS.Text = "?";
            Button_KAS.UseVisualStyleBackColor = true;
            Button_KAS.Click += Button_KAS_Click;
            // 
            // TesktextBoxVarX_KAS
            // 
            TesktextBoxVarX_KAS.AutoSize = true;
            TesktextBoxVarX_KAS.Location = new Point(81, 301);
            TesktextBoxVarX_KAS.Name = "TesktextBoxVarX_KAS";
            TesktextBoxVarX_KAS.Size = new Size(114, 20);
            TesktextBoxVarX_KAS.TabIndex = 7;
            TesktextBoxVarX_KAS.Text = "Переменная X:";
            // 
            // textBoxVarX_KAS
            // 
            textBoxVarX_KAS.Location = new Point(80, 324);
            textBoxVarX_KAS.Name = "textBoxVarX_KAS";
            textBoxVarX_KAS.Size = new Size(125, 27);
            textBoxVarX_KAS.TabIndex = 8;
            textBoxVarX_KAS.TextChanged += textBoxVarX_KAS_TextChanged;
            textBoxVarX_KAS.KeyPress += textBoxVarX_KAS_KeyPress;
            textBoxVarX_KAS.PreviewKeyDown += textBoxVarX_KAS_PreviewKeyDown;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBoxVarX_KAS);
            Controls.Add(TesktextBoxVarX_KAS);
            Controls.Add(Button_KAS);
            Controls.Add(groupBox1);
            Controls.Add(Exercise_KAS);
            Controls.Add(execute_KAS);
            Controls.Add(Task_KAS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 0 | Вариант 26 | Коневка А С";
            Load += FormMain_Load;
            ((System.ComponentModel.ISupportInitialize)Task_KAS).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox Task_KAS;
        private Button execute_KAS;
        private Label Exercise_KAS;
        private GroupBox groupBox1;
        private Label ResultText_KAS;
        private TextBox output_KAS;
        private Button Button_KAS;
        private Label TesktextBoxVarX_KAS;
        private TextBox textBoxVarX_KAS;
    }
}
