namespace MOPR5_Pareto_Narrowing
{
    public partial class Form1 : Form
    {

        Random rnd = new Random();
        int[,] myArr = new int[6, 10];
        int[] w_arr = new int[10];
        double[] val_arr = new double[6];
        double value = 0.0;
        int max_crit = 0, 
            count_crit = 0,
            count_prog = 0;

        public Form1()
        {
            InitializeComponent();
            GenArray();
            dataGridViewPareto.RowCount = 6;
            dataGridViewPareto1.RowCount = 6;
            for (int i = 0; i < 6; i++)
            {
                dataGridViewPareto.Rows[i].Cells[0].Value = "Вариант №" + Convert.ToString(i + 1);
                dataGridViewPareto1.Rows[i].Cells[0].Value = "Вариант №" + Convert.ToString(i + 1);
            }
            ShowArray();
            ShowArray1();
        }

        public void ShowArray()
        {
            // 1 колонка для заголовка + 10 колонок для критериев = 11
            dataGridViewPareto.ColumnCount = 11;

            for (int i = 0; i < 6; i++)
            {
                // По желанию: подписываем самую первую ячейку строки
                dataGridViewPareto.Rows[i].Cells[0].Value = "Строка " + (i + 1);

                for (int j = 0; j < 10; j++)
                {
                    dataGridViewPareto.Rows[i].Cells[j + 1].Value = myArr[i, j];
                }
            }

            //for (int i = 0; i < 6; i++)
            //{
            //    for (int j = 0; j < 10; j++)
            //    {
            //        dataGridViewPareto.Rows[i].Cells[j + 1].Value = myArr[i, j];
            //    }
            //}
        }

        public void ShowArray1()
        {
            // 1 колонка для заголовка + 10 колонок для критериев = 11
            dataGridViewPareto1.ColumnCount = 11;

            for (int i = 0; i < 6; i++)
            {
                // По желанию: подписываем самую первую ячейку строки
                dataGridViewPareto1.Rows[i].Cells[0].Value = "Строка " + (i + 1);

                for (int j = 0; j < 10; j++)
                {
                    dataGridViewPareto1.Rows[i].Cells[j + 1].Value = myArr[i, j];
                }
            }

            //for (int i = 0; i < 6; i++)
            //{
            //    for (int j = 0; j < 10; j++)
            //    {
            //        dataGridViewPareto1.Rows[i].Cells[j + 1].Value = myArr[i, j];
            //    }
            //}
        }

        public void GenArray()
        {
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    myArr[i, j] = rnd.Next(1,10);
                }
            }
        }

        public void ReadArray()
        {
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    myArr[i, j] = Convert.ToInt32(dataGridViewPareto.Rows[i].Cells[j + 1].Value);
                }
            }
        }
        public void ReadArray1()
        {
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    myArr[i, j] = Convert.ToInt32(dataGridViewPareto1.Rows[i].Cells[j + 1].Value);
                }
            }
        }

        public bool CompareArray(int[] arr1, int[] arr2)
        {
            int count = 0;
            for (int n = 0; n < arr1.Length; n++)
            {
                if (arr1[n] > arr2[n]) count++;
            }
            if (count == arr1.Length) return true;
            else return false;
        }

        public void FillArray(int[] arr3, int size, int arr_row)
        {
            for (int i = 0; i < size; i++) arr3[i] = myArr[arr_row, i];
        }

        public void ZeroArray(int size_row, int arr_row)
        {
            for (int i = 0; i < size_row; i++) myArr[arr_row, i] = 0;
        }

        public void BestResult()
        {
            label_Result.Text = string.Empty;
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (myArr[i, j] != 0)
                    {
                        if (i == 6) label_Result.Text += "Вариант №" + Convert.ToString(i + 1);
                        else label_Result.Text += "Вариант №" + Convert.ToString(i + 1) + " , ";
                        j = 10;
                    }
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button_array_Click(object sender, EventArgs e)
        {
            GenArray();
            ShowArray();
            ShowArray1(); 
        }

        private void button_calculate_Click(object sender, EventArgs e)
        {
            ShowArray1();
        }

        private void button_narrowing55_Click(object sender, EventArgs e)
        {
            ReadArray();
            int wk = Convert.ToInt32(textBox_maxParam.Text);
            wk--;
            double w_j = 1;
            double w_i;
            double q = Convert.ToDouble(textBox_coef.Text);
            w_i = Math.Round((w_j - (q * w_j)) / (q), 4);
            max_crit = Convert.ToInt32(textBox_maxParam.Text);
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (myArr[i, j] == 0)
                    {
                        count_crit += 1;
                    }
                }
                if (count_crit != 10)
                {
                    if (max_crit == 1)
                        for (int j = 1; j < 10; j++)
                        {
                            myArr[i,j] = Convert.ToInt32(myArr[i, wk] * w_j + w_i * myArr[i,j]);
                        }
                    else
                    {
                        for (int j = 0; j < 10; j++)
                        {
                            if (j == max_crit - 1) 
                            { 
                                continue; 
                            }
                            myArr[i, j] = Convert.ToInt32(myArr[i, wk] * w_j + w_i * myArr[i, j]);
                        }
                    }
                    count_crit = 0;
                }
                label_wi.Text = Convert.ToString(w_i);
                label_wj.Text = Convert.ToString(w_j);
                label_Result.Text = "Нажмите ввод.";
                ShowArray1();
            }
        }

        private void button_narrowing56_Click(object sender, EventArgs e)
        {
            ReadArray();
            int wk = Convert.ToInt32(textBox_maxParam.Text);
            wk--;
            double q = Convert.ToDouble(textBox_coef.Text);
            max_crit = Convert.ToInt32(textBox_maxParam.Text);

            for (int i = 0; i < 6; i++)
            { 
                for (int j = 0; j < 10; j++)
                {
                    if (myArr[i,j] == 0)
                    {
                        count_crit += 1;
                    }
                }
                if (count_crit != 10)
                {
                    if (max_crit == 1)
                        for (int j = 1; j < 10; j++)
                        {
                            myArr[i, j] = Convert.ToInt32(myArr[i, wk] * q + (1-q) * myArr[i, j]);
                        }
                    else
                    {
                        for (int j = 0; j < 10; j++)
                        {
                            if (j == max_crit - 1) continue;
                            myArr[i, j] = Convert.ToInt32(myArr[i, wk] * q + (1-q) * myArr[i, j]);
                        }
                    }
                    count_crit = 0;
                }
            }
            label_wi.Text = "wi";
            label_wj.Text = "wj";
            label_Result.Text = "Нажмите ввод.";
            ShowArray1();
        }
    }
}
