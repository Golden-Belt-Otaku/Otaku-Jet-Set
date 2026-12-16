using System;
using System.Windows.Forms;
using OtakuJetSet.Screens;

namespace OtakuJetSet
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SetupForm());
        }
    }
}
