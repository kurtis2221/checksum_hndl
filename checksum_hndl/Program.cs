using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace checksum_hndl
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            string filename = null;
            if (args.Length > 0) filename = args[0];
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1(filename));
        }
    }
}
