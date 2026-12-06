using System;
using System.Windows.Forms;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Forms;

namespace LibraryManagementSystem
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the Library Management System application (Section 1).
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            LibraryStore.EnsureInitialized();
            Application.Run(new MainDashboardForm());
        }
    }
}
