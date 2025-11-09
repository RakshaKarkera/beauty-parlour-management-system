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
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            psales ps = new psales();
            ps.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Services s = new Services();
            s.Show();
            this.Hide();

        }

  

      

        private void button7_Click(object sender, EventArgs e)
        {
            Product p= new Product();
            p.Show();
            this.Hide();
        }

      
        

        


        private void button3_Click(object sender, EventArgs e)
        {
            Product p = new Product();
            p.Show();
            this.Hide();
        }

        

        private void button3_Click_1(object sender, EventArgs e)
        {
            Purchase p = new Purchase();
            p.Show();
            this.Hide();

        }

        

        private void button6_Click(object sender, EventArgs e)
        {
            Customer c = new Customer();
            c.Show();
            this.Hide();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            ssales ss = new ssales();
            ss.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AppointmentBooking a = new AppointmentBooking();
            a.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            login l = new login();
            l.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }


       
    }
}