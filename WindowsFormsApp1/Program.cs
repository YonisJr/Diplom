using System;
using System.Windows.Forms;
using ChildrenCenter.Forms;
using ChildrenCenter.Data;

namespace ChildrenCenter
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // Load connection settings at startup (if implemented for persistence)
            // For now, this line is a placeholder for where you'd load from a file.
            // ConnectionConfig.LoadSettings(); 
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Показываем форму авторизации
            var loginForm = new LoginForm();

            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                // Если авторизация успешна, открываем главную форму
                Application.Run(new MainForm(loginForm.CurrentUser));
            }
            //Application.EnableVisualStyles();
            //Application.SetCompatibleTextRenderingDefault(false);

            //// Показываем форму авторизации
            //var AdminModuleForm = new AdminModuleForm();

            //if (AdminModuleForm.ShowDialog() == DialogResult.OK)
            //{
            //    // Если авторизация успешна, открываем главную форму
            //    Application.Run(AdminModuleForm);
            //}
        }
    }
}
