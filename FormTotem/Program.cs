using System;
using System.Windows.Forms;

namespace FormTotem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormTotem());
        }
    }
}