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
    public partial class psales : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-RLJ3NAMQ;Initial Catalog=Beauty Parlour Management;Integrated Security=True");
        public psales()
        {
            InitializeComponent();
            populate();
            GetCustomer();

        }
        private void populate()
        {
            con.Open();
            string query = "select * from Product";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            DataSet ds = new DataSet();
            sda.Fill(ds);
            productsDGV.DataSource = ds.Tables[0];
            con.Close();

        }
        private void SearchProducts()
        {
            con.Open();
            string query = "select * from Product where PName='" + searchtb.Text + "'";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            DataSet ds = new DataSet();
            sda.Fill(ds);
            productsDGV.DataSource = ds.Tables[0];
            con.Close();
        }
        
        private void productsDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Pname = productsDGV.SelectedRows[0].Cells[1].Value.ToString();
            Pstock = Convert.ToInt32(productsDGV.SelectedRows[0].Cells[3].Value.ToString());
            Price = Convert.ToInt32(productsDGV.SelectedRows[0].Cells[2].Value.ToString());

            if (Pname == "")
            {
                key = 0;
            }
            else
            {
                key = Convert.ToInt32(productsDGV.SelectedRows[0].Cells[0].Value.ToString());
            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            SearchProducts();
            searchtb.Text = "";
        }

        private void GetCustomer()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("select ID from Customer", con);
            SqlDataReader rdr;
            rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Load(rdr);
            CustidCb.ValueMember = "ID";
            CustidCb.DataSource = dt;
            con.Close();
        }

        private void Reset()
        {
           // CustNametb.Text = "";
            SQuantity.Text = "";
            key = 0;
        }
        int key = 0;
        string Pname;
        int Price, Pstock;
        int n = 1;

        private void AddToBill_Click(object sender, EventArgs e)
        {
            if (key == 0)
            {
                MessageBox.Show("select a product");
            }
            else if (SQuantity.Text == "")
            {
                MessageBox.Show("Enter the quantity");
            }

            else
            {
                int enteredQuantity = Convert.ToInt32(SQuantity.Text);
                if (enteredQuantity > Pstock)
                {
                    enteredQuantity = Pstock; // Set the quantity to available stock
                    MessageBox.Show("Only " + Pstock + " stocks available for product " + Pname, "Reminder");
                }
                else
                {
                    int Subtotal = enteredQuantity * Price;
                    subtotal.Text = Convert.ToString(Subtotal);
                    total += Subtotal;

                    DataGridViewRow newRow = new DataGridViewRow();
                    newRow.CreateCells(BillDGV);
                    newRow.Cells[0].Value = n;
                    newRow.Cells[1].Value = Pname;
                    newRow.Cells[2].Value = SQuantity.Text;
                    newRow.Cells[3].Value = Price;
                    newRow.Cells[4].Value = Subtotal;
                    BillDGV.Rows.Add(newRow);
                    totaltb.Text = Convert.ToString(total);
                    //totaltb.Text = BillDGV.SelectedRows[0].Cells[4].Value.ToString();}
                    // subtotal.Text = Convert.ToString(Subtotal);
                    n++;

                    UpdateQty();
                    CustidCb.Enabled = false;
                    Reset();
                }
            }
        }

        private void UpdateQty()
        {
            int newQty = Pstock - Convert.ToInt32(SQuantity.Text);
            newQty = Math.Max(newQty, 0);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("update Product set Quantity=@quantity where PId=@Id", con);


                cmd.Parameters.AddWithValue("@quantity", newQty);
                cmd.Parameters.AddWithValue("@Id", key);
                //cmd.Parameters.AddWithValue("@category", CNum.Text);
                cmd.ExecuteNonQuery();
                con.Close();
                populate();
                // Reset();
                // MessageBox.Show("Record updated successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void GetCustName()
        {
            con.Open();
            string query = "select * from Customer where Id=" + CustidCb.SelectedValue.ToString() + "";
            SqlCommand cmd = new SqlCommand(query, con);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                CustNametb.Text = dr["Name"].ToString();
            } con.Close();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void CustidCb_SelectionChangeCommitted(object sender, EventArgs e)
        {
            GetCustName();
        }

        int flag = 0;

        private void printbtn_Click(object sender, EventArgs e)
        {
            //m++;
            InsertBill();
            if (flag == 0)
            {
                printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("pprnm", 420, 600);
                if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
                {
                    printDocument1.Print();
                }
            }
        }

        private void InsertBill()
        {
            if (CustidCb.SelectedIndex == -1 || subtotal.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {

                    con.Open();
                    int m = 1;
                    SqlCommand cmd = new SqlCommand("INSERT INTO psalesbill (BNUM,BDate,CustId,CustName,Amt) " + " VALUES(@BN,@BD,@CI,@CN,@total)", con);

                    cmd.Parameters.AddWithValue("@BN", BillDGV.SelectedRows[0].Cells[0].Value.ToString());
                    cmd.Parameters.AddWithValue("@BD", BDate.Value.Date);
                    cmd.Parameters.AddWithValue("@CI", CustidCb.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@CN", CustNametb.Text);
                    cmd.Parameters.AddWithValue("@total", Convert.ToDouble(subtotal.Text));
                    m++;
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Bill Saved");
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        int prodid, prodqty, prodprice, total, pos = 100;
        string prodname;

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString("\n          Impress Beauty parlour ", new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Red, new Point(80));
            e.Graphics.DrawString("\n\nID         PRODUCT             PRICE      QUANTITY     TOTAL", new Font("Century Gothic", 10, FontStyle.Bold), Brushes.Red, new Point(24, 40));
            foreach (DataGridViewRow row in BillDGV.Rows )
            {
                prodid = Convert.ToInt32(row.Cells["Column1"].Value);
                prodname = "" + row.Cells["Column2"].Value;
                prodprice = Convert.ToInt32(row.Cells["Column5"].Value);
                prodqty = Convert.ToInt32(row.Cells["Column3"].Value);
                total = Convert.ToInt32(row.Cells["Column5"].Value);
                e.Graphics.DrawString("" + prodid, new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Blue, new Point(26,pos));
                e.Graphics.DrawString("" + prodname, new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Blue, new Point(75, pos));
                e.Graphics.DrawString("" + prodprice, new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Blue, new Point(200, pos));
                e.Graphics.DrawString("" + prodqty, new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Blue, new Point(270, pos));
                e.Graphics.DrawString("" + total, new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Blue, new Point(350, pos));
                pos = pos + 20;
            }
            e.Graphics.DrawString("Grand Total : RS" + totaltb.Text, new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Crimson, new Point(50, pos + 250));
            e.Graphics.DrawString("********************Impress Beauty Parlour**********************" + prodid, new Font("Century Gothic", 10, FontStyle.Bold), Brushes.Crimson, new Point(10, pos + 355));
            BillDGV.Rows.Clear();
            BillDGV.Refresh();
            pos = 100;
            subtotal.Text = "";
            n = 0;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            ViewBills v = new ViewBills();
            v.Show();
        }
        
        private void btnappointment_Click(object sender, EventArgs e)
        {
            AppointmentBooking a = new AppointmentBooking();
            a.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ssales ss = new ssales();
            ss.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            login l = new login();
            l.Show();
            this.Hide();
        }

        private void btnproducts_Click(object sender, EventArgs e)
        {
            Product p = new Product();
            p.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Customer c = new Customer();
            c.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Services s = new Services();
            s.Show();
            this.Hide();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Purchase p = new Purchase();
            p.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            psales ps = new psales();
            ps.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void productsDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            Pname = productsDGV.SelectedRows[0].Cells[1].Value.ToString();
            Pstock = Convert.ToInt32(productsDGV.SelectedRows[0].Cells[3].Value.ToString());
            Price = Convert.ToInt32(productsDGV.SelectedRows[0].Cells[2].Value.ToString());

            if (Pname == "")
            {
                key = 0;
            }
            else
            {
                key = Convert.ToInt32(productsDGV.SelectedRows[0].Cells[0].Value.ToString());
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            populate();
        }

        private void CustidCb_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}