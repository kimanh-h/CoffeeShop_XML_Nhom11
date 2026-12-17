using System;
using System.Windows.Forms;
using ShopCafeXML.Forms;

namespace ShopCafeXML
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}
