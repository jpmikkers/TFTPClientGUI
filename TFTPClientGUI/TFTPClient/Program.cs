using Avalonia;
using System;
namespace UIClient;

internal class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            //.With(
            //    new Win32PlatformOptions
            //    {
            //        // Enables DXGI flip-model swapchains for WinUI/DirectComposition.
            //        UseCompositionSwapChain = true,
            //        RenderingMode =
            //        [
            //            Win32RenderingMode.AngleEgl,
            //            Win32RenderingMode.Software
            //        ],
            //        CompositionMode =
            //        [
            //            Win32CompositionMode.WinUIComposition,
            //            Win32CompositionMode.DirectComposition,
            //            Win32CompositionMode.RedirectionSurface
            //        ]
            //    }
            //)
            .LogToTrace();
    //.UseManagedSystemDialogs()
}
