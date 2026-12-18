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
        private Playlist currentPlaylist = null;
        private bool _isSearching;
        private bool _suppressSelectionPlayback;
        private List<Song> viewSongs = new List<Song>();
        private List<Playlist> allPlaylists = new List<Playlist>();


        public Form1()
        {
            InitializeComponent();
        }

        private string SearchText()
        {
            string q = textBox1.Text.Trim();
            if (q == "Search..." || q == "Search songs or artists...") return "";
            return q;
        }
        private static bool HasText(string text, string q)
        {
            return text != null && text.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _isSearching = true;
            _suppressSelectionPlayback = true;
            try
            {
                FillPlaylistList(null);
                ApplySongFilter();

            }
            finally
            {
                _suppressSelectionPlayback = false;
                _isSearching = false;
            }
        }

        private void BindSongResults(List<Song> results)
        {
            songs = results ?? new List<Song>();

            _suppressSelectionPlayback = true;
            try
            {
                songlist.DataSource = null;
                songlist.DataSource = songs;
                songlist.ClearSelected();
            }
            finally
            {
                _suppressSelectionPlayback = false;
            }
            if (currentSong != null)
                currentIndex = songs.FindIndex(x => x.Id == currentSong.Id);
        }

        private void ApplySongFilter()
        {
            string q = SearchText();
            List<Song> shown = q == ""
                ? viewSongs
                : viewSongs.Where(s => HasText(s.Title, q) || HasText(s.Artist, q) || HasText(s.Album, q)).ToList();
            BindSongResults(shown);
        }

        internal void ShowLogoutButton()
        {
            button4.Hide();
            logoutButton.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.TextChanged -= txtSearch_TextChanged;
            textBox1.TextChanged += txtSearch_TextChanged;

            bool loggedIn = !Session.isGuest;
            playlist.Visible = button12.Visible = loggedIn;

            songlist.DoubleClick += (s, a) => PlaySong(songlist.SelectedIndex);
            songlist.MouseDown += songlist_MouseDown;

            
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

            this.VisibleChanged += (s, a) => 
            {
                if (!Visible)
                    player.controls.pause();
                else
                    LoadSongs();
            };
            this.FormClosing += (s, a) => { progressTimer.Stop(); player.controls.stop(); player.close(); };

            ReloadViews(null);

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtSearch_TextChanged(sender, e);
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
                LoadSongs();

                if (upd.LoginRequested)
                    button4_Click(this, EventArgs.Empty);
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

        private void LoadSongs()
        {
            try
            {
                viewSongs = currentPlaylist == null
                ? SongService.GetAllSongs()
                : PlaylistService.GetSongs(currentPlaylist.Id);

                ApplySongFilter();
               
            }
            catch (Exception ex)
            {
                string detail = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show("Could not load songs.\n\n" + ex.Message + "\n\n" + detail);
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
            if (_isSearching || _suppressSelectionPlayback)
                return;

            if (songlist.SelectedItem is Song selectedSong)
            {
                currentSong = selectedSong;
            }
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

        private void UpdateHeader()
        {
            label6.Text = currentPlaylist == null ? "All songs" : currentPlaylist.Name;
            button11.Visible = currentPlaylist != null && !Session.isGuest;
        }

        private void ReloadViews(int? selectId)
        {
            allPlaylists = Session.UserId.HasValue
            ? PlaylistService.GetForUser(Session.UserId.Value)
            : new List<Playlist>();

            FillPlaylistList(selectId);


            currentPlaylist = playlist.SelectedItem as Playlist;
            UpdateHeader();
            LoadSongs();
        }

        private void FillPlaylistList(int? selectId)
        {
            string q = SearchText();
            int keepId = selectId ?? (currentPlaylist != null ? currentPlaylist.Id : -1);

            playlist.SelectedIndexChanged -= playlist_Changed;
            playlist.Items.Clear();
            playlist.Items.Add("All songs");
            int select = 0;

            foreach (Playlist p in allPlaylists)
            {
                bool show = q == "" || HasText(p.Name, q) || p.Id == keepId;
                if (!show) continue;

                int idx = playlist.Items.Add(p);
                if (p.Id == keepId) select = idx;
            }

            playlist.SelectedIndex = select;
            playlist.SelectedIndexChanged += playlist_Changed;

        }

        private void DeleteSongFlow(Song song)
        {
            var answer = MessageBox.Show(
            "Delete \"" + song.Title + "\" for everyone? It will also be removed from all playlists.",
            "Delete song", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;

            if (currentSong != null && currentSong.Id == song.Id)
            {
                player.controls.stop();
                player.URL = "";
                currentSong = null;
                currentIndex = -1;
                label2.Text = "SONG TITLE";
                label3.Text = "Artist Name";
                button7.Text = "Ple";
            }

            try
            {
                SongService.DeleteSong(song);
                LoadSongs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete the song.\n\n" + ex.Message);
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {
            string name = Prompt.Show("Playlist name:");
            if (string.IsNullOrWhiteSpace(name)) return;

            try
            {
                int id = PlaylistService.Create(Session.UserId.Value, name.Trim());
                ReloadViews(id);   // jump straight into the new playlist
            }
            catch (Exception ex) { MessageBox.Show("Could not create the playlist.\n\n" + ex.Message); }

        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (currentPlaylist == null) return;

            var answer = MessageBox.Show("Delete \"" + currentPlaylist.Name + "\"? The songs themselves stay.",
                                         "Delete playlist", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes) return;

            try
            {
                PlaylistService.Delete(currentPlaylist.Id, Session.UserId.Value);
                ReloadViews(null);   // back to "All songs"
            }
            catch (Exception ex) { MessageBox.Show("Could not delete the playlist.\n\n" + ex.Message); 
            }
        }

        private void songlist_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;

            int i = songlist.IndexFromPoint(e.Location);
            if (i < 0) return;
            songlist.SelectedIndex = i;

            ShowSongMenu(songlist, e.Location, songs[i]);
        }

        private void playlist_EnabledChanged(object sender, EventArgs e)
        {

        }

        private void playlist_Changed(object sender, EventArgs e)
        {
            currentPlaylist = playlist.SelectedItem as Playlist;
            UpdateHeader();
            LoadSongs();
        }

        private void button13_Click(object sender, EventArgs e)
        {
           
        }

        private void ShowSongMenu(Control anchor, Point where, Song song)
        {
            if (Session.isGuest)
            {
                MessageBox.Show("Log in to use playlists.");
                return;
            }

            var menu = new ContextMenuStrip();

            var addMenu = new ToolStripMenuItem("Add to playlist");
            foreach (Playlist p in PlaylistService.GetForUser(Session.UserId.Value))
            {
                Playlist pl = p;
                addMenu.DropDownItems.Add(pl.Name, null, (s2, a2) =>
                {
                    bool added = PlaylistService.AddSong(pl.Id, song.Id);
                    MessageBox.Show(added ? "Added to " + pl.Name : "Already in " + pl.Name);
                });
            }
            if (addMenu.DropDownItems.Count == 0)
                addMenu.DropDownItems.Add("(no playlists yet)").Enabled = false;
            menu.Items.Add(addMenu);

            if (currentPlaylist != null)
            {
                menu.Items.Add("Remove from this playlist", null, (s2, a2) =>
                {
                    PlaylistService.RemoveSong(currentPlaylist.Id, song.Id);
                    LoadSongs();
                });
            }

            if (Session.isAdmin)
            {
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add("Delete song (admin)", null, (s2, a2) => DeleteSongFlow(song));
            }

            menu.Show(anchor, where);
        }
    }
}
