using System;
using System.Windows.Forms;
using FlowerMAX.WinFormsApp.Forms;

namespace FlowerMAX.WinFormsApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}