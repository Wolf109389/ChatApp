using ChatApp;

namespace ChatApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("ChatPage", typeof(Views.ChatPage));
        }
    }
}
