using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Spotibai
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
            try
            {
                Database.InitializeTables();
            }
            catch(Exception e)
            {
                MessageBox.Show("Couldn't set up the Database. Is  Mysql Running?\n\n" + e.Message);
                return;
            }
            Application.Run(new Form1());
        }
    }
}
