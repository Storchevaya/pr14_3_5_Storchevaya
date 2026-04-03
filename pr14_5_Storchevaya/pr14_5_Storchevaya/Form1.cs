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

namespace pr14_5_Storchevaya
{
    public partial class Form1 : Form
    {
        private string pathToFile1 = "";
        private string pathToFile2 = "";
        private List<Person> allPeople = new List<Person>();
        private List<Person> tempPeople1 = new List<Person>();
        private List<Person> tempPeople2 = new List<Person>();
        public Form1()
        {
            InitializeComponent();
            this.Text = "Задача 5 - Сортировка и группировка";
            button3.Enabled = false;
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
                    pathToFile1 = openFileDialog1.FileName;
                    tempPeople1.Clear();
                    listBox1.Items.Clear();
                    listBox1.Items.Add("ФАЙЛ С ФИО");
                    listBox1.Items.Add("");
                    string[] lines = File.ReadAllLines(pathToFile1);
                    foreach (string line in lines)
                    {
                        if (line.Trim() == "") continue;

                        string[] parts = line.Split(' ');

                        if (parts.Length != 3)
                        {
                            listBox1.Items.Add("Ошибка в строке: " + line);
                            continue;
                        }
                        Person person = new Person();
                        person.LastName = parts[0];
                        person.FirstName = parts[1];
                        person.Patronymic = parts[2];
                        tempPeople1.Add(person);
                        listBox1.Items.Add(person.LastName + " " + person.FirstName + " " + person.Patronymic);
                    }

                    listBox1.Items.Add("");
                    listBox1.Items.Add("Загружено: " + tempPeople1.Count + " человек");
                    listBox1.Items.Add("");
                    TryMergeData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialog1.Filter = "Текстовые файлы|*.txt";

                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    pathToFile2 = openFileDialog1.FileName;
                    tempPeople2.Clear();
                    listBox1.Items.Clear();
                    listBox1.Items.Add("ФАЙЛ С ВОЗРАСТОМ И ВЕСОМ");
                    listBox1.Items.Add("");
                    string[] lines = File.ReadAllLines(pathToFile2);
                    foreach (string line in lines)
                    {
                        if (line.Trim() == "") continue;
                        string[] parts = line.Split(' ');
                        if (parts.Length != 2)
                        {
                            listBox1.Items.Add("Ошибка в строке: " + line);
                            continue;
                        }
                        try
                        {
                            int age = Convert.ToInt32(parts[0]);
                            int weight = Convert.ToInt32(parts[1]);

                            Person person = new Person();
                            person.Age = age;
                            person.Weight = weight;

                            tempPeople2.Add(person);

                            listBox1.Items.Add("Возраст: " + age + " лет, вес: " + weight + " кг");
                        }
                        catch (FormatException)
                        {
                            listBox1.Items.Add("Ошибка в числовых данных: " + line);
                        }
                    }
                    listBox1.Items.Add("");
                    listBox1.Items.Add("Загружено: " + tempPeople2.Count + " человек");
                    listBox1.Items.Add("");
                    TryMergeData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
        private void TryMergeData()
        {
            if (tempPeople1.Count > 0 && tempPeople2.Count > 0)
            {
                allPeople.Clear();
                int max = Math.Min(tempPeople1.Count, tempPeople2.Count);

                for (int i = 0; i < max; i++)
                {
                    Person person = new Person();
                    person.LastName = tempPeople1[i].LastName;
                    person.FirstName = tempPeople1[i].FirstName;
                    person.Patronymic = tempPeople1[i].Patronymic;
                    person.Age = tempPeople2[i].Age;
                    person.Weight = tempPeople2[i].Weight;
                    allPeople.Add(person);
                }

                button3.Enabled = true;
                listBox1.Items.Add("Оба файла загружены!");
                listBox1.Items.Add("Объединено записей: " + allPeople.Count);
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

        private void button3_Click_1(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            try
            {
                if (allPeople.Count == 0)
                {
                    MessageBox.Show("Сначала загрузите оба файла!");
                    return;
                }
                var sorted = allPeople.OrderBy(p => p.Age).ToList();
                var grouped = sorted.GroupBy(p => char.ToUpper(p.LastName[0])).OrderBy(g => g.Key);
                listBox1.Items.Add("(отсортировано по возрасту, сгруппировано по первой букве фамилии)");
                listBox1.Items.Add("");
                foreach (var group in grouped)
                {
                    listBox1.Items.Add("Буква фамилии: " + group.Key);
                    foreach (Person person in group)
                    {
                        listBox1.Items.Add(person.LastName + " " + person.FirstName + " " + person.Patronymic +
                                          ", " + person.Age + " лет, " + person.Weight + " кг");
                    }
                    listBox1.Items.Add("");
                }
                listBox1.Items.Add("Всего: " + allPeople.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}
