using AkcentTest.Application;
using AkcentTest.UI;
using System;
using System.Windows.Forms;

using WinFormsApp = System.Windows.Forms.Application;

namespace AkcentTest
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            WinFormsApp.EnableVisualStyles();
            WinFormsApp.SetCompatibleTextRenderingDefault(false);

            string connStr = "";

            using (var connectionForm = new ConnectionForm())
            {
                if (connectionForm.ShowDialog() == DialogResult.OK)
                {
                    connStr = connectionForm.ConnectionString;
                }
                else
                {
                    return;
                }
            }

            WinFormsApp.Run(
                new MainForm(
                    new SqlLookupDataProvider(connStr),
                    new SqlEmployeeDataProvider(connStr)
                )
            );
        }
    }
}
