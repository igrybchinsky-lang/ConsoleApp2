using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;



namespace Project1
{
    public partial class Form3 : Form
    {
        List<Student> students = new List<Student>();
        int indexShow = 0;
        public Form3()
        {
            InitializeComponent();
        }

        private void btBack_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            this.Hide();
            f1.ShowDialog();
            this.Close();
        }
        private void ShowStudent()
        {
            lblscore.Text = $"{indexShow + 1}/{students.Count}";

            labelName.Text = students[indexShow].Name;
            labelLastName.Text = students[indexShow].LastName;
            labelFatherName.Text = students[indexShow].FatherName;
            labelDateOfBirth.Text = students[indexShow].DateOfBirth;
            labelJoinDate.Text = students[indexShow].JoinDate;
            labelNationality.Text = students[indexShow].Nationality;

            if (indexShow >= students.Count-1)
            {

                btnNext.Enabled = false;

            }
            if (indexShow == 0)
            {

                btnPrev.Enabled = false;

            }
           
        }
        private void button2_Click(object sender, EventArgs e)
        {

            indexShow++;
            ShowStudent();
            btnPrev.Enabled = true;

        }
        private void button1_Click(object sender, EventArgs e)
        {

            indexShow--;
            ShowStudent();
            btnNext.Enabled = true;

        }
        private void label9_Click(object sender, EventArgs e)
        {

        }
        private void Form3_Load_1(object sender, EventArgs e)
        {
            FileStream fs = new FileStream("Students.txt", FileMode.Open, FileAccess.Read);
            StreamReader st = new StreamReader(fs);
            while (!st.EndOfStream)
            {
                string line = st.ReadLine();
                string[] splittedLine = line.Split(';');
                Student s = new Student(splittedLine[0], splittedLine[1], splittedLine[2], splittedLine[3],
                splittedLine[4], splittedLine[5]);
                students.Add(s);
            }
            st.Close();
            fs.Close();
            ShowStudent();
                  
        }
        private void lbcount_Click(object sender, EventArgs e)
        {

        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            if (students.Count > 0)
            {
                // Remove the student at the current index
                students.RemoveAt(indexShow);

                // Adjust the indexShow if it goes beyond the bounds of the list
                if (indexShow >= students.Count)
                    indexShow--;

                // Display the updated student
                ShowStudent();

                // Enable/disable navigation buttons based on the updated index
                btnNext.Enabled = indexShow < students.Count - 1;
                btnPrev.Enabled = indexShow > 0;

                // Save the updated list of students back to the file
                SaveStudentsToFile();
            }
            else
            {
                MessageBox.Show("There are no students to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveStudentsToFile()
        {
            // Save the updated list of students back to the file
            FileStream fs = new FileStream("Students.txt", FileMode.Create, FileAccess.Write);
            StreamWriter sw = new StreamWriter(fs);

            foreach (Student student in students)
            {
                sw.WriteLine($"{student.Name};{student.LastName};{student.FatherName};" +
                             $"{student.DateOfBirth};{student.JoinDate};{student.Nationality}");
            }

            sw.Close();
            fs.Close();
        }

    }
}
