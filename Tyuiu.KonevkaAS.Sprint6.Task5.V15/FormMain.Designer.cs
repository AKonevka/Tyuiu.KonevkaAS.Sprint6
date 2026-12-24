namespace Tyuiu.KonevkaAS.Sprint6.Task4.V15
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            panel1 = new Panel();
            Answer_KAS = new Button();
            button2 = new Button();
            button1 = new Button();
            groupBox_KAS = new GroupBox();
            label1 = new Label();
            panel2 = new Panel();
            dataGridView_KAS = new DataGridView();
            panel3 = new Panel();
            chart_KAS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panel1.SuspendLayout();
            groupBox_KAS.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_KAS).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chart_KAS).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(Answer_KAS);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(groupBox_KAS);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 101);
            panel1.TabIndex = 0;
            // 
            // Answer_KAS
            // 
            Answer_KAS.Anchor = AnchorStyles.Right;
            Answer_KAS.Location = new Point(589, 12);
            Answer_KAS.Name = "Answer_KAS";
            Answer_KAS.Size = new Size(99, 62);
            Answer_KAS.TabIndex = 0;
            Answer_KAS.Text = "Выполнить";
            Answer_KAS.Click += Answer_KAS_Click;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Right;
            button2.Location = new Point(460, 12);
            button2.Name = "button2";
            button2.Size = new Size(108, 62);
            button2.TabIndex = 1;
            button2.Text = "открыть";
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Right;
            button1.Location = new Point(694, 12);
            button1.Name = "button1";
            button1.Size = new Size(94, 62);
            button1.TabIndex = 1;
            button1.Text = "Справка";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // groupBox_KAS
            // 
            groupBox_KAS.Controls.Add(label1);
            groupBox_KAS.Location = new Point(14, 7);
            groupBox_KAS.Name = "groupBox_KAS";
            groupBox_KAS.Size = new Size(250, 83);
            groupBox_KAS.TabIndex = 0;
            groupBox_KAS.TabStop = false;
            groupBox_KAS.Text = "Условие";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 23);
            label1.Name = "label1";
            label1.Size = new Size(214, 20);
            label1.TabIndex = 0;
            label1.Text = "Прочитать данные и вывести";
            // 
            // panel2
            // 
            panel2.Controls.Add(dataGridView_KAS);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 101);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(5);
            panel2.Size = new Size(250, 349);
            panel2.TabIndex = 1;
            // 
            // dataGridView_KAS
            // 
            dataGridView_KAS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_KAS.Dock = DockStyle.Fill;
            dataGridView_KAS.Location = new Point(5, 5);
            dataGridView_KAS.Name = "dataGridView_KAS";
            dataGridView_KAS.RowHeadersWidth = 51;
            dataGridView_KAS.Size = new Size(240, 339);
            dataGridView_KAS.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.Controls.Add(chart_KAS);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(250, 101);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(10);
            panel3.Size = new Size(550, 349);
            panel3.TabIndex = 2;
            // 
            // chart_KAS
            // 
            chartArea2.Name = "ChartArea1";
            chart_KAS.ChartAreas.Add(chartArea2);
            chart_KAS.Dock = DockStyle.Fill;
            legend2.Name = "Legend1";
            chart_KAS.Legends.Add(legend2);
            chart_KAS.Location = new Point(10, 10);
            chart_KAS.Name = "chart_KAS";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chart_KAS.Series.Add(series2);
            chart_KAS.Size = new Size(530, 329);
            chart_KAS.TabIndex = 0;
            chart_KAS.Text = "chart1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            MinimumSize = new Size(818, 497);
            Name = "FormMain";
            Text = "Form1";
            panel1.ResumeLayout(false);
            groupBox_KAS.ResumeLayout(false);
            groupBox_KAS.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView_KAS).EndInit();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chart_KAS).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button1;
        private GroupBox groupBox_KAS;
        private Label label1;
        private Button Answer_KAS;
        private Button button2;
        private Panel panel2;
        private Panel panel3;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_KAS;
        private DataGridView dataGridView_KAS;
    }
}
