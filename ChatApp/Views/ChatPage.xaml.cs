using ChatApp.Models;
using ChatApp.ViewModels;
using CommunityToolkit.Mvvm.ComponentModel;
namespace ChatApp.Views;

[QueryProperty(nameof(SelectedChat), "SelectedChat")]
public partial class ChatPage : ContentPage
{
    public ChatPage(ChatViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    public Chat SelectedChat
    {
        get => ((ChatViewModel)BindingContext).SelectedChat;
        set => ((ChatViewModel)BindingContext).SelectedChat = value;
    }
}