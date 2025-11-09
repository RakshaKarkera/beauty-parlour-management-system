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
    public partial class AppointmentBooking : Form
    {

      const double HHaircut=0;
       const double HTemporaryHairStraintning = 0;
    //    const double PPermanentStraintning = 7000;
    //    const double PTemporaryHairStraintning = 1000;
        
        
        SqlConnection con = new SqlConnection("Data Source=LAPTOP-RLJ3NAMQ;Initial Catalog=Beauty Parlour Management;Integrated Security=True");
        private SqlDataAdapter dataAdapter;
        private DataTable dataTable;

        public AppointmentBooking()
        {
            InitializeComponent();
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-RLJ3NAMQ;Initial Catalog=Beauty Parlour Management;Integrated Security=True");
            dataAdapter = new SqlDataAdapter("select * from AppointmentBooking", con);
            dataTable = new DataTable();
            dataAdapter.Fill(dataTable);
            dataGridView1.DataSource = dataTable;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged_1;
           // dataGridView1.CellContentClick += dataGridView1_CellContentClick;
           // dataGridView1.CellFormatting += dataGridView1_CellFormatting;

        }
        

        private void AppointmentBooking_Load(object sender, EventArgs e)
        {
            populateservices();
            comboBox1.Items.Add("Home Service");
            comboBox1.Items.Add("Parlour Service");
            //set default selection for service type
            comboBox1.SelectedIndex = 0;
        }


       
        private void ClearControls()
        {
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            comboBox1.SelectedIndex = 0;
            AppTime.Value = DateTime.Now;
            Date.Value = DateTime.Now.Date;
            foreach (Control control in panel1.Controls)
            {
                if (control is CheckBox)
                {
                    ((CheckBox)control).Checked = false;
                }
            }
            foreach (Control control in panel2.Controls)
            {
                if (control is CheckBox)
                {
                    ((CheckBox)control).Checked = false;
                }
            }
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

      
        double total;
        double h1,h2,h3,h4,h5,h6,h7,h8,h9,h10,h11,h12,h13,h14,h15;
        double p1, p2, p3, p4, p5, p6, p7, p8, p9, p10,p11,p12,p13,p14,p15;
      
        
        private void populateservices()
        {
            con.Open();
            string query = "select * from Services";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            DataSet ds = new DataSet();
            sda.Fill(ds);
            dataGridView2.DataSource = ds.Tables[0];
            con.Close();

        }



       

        private void txttemporaryhairstraintning_MouseClick(object sender, MouseEventArgs e)
        {
            txttemporaryhairstraintning.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedService = comboBox1.SelectedItem.ToString();
            if (selectedService == "Home Service")
            {
                panel4.Enabled = true;
                panel2.Enabled = false;
                panel4.Visible = true;
                panel2.Visible = false;
            }
            else if (selectedService == "Parlour Service")
            {
                panel4.Enabled = false;
                panel2.Enabled = true;
                panel4.Visible = false;
                panel2.Visible = true;
            }
        }

        //private void txthaircut_TextChanged(object sender, EventArgs e)
        //{
        //    con.Open();
        //    SqlCommand cmd = new SqlCommand("select Price from Services where SName=@name", con);
        //   // SqlDataReader da = new SqlDataReader();
        //    //while (da.Read())
        //    //{
        //        txthaircut.Text = scb1.Text.ToString();
        //    //}
        //    con.Close();

        //}

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txthaircut_MouseClick_1(object sender, MouseEventArgs e)
        {
            txthaircut.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();

      
        }

        private void textBox16_TextChanged(object sender, EventArgs e)
        {

        }

        private void txttemporaryhairstraintning_MouseClick_1(object sender, MouseEventArgs e)
        {
            txttemporaryhairstraintning.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();

        }

        private void txthenna_MouseClick(object sender, MouseEventArgs e)
        {
            txthenna.Text= dataGridView2.SelectedRows[0].Cells[2].Value.ToString();

        }

        private void txtBridalH_MouseClick(object sender, MouseEventArgs e)
        {
            txtBridalH.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void txtReceptionH_MouseClick(object sender, MouseEventArgs e)
        {
            txtReceptionH.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void txtMehendiH_MouseClick(object sender, MouseEventArgs e)
        {
            txtMehendiH.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void txtPartyH_MouseClick(object sender, MouseEventArgs e)
        {
            txtPartyH.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void txtBridalPackageH_MouseClick(object sender, MouseEventArgs e)
        {
            txtBridalPackageH.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void txtNonBridalH_MouseClick(object sender, MouseEventArgs e)
        {
            txtNonBridalH.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void txtEyebrowH_MouseClick(object sender, MouseEventArgs e)
        {
            txtReceptionH.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void txtNailArtH_MouseClick(object sender, MouseEventArgs e)
        {
            txtNailArtH.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void txtFacialH_MouseClick(object sender, MouseEventArgs e)
        {
            txtFacialH.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void txtPermanentStraightringP_MouseClick(object sender, MouseEventArgs e)
        {
            txtPermanentStraightringP.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
            
        }

        private void txtTemporaryStraightningP_MouseClick(object sender, MouseEventArgs e)
        {
            txtTemporaryStraightningP.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }

      
        private void txtHairStyleP_MouseClick(object sender, MouseEventArgs e)
        {
            txtHairStyleP.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void txtHairCutP_MouseClick(object sender, MouseEventArgs e)
        {
            txtHairCutP.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void txtNonBridalP_MouseClick(object sender, MouseEventArgs e)
        {
            txtNonBridalP.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void txtFacialP_MouseClick(object sender, MouseEventArgs e)
        {
            txtFacialP.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void txtEyebrowP_MouseClick(object sender, MouseEventArgs e)
        {
            txtEyebrowP.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void txtPedicureP_MouseClick(object sender, MouseEventArgs e)
        {

            txtPedicureP.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();

        }

        private void txtManicureP_MouseClick(object sender, MouseEventArgs e)
        {

            txtManicureP.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void txtHairSmootningP_MouseClick(object sender, MouseEventArgs e)
        {

            txtHairSmootningP.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void btn_total_Click_1(object sender, EventArgs e)
        {
            // double[] itemcost = new double[100];
            h1 = Convert.ToInt32(txthaircut.Text);
            h2 = Convert.ToDouble(txttemporaryhairstraintning.Text);
            h3 = Convert.ToDouble(txthenna.Text);
            h4 = Convert.ToDouble(txtBridalH.Text);
            h5 = Convert.ToDouble(txtReceptionH.Text);
            h6 = Convert.ToDouble(txtMehendiH.Text);
            h7 = Convert.ToDouble(txtPartyH.Text);
            h8 = Convert.ToDouble(txtBridalPackageH.Text);
            h9 = Convert.ToDouble(txtNonBridalH.Text);
            h10 = Convert.ToDouble(txtNailArtH.Text);
            h11 = Convert.ToDouble(txtPartyH.Text);
            h12 = Convert.ToDouble(txtFacialH.Text);
            h13 = Convert.ToDouble(txtWaxingH.Text);
            h14 = Convert.ToDouble(txtpermanenthairstraightingH.Text);
            h15 = Convert.ToDouble(txtHairstyleH.Text);

            p1 = Convert.ToInt32(txtPermanentStraightringP.Text);
            p2 = Convert.ToInt32(txtTemporaryStraightningP.Text);
            p3 = Convert.ToInt32(txtHairCutP.Text);
            p4 = Convert.ToInt32(txtHairStyleP.Text);
            p5 = Convert.ToInt32(txtNonBridalP.Text);
            p6 = Convert.ToInt32(txtFacialP.Text);
            p7 = Convert.ToInt32(txtEyebrowP.Text);
            p8 = Convert.ToInt32(txtPedicureP.Text);
            p9 = Convert.ToInt32(txtManicureP.Text);
            p10 = Convert.ToInt32(txtHairSmootningP.Text);
            p11 = Convert.ToInt32(txtHaircoloringP.Text);
            p12 = Convert.ToInt32(txtpartymakoverP.Text);
            p13 = Convert.ToInt32(txtwaxingP.Text);
            p14 = Convert.ToInt32(txtKeratintreatmentP.Text);
            p15 = Convert.ToInt32(txtAcnetreatmentP.Text);
            

            total = h1 + h2 + h3 + h4 + h5 + h6 + h7 + h8 + h9 + h10 + h11 + h12 + h13 + h14 + h15 + p1 + p2 + p3 + p4 + p4 + p6 + p7 + p8 + p9 + p10 + p11 + p12 + p13 + p14 + p15;

            txt_total.Text = Convert.ToString(total);
            //txthaircut.Text = 0;
            //txttemporaryhairstraintning.Text = 0;
            //int total = 0;
            //total = Convert.ToInt32(txthaircut.Text)+Convert.ToInt32(txttemporaryhairstraintning.Text);
            //txt_total.Text = Convert.ToString(total);
           
        }

        private void btn_Book_Click_1(object sender, EventArgs e)
        {

            string customerName = textBox1.Text;
            string PhoneNumber = textBox2.Text;
            string service = comboBox1.SelectedItem.ToString();
            DateTime selectedTime = AppTime.Value;
            DateTime selectedDate = Date.Value;
            //check if the appointtxtment is already booked on the selected date and time
            bool isAppointmentBooked = false;
            foreach (DataRow row in dataTable.Rows)
            {
                DateTime appointmentTime = (DateTime)row["AppointmentTime"];
                DateTime appointmentDate = (DateTime)row["AppointmentDate"];
                if (appointmentTime == selectedTime && appointmentDate == selectedDate)
                {
                    isAppointmentBooked = true;
                    break;
                }
            }
            if (isAppointmentBooked)
            {
                MessageBox.Show("Appointment already booked on the selected date and time . Please choose a different time.", "Booking Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }



            //get the selected services from the corresponding panel
            List<string> selectedServices = new List<string>();
            if (comboBox1.SelectedItem.ToString() == "Home Service")
            {
                foreach (Control control in panel4.Controls)
                {
                    CheckBox checkBox = control as CheckBox;
                    if (checkBox != null && checkBox.Checked)
                    {
                        selectedServices.Add(checkBox.Text);
                    }
                }
            }
            else
            {
                foreach (Control control in panel2.Controls)
                {
                    CheckBox checkBox = control as CheckBox;
                    if (checkBox != null && checkBox.Checked)
                    {
                        selectedServices.Add(checkBox.Text);
                    }
                }
            }


            //insert appointment to database
            string query = "insert into AppointmentBooking(CustomerName, PhoneNumber, Service , AppointmentTime, AppointmentDate, ServicesOffered, Stotal)" + "values(@CustomerName, @PhoneNumber, @Service , @AppointmentTime, @AppointmentDate, @ServicesOffered, @Stotal)";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@CustomerName", customerName);
                cmd.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
                cmd.Parameters.AddWithValue("@Service", service);
                cmd.Parameters.AddWithValue("@AppointmentTime", selectedTime);
                cmd.Parameters.AddWithValue("@AppointmentDate", selectedDate);
                cmd.Parameters.AddWithValue("@ServicesOffered", string.Join(",", selectedServices.ToArray()));
                cmd.Parameters.AddWithValue("@Stotal",txt_total.Text);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            dataTable.Clear();
            dataAdapter.Fill(dataTable);
            MessageBox.Show("Appointment successfully booked!", "Booking success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        

       
        }

        private void button5_Click(object sender, EventArgs e)
        {

            textBox1.Clear();
            textBox2.Clear(); 
            txt_total.Clear();
            txthaircut.Text="0"; ;
            txttemporaryhairstraintning.Text="0";
            txthenna.Text="0";
            txtBridalH.Text="0";
            txtReceptionH.Text="0";
            txtMehendiH.Text="0";
            txtPartyH.Text="0";
            txtBridalPackageH.Text="0";
            txtNonBridalH.Text="0";
            txtNailArtH.Text="0";
            txtPartyH.Text="0";
            txtFacialH.Text="0";
            txtWaxingH.Text = "0";
            txtpermanenthairstraightingH.Text = "0";
            txtHairstyleH.Text = "0";

            txtPermanentStraightringP.Text="0";
            txtTemporaryStraightningP.Text="0";
            txtHairCutP.Text="0";
            txtHairStyleP.Text="0";
            txtNonBridalP.Text="0";
           txtFacialP.Text="0";
            txtEyebrowP.Text="0";
            txtPedicureP.Text="0";
            txtManicureP.Text="0";
            txtHairSmootningP.Text="0";
            txtHaircoloringP.Text = "0";
            txtpartymakoverP.Text = "0";
            txtwaxingP.Text = "0";
            txtKeratintreatmentP.Text = "0";
            txtAcnetreatmentP.Text = "0";


            
        }

        private void dataGridView1_SelectionChanged_1(object sender, EventArgs e)
        {

            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                // Retrieve the appointment details from the selected row
                string customerName = selectedRow.Cells["CustomerName"].Value.ToString();
                string phoneNumber = selectedRow.Cells["PhoneNumber"].Value.ToString();
                string service = selectedRow.Cells["Service"].Value.ToString();
                DateTime appointmentTime = (DateTime)selectedRow.Cells["AppointmentTime"].Value;
                DateTime appointmentDate = (DateTime)selectedRow.Cells["AppointmentDate"].Value;
                string servicesOffered = selectedRow.Cells["ServicesOffered"].Value.ToString();

                // Display the appointment details in the respective controls
                textBox1.Text = customerName;
                textBox2.Text = phoneNumber;
                comboBox1.SelectedItem = service;
                AppTime.Value = appointmentTime;
                Date.Value = appointmentDate;

                // Check the corresponding checkboxes in the group box based on the services offered
                foreach (Control control in panel2.Controls)
                {
                    CheckBox checkBox = control as CheckBox;
                    if (checkBox != null)
                    {
                        checkBox.Checked = servicesOffered.Contains(checkBox.Text);
                    }
                }

                foreach (Control control in panel2.Controls)
                {
                    CheckBox checkBox = control as CheckBox;
                    if (checkBox != null)
                    {
                        checkBox.Checked = servicesOffered.Contains(checkBox.Text);
                    }
                }

            }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {

            // confirm cancellation with the user
            DialogResult result = MessageBox.Show("Are you sure you want to cancel the appointment?", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                //get the selected appointment details
                string customerName = textBox1.Text;
                DateTime appointmentTime = AppTime.Value;
                DateTime appointmentDate = Date.Value;
                //delete the appointment from database
                string query = "Delete from AppointmentBooking where CustomerName=@CustomerName AND  AppointmentTime=@AppointmentTime AND AppointmentDate=@AppointmentDate";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CustomerName", customerName);

                    cmd.Parameters.AddWithValue("@AppointmentTime", appointmentTime);
                    cmd.Parameters.AddWithValue("@AppointmentDate", appointmentDate);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                //clear the controls and refresh thr data table
                ClearControls();
                dataTable.Clear();
                dataAdapter.Fill(dataTable);

                // Update the DataGridView's data source
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = dataTable;
                dataGridView1.Refresh();

                MessageBox.Show("Appointment successfully cancelled.", "Cancellation Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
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

        private void txtWaxingH_MouseClick(object sender, MouseEventArgs e)
        {
            txtWaxingH.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void txtpermanenthairstraightingH_MouseClick(object sender, MouseEventArgs e)
        {
            txtpermanenthairstraightingH.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void txtHairstyleH_MouseClick(object sender, MouseEventArgs e)
        {
            txtHairstyleH.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void txtHaircoloringP_MouseClick(object sender, MouseEventArgs e)
        {
            txtHaircoloringP.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
 
        }

        private void txtpartymakoverP_MouseClick(object sender, MouseEventArgs e)
        {
            txtpartymakoverP.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();

        }

        private void waxingP_MouseClick(object sender, MouseEventArgs e)
        {
            txtwaxingP.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void KeratintreatmentP_MouseClick(object sender, MouseEventArgs e)
        {
            txtKeratintreatmentP.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void AcnetreatmentP_MouseClick(object sender, MouseEventArgs e)
        {
            txtAcnetreatmentP.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
        }
        private void SearchService()
        {
            con.Open();
            string query = "select * from Services where SName='" + PNameTb.Text + "'";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            DataSet ds = new DataSet();
            sda.Fill(ds);
            dataGridView2.DataSource = ds.Tables[0];
            con.Close();
        }
        
        private void btnsearch_Click(object sender, EventArgs e)
        {
            SearchService();
            PNameTb.Text = "";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            populateservices();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void PNameTb_TextChanged(object sender, EventArgs e)
        {

        }      
  }
}