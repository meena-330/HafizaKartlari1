
using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace HafizaKartlari1.Classes
{
    public static class DatabaseHelper
    {
        private static readonly string DbPath =
            Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "memory_game.db");

        private static readonly string ConnectionString =
            $"Data Source={DbPath}";

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(ConnectionString);
        }

        public static void CreateDatabase()
        {
            using (var connection = GetConnection())
            {
                connection.Open();

                string usersTable = @"
                    CREATE TABLE IF NOT EXISTS Users
                    (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT NOT NULL UNIQUE,
                        Password TEXT NOT NULL,
                        CreatedAt TEXT NOT NULL
                    );";

                string resultsTable = @"
                    CREATE TABLE IF NOT EXISTS GameResults
                    (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        UserId INTEGER NOT NULL,
                        Level TEXT NOT NULL,
                        Score INTEGER NOT NULL,
                        Duration INTEGER NOT NULL,
                        PlayedAt TEXT NOT NULL,
                        FOREIGN KEY(UserId)
                        REFERENCES Users(Id)
                    );";

                using (var command =
                    new SqliteCommand(usersTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                using (var command =
                    new SqliteCommand(resultsTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                using (var command = new SqliteCommand(
                    "PRAGMA foreign_keys = ON;", connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
