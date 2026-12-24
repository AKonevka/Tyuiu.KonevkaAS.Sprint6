namespace Tyuiu.KonevkaAS.Sprint6.Task4.V8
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title2 = new System.Windows.Forms.DataVisualization.Charting.Title();
            Reference_KAS = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            groupBox1 = new GroupBox();
            Execution = new Button();
            Save_KAS = new Button();
            Stop_KAS = new TextBox();
            label5 = new Label();
            label4 = new Label();
            Start_KAS = new TextBox();
            panel1 = new Panel();
            chartFunction = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panel3 = new Panel();
            outputText_KAS = new TextBox();
            panel2 = new Panel();
            groupBox2 = new GroupBox();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction).BeginInit();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // Reference_KAS
            // 
            Reference_KAS.Location = new Point(461, 47);
            Reference_KAS.Name = "Reference_KAS";
            Reference_KAS.Size = new Size(46, 29);
            Reference_KAS.TabIndex = 0;
            Reference_KAS.Text = "?";
            Reference_KAS.UseVisualStyleBackColor = true;
            Reference_KAS.Click += Reference_KAS_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 47);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.TabIndex = 1;
            label1.Text = "Условие";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 69);
            label2.Name = "label2";
            label2.Size = new Size(200, 20);
            label2.TabIndex = 2;
            label2.Text = "Протабулировать функцию";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 23);
            label3.Name = "label3";
            label3.Size = new Size(57, 20);
            label3.TabIndex = 4;
            label3.Text = "Вывод:";
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Right;
            groupBox1.Controls.Add(Execution);
            groupBox1.Controls.Add(Save_KAS);
            groupBox1.Controls.Add(Stop_KAS);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(Start_KAS);
            groupBox1.Controls.Add(Reference_KAS);
            groupBox1.Location = new Point(337, 27);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(513, 85);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ввод данных";
            // 
            // Execution
            // 
            Execution.Location = new Point(261, 48);
            Execution.Name = "Execution";
            Execution.Size = new Size(100, 29);
            Execution.TabIndex = 4;
            Execution.Text = "Выполнить";
            Execution.UseVisualStyleBackColor = true;
            Execution.Click += Execution_Click;
            // 
            // Save_KAS
            // 
            Save_KAS.Location = new Point(367, 48);
            Save_KAS.Name = "Save_KAS";
            Save_KAS.Size = new Size(94, 26);
            Save_KAS.TabIndex = 5;
            Save_KAS.Text = "Сохранить";
            Save_KAS.UseVisualStyleBackColor = true;
            Save_KAS.Click += Save_KAS_Click;
            // 
            // Stop_KAS
            // 
            Stop_KAS.Location = new Point(159, 52);
            Stop_KAS.Name = "Stop_KAS";
            Stop_KAS.Size = new Size(96, 27);
            Stop_KAS.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(177, 23);
            label5.Name = "label5";
            label5.Size = new Size(42, 20);
            label5.TabIndex = 2;
            label5.Text = "Стоп";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(43, 23);
            label4.Name = "label4";
            label4.Size = new Size(50, 20);
            label4.TabIndex = 1;
            label4.Text = "Старт:";
            // 
            // Start_KAS
            // 
            Start_KAS.Location = new Point(18, 52);
            Start_KAS.Name = "Start_KAS";
            Start_KAS.Size = new Size(121, 27);
            Start_KAS.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(groupBox2);
            panel1.Controls.Add(groupBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(882, 116);
            panel1.TabIndex = 7;
            panel1.Paint += this.panel1_Paint;
            // 
            // chartFunction
            // 
            chartFunction.Anchor = AnchorStyles.Right;
            chartArea2.Name = "ChartArea1";
            chartFunction.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chartFunction.Legends.Add(legend2);
            chartFunction.Location = new Point(51, 35);
            chartFunction.Name = "chartFunction";
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chartFunction.Series.Add(series2);
            chartFunction.Size = new Size(529, 275);
            chartFunction.TabIndex = 6;
            chartFunction.Text = "chart1";
            title2.Name = "Title1";
            title2.Text = "Функция";
            chartFunction.Titles.Add(title2);
            // 
            // panel3
            // 
            panel3.Controls.Add(chartFunction);
            panel3.Dock = DockStyle.Right;
            panel3.Location = new Point(304, 116);
            panel3.Name = "panel3";
            panel3.Size = new Size(578, 337);
            panel3.TabIndex = 9;
            // 
            // outputText_KAS
            // 
            outputText_KAS.Location = new Point(12, 6);
            outputText_KAS.Multiline = true;
            outputText_KAS.Name = "outputText_KAS";
            outputText_KAS.Size = new Size(207, 304);
            outputText_KAS.TabIndex = 3;
            outputText_KAS.TextChanged += this.outputText_KAS_TextChanged;
            // 
            // panel2
            // 
            panel2.Controls.Add(outputText_KAS);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 116);
            panel2.Name = "panel2";
            panel2.Size = new Size(288, 337);
            panel2.TabIndex = 8;
            panel2.Paint += this.panel2_Paint;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(label3);
            groupBox2.Location = new Point(3, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(250, 107);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
            // 
            // FormMein
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 453);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            MinimumSize = new Size(900, 500);
            Name = "FormMein";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartFunction).EndInit();
            panel3.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button Reference_KAS;
        private Label label1;
        private Label label2;
        private Label label3;
        private GroupBox groupBox1;
        private TextBox Start_KAS;
        private Button Save_KAS;
        private Button Execution;
        private TextBox Stop_KAS;
        private Label label5;
        private Label label4;
        private Panel panel1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction;
        private Panel panel3;
        private TextBox outputText_KAS;
        private Panel panel2;
        private GroupBox groupBox2;
    }
}
