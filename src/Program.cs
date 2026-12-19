using System;
using System.IO;
using System.Windows.Forms;

namespace SmartScaleExplorer
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();
            string path = (args.Length > 0 && Directory.Exists(args[0]))
                ? args[0]
                : Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            Application.Run(new MainForm(path));
        }
    }
}
