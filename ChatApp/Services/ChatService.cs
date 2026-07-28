using ChatApp.Models;
using ChatApp.Data;
using System.Diagnostics;

namespace ChatApp.Services
{
    public class ChatService
    {
        AppDatabase _database;

        public event Action<int, Message>? MessageSent;

        public ChatService(AppDatabase database)
        {
            _database = database;
        }

        public async Task<List<Chat>> GetChatsAsync()
        {
            await _database.Init();

            var chats = await _database.Database
                .Table<Chat>()
                .OrderByDescending(x => x.Time)
                .ToListAsync();

            foreach (var chat in chats)
            {
                chat.LastMessage = await _database.Database
                    .Table<Message>()
                    .Where(x => x.ChatId == chat.Id)
                    .OrderByDescending(x => x.SendTime)
                    .FirstOrDefaultAsync();
            }

            return chats;
        }
        public async Task<List<Message>> GetMessagesAsync(int chatId)
        {
            await _database.Init();

            return await _database.Database
            .Table<Message>()
            .Where(x => x.ChatId == chatId)
            .ToListAsync();
        }

        public async Task SendMessageAsync(Message message) 
        {
            await _database.Init();

            await _database.Database.InsertAsync(message);

            var chat = await _database.Database
                .Table<Chat>()
                .Where(x => x.Id == message.ChatId)
                .FirstOrDefaultAsync();

            if (chat != null)
            {
                chat.Time = message.SendTime;
                await _database.Database.UpdateAsync(chat);
            }

            try
            {
                MessageSent?.Invoke(message.ChatId, message);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
        }

        public async Task<Chat> CreateChatAsync(string title)
        {
            await _database.Init();

            var chat = new Chat
            {
                Title = title,
                AvatarURL = "https://png.pngtree.com/png-vector/20190329/ourmid/pngtree-vector-avatar-icon-png-image_889339.jpg"
            };

            await _database.Database.InsertAsync(chat);

            return chat;
        }
    }
}
