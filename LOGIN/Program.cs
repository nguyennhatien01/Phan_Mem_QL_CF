using System;
using System.Windows.Forms;

namespace LOGIN
{
    internal static class Program
    {
        /// <summary>
        /// Điểm bắt đầu của chương trình
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles(); // bật giao diện hiện đại
            Application.SetCompatibleTextRenderingDefault(false);

            // Mở dashboard (login flow unchanged)
            using (var login = new Login())
            {
                if (login.ShowDialog() == DialogResult.OK)
                {
                    // Start theme manager to auto-apply tone across forms
                    try { LOGIN.UI.ThemeManager.Start(); } catch { }
                    // Open main manager window instead of Dashboard
                    Application.Run(new Manager());
                    try { LOGIN.UI.ThemeManager.Stop(); } catch { }
                }
            }
        }
    }
}