using ChatApp.Models;
using ChatApp.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;
using ChatApp.Services;

namespace ChatApp.ViewModels
{
    public partial class ChatViewModel : ObservableObject
    {
        private readonly ChatService _chatService;
            

        public ChatViewModel(ChatService chatService)
        {
            _chatService = chatService;
        }

        [ObservableProperty]
        private Chat selectedChat;

        [ObservableProperty]
        private string messageText;

        public ObservableCollection<Message> Messages { get; set; } = new();

        [RelayCommand]
        private async Task SendMessage()
        {
            if (SelectedChat == null)
                return;

            if (string.IsNullOrWhiteSpace(MessageText))
                return;

            var message = new Message
            {
                ChatId = SelectedChat.Id,
                Text = MessageText,
                IsMine = true,
                SendTime = DateTime.Now
            };

            await _chatService.SendMessageAsync(message);
            
            Messages.Add(message);
                
            SelectedChat.LastMessage = message;
            SelectedChat.Time = message.SendTime;

            MessageText = string.Empty;
        }

        partial void OnSelectedChatChanged(Chat value)
        {
            _ = LoadMessagesAsync();
        }
        private async Task LoadMessagesAsync()
        {
            if (SelectedChat == null)
                return;

            Messages.Clear();

            var list = await _chatService.GetMessagesAsync(SelectedChat.Id);

            foreach (var message in list)
            {
                Messages.Add(message);
            }
        }
    }
}