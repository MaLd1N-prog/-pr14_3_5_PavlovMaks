using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr14_3_5_Pavlov
{
    public partial class FormTask4 : Form
    {
        public FormTask4()
        {
            InitializeComponent();
        }

        private void btnLoadFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Текстовые файлы|*.txt|Все файлы|*.*";
            openFile.Title = "Выберите файл с данными о людях";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string[] lines = File.ReadAllLines(openFile.FileName);
                    List<Person> young = new List<Person>();
                    List<Person> old = new List<Person>();

                    foreach (string line in lines)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        string[] parts = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 5)
                        {
                            Person person = new Person
                            {
                                LastName = parts[0],
                                FirstName = parts[1],
                                Patronymic = parts[2],
                                Age = int.Parse(parts[3]),
                                Weight = int.Parse(parts[4])
                            };

                            if (person.Age < 40)
                                young.Add(person);
                            else
                                old.Add(person);
                        }
                    }

                    string result = "=== Люди младше 40 лет ===\r\n\r\n";
                    if (young.Count == 0)
                        result += "Нет людей младше 40 лет\r\n";

                    foreach (var p in young)
                    {
                        result += $"{p.LastName} {p.FirstName} {p.Patronymic}\r\n";
                        result += $"Возраст: {p.Age} лет, Вес: {p.Weight} кг\r\n\r\n";
                    }

                    result += "=== Люди 40 лет и старше ===\r\n\r\n";
                    if (old.Count == 0)
                        result += "Нет людей 40 лет и старше\r\n";

                    foreach (var p in old)
                    {
                        result += $"{p.LastName} {p.FirstName} {p.Patronymic}\r\n";
                        result += $"Возраст: {p.Age} лет, Вес: {p.Weight} кг\r\n\r\n";
                    }

                    txtResult.Text = result;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при чтении файла: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtResult.Clear();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
