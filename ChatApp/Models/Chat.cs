using SQLite;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ChatApp.Models
{
    public partial class Chat : ObservableObject
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        [property: Ignore]
        [ObservableProperty]
        private Message? lastMessage = null;

        [ObservableProperty]
        private DateTime time;

        [property: Ignore]
        public string LastMessageText => LastMessage?.Text ?? "No messages yet";

        [property: Ignore]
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

        partial void OnLastMessageChanged(Message? value)
        {
            OnPropertyChanged(nameof(LastMessageText));
            OnPropertyChanged(nameof(DisplayTime));
        }
    }
}
