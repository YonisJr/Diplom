using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ChildrenCenter.Data; // For ConnectionConfig and DatabaseHelper
using Npgsql; // For NpgsqlException

namespace ChildrenCenter.Forms
{
    public partial class AdminModuleForm : Form
    {
        private TabControl tabControlAdmin;
        
        // DB Connection Tab
        private TextBox txtDbHost, txtDbName, txtDbUser, txtDbPassword;
        private Button btnTestConnection, btnSaveConnection;

        // User Management Tab
        private DataGridView dgvUsers;
        private TextBox txtUserId, txtUsernameAdmin, txtFullNameAdmin, txtEmailAdmin, txtNewPasswordAdmin, txtConfirmPasswordAdmin;
        private ComboBox cmbRoleAdmin;
        private CheckBox chkIsActiveAdmin;
        private Button btnLoadUsers, btnUpdateUserAdmin, btnClearUserFieldsAdmin;

        private DatabaseHelper dbHelper;

        public AdminModuleForm()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            LoadConnectionSettingsToUI();
            PopulateRoleComboBox();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
        }

        private void InitializeComponent()
        {
            this.Text = "Модуль Администратора";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterParent;

            tabControlAdmin = new TabControl();
            tabControlAdmin.Dock = DockStyle.Fill;

            // --- Tab 1: Database Connection ---
            TabPage tabDbConnection = new TabPage("Подключение к БД");
            InitializeDbConnectionTab(tabDbConnection);
            tabControlAdmin.TabPages.Add(tabDbConnection);

            // --- Tab 2: User Management ---
            TabPage tabUserManagement = new TabPage("Управление пользователями");
            InitializeUserManagementTab(tabUserManagement);
            tabControlAdmin.TabPages.Add(tabUserManagement);
            
            this.Controls.Add(tabControlAdmin);
        }

        private void InitializeDbConnectionTab(TabPage tabPage)
        {
            var panelDb = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            txtDbHost = new TextBox { Location = new Point(150, 20), Width = 200 };
            txtDbName = new TextBox { Location = new Point(150, 50), Width = 200 };
            txtDbUser = new TextBox { Location = new Point(150, 80), Width = 200 };
            txtDbPassword = new TextBox { Location = new Point(150, 110), Width = 200, UseSystemPasswordChar = true };

            panelDb.Controls.Add(new Label { Text = "Хост:", Location = new Point(20, 23) });
            panelDb.Controls.Add(txtDbHost);
            panelDb.Controls.Add(new Label { Text = "База данных:", Location = new Point(20, 53) });
            panelDb.Controls.Add(txtDbName);
            panelDb.Controls.Add(new Label { Text = "Пользователь:", Location = new Point(20, 83) });
            panelDb.Controls.Add(txtDbUser);
            panelDb.Controls.Add(new Label { Text = "Пароль:", Location = new Point(20, 113) });
            panelDb.Controls.Add(txtDbPassword);

            btnTestConnection = new Button { Text = "Тест соединения", Location = new Point(150, 150), Width = 120 };
            btnTestConnection.Click += BtnTestConnection_Click;
            panelDb.Controls.Add(btnTestConnection);

            btnSaveConnection = new Button { Text = "Сохранить настройки", Location = new Point(280, 150), Width = 150 };
            btnSaveConnection.Click += BtnSaveConnection_Click;
            panelDb.Controls.Add(btnSaveConnection);
            
            tabPage.Controls.Add(panelDb);
        }

        private void InitializeUserManagementTab(TabPage tabPage)
        {
            var panelUser = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            btnLoadUsers = new Button { Text = "Загрузить пользователей", Location = new Point(10, 10), Width = 180 };
            btnLoadUsers.Click += BtnLoadUsers_Click;
            panelUser.Controls.Add(btnLoadUsers);

            dgvUsers = new DataGridView
            {
                Location = new Point(10, 50),
                Width = 750,
                Height = 200,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false
            };
            dgvUsers.SelectionChanged += DgvUsers_SelectionChanged;
            panelUser.Controls.Add(dgvUsers);

            var grpUserDetails = new GroupBox { Text = "Редактирование пользователя", Location = new Point(10, 260), Width = 750, Height = 250 };
            
            txtUserId = new TextBox { Location = new Point(130, 25), Width = 70, ReadOnly = true };
            txtUsernameAdmin = new TextBox { Location = new Point(130, 55), Width = 200 };
            txtFullNameAdmin = new TextBox { Location = new Point(130, 85), Width = 200 };
            txtEmailAdmin = new TextBox { Location = new Point(130, 115), Width = 200 };
            cmbRoleAdmin = new ComboBox { Location = new Point(130, 145), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            chkIsActiveAdmin = new CheckBox { Text = "Активен", Location = new Point(130, 175) };

            txtNewPasswordAdmin = new TextBox { Location = new Point(500, 55), Width = 200, UseSystemPasswordChar = true };
            txtConfirmPasswordAdmin = new TextBox { Location = new Point(500, 85), Width = 200, UseSystemPasswordChar = true };

            grpUserDetails.Controls.Add(new Label { Text = "ID:", Location = new Point(15, 28) });
            grpUserDetails.Controls.Add(txtUserId);
            grpUserDetails.Controls.Add(new Label { Text = "Логин:", Location = new Point(15, 58) });
            grpUserDetails.Controls.Add(txtUsernameAdmin);
            grpUserDetails.Controls.Add(new Label { Text = "ФИО:", Location = new Point(15, 88) });
            grpUserDetails.Controls.Add(txtFullNameAdmin);
            grpUserDetails.Controls.Add(new Label { Text = "Email:", Location = new Point(15, 118) });
            grpUserDetails.Controls.Add(txtEmailAdmin);
            grpUserDetails.Controls.Add(new Label { Text = "Роль:", Location = new Point(15, 148) });
            grpUserDetails.Controls.Add(cmbRoleAdmin);
            grpUserDetails.Controls.Add(chkIsActiveAdmin);

            grpUserDetails.Controls.Add(new Label { Text = "Новый пароль:", Location = new Point(380, 58) });
            grpUserDetails.Controls.Add(txtNewPasswordAdmin);
            grpUserDetails.Controls.Add(new Label { Text = "Подтвердите пароль:", Location = new Point(380, 88) });
            grpUserDetails.Controls.Add(txtConfirmPasswordAdmin);

            btnUpdateUserAdmin = new Button { Text = "Обновить пользователя", Location = new Point(500, 140), Width = 200 };
            btnUpdateUserAdmin.Click += BtnUpdateUserAdmin_Click;
            grpUserDetails.Controls.Add(btnUpdateUserAdmin);

            btnClearUserFieldsAdmin = new Button { Text = "Очистить поля", Location = new Point(500, 170), Width = 200 };
            btnClearUserFieldsAdmin.Click += (s, e) => ClearUserFields();
            grpUserDetails.Controls.Add(btnClearUserFieldsAdmin);

            panelUser.Controls.Add(grpUserDetails);
            tabPage.Controls.Add(panelUser);
        }

        private void LoadConnectionSettingsToUI()
        {
            ConnectionConfig.LoadSettings(); // Ensure defaults or loaded settings are used
            txtDbHost.Text = ConnectionConfig.Host;
            txtDbName.Text = ConnectionConfig.Database;
            txtDbUser.Text = ConnectionConfig.Username;
            txtDbPassword.Text = ConnectionConfig.Password;
        }

        private void PopulateRoleComboBox()
        {
            cmbRoleAdmin.Items.AddRange(new string[] { "admin", "manager", "secretary", "teacher", "accountant", "director", "psychologist", "methodist", "staff" });
        }

        private void BtnTestConnection_Click(object sender, EventArgs e)
        {
            string oldHost = ConnectionConfig.Host;
            string oldDb = ConnectionConfig.Database;
            string oldUser = ConnectionConfig.Username;
            string oldPass = ConnectionConfig.Password;

            try
            {
                ConnectionConfig.Host = txtDbHost.Text;
                ConnectionConfig.Database = txtDbName.Text;
                ConnectionConfig.Username = txtDbUser.Text;
                ConnectionConfig.Password = txtDbPassword.Text;

                if (dbHelper.TestConnection())
                {
                    MessageBox.Show("Соединение с базой данных успешно установлено!", "Тест соединения", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Не удалось установить соединение с базой данных.", "Тест соединения", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка соединения: {ex.Message}", "Тест соединения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Revert to original settings if not saving, so other parts of app aren't affected by a failed test
                ConnectionConfig.Host = oldHost;
                ConnectionConfig.Database = oldDb;
                ConnectionConfig.Username = oldUser;
                ConnectionConfig.Password = oldPass;
            }
        }

        private void BtnSaveConnection_Click(object sender, EventArgs e)
        {
            try
            {
                ConnectionConfig.SaveSettings(txtDbHost.Text, txtDbName.Text, txtDbUser.Text, txtDbPassword.Text);
                MessageBox.Show("Настройки соединения сохранены (для текущей сессии).", "Сохранение настроек", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // In a real app, this would write to a persistent config file.
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения настроек: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLoadUsers_Click(object sender, EventArgs e)
        {
            try
            {
                dgvUsers.DataSource = dbHelper.GetUsersForAdmin();
                if (dgvUsers.Columns["id"] != null) dgvUsers.Columns["id"].Width = 50;
                if (dgvUsers.Columns["username"] != null) dgvUsers.Columns["username"].Width = 120;
                if (dgvUsers.Columns["full_name"] != null) dgvUsers.Columns["full_name"].Width = 150;
                if (dgvUsers.Columns["role"] != null) dgvUsers.Columns["role"].Width = 100;
                if (dgvUsers.Columns["is_active"] != null) dgvUsers.Columns["is_active"].Width = 70;

            }
            catch (NpgsqlException pgEx)
            {
                 MessageBox.Show($"Ошибка базы данных при загрузке пользователей: {pgEx.Message}\nПроверьте настройки подключения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (InvalidOperationException opEx)
            {
                 MessageBox.Show($"{opEx.Message}", "Ошибка конфигурации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvUsers.SelectedRows[0];
                txtUserId.Text = selectedRow.Cells["id"].Value.ToString();
                txtUsernameAdmin.Text = selectedRow.Cells["username"].Value.ToString();
                txtFullNameAdmin.Text = selectedRow.Cells["full_name"].Value.ToString();
                txtEmailAdmin.Text = selectedRow.Cells["email"].Value?.ToString() ?? "";
                cmbRoleAdmin.SelectedItem = selectedRow.Cells["role"].Value.ToString();
                chkIsActiveAdmin.Checked = Convert.ToBoolean(selectedRow.Cells["is_active"].Value);
                txtNewPasswordAdmin.Clear();
                txtConfirmPasswordAdmin.Clear();
            }
        }
        
        private void ClearUserFields()
        {
            txtUserId.Clear();
            txtUsernameAdmin.Clear();
            txtFullNameAdmin.Clear();
            txtEmailAdmin.Clear();
            cmbRoleAdmin.SelectedIndex = -1;
            chkIsActiveAdmin.Checked = false;
            txtNewPasswordAdmin.Clear();
            txtConfirmPasswordAdmin.Clear();
            dgvUsers.ClearSelection();
        }

        private void BtnUpdateUserAdmin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserId.Text))
            {
                MessageBox.Show("Выберите пользователя для обновления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtUsernameAdmin.Text) || string.IsNullOrWhiteSpace(txtFullNameAdmin.Text) || cmbRoleAdmin.SelectedItem == null)
            {
                MessageBox.Show("Логин, ФИО и Роль не могут быть пустыми.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string newPassword = txtNewPasswordAdmin.Text;
            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                if (newPassword != txtConfirmPasswordAdmin.Text)
                {
                    MessageBox.Show("Новый пароль и подтверждение не совпадают.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (newPassword.Length < 6)
                {
                     MessageBox.Show("Пароль должен быть не менее 6 символов.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else // If new password fields are empty, don't change the password
            {
                newPassword = null; 
            }


            try
            {
                int userId = Convert.ToInt32(txtUserId.Text);
                bool success = dbHelper.UpdateUserAdmin(
                    userId,
                    txtUsernameAdmin.Text,
                    newPassword, // Pass null if not changing
                    cmbRoleAdmin.SelectedItem.ToString(),
                    txtFullNameAdmin.Text,
                    txtEmailAdmin.Text,
                    chkIsActiveAdmin.Checked
                );

                if (success)
                {
                    MessageBox.Show("Данные пользователя успешно обновлены.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BtnLoadUsers_Click(null, null); // Refresh list
                    ClearUserFields();
                }
                else
                {
                    MessageBox.Show("Не удалось обновить данные пользователя.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (InvalidOperationException opEx) // Catch specific exception for username conflict
            {
                MessageBox.Show(opEx.Message, "Ошибка обновления", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления пользователя: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
