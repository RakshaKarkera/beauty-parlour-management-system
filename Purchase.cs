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
    public partial class Purchase : Form
    {
        private SqlConnection con = new SqlConnection("Data Source=LAPTOP-RLJ3NAMQ;Initial Catalog=Beauty Parlour Management;Integrated Security=True");
        DataSet ds;
        SqlDataAdapter adp = new SqlDataAdapter();

        public Purchase()
        {
            InitializeComponent();
            populate();
            populate1();
            GetProduct();
        }

        private void populate()
        {
            con.Open();
            string query = "select * from Purchases";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            DataSet ds = new DataSet();
            sda.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];
            con.Close();
        }
        private void Reset()
        {
            SupId.Text = "";
            SupName.Text = "";
            ProId.Text = "";
            SupPhone.Text = "";
            ProName.Text = "";
            ProPrice.Text = "";
            ProQuantity.Text = "";
        }
        private void populate1()
        {
            con.Open();
            string query = "select * from Product";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            DataSet ds = new DataSet();
            sda.Fill(ds);
            pdgv.DataSource = ds.Tables[0];
            con.Close();
        }
        private void GetProduct()
        {
            if (pdgv.SelectedRows.Count > 0)
            {
                SupId.Text = pdgv.SelectedRows[0].Cells["PId"].Value.ToString();
                SupName.Text = pdgv.SelectedRows[0].Cells["PName"].Value.ToString();
                ProId.Text = pdgv.SelectedRows[0].Cells["Amount"].Value.ToString();
                SupPhone.Text = pdgv.SelectedRows[0].Cells["Quantity"].Value.ToString();
            }
        }
        private void Purchase_Load(object sender, EventArgs e)
        {
            disp_data();
         }
         
       

        private void btn_insert_Click(object sender, EventArgs e)
        {
            if (SupId.Text == "" || SupName.Text == "" || ProId.Text=="" || SupPhone.Text=="" || ProName.Text=="" || ProPrice.Text=="" ||ProQuantity.Text=="")
            {
                MessageBox.Show("Enter all the Fields");
            }
            else
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("select * from Purchases where SId='"+Convert.ToInt32(SupId.Text)+"'",con);
                ds = new DataSet();
                adp.SelectCommand=cmd;
                adp.Fill(ds,"dataGridView1");
                cmd.ExecuteNonQuery();
                if(ds.Tables["dataGridView1"].Rows.Count>0)
                {
                    MessageBox.Show("ID already exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    try
                    {

                    
                    cmd.CommandText = "insert into Purchases Values(@SID,@SupplierName,@PhoneNumber,@PName,@PId,@Quantity,@Amount)";

                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("@SID",SqlDbType.NVarChar).Value=SupId.Text;
                    cmd.Parameters.Add("@SupplierName",SqlDbType.NVarChar).Value=SupName.Text;
                    cmd.Parameters.Add("@PhoneNumber", SqlDbType.NVarChar).Value = SupPhone.Text;
                    cmd.Parameters.Add("PName", SqlDbType.NVarChar).Value = ProName.Text;
                    cmd.Parameters.Add("PId", SqlDbType.NVarChar).Value = ProId.Text;
                    cmd.Parameters.Add("@Quantity",SqlDbType.NVarChar).Value=ProQuantity.Text;
                    cmd.Parameters.Add("Amount",SqlDbType.NVarChar).Value=ProPrice.Text;
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Supplier added succesfully","Success",MessageBoxButtons.OK,MessageBoxIcon.Information);

                       
                    }
                    catch(Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    finally
                    {
                        con.Close();
                        UpdateQty();
                        populate();
                        Reset();
                        populate1();
                    }
                }

            }
        }

      

       
        private bool IsSIDExists(int SID)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-RLJ3NAMQ;Initial Catalog=Beauty Parlour Management;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Purchases WHERE SID = @SID", con);
            cmd.Parameters.AddWithValue("@SID", SID);
            int count = (int)cmd.ExecuteScalar();
            con.Close();
            return count > 0;
        }
        public void disp_data()
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from Purchases ";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();
          
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from Purchases where SupplierName='" + SupName.Text + "'";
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
                MessageBox.Show("Supplier not found");
            }
            
            con.Close();
        }

        private void btn_display_Click(object sender, EventArgs e)
        {
            //disp_data();
            populate();
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("update Purchases set SupplierName=@SupplierName,PhoneNumber = @PhoneNumber,PName=@PName,PId=@PId,Quantity=@Quantity,Amount=@Amount where SID=@SID ", con);
            con.Open();
            cmd.Parameters.Add("@SID", SqlDbType.NVarChar).Value = SupId.Text;
            cmd.Parameters.Add("@SupplierName", SqlDbType.NVarChar).Value = SupName.Text;
            cmd.Parameters.Add("@PhoneNumber", SqlDbType.NVarChar).Value = SupPhone.Text;
            cmd.Parameters.Add("PName", SqlDbType.NVarChar).Value = ProName.Text;
            cmd.Parameters.Add("PId", SqlDbType.NVarChar).Value = ProId.Text;
            cmd.Parameters.Add("@Quantity", SqlDbType.NVarChar).Value = ProQuantity.Text;


            cmd.Parameters.Add("Amount", SqlDbType.NVarChar).Value = ProPrice.Text;
            cmd.ExecuteNonQuery();
            con.Close();
            disp_data();
            MessageBox.Show("Record Successfully Updated");

        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "delete from Purchases where SID='" + SupId.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();
            //disp_data();
            populate();
            MessageBox.Show("Record deleted successfully");
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            Home H = new Home();
            H.Show();
            this.Hide();
        }

        private void pictureBox12_Click_1(object sender, EventArgs e)
        {
            Home H = new Home();
            H.Show();
            this.Hide();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        
        /*private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];
                textBox1.Text = row.Cells["SID"].Value.ToString();
                textBox2.Text = row.Cells["supplierName"].Value.ToString();
                pnamecb.Text = row.Cells["ProductName"].Value.ToString();
                textBox4.Text = row.Cells["PhoneNumber"].Value.ToString();
                pqtb.Text = row.Cells["ProductQuantity"].Value.ToString();
            }
        }*/
        
        private void btnappointment_Click(object sender, EventArgs e)
        {
            AppointmentBooking a = new AppointmentBooking();
            a.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            psales s = new psales();
            s.Show();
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

        private void button8_Click(object sender, EventArgs e)
        {
            Services s = new Services();
            s.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            login l = new login();
            l.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pdgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                ProId.Text = pdgv.SelectedRows[0].Cells[0].Value.ToString();
                ProName.Text = pdgv.SelectedRows[0].Cells[1].Value.ToString();
                ProPrice.Text = pdgv.SelectedRows[0].Cells[2].Value.ToString();
                ProQuantity.Text = pdgv.SelectedRows[0].Cells[3].Value.ToString();
            }
        }
      /*  private void GetProPrice()
        {
            con.Open();
            string query = "select * from Product where PName=" + pnamecb.SelectedValue.ToString() + "";
            SqlCommand cmd = new SqlCommand(query, con);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                pnamecb.Text = dr["Quantity"].ToString();
            } con.Close();
        }*/
        

      
        
        int Pstock,PPrice;
       // String Pname;

        private void pdgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Pstock = Convert.ToInt32(pdgv.SelectedRows[0].Cells[3].Value.ToString());
            PPrice = Convert.ToInt32(pdgv.SelectedRows[0].Cells[2].Value.ToString());
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                SupId.Text = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                SupName.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                SupPhone.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
                ProName.Text = dataGridView1.SelectedRows[0].Cells[5].Value.ToString();
                ProId.Text = dataGridView1.SelectedRows[0].Cells[4].Value.ToString();
                ProQuantity.Text = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
                
                
                ProPrice.Text = dataGridView1.SelectedRows[0].Cells[6].Value.ToString();

            }


        }
        //int Ppstock;
        private void UpdateQty()
        {
            Pstock = Convert.ToInt32(pdgv.SelectedRows[0].Cells[3].Value.ToString());
            int purchasedqty = Convert.ToInt32(ProQuantity.Text);
            int newQty = Pstock + purchasedqty;
            int newprice = Convert.ToInt32(ProPrice.Text);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("update Product set Quantity=@Quantity,Amount=@Amount where PId=@PId", con);
                cmd.Parameters.AddWithValue("@Quantity", newQty);
                cmd.Parameters.AddWithValue("@Amount", newprice);
                cmd.Parameters.AddWithValue("@PId", ProId.Text);
                cmd.ExecuteNonQuery();
                con.Close();
                populate1();
                Reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                SupId.Text = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                SupName.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                SupPhone.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
                ProName.Text = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
                ProId.Text = dataGridView1.SelectedRows[0].Cells[4].Value.ToString();
                ProQuantity.Text = dataGridView1.SelectedRows[0].Cells[5].Value.ToString();
                ProPrice.Text = dataGridView1.SelectedRows[0].Cells[6].Value.ToString();

            } 
        }

        



    }
}

       
    


