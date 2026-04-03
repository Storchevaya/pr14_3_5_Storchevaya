using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr14_3_Storchevaya
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Задача 3 - Очередь чисел";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            try
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("Введите число!", "Ошибка");
                    return;
                }

                int n = Convert.ToInt32(textBox1.Text);

                if (n <= 0)
                {
                    MessageBox.Show("Введите число больше 0!", "Ошибка");
                    return;
                }
                Queue<int> queue = new Queue<int>();

                for (int i = 1; i <= n; i++)
                {
                    queue.Enqueue(i);
                }

                listBox1.Items.Add("Очередь заполнена числами от 1 до " + n);
                listBox1.Items.Add("Извлечение элементов:");
                while (queue.Count > 0)
                {
                    int number = queue.Dequeue();
                    listBox1.Items.Add("Извлечено: " + number + ", осталось: " + queue.Count);
                }
                listBox1.Items.Add("");
                listBox1.Items.Add("Очередь пуста: " + (queue.Count == 0));
            }
            catch (FormatException)
            {
                MessageBox.Show("Введите целое число!", "Ошибка");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка");
            }
        }
    }
}
