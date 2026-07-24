using SQLite;
using System.Collections.Generic;

namespace ChatApp.Models
{
    public class Chat
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        [Ignore]
        public Message? LastMessage { get; set; } = null;
        public DateTime Time { get; set; }

        [Ignore]
        public string LastMessageText => LastMessage?.Text ?? "No messages yet";

        [Ignore]
        public string DisplayTime
        {
            get {
                if (LastMessage == null)
                    return "";

                if (LastMessage.SendTime.Date == DateTime.Today)
                    return LastMessage.SendTime.ToString("HH:mm");

                if (LastMessage.SendTime.Date == DateTime.Today.AddDays(-1))
                    return "Yesterday";
                
                if (LastMessage.SendTime.Year == DateTime.Today.Year)
                    return LastMessage.SendTime.ToString("dd MMM");
                
                return LastMessage.SendTime.ToString("MM/dd/yyyy HH:mm");
            }
        }
        public string AvatarURL { get; set; } = string.Empty;
    }
}
