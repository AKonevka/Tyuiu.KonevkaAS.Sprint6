using Tyuiu.KonevkaAS.Sprint6.Task1.V3.Lib;
namespace Tyuiu.KonevkaAS.Sprint6.Task1.V3
{
    partial class FormMain_KAS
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
            condition_KAS = new GroupBox();
            conditionText_KAS = new Label();
            DataEntry_KAS = new GroupBox();
            Stop_KAS = new TextBox();
            Start_KAS = new TextBox();
            StopText_KAS = new Label();
            StartText_KAS = new Label();
            return_KAS = new GroupBox();
            dataOutput_KAS = new TextBox();
            Reference_KAS = new Button();
            execute_KAS = new Button();
            condition_KAS.SuspendLayout();
            DataEntry_KAS.SuspendLayout();
            return_KAS.SuspendLayout();
            SuspendLayout();
            // 
            // condition_KAS
            // 
            condition_KAS.Controls.Add(conditionText_KAS);
            condition_KAS.Location = new Point(24, 33);
            condition_KAS.Name = "condition_KAS";
            condition_KAS.Size = new Size(535, 323);
            condition_KAS.TabIndex = 0;
            condition_KAS.TabStop = false;
            condition_KAS.Text = "Условие";
            condition_KAS.Enter += groupBox1_Enter;
            // 
            // conditionText_KAS
            // 
            conditionText_KAS.AutoSize = true;
            conditionText_KAS.Location = new Point(15, 24);
            conditionText_KAS.Name = "conditionText_KAS";
            conditionText_KAS.Size = new Size(200, 20);
            conditionText_KAS.TabIndex = 0;
            conditionText_KAS.Text = "Протабулировать функцию";
            conditionText_KAS.Click += label1_Click;
            // 
            // DataEntry_KAS
            // 
            DataEntry_KAS.Controls.Add(Stop_KAS);
            DataEntry_KAS.Controls.Add(Start_KAS);
            DataEntry_KAS.Controls.Add(StopText_KAS);
            DataEntry_KAS.Controls.Add(StartText_KAS);
            DataEntry_KAS.Location = new Point(26, 362);
            DataEntry_KAS.Name = "DataEntry_KAS";
            DataEntry_KAS.Size = new Size(332, 82);
            DataEntry_KAS.TabIndex = 1;
            DataEntry_KAS.TabStop = false;
            DataEntry_KAS.Text = "groupBox1";
            // 
            // Stop_KAS
            // 
            Stop_KAS.Location = new Point(183, 49);
            Stop_KAS.Name = "Stop_KAS";
            Stop_KAS.Size = new Size(130, 27);
            Stop_KAS.TabIndex = 3;
            Stop_KAS.TextChanged += Stop_KAS_TextChanged;
            // 
            // Start_KAS
            // 
            Start_KAS.Location = new Point(43, 49);
            Start_KAS.Multiline = true;
            Start_KAS.Name = "Start_KAS";
            Start_KAS.Size = new Size(114, 27);
            Start_KAS.TabIndex = 2;
            // 
            // StopText_KAS
            // 
            StopText_KAS.AutoSize = true;
            StopText_KAS.Location = new Point(183, 23);
            StopText_KAS.Name = "StopText_KAS";
            StopText_KAS.Size = new Size(94, 20);
            StopText_KAS.TabIndex = 1;
            StopText_KAS.Text = "Конец шага:";
            // 
            // StartText_KAS
            // 
            StartText_KAS.AutoSize = true;
            StartText_KAS.Location = new Point(54, 23);
            StartText_KAS.Name = "StartText_KAS";
            StartText_KAS.Size = new Size(88, 20);
            StartText_KAS.TabIndex = 0;
            StartText_KAS.Text = "Старт шага:";
            StartText_KAS.Click += label1_Click_1;
            // 
            // return_KAS
            // 
            return_KAS.Controls.Add(dataOutput_KAS);
            return_KAS.Location = new Point(595, 33);
            return_KAS.Name = "return_KAS";
            return_KAS.Size = new Size(350, 405);
            return_KAS.TabIndex = 2;
            return_KAS.TabStop = false;
            return_KAS.Text = "Вывод данных";
            // 
            // dataOutput_KAS
            // 
            dataOutput_KAS.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataOutput_KAS.Location = new Point(18, 33);
            dataOutput_KAS.Multiline = true;
            dataOutput_KAS.Name = "dataOutput_KAS";
            dataOutput_KAS.ReadOnly = true;
            dataOutput_KAS.ScrollBars = ScrollBars.Vertical;
            dataOutput_KAS.Size = new Size(326, 332);
            dataOutput_KAS.TabIndex = 0;
            dataOutput_KAS.TextChanged += dataOutput_KAS_TextChanged;
            // 
            // Reference_KAS
            // 
            Reference_KAS.BackColor = SystemColors.ActiveCaption;
            Reference_KAS.Location = new Point(381, 387);
            Reference_KAS.Name = "Reference_KAS";
            Reference_KAS.Size = new Size(108, 49);
            Reference_KAS.TabIndex = 3;
            Reference_KAS.TabStop = false;
            Reference_KAS.Text = "Справка";
            Reference_KAS.UseVisualStyleBackColor = false;
            Reference_KAS.Click += Reference_KAS_Click;
            // 
            // execute_KAS
            // 
            execute_KAS.BackColor = SystemColors.MenuHighlight;
            execute_KAS.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            execute_KAS.Location = new Point(495, 382);
            execute_KAS.Name = "execute_KAS";
            execute_KAS.Size = new Size(97, 60);
            execute_KAS.TabIndex = 4;
            execute_KAS.Text = "Выполнить";
            execute_KAS.UseVisualStyleBackColor = false;
            execute_KAS.Click += execute_KAS_Click;
            // 
            // FormMain_KAS
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(976, 450);
            Controls.Add(execute_KAS);
            Controls.Add(Reference_KAS);
            Controls.Add(return_KAS);
            Controls.Add(DataEntry_KAS);
            Controls.Add(condition_KAS);
            Name = "FormMain_KAS";
            Text = "Спринт 6 | Таск 1 | Вариант 3 | Коневка А С";
            condition_KAS.ResumeLayout(false);
            condition_KAS.PerformLayout();
            DataEntry_KAS.ResumeLayout(false);
            DataEntry_KAS.PerformLayout();
            return_KAS.ResumeLayout(false);
            return_KAS.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox condition_KAS;
        private Label conditionText_KAS;
        private GroupBox DataEntry_KAS;
        private Label StartText_KAS;
        private TextBox Stop_KAS;
        private TextBox Start_KAS;
        private Label StopText_KAS;
        private GroupBox return_KAS;
        private TextBox dataOutput_KAS;
        private Button Reference_KAS;
        private Button execute_KAS;
    }
}
