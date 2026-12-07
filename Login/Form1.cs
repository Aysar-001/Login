using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Login
{
    public partial class Form1 : Form
    {
        string id = "me";
        string pass = "1234";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void label6_Click(object sender, EventArgs e)
        {

        }


        private void label7_Click(object sender, EventArgs e)
        {
            textBox1.Focus();
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textBox2.Focus();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                login();
            }
        }

        private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form Registration = new Registration();
            Registration.ShowDialog();
            this.Hide();
            
        }
        public void login()
        {
            if (textBox1.Text == id)
            {
                if (textBox2.Text == pass)
                {
                    Form succesful_login = new Form();
                    succesful_login.ShowDialog();

                    this.Hide();

                }
                else
                {
                    
                    label5.Visible = false;
                }
                if (textBox2.Text == pass)
                {
                    if (textBox1.Text == id)
                    {
                        Form succesful_login = new Form();
                        succesful_login.ShowDialog();
                    }
                    else
                    {
                        label5 .Visible = true;
                        
                    }
                }


            }
            
            
        }


        private void button1_Click(object sender, EventArgs e)
        {
            string id = textBox1.Text;
            string pass = textBox2.Text;

            if (id == "User_ID" && pass == "Password")
            {
                Succesful_login nextform = new Succesful_login();
                nextform.ShowDialog();
            }

            else
            {
                label5.Visible = true;
                
            }




        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
     

    }
