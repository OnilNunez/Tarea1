using AgroBadia;
using System;
using System.Windows.Forms;

namespace AgroBadia
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}