namespace Tyuiu.KonevkaAS.Sprint6.Task2.V18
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            dataGridView_KAS = new DataGridView();
            X = new DataGridViewTextBoxColumn();
            F = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            Stop_KAS = new TextBox();
            Start_KAS = new TextBox();
            label3 = new Label();
            label2 = new Label();
            Answer = new Button();
            Exacution = new Button();
            chart_KAS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)dataGridView_KAS).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chart_KAS).BeginInit();
            SuspendLayout();
            // 
            // dataGridView_KAS
            // 
            dataGridView_KAS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_KAS.Columns.AddRange(new DataGridViewColumn[] { X, F });
            dataGridView_KAS.Location = new Point(466, 17);
            dataGridView_KAS.Name = "dataGridView_KAS";
            dataGridView_KAS.RowHeadersVisible = false;
            dataGridView_KAS.RowHeadersWidth = 51;
            dataGridView_KAS.Size = new Size(254, 393);
            dataGridView_KAS.TabIndex = 0;
            dataGridView_KAS.CellContentClick += dataGridView1_CellContentClick;
            // 
            // X
            // 
            X.FillWeight = 50F;
            X.HeaderText = "X";
            X.MinimumWidth = 6;
            X.Name = "X";
            X.Width = 125;
            // 
            // F
            // 
            F.FillWeight = 50F;
            F.HeaderText = "F(x)";
            F.MinimumWidth = 6;
            F.Name = "F";
            F.Width = 125;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(16, 17);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(326, 225);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 32);
            label1.Name = "label1";
            label1.Size = new Size(173, 20);
            label1.TabIndex = 0;
            label1.Text = "Табулировать функцию";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(Stop_KAS);
            groupBox2.Controls.Add(Start_KAS);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(34, 296);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(306, 133);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод данных";
            // 
            // Stop_KAS
            // 
            Stop_KAS.Location = new Point(166, 71);
            Stop_KAS.Name = "Stop_KAS";
            Stop_KAS.Size = new Size(125, 27);
            Stop_KAS.TabIndex = 3;
            // 
            // Start_KAS
            // 
            Start_KAS.Location = new Point(17, 71);
            Start_KAS.Name = "Start_KAS";
            Start_KAS.Size = new Size(125, 27);
            Start_KAS.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(184, 35);
            label3.Name = "label3";
            label3.Size = new Size(91, 20);
            label3.TabIndex = 1;
            label3.Text = "Конец шага";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 35);
            label2.Name = "label2";
            label2.Size = new Size(85, 20);
            label2.TabIndex = 0;
            label2.Text = "Старт шага";
            // 
            // Answer
            // 
            Answer.BackColor = SystemColors.ActiveCaption;
            Answer.Location = new Point(346, 351);
            Answer.Name = "Answer";
            Answer.Size = new Size(94, 59);
            Answer.TabIndex = 3;
            Answer.Text = "Справка";
            Answer.UseVisualStyleBackColor = false;
            Answer.Click += Answer_Click;
            // 
            // Exacution
            // 
            Exacution.BackColor = SystemColors.MenuHighlight;
            Exacution.Location = new Point(346, 277);
            Exacution.Name = "Exacution";
            Exacution.Size = new Size(114, 68);
            Exacution.TabIndex = 4;
            Exacution.Text = "Выполнить";
            Exacution.UseVisualStyleBackColor = false;
            Exacution.Click += Exacution_Click;
            Exacution.MouseDown += Exacution_MouseDown;
            Exacution.MouseEnter += Exacution_MouseEnter;
            Exacution.MouseLeave += Exacution_MouseLeave;
            // 
            // chart_KAS
            // 
            chartArea1.Name = "ChartArea1";
            chart_KAS.ChartAreas.Add(chartArea1);
            legend1.Enabled = false;
            legend1.Name = "Legend1";
            chart_KAS.Legends.Add(legend1);
            chart_KAS.Location = new Point(755, 19);
            chart_KAS.Name = "chart_KAS";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.IsVisibleInLegend = false;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chart_KAS.Series.Add(series1);
            chart_KAS.Size = new Size(368, 375);
            chart_KAS.TabIndex = 5;
            chart_KAS.Text = "chart1";
            chart_KAS.Click += chart1_Click;
            // 
            // FormMein
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1194, 450);
            Controls.Add(chart_KAS);
            Controls.Add(Exacution);
            Controls.Add(Answer);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(dataGridView_KAS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMein";
            Text = "Спринт 6 | Таск 2 | Вариант 18 | Коневка А С";
            Load += FormMein_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView_KAS).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chart_KAS).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView_KAS;
        private GroupBox groupBox1;
        private Label label1;
        private GroupBox groupBox2;
        private Label label2;
        private DataGridViewTextBoxColumn X;
        private DataGridViewTextBoxColumn F;
        private TextBox Stop_KAS;
        private TextBox Start_KAS;
        private Label label3;
        private Button Answer;
        private Button Exacution;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_KAS;
    }
}
