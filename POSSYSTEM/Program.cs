using POSSYSTEM.Presentation;
using POSSYSTEM.Report;
using POSSYSTEM.UI;
using POSSYSTEM.UserControll;
using System;
using System.Runtime.Versioning;
using System.Windows.Forms;
namespace POSSYSTEM
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()                                                        
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin());
        }
    }
}
