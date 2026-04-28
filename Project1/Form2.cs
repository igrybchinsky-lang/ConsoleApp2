using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
namespace Project1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void bSave_Click(object sender, EventArgs e)
        {
            // Check if any of the textboxes is empty
            if (string.IsNullOrWhiteSpace(tb1.Text) ||
                string.IsNullOrWhiteSpace(tb2.Text) ||
                string.IsNullOrWhiteSpace(tb3.Text) ||
                string.IsNullOrWhiteSpace(tb4.Text) ||
                string.IsNullOrWhiteSpace(tb5.Text) ||
                string.IsNullOrWhiteSpace(tb6.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }

            // Check if any textbox contains the ';' symbol
            if (tb1.Text.Contains(';') ||
                tb2.Text.Contains(';') ||
                tb3.Text.Contains(';') ||
                tb4.Text.Contains(';') ||
                tb5.Text.Contains(';') ||
                tb6.Text.Contains(';'))
            {
                MessageBox.Show("Please avoid using the ';' symbol in any field.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Stop further execution if ';' symbol is found
            }

            // Continue with saving data if all textboxes have valid content
            FileStream fs = new FileStream("Students.txt", FileMode.Append, FileAccess.Write);
            StreamWriter sw = new StreamWriter(fs);

            //Puts the text in the textfile seperated with ;
            sw.WriteLine($"{tb1.Text} ; {tb2.Text} ; {tb3.Text} ; {tb4.Text} ; {tb5.Text} ; {tb6.Text}");

            // Clear the textboxes after savingg
            tb1.Clear();
            tb2.Clear();
            tb3.Clear();
            tb4.Clear();
            tb5.Clear();
            tb6.Clear();

            sw.Close();
            fs.Close();
            MessageBox.Show("File Saved!");
        }


        private void tbCancel_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            this.Hide();
            f1.ShowDialog();
            this.Close();
        }

        private void tb1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
