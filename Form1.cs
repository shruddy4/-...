using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp10
{
    public partial class Form1 : Form
    {
        public class Student
        {
            public int ID { get; set; }
            public string Name { get; set; }

            public Student(int id, string name)
            {
                ID = id;
                Name = name;
            }

            public override string ToString()
            {
                return Name;
            }
        }

        List<Student> studGroup = new List<Student>();

        public Form1()
        {
            InitializeComponent();
            InitializeStudents();
            InitializeListBox();
        }

        private void InitializeStudents()
        {
            // Добавляем студентов согласно таблице
            studGroup.Add(new Student(111, "Иванов Саша"));
            studGroup.Add(new Student(222, "Петров Витя"));
            studGroup.Add(new Student(333, "Васильева Юля"));
            studGroup.Add(new Student(444, "Гришин Костя"));
        }

        private void InitializeListBox()
        {
            // Настраиваем ListBox
            listBox1.DisplayMember = "Name";
            listBox1.ValueMember = "ID";
            listBox1.DataSource = studGroup;

            // Выбираем первый элемент
            if (listBox1.Items.Count > 0)
                listBox1.SelectedIndex = 0;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Показываем ID студента
            if (listBox1.SelectedValue != null)
            {
                int selectedID = (int)listBox1.SelectedValue;
                MessageBox.Show($"ID выбранного студента: {selectedID}",
                              "Информация",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
            }
        }
    }
}
