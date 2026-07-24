using ChatApp.Models;
using SQLite;
using Microsoft.Maui.Storage;
using System.IO;
using System.Diagnostics;

namespace ChatApp.Data
{
    public class AppDatabase
    {
        SQLiteAsyncConnection database;

        public async Task Init()
        {
            if (database != null)
                return;

            database = new SQLiteAsyncConnection(
                Path.Combine(FileSystem.AppDataDirectory, "chat.db"));

            await database.CreateTableAsync<Chat>();
            await database.CreateTableAsync<Message>();
        }

        public SQLiteAsyncConnection Database => database;
    }
}