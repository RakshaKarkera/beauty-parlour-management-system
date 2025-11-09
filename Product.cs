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
    public partial class Product : Form
    {
        SqlConnection con = new SqlConnection("Data Source=LAPTOP-RLJ3NAMQ;Initial Catalog=Beauty Parlour Management;Integrated Security=True");
        //private bool formLoaded = false; 
       
        public Product()
        {
            InitializeComponent();
        }

        private void btn_add_Click_1(object sender, EventArgs e)
        {

            if (ProId.Text == "" || ProName.Text == "" || ProPrice.Text == "" || ProQuantity.Text == " ")
            {
                MessageBox.Show("Enter all the Fields");
            }
            else
            {
                int PId = int.Parse(ProId.Text);
                if (IsPIdExists(PId))
                {
                    MessageBox.Show("Id already exist");
                }
                else
                {
                    con.Open();
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "insert into Product Values('" + ProId.Text + "','" + ProName.Text + "','" + ProPrice.Text + "','" + ProQuantity.Text + "')";
                    cmd.ExecuteNonQuery();
                    con.Close();
                    ProId.Text = "";
                    ProName.Text = "";
                    ProPrice.Text = "";
                    ProQuantity.Text = "";
                    disp_data();
                    MessageBox.Show("Record inserted successfully");
                }
            }
        }

        private bool IsPIdExists(int PId)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-RLJ3NAMQ;Initial Catalog=Beauty Parlour Management;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Product WHERE PId = @PId", con);
            cmd.Parameters.AddWithValue("@PId", PId);
            int count = Convert.ToInt32(cmd.ExecuteScalar());

            
            con.Close();
            return count > 0;
        }

        public void disp_data()
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select PId, PName, Amount, Quantity from Product";
            
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();
          }

        private void Product_Load(object sender, EventArgs e)
        {
            disp_data();
        }
        
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        
        private void btn_display_Click(object sender, EventArgs e)
        {
            disp_data();
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
        
        private void btn_update_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int productId = int.Parse(ProId.Text);
                SqlCommand cmd = new SqlCommand("UPDATE Product SET PName=@PName, Amount=@Amount, Quantity=@Quantity WHERE PId=@PId", con);
                con.Open();
                cmd.Parameters.AddWithValue("@PId", int.Parse(ProId.Text));
                cmd.Parameters.AddWithValue("@PName", ProName.Text);
                cmd.Parameters.AddWithValue("@Amount", double.Parse(ProPrice.Text));
                cmd.Parameters.AddWithValue("@Quantity", int.Parse(ProQuantity.Text));
                cmd.ExecuteNonQuery();
                con.Close();
                disp_data();
                MessageBox.Show("Record Successfully Updated");
            }
        }

        private void btn_search_Click_1(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from Product where PName='" + ProName.Text + "'";
            cmd.ExecuteNonQuery();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
            }
            else
            {
                MessageBox.Show("Product  not found");
            }

            con.Close();
        }

        private void btn_display_Click_1(object sender, EventArgs e)
        {
            disp_data();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ProId.Clear();
            ProName.Clear();
            ProPrice.Clear();
            ProQuantity.Clear();
        }

        private void btn_delete_Click_1(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "delete from Product where PName='" + ProName.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();
            disp_data();
            MessageBox.Show("Record deleted successfully");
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

        private void dataGridView1_SelectionChanged_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];
                ProId.Text = row.Cells["PId"].Value.ToString();
                ProName.Text = row.Cells["PName"].Value.ToString();
                ProPrice.Text = row.Cells["Amount"].Value.ToString();
                ProQuantity.Text = row.Cells["Quantity"].Value.ToString();
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }   
    }
}


