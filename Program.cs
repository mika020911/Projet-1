using System;
using System.Windows.Forms;
using MagasinVetementsApp.Views;
using WindowsFormsApp1;

namespace MagasinVetementsApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Dashboard());
        }
    }
}