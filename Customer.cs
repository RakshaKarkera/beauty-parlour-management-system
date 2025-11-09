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
    public partial class Customer : Form
    {
       
        public Customer()
        {
            InitializeComponent();
        }

        private void Customer_Load(object sender, EventArgs e)
        {
            disp_data();
        }

        private void btn_insert_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == " " || textBox2.Text == " " || textBox3.Text == "")
            {
                MessageBox.Show("Enter all fields");
            }
            else
            {
                int id = int.Parse(textBox1.Text);
                if (IsIdExists(id))
                {
                    MessageBox.Show("ID already exists");
                }
                else
                {
                    SqlConnection con = new SqlConnection("Data Source=LAPTOP-RLJ3NAMQ;Initial Catalog=Beauty Parlour Management;Integrated Security=True");
                    con.Open();
                    SqlCommand cmd = new SqlCommand("insert into Customer Values(@ID,@Name,@ContactDetails,@Address)", con);
                    cmd.Parameters.AddWithValue("@ID", int.Parse(textBox1.Text));
                    cmd.Parameters.AddWithValue("@Name", textBox2.Text);
                    cmd.Parameters.AddWithValue("@ContactDetails", double.Parse(textBox3.Text));
                    cmd.Parameters.AddWithValue("@Address", textBox4.Text);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    disp_data();
                    MessageBox.Show("Successfully saved");
                }
            }

        }

        private bool IsIdExists(int id)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-RLJ3NAMQ;Initial Catalog=Beauty Parlour Management;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Customer WHERE ID = @ID", con);
            cmd.Parameters.AddWithValue("@ID", id);
            int count = (int)cmd.ExecuteScalar();
            con.Close();
            return count > 0;
        }

        public void disp_data()
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-RLJ3NAMQ;Initial Catalog=Beauty Parlour Management;Integrated Security=True");

            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from Customer";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
           
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-RLJ3NAMQ;Initial Catalog=Beauty Parlour Management;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("update Customer set Name = @Name, ContactDetails= @ContactDetails , Address = @Address where Id=@ID", con);
            cmd.Parameters.AddWithValue("@ID", int.Parse(textBox1.Text));
            cmd.Parameters.AddWithValue("@Name", textBox2.Text);
            cmd.Parameters.AddWithValue("@ContactDetails", double.Parse(textBox3.Text));
            cmd.Parameters.AddWithValue("@Address", textBox4.Text);
            cmd.ExecuteNonQuery();
            con.Close();
            disp_data();
            MessageBox.Show("Successfully updated");
            
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-RLJ3NAMQ;Initial Catalog=Beauty Parlour Management;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Delete Customer where  Name=@Name", con);
            cmd.Parameters.AddWithValue("@Name",textBox2.Text);
            cmd.ExecuteNonQuery();
            con.Close();
            disp_data();
            MessageBox.Show("Successfully deleted");

        }

        private void btn_search_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-RLJ3NAMQ;Initial Catalog=Beauty Parlour Management;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Select * from Customer  where Name=@Name", con);
            cmd.Parameters.AddWithValue("@Name",textBox2.Text);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
            }
            else
            {
                MessageBox.Show("Customer not found");

            }
        }

        private void btn_Display_Click(object sender, EventArgs e)
        {
            disp_data();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            
         if (dataGridView1.SelectedRows.Count > 0)
         {
        DataGridViewRow row = dataGridView1.SelectedRows[0];
        textBox1.Text = row.Cells["ID"].Value.ToString();
        textBox2.Text = row.Cells["Name"].Value.ToString();
        textBox3.Text = row.Cells["ContactDetails"].Value.ToString();
        textBox4.Text = row.Cells["Address"].Value.ToString();
        //textBox1.Enabled = false;
         }
     }
        private void label5_Click(object sender, EventArgs e)
        {
            login l = new login();
            l.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AppointmentBooking a = new AppointmentBooking();
            a.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Product p = new Product();
            p.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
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

        private void label4_Click(object sender, EventArgs e)
        {
            login l = new login();
            l.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
    
