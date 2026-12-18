using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Spotibai
{
    public class Playlist
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public override string ToString() => Name;
    }

    public static class PlaylistService
    {
   
        public static List<Playlist> GetForUser(int userId)
        {
            var list = new List<Playlist>();
            using (MySqlConnection con = Database.GetConnection())
            {
                con.Open();
                string q = "SELECT playlist_id, name FROM playlists WHERE user_id = @u ORDER BY name";
                using (MySqlCommand cmd = new MySqlCommand(q, con))
                {
                    cmd.Parameters.AddWithValue("@u", userId);
                    using (MySqlDataReader r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new Playlist { Id = r.GetInt32("playlist_id"), Name = r.GetString("name") });
                }

            }
            return list;
        }

        public static int Create(int userId, string name)
        {
            using (MySqlConnection con = Database.GetConnection())
            {   
                con.Open();
                string q = "INSERT INTO playlists (user_id, name) VALUES (@u, @n)";
                using (MySqlCommand cmd = new MySqlCommand(q, con))
                {
                    cmd.Parameters.AddWithValue("@u", userId);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.ExecuteNonQuery();
                    return (int)cmd.LastInsertedId;
                }

            }
        }

        public static void Delete(int playlistId, int userId)
        {
            using (MySqlConnection con = Database.GetConnection())
            {
                con.Open();
                string q = "DELETE FROM playlists    WHERE playlist_id = @p And user_id = @u";
                using (MySqlCommand cmd = new MySqlCommand(q, con))
                {
                    cmd.Parameters.AddWithValue("@p", playlistId);
                    cmd.Parameters.AddWithValue("@u", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        
        public static bool AddSong(int playlistId, int songId)
        {
            using (MySqlConnection con = Database.GetConnection())
            {
                con.Open();
                string q = "INSERT IGNORE INTO playlist_songs (playlist_id, song_id) VALUES (@p, @s)";
                using (MySqlCommand cmd = new MySqlCommand(q, con))
                {
                    cmd.Parameters.AddWithValue("@p", playlistId);
                    cmd.Parameters.AddWithValue("@s", songId);
                    return cmd.ExecuteNonQuery() > 0;

                }
            }
        }

        public static void RemoveSong(int playlistId, int songId)
        {
            using (MySqlConnection con = Database.GetConnection())
            {
                con.Open();
                string q = "DELETE FROM playlist_songs WHERE playlist_id = @p AND song_id = @s";
                using (MySqlCommand cmd = new MySqlCommand(q, con))
                {
                    cmd.Parameters.AddWithValue("@p", playlistId);
                    cmd.Parameters.AddWithValue("@s", songId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<Song> GetSongs(int playlistId)
        {
            var songs = new List<Song>();
            using (MySqlConnection con = Database.GetConnection())
            {
                con.Open();
                string q = @"SELECT s.song_id, s.title, s.artist, s.album, s.file_path
                             FROM playlist_songs ps
                             JOIN songs s ON s.song_id = ps.song_id
                             WHERE ps.playlist_id = @p
                             ORDER BY ps.date_added";
                using (MySqlCommand cmd = new MySqlCommand(q, con))
                {
                    cmd.Parameters.AddWithValue("@p", playlistId);
                    using (MySqlDataReader r = cmd.ExecuteReader())
                        while (r.Read())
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
            return songs;
        }
    }
}   
