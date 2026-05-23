namespace MOPR5_Pareto_Narrowing
{
    partial class Form1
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
            dataGridViewPareto1 = new DataGridView();
            dataGridViewPareto = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label_wi = new Label();
            label_Result = new Label();
            label_wj = new Label();
            button_narrowing55 = new Button();
            button_narrowing56 = new Button();
            button_array = new Button();
            button_calculate = new Button();
            button5 = new Button();
            textBox_coef = new TextBox();
            textBox_maxParam = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPareto1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPareto).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewPareto1
            // 
            dataGridViewPareto1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPareto1.Location = new Point(10, 380);
            dataGridViewPareto1.Name = "dataGridViewPareto1";
            dataGridViewPareto1.Size = new Size(925, 320);
            dataGridViewPareto1.TabIndex = 0;
            // 
            // dataGridViewPareto
            // 
            dataGridViewPareto.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPareto.Location = new Point(12, 12);
            dataGridViewPareto.Name = "dataGridViewPareto";
            dataGridViewPareto.Size = new Size(926, 320);
            dataGridViewPareto.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(383, 351);
            label1.Name = "label1";
            label1.Size = new Size(203, 15);
            label1.TabIndex = 2;
            label1.Text = "Массив после обнуления значений";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 709);
            label2.Name = "label2";
            label2.Size = new Size(110, 15);
            label2.TabIndex = 3;
            label2.Text = "Важный критерий:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(471, 709);
            label3.Name = "label3";
            label3.Size = new Size(260, 15);
            label3.TabIndex = 4;
            label3.Text = "Коэффициент относительной влажности (0:1)";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(10, 760);
            label4.Name = "label4";
            label4.Size = new Size(41, 15);
            label4.TabIndex = 5;
            label4.Text = "Ответ:";
            // 
            // label_wi
            // 
            label_wi.AutoSize = true;
            label_wi.Location = new Point(13, 785);
            label_wi.Name = "label_wi";
            label_wi.Size = new Size(22, 15);
            label_wi.TabIndex = 6;
            label_wi.Text = "wi:";
            // 
            // label_Result
            // 
            label_Result.AutoSize = true;
            label_Result.Location = new Point(82, 760);
            label_Result.Name = "label_Result";
            label_Result.Size = new Size(38, 15);
            label_Result.TabIndex = 7;
            label_Result.Text = "label6";
            // 
            // label_wj
            // 
            label_wj.AutoSize = true;
            label_wj.Location = new Point(82, 785);
            label_wj.Name = "label_wj";
            label_wj.Size = new Size(25, 15);
            label_wj.TabIndex = 8;
            label_wj.Text = "wj: ";
            // 
            // button_narrowing55
            // 
            button_narrowing55.Location = new Point(232, 706);
            button_narrowing55.Name = "button_narrowing55";
            button_narrowing55.Size = new Size(105, 23);
            button_narrowing55.TabIndex = 9;
            button_narrowing55.Text = "Сужение (5.5)";
            button_narrowing55.UseVisualStyleBackColor = true;
            button_narrowing55.Click += button_narrowing55_Click;
            // 
            // button_narrowing56
            // 
            button_narrowing56.Location = new Point(343, 706);
            button_narrowing56.Name = "button_narrowing56";
            button_narrowing56.Size = new Size(105, 23);
            button_narrowing56.TabIndex = 10;
            button_narrowing56.Text = "Сужение (5.6)";
            button_narrowing56.UseVisualStyleBackColor = true;
            button_narrowing56.Click += button_narrowing56_Click;
            // 
            // button_array
            // 
            button_array.Location = new Point(828, 752);
            button_array.Name = "button_array";
            button_array.Size = new Size(93, 23);
            button_array.TabIndex = 11;
            button_array.Text = "Массив";
            button_array.UseVisualStyleBackColor = true;
            button_array.Click += button_array_Click;
            // 
            // button_calculate
            // 
            button_calculate.Location = new Point(828, 781);
            button_calculate.Name = "button_calculate";
            button_calculate.Size = new Size(93, 23);
            button_calculate.TabIndex = 12;
            button_calculate.Text = "Вычислить";
            button_calculate.UseVisualStyleBackColor = true;
            button_calculate.Click += button_calculate_Click;
            // 
            // button5
            // 
            button5.Location = new Point(846, 343);
            button5.Name = "button5";
            button5.Size = new Size(75, 23);
            button5.TabIndex = 13;
            button5.Text = "Выход";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // textBox_coef
            // 
            textBox_coef.Location = new Point(737, 706);
            textBox_coef.Name = "textBox_coef";
            textBox_coef.Size = new Size(100, 23);
            textBox_coef.TabIndex = 14;
            // 
            // textBox_maxParam
            // 
            textBox_maxParam.Location = new Point(126, 706);
            textBox_maxParam.Name = "textBox_maxParam";
            textBox_maxParam.Size = new Size(100, 23);
            textBox_maxParam.TabIndex = 15;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(949, 823);
            Controls.Add(textBox_maxParam);
            Controls.Add(textBox_coef);
            Controls.Add(button5);
            Controls.Add(button_calculate);
            Controls.Add(button_array);
            Controls.Add(button_narrowing56);
            Controls.Add(button_narrowing55);
            Controls.Add(label_wj);
            Controls.Add(label_Result);
            Controls.Add(label_wi);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridViewPareto);
            Controls.Add(dataGridViewPareto1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridViewPareto1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPareto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewPareto1;
        private DataGridView dataGridViewPareto;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label_wi;
        private Label label_Result;
        private Label label_wj;
        private Button button_narrowing55;
        private Button button_narrowing56;
        private Button button_array;
        private Button button_calculate;
        private Button button5;
        private TextBox textBox_coef;
        private TextBox textBox_maxParam;
    }
}
