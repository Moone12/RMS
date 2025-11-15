using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new UserInfoSystemLoginForm());
            //Application.Run(new UserInfoSystemForm());
            //Application.Run(new CateringSystemLoginForm());
            Application.Run(new CateringMainForm());
            //Application.Run(new Form4());
        }
    }
}
