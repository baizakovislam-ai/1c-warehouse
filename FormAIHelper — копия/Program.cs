using System;
using System.Windows.Forms;

namespace FormAIHelper
{
    internal static class AIHelper
    {
        [STAThread]
        static void Main()
        {
            OllamaSetupChecker.RunOnce();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormConnect());
        }
    }
}
