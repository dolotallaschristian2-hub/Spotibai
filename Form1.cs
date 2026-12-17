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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        internal void ShowLogoutButton()
        {
            button4.Hide();
            logoutButton.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "SpotiBai - " + Session.Username + " (" + Session.Role + ")";
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form2 upd = new Form2();

            upd.FormClosed += (s, args) =>
            {
                this.Show();
            };
            upd.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Login lg = new Login();

            lg.FormClosed += (s, args) =>
            {
                this.Show();
            };

            lg.Show();
            this.Hide();
        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            Session.Logout();
            this.Close();
        }


       
    }
}
