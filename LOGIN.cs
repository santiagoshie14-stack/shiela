using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace WinFormsApp17
{
    public partial class LOGIN : Form
    {
        public LOGIN()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //get username and password from the textboxes, remove extra spaces
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            //check if username or password is equity
            if (username == "" || password == "") ;
            {
                MessageBox.Show("please enter username and password.");
                return; //stop the Login process/program
            }
            //calss db connection string
            DBConnect db = new DBConnect();

            try
            {
                db.Open(); //open Database connetion
                //SQL quary to count matching username and passwod
                string query = "SELECT COUNT (*) FROM users WHERE " +
                    "username=@username AND password=@paswrod";

                //create MTSQL command
                MySql.Data.MySqlClient.MySqlCommand amd = 
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                //and parameters to prevent SQL injection
                amd.Parameters.AddWithValue("username", username);
                amd.Parameters.AddWithValue("password", password);

                //execute query and get results
                int count = Convert.ToInt32(amd.ExecuteScalar());
                if (count == 1)
                {
                    //if i record found , login successful
                    MessageBox.Show("Login successful");
                    //open Dashboard
                    DashBoard dashBoard = new DashBoard();
                    dashBoard.Show();
                    this.Hide();
                }
                else
                {
                    //no match found
                    MessageBox.Show("Invalid Username or Password");
                }
            }
            catch (Exception ex)
            {
                //show error message if something goes wrong
                MessageBox.Show(ex.Message);
            } 
            finally
            {
                db.Close(); //close database connection
            }
            }
        }
    }
}
