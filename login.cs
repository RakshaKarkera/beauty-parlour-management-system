using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Beauty_parlour_management
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }


        private void login_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Enter the username");
            }
            else if (textBox2.Text == "")
            {
                MessageBox.Show("Enter the password");
            }
            else
            {
                SqlConnection con = new SqlConnection("Data Source=LAPTOP-RLJ3NAMQ;Initial Catalog=Beauty Parlour Management;Integrated Security=true");
                SqlCommand cmd = new SqlCommand("Select * from Login where username=@username and password=@password", con);
                cmd.Parameters.AddWithValue("@username", textBox1.Text);
                cmd.Parameters.AddWithValue("@password", textBox2.Text);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                            MessageBox.Show(" you are logged in successfully");
                            if (textBox1.Text == "Admin")
                            {
                                Home H = new Home();
                                H.Show();
                                this.Hide();
                            }
                    }
                }
                          else 
                            {

                                MessageBox.Show("username or password is invalid");
                            }
                        }


                    }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ResetPassword R = new ResetPassword();
            R.Show();
            this.Hide();
        }
    }
}


        

       


    




        
    