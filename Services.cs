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
    public partial class Services : Form
    {
        SqlConnection con = new SqlConnection("Data Source=LAPTOP-RLJ3NAMQ;Initial Catalog=Beauty Parlour Management;Integrated Security=True");

        public Services()
        {
            InitializeComponent();
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "")
            {
                MessageBox.Show("Enter all the Fields");
            }
            else
            {
                int SId = int.Parse(textBox1.Text);
                if (IsSIdExists(SId))
                {
                    MessageBox.Show("ID already exists");
                }
                else
                {
                    con.Open();
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "insert into Services Values('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "')";
                    cmd.ExecuteNonQuery();
                    con.Close();
                    textBox1.Text = "";
                    textBox2.Text = "";
                    textBox3.Text = "";
                    disp_data();

                    MessageBox.Show("Record inserted successfully");
                }
            }
        }

        private bool IsSIdExists(int SId)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-RLJ3NAMQ;Initial Catalog=Beauty Parlour Management;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Services WHERE SId = @SId", con);
            cmd.Parameters.AddWithValue("@SId", SId);
            int count = (int)cmd.ExecuteScalar();
            con.Close();
            return count > 0;
        }

        public void disp_data()
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from Services";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();
        }

        private void Services_Load(object sender, EventArgs e)
        {
            disp_data();
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "delete from Services where SName='" + textBox2.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();
            disp_data();
            MessageBox.Show("Record deleted successfully");
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("update Services set SName=@SName,Price =@Price where SId=@SId ", con);
            con.Open();
            cmd.Parameters.AddWithValue("@SId", int.Parse(textBox1.Text));
            cmd.Parameters.AddWithValue("@SName", textBox2.Text);
            cmd.Parameters.AddWithValue("@Price", double.Parse(textBox3.Text));
            cmd.ExecuteNonQuery();
            con.Close();
            disp_data();
            MessageBox.Show("Record Successfully Updated");
        }
        
        private void btn_search_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from Services where SName='" + textBox2.Text + "'";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
            }
            else
            {
                MessageBox.Show("Service not found");
            }
            con.Close();
        }

        private void btn_display_Click(object sender, EventArgs e)
        {
            disp_data();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }

        
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Home H = new Home();
            H.Show();
            this.Hide();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];
                textBox1.Text = row.Cells["SId"].Value.ToString();
                textBox2.Text = row.Cells["SName"].Value.ToString();
                textBox3.Text = row.Cells["Price"].Value.ToString();
            }
        }
        
        private void btnappointment_Click(object sender, EventArgs e)
        {
            AppointmentBooking a = new AppointmentBooking();
            a.Show();
            this.Hide();
        }

        private void btnproducts_Click(object sender, EventArgs e)
        {
            Product p = new Product();
            p.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Purchase pu = new Purchase();
            pu.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Customer c = new Customer();
            c.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            psales s = new psales();
            s.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ssales ss = new ssales();
            ss.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Services s = new Services();
            s.Show();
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
    }
}

        

    

        

    
