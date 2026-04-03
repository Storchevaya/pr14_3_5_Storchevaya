using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr14_4_Storchevaya
{
    public partial class Form1 : Form
    {
        private string filePath = "";
        private List<Person> allPeople = new List<Person>();
        public Form1()
        {
            InitializeComponent();
            this.Text = "Задача 4 - Фильтрация людей";
            button2.Enabled = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialog1.Filter = "Текстовые файлы|*.txt";

                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    filePath = openFileDialog1.FileName;
                    button2.Enabled = true;
                    MessageBox.Show("Загружен файл: " + Path.GetFileName(filePath));
                    string[] lines = File.ReadAllLines(filePath);
                    foreach (string line in lines)
                    {
                        if (line.Trim() == "") continue;

                        string[] parts = line.Split(' ');

                        if (parts.Length != 5)
                        {
                            listBox1.Items.Add("Ошибка в строке: " + line);
                            continue;
                        }

                        try
                        {
                            int age = Convert.ToInt32(parts[3]);
                            int weight = Convert.ToInt32(parts[4]);
                            Person person = new Person();
                            person.LastName = parts[0];
                            person.FirstName = parts[1];
                            person.Patronymic = parts[2];
                            person.Age = age;
                            person.Weight = weight;
                            allPeople.Add(person);
                            listBox1.Items.Add(person.LastName + " " + person.FirstName + " " + person.Patronymic +
                                              ", " + person.Age + " лет, вес: " + person.Weight + " кг");
                        }
                        catch (FormatException)
                        {
                            listBox1.Items.Add("Ошибка в числовых данных: " + line);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            try
            {
                if (!File.Exists(filePath))
                {
                    MessageBox.Show("Файл не найден!");
                    return;
                }

                string[] lines = File.ReadAllLines(filePath);
                List<Person> people = new List<Person>();

                foreach (string line in lines)
                {
                    if (line.Trim() == "") continue;

                    string[] parts = line.Split(' ');

                    if (parts.Length != 5)
                    {
                        listBox1.Items.Add("Ошибка в строке: " + line);
                        continue;
                    }

                    int age = Convert.ToInt32(parts[3]);
                    int weight = Convert.ToInt32(parts[4]);

                    Person person = new Person();
                    person.LastName = parts[0];
                    person.FirstName = parts[1];
                    person.Patronymic = parts[2];
                    person.Age = age;
                    person.Weight = weight;

                    people.Add(person);
                }

                if (people.Count == 0)
                {
                    listBox1.Items.Add("Нет данных для отображения");
                    return;
                }
                Queue<Person> young = new Queue<Person>();
                Queue<Person> others = new Queue<Person>();

                foreach (Person person in people)
                {
                    if (person.Age < 40)
                        young.Enqueue(person);
                    else
                        others.Enqueue(person);
                }

                listBox1.Items.Add("ЛЮДИ МЛАДШЕ 40 ЛЕТ");
                listBox1.Items.Add("");

                while (young.Count > 0)
                {
                    Person person = young.Dequeue();
                    listBox1.Items.Add(person.LastName + " " + person.FirstName + " " + person.Patronymic +
                                      ", " + person.Age + " лет, вес: " + person.Weight + " кг");
                }

                listBox1.Items.Add("");
                listBox1.Items.Add("ОСТАЛЬНЫЕ ЛЮДИ");
                listBox1.Items.Add("");

                while (others.Count > 0)
                {
                    Person person = others.Dequeue();
                    listBox1.Items.Add(person.LastName + " " + person.FirstName + " " + person.Patronymic +
                                      ", " + person.Age + " лет, вес: " + person.Weight + " кг");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Ошибка в формате числовых данных!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
        class Person
        {
            public string LastName;
            public string FirstName;
            public string Patronymic;
            public int Age;
            public int Weight;
        }
    }
}
