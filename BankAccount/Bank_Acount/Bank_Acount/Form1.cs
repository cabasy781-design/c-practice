using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank_Acount
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string constring = "Data Source=DESKTOP-3MJ11AA\\SQLEXPRESS; Initial catalog=Bank; Integrated Security=True";
        private void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(constring);
                con.Open();
                String query;

                if (txtdatecreated.Text == "")
                {
                    query = "insert into Acounts(fullname, Deposit,DateOfCreatedAcount) values(@fullname, @Deposit,GETDATE())";
                }
                else {
                    query = "insert into Acounts(fullname, Deposit,DateOfCreatedAcount) values(@fullname, @Deposit,@DateOfCreatedAcount)";
                }

                SqlCommand command = new SqlCommand(query, con);
                command.Parameters.AddWithValue("@Fullname", txtname.Text);
                command.Parameters.AddWithValue("@Deposit", txtdeposit.Text);
                command.Parameters.AddWithValue("@DateOfCreatedAcount", txtdatecreated.Text);

                command.ExecuteNonQuery();

                MessageBox.Show("successfull");
                con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(constring);
                con.Open();

                String query;
                query = "update Acounts set FullName = @fullname , Deposit= @Deposit ,DateOfCreatedAcount=@DateOfCreatedAcount where AcountID = @AcountID";

                SqlCommand comand = new SqlCommand(query, con);
                comand.Parameters.AddWithValue("@Fullname", txtname.Text);
                comand.Parameters.AddWithValue("@Deposit", txtdeposit.Text);
                comand.Parameters.AddWithValue("@AcountID", txtid.Text);
                comand.Parameters.AddWithValue("@DateOfCreatedAcount", txtdatecreated.Text);

                int rows = comand.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("waa lagu guulaystay");
                }
                else
                {
                    MessageBox.Show("id ayaa loo baahanyahy");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(constring);
                con.Open();

                string query = "delete Acounts where AcountId = @AcountId ";
                SqlCommand comand = new SqlCommand(query, con);
                comand.Parameters.AddWithValue("@AcountId", txtid.Text);
                int rows = comand.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("waala delte gareeyay");
                }
                else
                {
                    MessageBox.Show("error!");
                }

                con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtname.Clear();
            txtid.Clear();
            txtdeposit.Clear();
            txtdatecreated.Clear();

            lblresult.Text = "";
        }

        private void btntotal_Click(object sender, EventArgs e)
        {
            try
            {

                SqlConnection con = new SqlConnection(constring);
                con.Open();

                String query = "select count(*) from Acounts";
                SqlCommand command = new SqlCommand(query, con);

                int total = (int)command.ExecuteScalar();
                lblresult.Text = total.ToString();

                con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                SqlConnection con = new SqlConnection(constring);

                String query;
                query = "select * from Acounts";

                SqlDataAdapter add = new SqlDataAdapter(query, con);
                DataSet ds = new DataSet();
                add.Fill(ds);

                dataGridView1.DataSource = ds.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}
