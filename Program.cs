using N7_D19_PM3.BLL;
using N7_D19_PM3.GUI;

namespace N7_D19_PM3
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            AdminSession.DangXuat();
            Application.Run(new frmMain());
        }
    }
}