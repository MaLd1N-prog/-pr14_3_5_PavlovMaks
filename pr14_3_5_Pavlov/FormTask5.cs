using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr14_3_5_Pavlov
{
    public partial class FormTask5 : Form
    {
        public FormTask5()
        {
            InitializeComponent();
        }

        private void btnLoadFirstFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Текстовые файлы|*.txt";
            openFile.Title = "Выберите файл с ФИО";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                txtFirstFile.Text = openFile.FileName;
            }
        }

        private void btnLoadSecondFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Текстовые файлы|*.txt";
            openFile.Title = "Выберите файл с возрастом и весом";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                txtSecondFile.Text = openFile.FileName;
            }
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFirstFile.Text) || string.IsNullOrEmpty(txtSecondFile.Text))
            {
                MessageBox.Show("Пожалуйста, выберите оба файла!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string[] fioLines = File.ReadAllLines(txtFirstFile.Text);
                string[] dataLines = File.ReadAllLines(txtSecondFile.Text);

                List<Person> people = new List<Person>();

                for (int i = 0; i < Math.Min(fioLines.Length, dataLines.Length); i++)
                {
                    if (string.IsNullOrWhiteSpace(fioLines[i]) ||
                        string.IsNullOrWhiteSpace(dataLines[i]))
                        continue;

                    string[] fioParts = fioLines[i].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    string[] dataParts = dataLines[i].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    if (fioParts.Length >= 3 && dataParts.Length >= 2)
                    {
                        Person person = new Person
                        {
                            LastName = fioParts[0],
                            FirstName = fioParts[1],
                            Patronymic = fioParts[2],
                            Age = int.Parse(dataParts[0]),
                            Weight = int.Parse(dataParts[1])
                        };
                        people.Add(person);
                    }
                }

               
                people = people.OrderBy(p => p.Age).ToList();

               
                var groups = people.GroupBy(p => p.LastName[0].ToString().ToUpper())
                                   .OrderBy(g => g.Key);

                string result = "=== Информация о людях ===\r\n";
                result += $"Всего людей: {people.Count}\r\n\r\n";

                foreach (var group in groups)
                {
                    result += $"╔════════════════════════════════════════╗\r\n";
                    result += $"║  Буква: {group.Key}";
                    result += new string(' ', 35 - 9 - group.Key.Length) + "║\r\n";
                    result += $"╠════════════════════════════════════════╣\r\n";

                    foreach (var person in group)
                    {
                        string info = $"{person.LastName} {person.FirstName} {person.Patronymic}";
                        string ageWeight = $"{person.Age} лет, {person.Weight} кг";
                        result += $"║ {info,-38} ║\r\n";
                        result += $"║ {ageWeight,-38} ║\r\n";
                        result += $"╠════════════════════════════════════════╣\r\n";
                    }
                    result += $"╚════════════════════════════════════════╝\r\n\r\n";
                }

                txtResult.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обработке файлов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtResult_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFirstFile.Clear();
            txtSecondFile.Clear();
            txtResult.Clear();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
