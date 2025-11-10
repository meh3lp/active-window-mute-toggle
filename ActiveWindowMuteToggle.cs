// ActiveWindowMuteToggle.cs
// Target: .NET 6/7/8 (Windows). Requires NuGet package: NAudio
using System;
using System.Windows.Forms;

namespace ActiveWindowMuteToggle
{
    public static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (var context = new TrayApplicationContext())
            {
                Application.Run(context);
            }
        }
    }
}
