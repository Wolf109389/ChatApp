using ChatApp.Models;
using ChatApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace ChatApp.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        public ObservableCollection<Chat> Chats { get; set; } = new();

        private readonly ChatService _chatService;

        public MainViewModel(ChatService chatService)
        {
            _chatService = chatService;

            _ = LoadChatsAsync();
        }

        public async Task LoadChatsAsync()
        {
            Chats.Clear();
            var chats = await _chatService.GetChatsAsync();

            foreach (var chat in chats)
            {
                Chats.Add(chat);
            }
        }

        [RelayCommand]
        public async Task OpenChat(Chat chat)
        {
            if (chat == null)
                return;

            var navigationParameter = new Dictionary<string, object>
            {
                { "SelectedChat", chat }
            };

            await Shell.Current.GoToAsync("ChatPage", navigationParameter);
        }

        [ObservableProperty]
        private string newChatName = "";

        [ObservableProperty]
        bool isCreateChatPopupVisible = false;

        [RelayCommand]
        public async Task CreateChat()
        {
            if (string.IsNullOrWhiteSpace(NewChatName))
                return;

            var chat = await _chatService.CreateChatAsync(NewChatName);

            await LoadChatsAsync();

            NewChatName = "";
            IsCreateChatPopupVisible = false;
        }

        [RelayCommand]
        public async Task OpenModalWindowCreateChat()
        {
            IsCreateChatPopupVisible = true;
        }

        [RelayCommand]
        public async Task CancelCreateChat()
        {
            IsCreateChatPopupVisible = false;
            NewChatName = "";
        }
        [ObservableProperty]
        bool isShowButonPathDatabaseVisible = true;

        [RelayCommand]
        public async Task ShowPathDatabase()
        {
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "chat.db");
            Debug.WriteLine(dbPath);
        }
    }
}
