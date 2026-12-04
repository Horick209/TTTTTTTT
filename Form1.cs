using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        string name1, name2;
        int flag1;
        int x1, x2;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label1.Text = "0";
            label2.Text = "0";
            label3.Text = "";

            pictureBox1.Left = 1;
            pictureBox2.Left = 1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show("Имя не введено!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                flag1 = 1;
                timer1.Start(); 
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text = "0";
            label2.Text = "0";
            label3.Text = "";
            pictureBox1.Left = 1;
            pictureBox2.Left = 1;
            flag1 = 0;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            name1 = textBox1.Text;
            name2 = textBox2.Text;

            if (flag1 != 0)
            {
                Random md = new Random(); 
                int count = md.Next(8); 
                x1 += count; 
                label1.Text = x1.ToString(); 
                pictureBox1.Left = x1; 
                count = md.Next(8);
                x2 += count;
                label2.Text = x2.ToString();
                pictureBox2.Left = x2;

                if (x1 >= 676 || x2 >= 676) 
                {
                    flag1 = 0;

                    if (x1 >=676)
                    {
                        label3.Text = $"Игрок {name1} победил!";
                    }
                    else if (x2 >= 676)
                    {
                        label3.Text = $"Игрок {name2} победил!";
                    }
                }
            }
        }
    }
}