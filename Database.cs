
using MySql.Data.MySqlClient;
using System;

namespace Spotibai
{
    public class Database
    {
        private static string serverString =
            "Server=localhost;" +
            "Port=3306;" +
            "Uid=root;" +
            "Pwd=;" +
            "SslMode=Disabled;";
        private static string connectionString =
            "Server=localhost;" +
            "Port=3306;" +
            "Database=spotibai_db;" +
            "Uid=root;" +
            "Pwd=;" +
            "SslMode=Disabled;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public static MySqlConnection GetServerConnection()
        {
            return new MySqlConnection(serverString);
        }

        public static void InitializeTables()
        {
            using (MySqlConnection con = GetServerConnection())
            {
                con.Open();
                using(MySqlCommand cmd = new MySqlCommand(
                    "CREATE DATABASE IF NOT EXISTS spotibai_db", con))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            string[] statements = new string[]
            {
                @"CREATE TABLE IF NOT EXISTS users (
                    user_id   INT AUTO_INCREMENT PRIMARY KEY,
                    username  VARCHAR(50)  NOT NULL UNIQUE,
                    password  VARCHAR(255) NOT NULL,
                    role      ENUM('admin','user') NOT NULL DEFAULT 'user'
                  )",

                @"CREATE TABLE IF NOT EXISTS songs (
                    song_id     INT AUTO_INCREMENT PRIMARY KEY,
                    title       VARCHAR(150) NOT NULL,
                    artist      VARCHAR(150) NOT NULL,
                    album       VARCHAR(150) NULL,
                    genre       VARCHAR(50)  NULL,
                    duration    INT NULL,
                    file_path   VARCHAR(500) NOT NULL,
                    added_by    INT NULL,
                    date_added  TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    FOREIGN KEY (added_by) REFERENCES users(user_id) ON DELETE SET NULL
                  )",

                  @"CREATE TABLE IF NOT EXISTS playlists (
                    playlist_id  INT AUTO_INCREMENT PRIMARY KEY,
                    user_id      INT NOT NULL,
                    name         VARCHAR(100) NOT NULL,
                    date_created TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    FOREIGN KEY (user_id) REFERENCES users(user_id) ON DELETE CASCADE
                  )",

                   @"CREATE TABLE IF NOT EXISTS playlist_songs (
                    playlist_id INT NOT NULL,
                    song_id     INT NOT NULL,
                    date_added  TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    PRIMARY KEY (playlist_id, song_id),
                    FOREIGN KEY (playlist_id) REFERENCES playlists(playlist_id) ON DELETE CASCADE,
                    FOREIGN KEY (song_id) REFERENCES songs(song_id) ON DELETE CASCADE
                  )",

                   @"INSERT IGNORE INTO users (username, password, role)
                  VALUES ('admin', 'admin123', 'admin')"
            };
            
            using (MySqlConnection con = GetConnection())
            {
                con.Open();
                foreach(string sql in statements)
                {
                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
