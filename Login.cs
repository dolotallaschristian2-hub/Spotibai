using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace Spotibai
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();

            textBox2.UseSystemPasswordChar = true;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            String user = textBox1.Text;
            String pass = textBox2.Text;

            if (user == "" || pass == "")
            {
                MessageBox.Show("Please Enter Your Username or Password");
                return;
            }

            try
            {
                using (MySqlConnection con = Database.GetConnection())
                {
                    con.Open();

                    string query = "SELECT COUNT(*) FROM users " +
                                   "WHERE username = @username " +
                                   "AND password = @password";

                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@username", user);
                        cmd.Parameters.AddWithValue("@password", pass);

                        int result = Convert.ToInt32(cmd.ExecuteScalar());

                        if (result > 0)
                        {
                            MessageBox.Show("Login Successful");
                            Form1 fr = new Form1();
                            fr.ShowLogoutButton();

                            fr.FormClosed += (s, args) =>
                            {
                                textBox1.Clear();
                                textBox2.Clear();
                                this.Show();
                            };
                            fr.Show();
                            this.Hide();

                        }
                        else
                        {
                            MessageBox.Show("Incorrect Username or Password");
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Register rs = new Register();

            rs.FormClosed += (s, args) =>
            {
                this.Show();
            };
            rs.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            purgot pr = new purgot();

            pr.FormClosed += (s, args) =>
            {
                this.Show();
            };
            pr.Show();
            this.Hide();

        }
        private void TestConnection()
        {
            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();
                    MessageBox.Show("Database Connected Successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection Failed: " + ex.Message);
            }
        }
    }
}
