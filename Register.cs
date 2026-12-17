using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Spotibai
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Login lg = new Login();

            lg.FormClosed += (s, args) =>
            {
                this.Show();
            };

            lg.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text;

            if(username == "" ||  password == "")
            {
                MessageBox.Show("Fill in both Fields");
                return;
            }

            string query = "INSERT INTO  users (username,password,role) VALUES (@u, @p,'user')";

            try
            {
                using (MySqlConnection con = Database.GetConnection())
                {
                    con.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@p", password);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Account Created! You can now log in.");
                this.Close();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("That username is already taken.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registration failed.\n\n" + ex.Message);
            }
        }
    }
}
