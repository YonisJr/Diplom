using System;
using System.Drawing;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text;
using Npgsql;
using ChildrenCenter.Models;
using ChildrenCenter.Data;

namespace ChildrenCenter.Forms
{
    public partial class LoginForm : Form
    {
        // Добавляем объявление переменной
        private bool isPasswordVisible = false;
        private DatabaseHelper dbHelper;

        public User CurrentUser { get; private set; }

        public LoginForm()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            InitializeComponent();
            dbHelper = new DatabaseHelper();
        }

        private void BtnShowPassword_Click(object sender, EventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;
            txtPassword.UseSystemPasswordChar = !isPasswordVisible;
            btnShowPassword.Text = isPasswordVisible ? "🙈" : "👁";
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Пожалуйста, введите логин и пароль!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Attempt to load connection settings at login, if not already loaded
                // ConnectionConfig.LoadSettings(); // This would be for persistent settings

                CurrentUser = dbHelper.AuthenticateUser(txtUsername.Text, txtPassword.Text);

                if (CurrentUser != null)
                {
                    if (!CurrentUser.IsActive)
                    {
                        MessageBox.Show("Учетная запись деактивирована. Обратитесь к адм��нистратору.", "Ошибка авторизации",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        CurrentUser = null; // Ensure CurrentUser is null if login fails
                        return;
                    }
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль, или пользователь неактивен!", "Ошибка авторизации",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (NpgsqlException pgEx)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {pgEx.Message}\nПожалуйста, проверьте настройки подключения или обратитесь к администратору.", "Ошибка базы данных",
                   MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (InvalidOperationException opEx) // Catch if connection string is not configured
            {
                MessageBox.Show($"{opEx.Message}\nПожалуйста, настройте подключение в модуле администратора или обратитесь к администратору.", "Ошибка конфигурации",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LinkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Для восстановления пароля обратитесь к системному администратору.",
                "Восстановление пароля", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        
    }
}
