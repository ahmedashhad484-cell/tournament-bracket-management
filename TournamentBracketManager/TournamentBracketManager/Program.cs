using System;
using System.Runtime.InteropServices;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;

namespace TournamentBracketManager
{
    /// <summary>
    /// Custom entry point so the app shows a visible error dialog
    /// instead of silently crashing when something goes wrong.
    /// Requires DISABLE_XAML_GENERATED_MAIN in the csproj.
    /// </summary>
    public static class Program
    {
        // Native Win32 MessageBox — works even when WinUI fails to initialize
        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern int MessageBoxW(IntPtr hWnd, string text, string caption, uint type);

        private const uint MB_OK = 0x0;
        private const uint MB_ICONERROR = 0x10;

        [STAThread]
        static void Main(string[] args)
        {
            try
            {
                WinRT.ComWrappersSupport.InitializeComWrappers();

                Application.Start((p) =>
                {
                    var context = new DispatcherQueueSynchronizationContext(
                        DispatcherQueue.GetForCurrentThread());
                    System.Threading.SynchronizationContext.SetSynchronizationContext(context);
                    new App();
                });
            }
            catch (Exception ex)
            {
                string msg = $"Tournament Bracket Manager failed to start.\n\n" +
                             $"Error: {ex.Message}\n\n" +
                             $"Details:\n{ex}";

                // Write to log if possible
                try
                {
                    string crashLog = System.IO.Path.Combine(
                        AppContext.BaseDirectory, "crash.log");
                    System.IO.File.WriteAllText(crashLog,
                        $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] FATAL STARTUP CRASH\n{ex}\n");
                }
                catch { /* ignore if we can't write */ }

                // Show a native Win32 dialog so the user SEES the error
                MessageBoxW(IntPtr.Zero, msg, "Startup Error", MB_OK | MB_ICONERROR);
            }
        }
    }
}
