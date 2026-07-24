#if WINDOWS
using Microsoft.Maui.LifecycleEvents;
using WinRT.Interop;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
#endif
using ChatApp.Data;
using ChatApp.Services;
using ChatApp.ViewModels;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.LifecycleEvents;

namespace ChatApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            builder.ConfigureLifecycleEvents(events =>
            {
#if WINDOWS
            events.AddWindows(window =>
            {
                window.OnWindowCreated(window =>
                {
                    IntPtr hWnd = WindowNative.GetWindowHandle(window);
                    WindowId windowId = Win32Interop.GetWindowIdFromWindow(hWnd);
                    AppWindow appWindow = AppWindow.GetFromWindowId(windowId);

                    appWindow.Resize(new Windows.Graphics.SizeInt32
                    {
                        Width = 420,
                        Height = 800
                    });
                });
            });
#endif
            });

#if DEBUG
            builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<AppDatabase>();

            builder.Services.AddSingleton<ChatService>();

            builder.Services.AddTransient<MainViewModel>();
            builder.Services.AddTransient<ChatViewModel>();

            return builder.Build();
        }
    }
}
