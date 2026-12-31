using System;
using Mjonir;

namespace AvaShellLab.Desktop;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args) => BuildMjonirApp().StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildMjonirApp() =>
        AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont().LogToTrace();
}
