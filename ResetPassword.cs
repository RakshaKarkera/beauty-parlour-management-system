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
    public partial class ResetPassword : Form
    {
        public ResetPassword()
        {
            InitializeComponent();
        }

        private void ResetPassword_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-RLJ3NAMQ;Initial Catalog=Beauty Parlour Management;Integrated Security=true");
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from login where username=@username AND password = @password", con);
            cmd.Parameters.AddWithValue("@username", textBox1.Text);
            cmd.Parameters.AddWithValue("@password", textBox2.Text);
           
            SqlDataReader dr = cmd.ExecuteReader();       
            if (dr.Read())
            {
                MessageBox.Show("success....");                                     
                panel1.Visible = true;
            }
            else
            {
                MessageBox.Show("Password does not Match");
            }
            dr.Close();
            con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (txtnew.Text == txtconfirm.Text)
            {
                SqlConnection con = new SqlConnection("Data Source=LAPTOP-RLJ3NAMQ;Initial Catalog=Beauty Parlour Management;Integrated Security=true");
                con.Open();
                SqlCommand cmd = new SqlCommand("update login set password= @newPassword WHERE username = @username", con);
                cmd.Parameters.AddWithValue("@newPassword",txtnew.Text);
                cmd.Parameters.AddWithValue("@username", textBox1.Text);
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Password Changed succesfully..");
                 login L = new login();
                 L.Show();
                 this.Hide();
            }
            else
            {
                MessageBox.Show("Password Does not match");
            }
        }    
    }
}
