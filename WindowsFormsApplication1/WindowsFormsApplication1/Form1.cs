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


namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            panelLogin.Visible = true;
            panelBook.Visible = false;
            panelMember.Visible = false;
            panelLoan.Visible = false;
            panelSearch.Visible = false;
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "admin" && textBox2.Text == "1234")
            {
                panelLogin.Visible = false;
                panelBook.Visible = true; // بعد از ورود پنل کتاب نمایش داده شود
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            File.AppendAllText("books.txt",
       textBox3.Text + "|" + textBox4.Text + Environment.NewLine);
            textBox3.Clear();
            textBox4.Clear();

            panelBook.Visible = false;
            panelLoan.Visible = true; // بعد از ثبت کتاب پنل امانت باز شود

        }

        private void button3_Click(object sender, EventArgs e)
        {

            File.AppendAllText("members.txt",
               textBox6.Text + "|" + textBox5.Text + Environment.NewLine);
            textBox6.Clear();
            textBox5.Clear();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            File.AppendAllText("loans.txt",
          textBox8.Text + "|" +
          textBox7.Text + "|" +
          dateTimePicker2.Value.ToShortDateString() + "|" +
          dateTimePicker1.Value.ToShortDateString() + Environment.NewLine);

            // پاک کردن تکس‌باکس‌ها
            textBox8.Clear();
            textBox7.Clear();

            // رفتن به پنل بعدی (جستجو یا پنل بعدی که میخوای نمایش بدی)
            panelLoan.Visible = false;      // پنل فعلی مخفی شود
            panelSearch.Visible = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            foreach (string line in File.ReadAllLines("books.txt"))
            {
                if (line.Contains(textBox9.Text))
                    listBox1.Items.Add(line);
            }
        }

        private void panelLogin_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
