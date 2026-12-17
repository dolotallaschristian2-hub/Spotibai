using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spotibai
{
    public static class SongService
    {
        public static string MusicFolder =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Music");

        public static void AddSong(string sourceFile, string title, string artist, string album)
        {
            Directory.CreateDirectory(MusicFolder);

            string newName = Guid.NewGuid().ToString("N") + Path.GetExtension(sourceFile);
            File.Copy(sourceFile, Path.Combine(MusicFolder, newName));

            string relativePath = Path.Combine("Music", newName);

            string query = @"INSERT INTO  songs  (title, artist, album, file_path, added_by) VALUES (@title, @artist, @album, @path, @added_by)";

            using (MySqlConnection con = Database.GetConnection())
            {
                con.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, con)) 
                {
                    cmd.Parameters.AddWithValue("@title", title);
                    cmd.Parameters.AddWithValue("@artist", artist);
                    cmd.Parameters.AddWithValue("@album",
                        string.IsNullOrWhiteSpace(album) ? (object)DBNull.Value : album);
                    cmd.Parameters.AddWithValue("@path", relativePath);
                    cmd.Parameters.AddWithValue("@added_by", 
                        Session.UserId.HasValue ? (object)Session.UserId.Value : DBNull.Value);
                    cmd.ExecuteNonQuery();
                }

            }
        }

        public static List<Song> GetAllSongs() 
        { 
            var songs = new List<Song>();
            string query = "SELECT song_id, title, artist, album, file_path FROM songs ORDER BY date_added DESC";

            using(MySqlConnection con = Database.GetConnection())
            {
                con.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                using (MySqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        songs.Add(new Song
                        {
                            Id = r.GetInt32("song_id"),
                            Title = r.GetString("title"),
                            Artist = r.GetString("artist"),
                            Album = r.IsDBNull(r.GetOrdinal("album")) ? "" : r.GetString("album"),
                            FilePath = r.GetString("file_path")
                        });
                    }
                }   

            }
            return songs;
        }
    }
}
