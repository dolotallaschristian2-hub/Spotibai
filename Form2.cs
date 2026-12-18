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
    public partial class Form2 : Form
    {
        internal bool LoginRequested = false;
        public Form2()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            button2.Click += button2_Click;
            button2.Visible = label2.Visible = Session.isGuest;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog()) 
            {
                dlg.Filter = "Audio files|*.mp3;*wav;*.m4a|All files|*.*";
                if(dlg.ShowDialog() == DialogResult.OK)
                {
                    txtFileLoc.Text = dlg.FileName;
                    if (string.IsNullOrWhiteSpace(txtFileLoc.Text))
                        txtFileLoc.Text = System.IO.Path.GetFileNameWithoutExtension(dlg.FileName);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void label5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFileLoc.Text) ||
                string.IsNullOrWhiteSpace(titletxtbox.Text) ||
                string.IsNullOrWhiteSpace(artisttxtbox.Text))
            {
                MessageBox.Show("Choose a file and fill in the title and artist. Album is Optional");
                return;
            }

            try
            {
                SongService.AddSong(txtFileLoc.Text, titletxtbox.Text.Trim(), artisttxtbox.Text.Trim(), albumtxtbox.Text.Trim());
                MessageBox.Show("Song Added!");
                txtFileLoc.Clear(); titletxtbox.Clear(); artisttxtbox.Clear(); albumtxtbox.Clear();
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Could not add  the song \n\n" + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoginRequested = true;
            this.Close();

        }
    }
}
