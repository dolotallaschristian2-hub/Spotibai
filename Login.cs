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
            string query = "Select user_id,username,role FROM users WHERE username = @u AND password = @p";

            try
            {
                using (MySqlConnection con = Database.GetConnection())
                {
                    con.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@u", textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@p", textBox2.Text);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Session.UserId = reader.GetInt32("user_id");
                                Session.Username = reader.GetString("username");
                                Session.Role = reader.GetString("role");

                                Form1 main = new Form1();
                                main.ShowLogoutButton();
                                main.FormClosed += (s, args) =>
                                {
                                    this.Close();
                                };
                                main.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Incorrect username or password");
                            }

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
