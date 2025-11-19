// ActiveWindowMuteToggle.cs
// Target: .NET 6/7/8 (Windows). Requires NuGet package: NAudio
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ActiveWindowMuteToggle
{
    public static class Program
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool AllocConsole();

        [STAThread]
        static void Main()
        {
            #if DEBUG
            AllocConsole(); // Attach a console window for Console.WriteLine output
            Console.WriteLine("Debug console initialized");
            #endif

            ApplicationConfiguration.Initialize();

            using (var context = new TrayApplicationContext())
            {
                Application.Run(context);
            }
        }
    }
}
