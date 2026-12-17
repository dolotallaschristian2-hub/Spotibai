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
        //Variables
        private WMPLib.WindowsMediaPlayer player = new WMPLib.WindowsMediaPlayer();
        private List<Song> songs = new List<Song>();
        private Song currentSong = null;
        private int currentIndex = -1;
        private bool shuffle = false;
        private int loopMode = 0;
        private Random rng = new Random();
        private Timer progressTimer = new Timer { Interval = 500 };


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
            LoadSongs();
            button5.Click += shuffleBtn_Click;
            button6.Click += prevBtn_Click;
            button7.Click += pauseplayBtn_Click;
            button8.Click += nextBtn_Click;
            button9.Click += loopBtn_Click;
            button10.Click += muteBtn_Click;
            trackProgress.Scroll += (s, a) => player.controls.currentPosition = trackProgress.Value;

            player.PlayStateChange += new WMPLib._WMPOCXEvents_PlayStateChangeEventHandler(Player_PlayStateChange);

            progressTimer.Tick += ProgressTimer_Tick;
            progressTimer.Start();

            this.VisibleChanged += (s, a) => { if (!Visible) player.controls.pause(); };
            this.FormClosing += (s, a) => { progressTimer.Stop(); player.controls.stop(); player.close(); };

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

            upd.FormClosed += (s, args) => LoadSongs();
            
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

        private void LoadSongs()
        {
            try
            {   
                songs = SongService.GetAllSongs();
                songlist.DataSource = null;
                songlist.DataSource = songs;

                if(currentSong != null) 
                    currentIndex = songs.FindIndex(x => x.Id == currentSong.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load songs.\n\n" + ex.Message);
            }
        }

        private void PlaySong(int index)
        {
            if (index < 0 || index >= songs.Count) return;

            Song song = songs[index];
            if (!System.IO.File.Exists(song.FullPath))
            {
                MessageBox.Show("This song's file isn't on this computer.");
                return;
            }
            currentIndex = index;
            currentSong = song;
            songlist.SelectedIndex = index;

            player.URL = song.FullPath;
            label2.Text = song.Title;
            label3.Text = song.Artist;
            button7.Text = "Pos";
        }

        private void PlayNext(bool songEnded)
        {
            if (songs.Count == 0) return;

            if (songEnded && loopMode == 2)
            {
                PlaySong(currentIndex);
                return;
            }

            int next;
            if (shuffle && songs.Count > 1)
            {
                do { next = rng.Next(songs.Count); } while (next == currentIndex);
            }
            else
            {
                next = currentIndex + 1;
                if(next >= songs.Count)
                {
                    if(!songEnded || loopMode ==1) next = 0;
                    else 
                    { 
                        button7.Text = "Ple"; return; 
                    }
                }
                PlaySong(next);
            }
        }

        private void SetToggleLook(Button b, bool on)
        {
            b.ForeColor = on ? Color.LimeGreen : Color.Black;   
        }

        private void  pauseplayBtn_Click(object sender, EventArgs e)
        {
            var state = player.playState;

            if(state == WMPLib.WMPPlayState.wmppsPlaying)
            {
                player.controls.pause();
                button7.Text = "Ple";
            }
            else if (state == WMPLib.WMPPlayState.wmppsPaused)
            {
                player.controls.play();
                button7.Text = "Pos";
            }
            else
            {
                PlaySong(songlist.SelectedIndex >= 0 ? songlist.SelectedIndex : 0);
            }
        }

        private void nextBtn_Click(object sender, EventArgs e)
        {
            PlayNext(false);
        }

        private void prevBtn_Click(Object sender, EventArgs e)
        {
            if(songs.Count == 0)
            {
                return;
            }

            if(currentSong != null && player.controls.currentPosition > 3)
            {
                player.controls.currentPosition = 0;
                return;
            }
            int prev = currentIndex - 1;
            if (prev < 0) prev = songs.Count - 1;
            PlaySong(prev);
        }

        private void shuffleBtn_Click(object sender, EventArgs e)
        {
            shuffle = !shuffle;
            SetToggleLook(button5, shuffle);
        }

        private void loopBtn_Click(object sender, EventArgs e)
        {
            loopMode = (loopMode + 1) % 3;
            button9.Text = loopMode == 0 ? "Luf" : loopMode == 1 ? "Luf All" : "Luf 1";
            SetToggleLook(button9, loopMode != 0);
        }
        private void muteBtn_Click(object sender, EventArgs e)
        {
            player.settings.mute = !player.settings.mute;
            button10.Text = player.settings.mute ? "Unmyut" : "Myut";
        }

        private void ProgressTimer_Tick(object sender, EventArgs e)
        {
            if(player.currentMedia == null)
            {
                return;
            }

            double duration = player.currentMedia.duration;
            if(duration > 0)
            {
                trackProgress.Maximum = (int)duration;
                trackProgress.Value = Math.Min((int)player.controls.currentPosition, trackProgress.Maximum);
                label4.Text = player.controls.currentPositionString;
                label5.Text = player.currentMedia.durationString;
            }
        }

        private void Player_PlayStateChange(int newState)
        {
            if(newState == (int)WMPLib.WMPPlayState.wmppsMediaEnded)
            {
                this.BeginInvoke((Action)(() => PlayNext(true)));
            }
        }



        private void songlist_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void songlist_DoubleClick_1(object sender, EventArgs e)
        {
            Song song = songlist.SelectedItem as Song;
            if (song == null) return;

            if (!System.IO.File.Exists(song.FullPath))
            {
                MessageBox.Show("This song's file isn't on this computer.");
                return;
            }

            player.URL = song.FullPath;
            player.controls.play();
            label2.Text = song.Title;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {

        }
    }
}
