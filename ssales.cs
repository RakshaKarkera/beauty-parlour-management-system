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
    public partial class ssales : Form
    {
        public ssales()
        {
            InitializeComponent();
            populate();
        }
        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-RLJ3NAMQ;Initial Catalog=Beauty Parlour Management;Integrated Security=True");
      
        private void populate()
        {
            con.Open();
            string query = "select * from AppointmentBooking";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            DataSet ds = new DataSet();
            sda.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];
            con.Close();

        }
        private void SearchService()
        {
            con.Open();
            string query = "select * from AppointmentBooking where CustomerName='" + CusNameTb.Text + "'";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            DataSet ds = new DataSet();
            sda.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];
            con.Close();
        }
        
        private void btnsearch_Click(object sender, EventArgs e)
        {
            SearchService();
            CusNameTb.Text = "";
        }

        private void ssales_Load(object sender, EventArgs e)
        {
            populate();
            displaytogrid();
        }

        private void AddToBill_Click(object sender, EventArgs e)
        {

            DataGridViewRow newRow = new DataGridViewRow();
            newRow.CreateCells(Servicebill);
            newRow.Cells[0].Value = txtCName.Text;
            newRow.Cells[1].Value = txtPhone.Text;
            newRow.Cells[2].Value = txtTime.Text;
            newRow.Cells[3].Value = txtDate.Text;
            newRow.Cells[4].Value = txtService.Text;
            newRow.Cells[5].Value = txtSOffered.Text;
            newRow.Cells[6].Value = txttotal.Text;
            Servicebill.Rows.Add(newRow);
            n++;
        }
        private void displaytogrid()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from AppointmentBooking", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            con.Close();
            dataGridView1.DataSource = ds.Tables[0];
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
                        if (e.RowIndex >= 0)
            {
                txtCName.Text = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                txtPhone.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                txtTime.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
                txtDate.Text = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
                txtService.Text = dataGridView1.SelectedRows[0].Cells[4].Value.ToString();
                txtSOffered.Text = dataGridView1.SelectedRows[0].Cells[5].Value.ToString();
                txttotal.Text = dataGridView1.SelectedRows[0].Cells[6].Value.ToString();
            }
        }
        int n = 1;
        int flag = 1;

        private void printbtn_Click(object sender, EventArgs e)
        {
            InsertBill();
            if (flag == 1)
            {
                printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("pprnm", 385, 600);
                if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
                {
                    printDocument1.Print();
                }
            }
        }
        private void InsertBill()
        {
            try
            {

                con.Open();
                int m = 1;
                SqlCommand cmd = new SqlCommand("INSERT INTO ssalesbill (name,phone,time,date,service,servicesoffered,total) " + " VALUES(@NA,@PH,@TI,@DA,@SE,@SO,@T)", con);

                cmd.Parameters.AddWithValue("@NA", txtCName.Text);
                cmd.Parameters.AddWithValue("@PH", txtPhone.Text);
                cmd.Parameters.AddWithValue("@TI", Convert.ToDateTime(txtTime.Text));
                cmd.Parameters.AddWithValue("@DA", Convert.ToDateTime(txtDate.Text));
                cmd.Parameters.AddWithValue("@SE", txtService.Text);
                cmd.Parameters.AddWithValue("@SO", txtSOffered.Text);
                cmd.Parameters.AddWithValue("@T", txttotal.Text);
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

        private void Servicebill_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }

        }
        int pos = 60;

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString("Impress Beauty parlour ", new Font("Century Gothic", 18, FontStyle.Bold), Brushes.Red, new Point(80));
            e.Graphics.DrawString("NAME     \n\nPHONE NO.    \n\n TIME    \n\n DATE    \n\n SERVICE    \n\n SERVICES OFFERED    \n\n TOTAL", new Font("Century Gothic", 10, FontStyle.Bold), Brushes.Red, new Point(24, 90));
            e.Graphics.DrawString("" + Servicebill.SelectedRows[0].Cells[0].Value.ToString(), new Font("Century Gothic", 10, FontStyle.Bold), Brushes.Black, new Point(150, 85));
            e.Graphics.DrawString("" + Servicebill.SelectedRows[0].Cells[1].Value.ToString(), new Font("Century Gothic", 10, FontStyle.Bold), Brushes.Black, new Point(150, 120));
            e.Graphics.DrawString("" + Servicebill.SelectedRows[0].Cells[2].Value.ToString(), new Font("Century Gothic", 10, FontStyle.Bold), Brushes.Black, new Point(150, 155));
            e.Graphics.DrawString("" + Servicebill.SelectedRows[0].Cells[3].Value.ToString(), new Font("Century Gothic", 10, FontStyle.Bold), Brushes.Black, new Point(150, 190));
            e.Graphics.DrawString("" + Servicebill.SelectedRows[0].Cells[4].Value.ToString(), new Font("Century Gothic", 10, FontStyle.Bold), Brushes.Black, new Point(150, 227));
            e.Graphics.DrawString("" + Servicebill.SelectedRows[0].Cells[5].Value.ToString(), new Font("Century Gothic", 10, FontStyle.Bold), Brushes.Black, new Point(150, 265));
            e.Graphics.DrawString("" + Servicebill.SelectedRows[0].Cells[6].Value.ToString(), new Font("Century Gothic", 10, FontStyle.Bold), Brushes.Black, new Point(150, 300));
            pos = pos + 60;
            e.Graphics.DrawString("*******************Impress Beauty Parlour******************* ", new Font("Century Gothic", 10, FontStyle.Bold), Brushes.Crimson, new Point(10, pos + 270));
            pos = 100;
            n = 0;

        }

        private void button9_Click(object sender, EventArgs e)
        {
            ViewBills v = new ViewBills();
            v.Show();
            this.Hide();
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

        private void label7_Click(object sender, EventArgs e)
        {
            login l = new login();
            l.Show();
            this.Hide();
        }

        private void button9_Click_1(object sender, EventArgs e)
        {
            SViewBill s = new SViewBill();
            s.Show();
            this.Hide();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            populate();
        }
    }
}