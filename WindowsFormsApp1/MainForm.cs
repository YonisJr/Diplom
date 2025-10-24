using System;
using System.Drawing;
using System.Windows.Forms;
using ChildrenCenter.Models;
using ChildrenCenter.Forms;

namespace ChildrenCenter
{
    public partial class MainForm : Form
    {
        private User currentUser;
      

        public MainForm(User user)
        {

            currentUser = user;
            InitializeComponent();
            SetupMenuByRole();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
        }

     

        

        

        private void SetupMenuByRole()
        {
            

            // Общие пункты меню
            var fileMenu = new ToolStripMenuItem("Файл");
            fileMenu.DropDownItems.Add("Выход", null, (s, e) => Application.Exit());

            // Меню в зависимости от роли
            if (currentUser.Role == "admin")
            {
                SetupAdminMenu();
            }
            else if (currentUser.Role == "manager")
            {
                SetupManagerMenu();
            }
            else if (currentUser.Role == "director")
            {
                SetupDirectorMenu();
            }

            var helpMenu = new ToolStripMenuItem("Справка");
            helpMenu.DropDownItems.Add("О программе", null, ShowAbout);

            
        }

        private void SetupDirectorMenu() 
        {
            // Меню для руководителя (может быть урезано по сравнению с админом)
            var parentsMenu = new ToolStripMenuItem("Родители и дети");
            parentsMenu.DropDownItems.Add("Управление родителями", null, (s, e) => OpenParentsForm());
            parentsMenu.DropDownItems.Add("Управление детьми", null, (s, e) => OpenChildrenForm());

            var teachersMenu = new ToolStripMenuItem("Преподаватели");
            teachersMenu.DropDownItems.Add("Управление преподавателями", null, (s, e) => OpenTeachersForm());

            var servicesMenu = new ToolStripMenuItem("Услуги");
            servicesMenu.DropDownItems.Add("Управление услугами", null, (s, e) => OpenServicesForm());

            var scheduleMenu = new ToolStripMenuItem("Расписание");
            scheduleMenu.DropDownItems.Add("Составить расписание", null, (s, e) => OpenScheduleForm());
            scheduleMenu.DropDownItems.Add("Просмотр расписания", null, (s, e) => OpenScheduleViewForm());

            var attendanceMenu = new ToolStripMenuItem("Посещаемость");
            attendanceMenu.DropDownItems.Add("Отметка посещаемости", null, (s, e) => OpenAttendanceForm());
            attendanceMenu.DropDownItems.Add("Перерасчет оплаты", null, (s, e) => OpenPaymentRecalculationForm());

            var helpMenu = new ToolStripMenuItem("Справка");
            helpMenu.DropDownItems.Add("О программе", null, ShowAbout);

            var fileMenu = new ToolStripMenuItem("Файл");
            fileMenu.DropDownItems.Add("Выход", null, (s, e) => Application.Exit());
            // Руководитель не имеет доступа к системным настройкам по умолчанию
            // Если нужно, можно добавить adminMenu и сюда.

            menuStrip.Items.AddRange(new ToolStripItem[] {
                parentsMenu, teachersMenu, servicesMenu, scheduleMenu, attendanceMenu,helpMenu,fileMenu
            });
            
        }

        private void SetupManagerMenu()
        {
            // Меню для администратора
            var parentsMenu = new ToolStripMenuItem("Родители и дети");
            parentsMenu.DropDownItems.Add("Управление родителями", null, (s, e) => OpenParentsForm());
            parentsMenu.DropDownItems.Add("Управление детьми", null, (s, e) => OpenChildrenForm());

            var scheduleMenu = new ToolStripMenuItem("Расписание");
            scheduleMenu.DropDownItems.Add("Составить расписание", null, (s, e) => OpenScheduleForm());
            scheduleMenu.DropDownItems.Add("Просмотр расписания", null, (s, e) => OpenScheduleViewForm());

            var attendanceMenu = new ToolStripMenuItem("Посещаемость");
            attendanceMenu.DropDownItems.Add("Отметка посещаемости", null, (s, e) => OpenAttendanceForm());
            var helpMenu = new ToolStripMenuItem("Справка");
            helpMenu.DropDownItems.Add("О программе", null, ShowAbout);

            var fileMenu = new ToolStripMenuItem("Файл");
            fileMenu.DropDownItems.Add("Выход", null, (s, e) => Application.Exit());
            menuStrip.Items.AddRange(new ToolStripItem[]{parentsMenu, scheduleMenu, attendanceMenu,helpMenu,fileMenu });
        }

        private void SetupAdminMenu()
        {
            var AdminModul = new ToolStripMenuItem("Админ!");
            AdminModul.DropDownItems.Add("Административная панель", null, (s, e) => OpenAdminModuleForm());

            var fileMenu = new ToolStripMenuItem("Файл");
            fileMenu.DropDownItems.Add("Выход", null, (s, e) => Application.Exit());

            menuStrip.Items.AddRange(new ToolStripItem[]{AdminModul,fileMenu});
        }

        // Методы для открытия форм
        private void OpenParentsForm()
        {
            try
            {
                var form = new ParentsManagementForm();
                ShowFormInPanel(form);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenChildrenForm()
        {
            try
            {
                var form = new ChildrenManagementForm();
                ShowFormInPanel(form);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenTeachersForm()
        {
            try
            {
                var form = new TeachersManagementForm();
                ShowFormInPanel(form);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenServicesForm()
        {
            try
            {
                var form = new ServicesManagementForm();
                ShowFormInPanel(form);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenScheduleForm()
        {
            try
            {
                var form = new ScheduleManagementForm();
                ShowFormInPanel(form);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия формы расписания: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenScheduleViewForm()
        {
            try
            {
                var form = new ScheduleViewForm();
                ShowFormInPanel(form);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия формы просмотра расписания: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenAttendanceForm()
        {
            try
            {
                // Создаем форму посещаемости
                var attendanceForm = new AttendanceForm();

                // Очищаем главную панель
                mainPanel.Controls.Clear();

                // Настраиваем форму для отображения в панели
                attendanceForm.TopLevel = false;
                attendanceForm.FormBorderStyle = FormBorderStyle.None;
                attendanceForm.Dock = DockStyle.Fill;

                // Добавляем форму в панель и показываем
                mainPanel.Controls.Add(attendanceForm);
                attendanceForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия формы посещаемости: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenPaymentRecalculationForm()
        {
            try
            {
                var form = new PaymentRecalculationForm();
                ShowFormInPanel(form);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия формы перерасчета оплаты: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowFormInPanel(Form form)
        {
            try
            {
                mainPanel.Controls.Clear();
                form.TopLevel = false;
                form.FormBorderStyle = FormBorderStyle.None;
                form.Dock = DockStyle.Fill;
                mainPanel.Controls.Add(form);
                form.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка отображения формы: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowWelcomeMessage()
        {
            welcomeLabel = new Label();
            welcomeLabel.Text = $"Добро пожаловать, {currentUser.FullName}!\n\nВыберите нужный раздел из меню для работы с системой.";
            welcomeLabel.Font = new Font("Arial", 14, FontStyle.Regular);
            welcomeLabel.ForeColor = Color.DarkBlue;
            welcomeLabel.TextAlign = ContentAlignment.MiddleCenter;
            welcomeLabel.Dock = DockStyle.Fill;
           
        }

        private string GetRoleDisplayName(string role)
        {
            switch (role)
            {
                case "admin":
                    return "Администратор";
                case "manager":
                    return "Руководитель";
                default:
                    return "Неизвестно";
            }
        }

        private void ShowAbout(object sender, EventArgs e)
        {
            MessageBox.Show("Система управления детским центром\nВерсия 1.0\n© 2024",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OpenAdminModuleForm()
        {
            try
            {
                var form = new AdminModuleForm();
                // Admin module is usually a dialog, not MDI child
                form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия модуля администратора: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
    }
}
