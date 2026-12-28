using System;
using System.Data;
using System.Data.SqlClient;


using System.Windows.Forms;


namespace Bank_Account_Management_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        String constring = "data source=localhost\\SQLEXPRESS;initial catalog= Bankss;integrated security=true";

        private void btn_read_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conn = new SqlConnection(constring);
                string query = "select * from account";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataSet ds = new DataSet();
                da.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
            
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            
        
            try
            {
                SqlConnection conn = new SqlConnection(constring);
                conn.Open();

                string query;

                if (txtdatacreated.Text == "")
                {
                    query = "INSERT INTO Account (FullName, Deposit, DateCreated) " +
                            "VALUES (@FullName, @Deposit, GETDATE())";
                }
                else
                {
                    query = "INSERT INTO Account (FullName, Deposit, DateCreated) " +
                            "VALUES (@FullName, @Deposit, @DateCreated)";
                }

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@FullName", txtaccountname.Text);
                cmd.Parameters.AddWithValue("@Deposit", txtdeposit.Text);

                if (txtdatacreated.Text != "")
                {
                    cmd.Parameters.AddWithValue("@DateCreated", txtdatacreated.Text);
                }

                cmd.ExecuteNonQuery();

                MessageBox.Show("Data inserted successfully");

                conn.Close();

                btn_read_Click(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
           
        private void btn_update_Click(object sender, EventArgs e)
        {
           
            try
            {
                SqlConnection con = new SqlConnection(constring);
                con.Open();

                string query = "UPDATE Account SET " +
                               "FullName=@FullName, " +
                               "Deposit=@Deposit, " +
                               "DateCreated=@DateCreated " +
                               "WHERE AccountID=@AccountID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@AccountID", txtaccountid.Text);
                cmd.Parameters.AddWithValue("@FullName", txtaccountname.Text);
                cmd.Parameters.AddWithValue("@Deposit", txtdeposit.Text);
                cmd.Parameters.AddWithValue("@DateCreated", txtdatacreated.Text);

                int rows = cmd.ExecuteNonQuery();

                con.Close();

                if (rows > 0)
                {
                    MessageBox.Show("Record updated successfully");
                    btn_read_Click(null, EventArgs.Empty);
                }
                else
                {
                    MessageBox.Show("Record not found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
                    

        private void btn_delete_Click(object sender, EventArgs e)
        {
         
        {
         
        
            try
            {
                SqlConnection con = new SqlConnection(constring);
                con.Open();

                string query = "DELETE FROM Account WHERE AccountID=@AccountID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@AccountID", txtaccountid.Text);

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("Record deleted successfully");

                    // Refresh DataGridView
                    btn_read_Click(null, EventArgs.Empty);

                    // Clear TextBoxes
                    txtaccountid.Clear();
                    txtaccountname.Clear();
                    txtdeposit.Clear();
                    txtdatacreated.Clear();
                }
                else
                {
                    MessageBox.Show("Record not found");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
    

        

        private void btn_clear_Click(object sender, EventArgs e)
        {
            try
            {
                txtaccountid.Clear();
                txtaccountname.Clear();
                txtdeposit.Clear();
                txtdatacreated.Clear();

                lbl_total.Text = "";
            }
            catch (Exception ex) { 
                MessageBox.Show(ex.Message);
            
            }
        }

        private void btn_totalcount_Click(object sender, EventArgs e)
        {
           
        
            try
            {
                SqlConnection con = new SqlConnection(constring);
                con.Open();

                string query = "SELECT COUNT(*) FROM Account";

                SqlCommand cmd = new SqlCommand(query, con);

                int count = (int)cmd.ExecuteScalar();

                lbl_total.Text = count.ToString();

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
    }
    


