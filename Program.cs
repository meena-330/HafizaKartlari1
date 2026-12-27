
using HafizaKartlari1.Classes;
using System;
using System.Windows.Forms;

namespace HafizaKartlari1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            DatabaseHelper.CreateDatabase();

            Application.Run(new AuthForm());
        }
    }
}
