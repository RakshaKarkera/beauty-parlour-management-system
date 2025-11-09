using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Beauty_parlour_management
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
          Application.Run(new Form1());
        }
    }
}
