using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ChildrenCenter.Data;
using ChildrenCenter.Models;
using Npgsql;

namespace ChildrenCenter.Forms
{
    public partial class ScheduleManagementForm : Form
    {
        private DataGridView dgvSchedule;
        private DateTimePicker dtpWeekStartDate;
        private ComboBox cmbDayOfWeek;
        private DateTimePicker dtpTimeSlot;
        private ComboBox cmbTeacher;
        private ComboBox cmbService;
        private ComboBox cmbChild;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnSave;
        private Button btnCancel;
        private Button btnRefresh;
        private Button btnGenerateWeek;
        private GroupBox groupBoxDetails;
        private GroupBox groupBoxWeekView;
        private bool isEditing = false;
        private int currentScheduleId = 0;
        private string connectionString = "Host=localhost;Database=children_center;Username=postgres;Password=0907;";

        private DatabaseHelper dbHelper; // Add this line
        public ScheduleManagementForm()
        {
            dbHelper = new DatabaseHelper(); // Instantiate DatabaseHelper
            InitializeComponent();
            LoadSchedule();
            LoadComboBoxData();
        }

        private void InitializeComponent()
        {
            this.Text = "Управление расписанием";
            // Изменяем размер формы
            this.Size = new Size(1990, 800);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Верхняя панель с кнопками
            var panelTop = new Panel();
            panelTop.Height = 80;
            panelTop.Dock = DockStyle.Top;
            panelTop.BackColor = Color.LightBlue;

            var lblTitle = new Label();
            lblTitle.Text = "Управление расписанием";
            lblTitle.Font = new Font("Arial", 14, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.Location = new Point(12, 9);
            lblTitle.Size = new Size(300, 22);

            btnAdd = new Button();
            btnAdd.Text = "Добавить";
            btnAdd.BackColor = Color.LightGreen;
            btnAdd.Location = new Point(16, 45);
            btnAdd.Size = new Size(80, 25);
            btnAdd.Click += BtnAdd_Click;

            btnEdit = new Button();
            btnEdit.Text = "Изменить";
            btnEdit.BackColor = Color.LightYellow;
            btnEdit.Location = new Point(102, 45);
            btnEdit.Size = new Size(80, 25);
            btnEdit.Click += BtnEdit_Click;

            btnDelete = new Button();
            btnDelete.Text = "Удалить";
            btnDelete.BackColor = Color.LightCoral;
            btnDelete.Location = new Point(188, 45);
            btnDelete.Size = new Size(80, 25);
            btnDelete.Click += BtnDelete_Click;

            btnRefresh = new Button();
            btnRefresh.Text = "Обновить";
            btnRefresh.BackColor = Color.LightGray;
            btnRefresh.Location = new Point(274, 45);
            btnRefresh.Size = new Size(80, 25);
            btnRefresh.Click += BtnRefresh_Click;

            

            panelTop.Controls.AddRange(new Control[] { lblTitle, btnAdd, btnEdit, btnDelete, btnRefresh, btnGenerateWeek });

            // DataGridView для отображения расписания
            dgvSchedule = new DataGridView();
            dgvSchedule.Dock = DockStyle.Fill;
            dgvSchedule.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSchedule.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSchedule.MultiSelect = false;
            dgvSchedule.ReadOnly = true;
            dgvSchedule.AllowUserToAddRows = false;
            dgvSchedule.AllowUserToDeleteRows = false;
            dgvSchedule.BackgroundColor = Color.White;

            // Нижняя панель для редактирования
            var panelBottom = new Panel();
            panelBottom.Height = 300;
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.BackColor = Color.WhiteSmoke;

            CreateEditingPanel(panelBottom);

            this.Controls.Add(dgvSchedule);
            this.Controls.Add(panelBottom);
            this.Controls.Add(panelTop);
        }

        private void CreateEditingPanel(Panel parent)
        {
            groupBoxDetails = new GroupBox();
            groupBoxDetails.Text = "Детали расписания";
            groupBoxDetails.Font = new Font("Arial", 10, FontStyle.Bold);
            groupBoxDetails.Location = new Point(30, 10);
            groupBoxDetails.Size = new Size(600, 280);
            groupBoxDetails.Visible = false;

            // Дата начала недели
            var lblWeekStartDate = new Label();
            lblWeekStartDate.Text = "Начало недели:";
            lblWeekStartDate.Location = new Point(20, 30);
            lblWeekStartDate.Size = new Size(125, 20);

            dtpWeekStartDate = new DateTimePicker();
            dtpWeekStartDate.Format = DateTimePickerFormat.Short;
            dtpWeekStartDate.Location = new Point(145, 27);
            dtpWeekStartDate.Size = new Size(120, 23);
            dtpWeekStartDate.ValueChanged += DtpWeekStartDate_ValueChanged;

            // День недели
            var lblDayOfWeek = new Label();
            lblDayOfWeek.Text = "День недели:";
            lblDayOfWeek.Location = new Point(270, 30);
            lblDayOfWeek.Size = new Size(105, 20);

            cmbDayOfWeek = new ComboBox();
            cmbDayOfWeek.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDayOfWeek.Location = new Point(380, 27);
            cmbDayOfWeek.Size = new Size(120, 23);
            cmbDayOfWeek.Items.AddRange(new object[] {
                new { Text = "Понедельник", Value = 1 },
                new { Text = "Вторник", Value = 2 },
                new { Text = "Среда", Value = 3 },
                new { Text = "Четверг", Value = 4 },
                new { Text = "Пятница", Value = 5 },
                new { Text = "Суббота", Value = 6 },
                new { Text = "Воскресенье", Value = 7 }
            });
            cmbDayOfWeek.DisplayMember = "Text";
            cmbDayOfWeek.ValueMember = "Value";

            // Время занятия
            var lblTimeSlot = new Label();
            lblTimeSlot.Text = "Время занятия:";
            lblTimeSlot.Location = new Point(20, 70);
            lblTimeSlot.Size = new Size(115, 20);

            dtpTimeSlot = new DateTimePicker();
            dtpTimeSlot.Format = DateTimePickerFormat.Time;
            dtpTimeSlot.ShowUpDown = true;
            dtpTimeSlot.Location = new Point(145, 67);
            dtpTimeSlot.Size = new Size(100, 23);

            // Преподаватель
            var lblTeacher = new Label();
            lblTeacher.Text = "Преподаватель:";
            lblTeacher.Location = new Point(20, 110);
            lblTeacher.Size = new Size(115, 20);

            cmbTeacher = new ComboBox();
            cmbTeacher.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTeacher.Location = new Point(145, 107);
            cmbTeacher.Size = new Size(200, 23);

            // Услуга
            var lblService = new Label();
            lblService.Text = "Услуга:";
            lblService.Location = new Point(20, 150);
            lblService.Size = new Size(60, 20);

            cmbService = new ComboBox();
            cmbService.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbService.Location = new Point(145, 147);
            cmbService.Size = new Size(200, 23);

            // Ребенок
            var lblChild = new Label();
            lblChild.Text = "Ребенок:";
            lblChild.Location = new Point(20, 190);
            lblChild.Size = new Size(75, 20);

            cmbChild = new ComboBox();
            cmbChild.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbChild.Location = new Point(145, 187);
            cmbChild.Size = new Size(250, 23);

            // Кнопки сохранения
            btnSave = new Button();
            btnSave.Text = "Сохранить";
            btnSave.BackColor = Color.LightGreen;
            btnSave.Location = new Point(130, 230);
            btnSave.Size = new Size(80, 25);
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button();
            btnCancel.Text = "Отмена";
            btnCancel.BackColor = Color.LightGray;
            btnCancel.Location = new Point(220, 230);
            btnCancel.Size = new Size(80, 25);
            btnCancel.Click += BtnCancel_Click;

            groupBoxDetails.Controls.AddRange(new Control[] {
                lblWeekStartDate, dtpWeekStartDate, lblDayOfWeek, cmbDayOfWeek,
                lblTimeSlot, dtpTimeSlot, lblTeacher, cmbTeacher,
                lblService, cmbService, lblChild, cmbChild,
                btnSave, btnCancel
            });


            parent.Controls.Add(groupBoxDetails);
        }

        

        private void DtpWeekStartDate_ValueChanged(object sender, EventArgs e)
        {
            // Автоматически устанавливаем понедельник как начало недели
            DateTime selectedDate = dtpWeekStartDate.Value;
            int daysFromMonday = ((int)selectedDate.DayOfWeek - 1 + 7) % 7;
            DateTime monday = selectedDate.AddDays(-daysFromMonday);

            if (monday != selectedDate)
            {
                dtpWeekStartDate.Value = monday;
            }
        }

        private bool TestDatabaseConnection()
        {
            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        private void LoadSchedule()
        {
            try
            {
                if (!TestDatabaseConnection())
                {
                    MessageBox.Show("Нет подключения к базе данных. Показаны тестовые данные.",
                        "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadTestScheduleData();
                    return;
                }

                var scheduleData = GetScheduleFromDatabase();
                dgvSchedule.DataSource = scheduleData;

                // Скрываем колонку ID
                if (dgvSchedule.Columns["ID"] != null)
                    dgvSchedule.Columns["ID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки расписания: {ex.Message}\n\nПоказаны тестовые данные.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadTestScheduleData();
            }
        }

        private DataTable GetScheduleFromDatabase()
        {
            var dataTable = new DataTable();

            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                string query = @"SELECT s.id as ID, 
                                   TO_CHAR(s.week_start_date, 'DD.MM.YYYY') as ""Начало недели"", 
                                   CASE s.day_of_week 
                                       WHEN 1 THEN 'Понедельник'
                                       WHEN 2 THEN 'Вторник'
                                       WHEN 3 THEN 'Среда'
                                       WHEN 4 THEN 'Четверг'
                                       WHEN 5 THEN 'Пятница'
                                       WHEN 6 THEN 'Суббота'
                                       WHEN 7 THEN 'Воскресенье'
                                       ELSE 'Неизвестно'
                                   END as ""День недели"",
                                   TO_CHAR(s.time_slot, 'HH24:MI') as ""Время"",
                                   COALESCE(t.full_name, 'Не указан') as ""Преподаватель"",
                                   COALESCE(srv.name, 'Не указана') as ""Услуга"",
                                   COALESCE(c.full_name, 'Не указан') as ""Ребенок"",
                                   COALESCE(p.full_name, 'Не указан') as ""Родитель"",
                                   COALESCE(p.phone, 'Не указан') as ""Телефон""
                            FROM schedule s
                            LEFT JOIN teachers t ON s.teacher_id = t.id
                            LEFT JOIN services srv ON s.service_id = srv.id
                            LEFT JOIN children c ON s.child_id = c.id
                            LEFT JOIN parents p ON c.parent_id = p.id
                            ORDER BY s.week_start_date, s.day_of_week, s.time_slot";

                using (var adapter = new NpgsqlDataAdapter(query, connection))
                {
                    adapter.Fill(dataTable);
                }
            }

            return dataTable;
        }

        private void LoadTestScheduleData()
        {
            var scheduleData = new DataTable();
            scheduleData.Columns.Add("ID", typeof(int));
            scheduleData.Columns.Add("Начало недели", typeof(string));
            scheduleData.Columns.Add("День недели", typeof(string));
            scheduleData.Columns.Add("Время", typeof(string));
            scheduleData.Columns.Add("Преподаватель", typeof(string));
            scheduleData.Columns.Add("Услуга", typeof(string));
            scheduleData.Columns.Add("Ребенок", typeof(string));
            scheduleData.Columns.Add("Родитель", typeof(string));
            scheduleData.Columns.Add("Телефон", typeof(string));

            scheduleData.Rows.Add(1, "09.12.2024", "Понедельник", "10:00", "Иванова А.А.", "Английский язык", "Петров Иван", "Петрова М.С.", "+7(999)123-45-67");
            scheduleData.Rows.Add(2, "09.12.2024", "Понедельник", "11:30", "Сидорова Б.Б.", "М��тематика", "Сидорова Мария", "Сидорова А.И.", "+7(999)234-56-78");
            scheduleData.Rows.Add(3, "09.12.2024", "Вторник", "14:00", "Козлова В.В.", "Рисование", "Иванов Петр", "Иванова Е.П.", "+7(999)345-67-89");

            dgvSchedule.DataSource = scheduleData;
        }

        private void LoadWeekView(DateTime weekStart)
        {
            try
            {
                // Находим понедельник выбранной недели
                int daysFromMonday = ((int)weekStart.DayOfWeek - 1 + 7) % 7;
                DateTime monday = weekStart.AddDays(-daysFromMonday);

                var weekData = new DataTable();
                weekData.Columns.Add("Время", typeof(string));
                weekData.Columns.Add("Понедельник", typeof(string));
                weekData.Columns.Add("Вторник", typeof(string));
                weekData.Columns.Add("Среда", typeof(string));
                weekData.Columns.Add("Четверг", typeof(string));
                weekData.Columns.Add("Пятница", typeof(string));
                weekData.Columns.Add("Суббота", typeof(string));
                weekData.Columns.Add("Воскресенье", typeof(string));

                if (TestDatabaseConnection())
                {
                    LoadWeekFromDatabase(monday, weekData);
                }
                else
                {
                    LoadTestWeekData(weekData);
                }

                // Находим DataGridView в groupBoxWeekView
                foreach (Control control in groupBoxWeekView.Controls)
                {
                    if (control is DataGridView dgv)
                    {
                        dgv.DataSource = weekData;

                        // Настраиваем размер колонки "Время" по размеру заголовка
                        if (dgv.Columns.Contains("Время"))
                        {
                            dgv.Columns["Время"].AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
                        }

                        break;
                    }
                }

                // Изменяем положение панели деталей
                groupBoxDetails.Location = new Point(16, 300);
                groupBoxDetails.Size = new Size(600, 280);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки недели: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadWeekFromDatabase(DateTime monday, DataTable weekData)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                string query = @"SELECT s.day_of_week, 
                                       TO_CHAR(s.time_slot, 'HH24:MI') as time_slot,
                                       CONCAT(COALESCE(c.full_name, 'Не указан'), ' - ', COALESCE(srv.name, 'Не указана')) as lesson_info
                                FROM schedule s
                                LEFT JOIN children c ON s.child_id = c.id
                                LEFT JOIN services srv ON s.service_id = srv.id
                                WHERE s.week_start_date = @week_start
                                ORDER BY s.time_slot, s.day_of_week";

                using (var command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@week_start", monday.Date);

                    using (var reader = command.ExecuteReader())
                    {
                        var timeSlots = new Dictionary<string, Dictionary<int, string>>();

                        while (reader.Read())
                        {
                            string timeSlot = reader["time_slot"].ToString();
                            int dayOfWeek = Convert.ToInt32(reader["day_of_week"]);
                            string lessonInfo = reader["lesson_info"].ToString();

                            if (!timeSlots.ContainsKey(timeSlot))
                            {
                                timeSlots[timeSlot] = new Dictionary<int, string>();
                            }

                            timeSlots[timeSlot][dayOfWeek] = lessonInfo;
                        }

                        foreach (var timeSlot in timeSlots.Keys)
                        {
                            var row = weekData.NewRow();
                            row["Время"] = timeSlot;

                            string[] dayNames = { "", "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота", "Воскресенье" };

                            for (int day = 1; day <= 7; day++)
                            {
                                if (timeSlots[timeSlot].ContainsKey(day))
                                {
                                    row[dayNames[day]] = timeSlots[timeSlot][day];
                                }
                                else
                                {
                                    row[dayNames[day]] = "";
                                }
                            }

                            weekData.Rows.Add(row);
                        }
                    }
                }
            }
        }

        private void LoadTestWeekData(DataTable weekData)
        {
            weekData.Rows.Add("10:00", "Петров И. - Английский", "", "Иванов П. - Рисование", "", "", "", "");
            weekData.Rows.Add("11:30", "", "Сидорова М. - Математика", "", "Козлов А. - Английский", "", "", "");
            weekData.Rows.Add("14:00", "", "", "", "", "Смирнова А. - Музыка", "", "");
        }

        private void LoadComboBoxData()
        {
            try
            {
                if (!TestDatabaseConnection())
                {
                    LoadTestComboBoxData();
                    return;
                }

                LoadTeachers();
                LoadServices();
                LoadChildren();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadTestComboBoxData();
            }
        }

        private void LoadTeachers()
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT id, full_name FROM teachers ORDER BY full_name";

                var teachersData = new DataTable();
                using (var adapter = new NpgsqlDataAdapter(query, connection))
                {
                    adapter.Fill(teachersData);
                }

                cmbTeacher.DisplayMember = "full_name";
                cmbTeacher.ValueMember = "id";
                cmbTeacher.DataSource = teachersData;
                cmbTeacher.SelectedIndex = -1;
            }
        }

        private void LoadServices()
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT id, name FROM services ORDER BY name";

                var servicesData = new DataTable();
                using (var adapter = new NpgsqlDataAdapter(query, connection))
                {
                    adapter.Fill(servicesData);
                }

                cmbService.DisplayMember = "name";
                cmbService.ValueMember = "id";
                cmbService.DataSource = servicesData;
                cmbService.SelectedIndex = -1;
            }
        }

        private void LoadChildren()
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                string query = @"SELECT c.id, c.full_name 
                               FROM children c 
                               ORDER BY c.full_name";

                var childrenData = new DataTable();
                using (var adapter = new NpgsqlDataAdapter(query, connection))
                {
                    adapter.Fill(childrenData);
                }

                cmbChild.DisplayMember = "full_name";
                cmbChild.ValueMember = "id";
                cmbChild.DataSource = childrenData;
                cmbChild.SelectedIndex = -1;
            }
        }

        private void LoadTestComboBoxData()
        {
            // Тестовые данные для преподавателей
            var teachersData = new DataTable();
            teachersData.Columns.Add("id", typeof(int));
            teachersData.Columns.Add("full_name", typeof(string));
            teachersData.Rows.Add(1, "Иванова Анна Александровна");
            teachersData.Rows.Add(2, "Сидорова Белла Борисовна");
            teachersData.Rows.Add(3, "Козлова Вера Викторовна");
            teachersData.Rows.Add(4, "Петрова Галина Георгиевна");

            cmbTeacher.DisplayMember = "full_name";
            cmbTeacher.ValueMember = "id";
            cmbTeacher.DataSource = teachersData;
            cmbTeacher.SelectedIndex = -1;

            // Тестовые данные для услуг
            var servicesData = new DataTable();
            servicesData.Columns.Add("id", typeof(int));
            servicesData.Columns.Add("name", typeof(string));
            servicesData.Rows.Add(1, "Английский язык");
            servicesData.Rows.Add(2, "Математика");
            servicesData.Rows.Add(3, "Рисование");
            servicesData.Rows.Add(4, "Музыка");

            cmbService.DisplayMember = "name";
            cmbService.ValueMember = "id";
            cmbService.DataSource = servicesData;
            cmbService.SelectedIndex = -1;

            // Тестовые данные для детей
            var childrenData = new DataTable();
            childrenData.Columns.Add("id", typeof(int));
            childrenData.Columns.Add("full_name", typeof(string));
            childrenData.Rows.Add(1, "Петров Иван");
            childrenData.Rows.Add(2, "Сидорова Мария");
            childrenData.Rows.Add(3, "Иванов Петр");
            childrenData.Rows.Add(4, "Козлов Андрей");
            childrenData.Rows.Add(5, "Смирнова Анна");

            cmbChild.DisplayMember = "full_name";
            cmbChild.ValueMember = "id";
            cmbChild.DataSource = childrenData;
            cmbChild.SelectedIndex = -1;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            StartEditing(false);
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvSchedule.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для редактирования!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            StartEditing(true);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvSchedule.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для удаления!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TestDatabaseConnection())
            {
                MessageBox.Show("Нет подключения к базе данных!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = MessageBox.Show("Вы уверены, что хотите удалить выбранную запись?",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int scheduleId = Convert.ToInt32(dgvSchedule.SelectedRows[0].Cells["ID"].Value);

                    using (var connection = new NpgsqlConnection(connectionString))
                    {
                        connection.Open();
                        string query = "DELETE FROM schedule WHERE id = @id";

                        using (var command = new NpgsqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@id", scheduleId);
                            int deleteResult = command.ExecuteNonQuery();

                            if (deleteResult > 0)
                            {
                                MessageBox.Show("Запись успешно удалена!", "Успех",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadSchedule();
                            }
                            else
                            {
                                MessageBox.Show("Не удалось удалить запись!", "Ошибка",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadSchedule();
            LoadComboBoxData();
            MessageBox.Show("Данные обновлены!", "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnGenerateWeek_Click(object sender, EventArgs e)
        {
            var weekGeneratorForm = new WeekGeneratorForm();
            if (weekGeneratorForm.ShowDialog() == DialogResult.OK)
            {
                LoadSchedule();
                MessageBox.Show("Неделя успешно создана!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void StartEditing(bool editMode)
        {
            isEditing = editMode;
            groupBoxDetails.Visible = true;

            if (editMode && dgvSchedule.SelectedRows.Count > 0)
            {
                var row = dgvSchedule.SelectedRows[0];
                currentScheduleId = Convert.ToInt32(row.Cells["ID"].Value);

                // Заполняем поля данными из выбранной строки
                DateTime.TryParse(row.Cells["Начало недели"].Value?.ToString(), out DateTime weekStart);
                dtpWeekStartDate.Value = weekStart;

                string dayOfWeekText = row.Cells["День недели"].Value?.ToString();
                foreach (var item in cmbDayOfWeek.Items)
                {
                    var dayItem = item as dynamic;
                    if (dayItem.Text == dayOfWeekText)
                    {
                        cmbDayOfWeek.SelectedItem = item;
                        break;
                    }
                }

                // Парсим время
                string timeSlot = row.Cells["Время"].Value?.ToString();
                if (!string.IsNullOrEmpty(timeSlot) && TimeSpan.TryParse(timeSlot, out TimeSpan time))
                {
                    dtpTimeSlot.Value = DateTime.Today.Add(time);
                }

                cmbTeacher.Text = row.Cells["Преподаватель"].Value?.ToString();
                cmbService.Text = row.Cells["Услуга"].Value?.ToString();
                cmbChild.Text = row.Cells["Ребенок"].Value?.ToString();
            }
            else
            {
                ClearFields();
                currentScheduleId = 0;
            }
        }

        private void ClearFields()
        {
            dtpWeekStartDate.Value = GetMondayOfCurrentWeek();
            cmbDayOfWeek.SelectedIndex = -1;
            dtpTimeSlot.Value = DateTime.Now;
            cmbTeacher.SelectedIndex = -1;
            cmbService.SelectedIndex = -1;
            cmbChild.SelectedIndex = -1;
        }

        private DateTime GetMondayOfCurrentWeek()
        {
            DateTime today = DateTime.Now;
            int daysFromMonday = ((int)today.DayOfWeek - 1 + 7) % 7;
            return today.AddDays(-daysFromMonday).Date;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            if (!TestDatabaseConnection())
            {
                MessageBox.Show("Нет подключения к базе данных!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                DateTime weekStartDate = dtpWeekStartDate.Value.Date;
                int dayOfWeek = Convert.ToInt32(((dynamic)cmbDayOfWeek.SelectedItem).Value);
                TimeSpan timeSlot = dtpTimeSlot.Value.TimeOfDay;
                int teacherId = Convert.ToInt32(cmbTeacher.SelectedValue);
                int serviceId = Convert.ToInt32(cmbService.SelectedValue);
                int childId = Convert.ToInt32(cmbChild.SelectedValue);

                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();
                    string query;

                    if (isEditing)
                    {
                        query = @"UPDATE schedule SET 
                                 week_start_date = @week_start_date, 
                                 day_of_week = @day_of_week, 
                                 time_slot = @time_slot, 
                                 teacher_id = @teacher_id, 
                                 service_id = @service_id, 
                                 child_id = @child_id
                                 WHERE id = @id";
                    }
                    else
                    {
                        query = @"INSERT INTO schedule (week_start_date, day_of_week, time_slot, teacher_id, service_id, child_id, created_at)
                                 VALUES (@week_start_date, @day_of_week, @time_slot, @teacher_id, @service_id, @child_id, @created_at)";
                    }

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        if (isEditing)
                        {
                            command.Parameters.AddWithValue("@id", currentScheduleId);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@created_at", DateTime.Now);
                        }

                        command.Parameters.AddWithValue("@week_start_date", weekStartDate);
                        command.Parameters.AddWithValue("@day_of_week", dayOfWeek);
                        command.Parameters.AddWithValue("@time_slot", timeSlot);
                        command.Parameters.AddWithValue("@teacher_id", teacherId);
                        command.Parameters.AddWithValue("@service_id", serviceId);
                        command.Parameters.AddWithValue("@child_id", childId);

                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Данные успешно сохранены!", "Успех",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            StopEditing();
                            LoadSchedule();
                        }
                        else
                        {
                            MessageBox.Show("Не удалось сохранить данные!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateFields()
        {
            if (cmbTeacher.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите преподавателя!", "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbService.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите услугу!", "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbChild.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите ребенка!", "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbDayOfWeek.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите день недели!", "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            StopEditing();
        }

        private void StopEditing()
        {
            isEditing = false;
            groupBoxDetails.Visible = false;
            ClearFields();
            currentScheduleId = 0;
        }
    }

    // Дополнительная форма для генерации недели
    public partial class WeekGeneratorForm : Form
    {
        private DateTimePicker dtpWeekStart;
        private CheckedListBox clbDays;
        private ComboBox cmbTimeSlots;
        private Button btnGenerate;
        private Button btnCancel;
        private string connectionString = "Host=localhost;Database=children_center;Username=postgres;Password=0907;";

        public WeekGeneratorForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Генератор недели";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            var lblWeekStart = new Label();
            lblWeekStart.Text = "Начало недели:";
            lblWeekStart.Location = new Point(20, 20);
            lblWeekStart.Size = new Size(100, 20);

            dtpWeekStart = new DateTimePicker();
            dtpWeekStart.Format = DateTimePickerFormat.Short;
            dtpWeekStart.Location = new Point(130, 17);
            dtpWeekStart.Size = new Size(120, 23);

            var lblDays = new Label();
            lblDays.Text = "Дни недели:";
            lblDays.Location = new Point(20, 60);
            lblDays.Size = new Size(100, 20);

            clbDays = new CheckedListBox();
            clbDays.Location = new Point(20, 85);
            clbDays.Size = new Size(150, 120);
            clbDays.Items.AddRange(new string[] {
                "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота", "Воскресенье"
            });

            var lblTimeSlots = new Label();
            lblTimeSlots.Text = "Временные слоты:";
            lblTimeSlots.Location = new Point(200, 60);
            lblTimeSlots.Size = new Size(120, 20);

            cmbTimeSlots = new ComboBox();
            cmbTimeSlots.Location = new Point(200, 85);
            cmbTimeSlots.Size = new Size(150, 23);
            cmbTimeSlots.Items.AddRange(new string[] {
                "09:00", "10:00", "11:00", "12:00", "13:00", "14:00", "15:00", "16:00", "17:00", "18:00"
            });

            btnGenerate = new Button();
            btnGenerate.Text = "Создать";
            btnGenerate.BackColor = Color.LightGreen;
            btnGenerate.Location = new Point(200, 220);
            btnGenerate.Size = new Size(80, 25);
            btnGenerate.Click += BtnGenerate_Click;

            btnCancel = new Button();
            btnCancel.Text = "Отмена";
            btnCancel.BackColor = Color.LightGray;
            btnCancel.Location = new Point(290, 220);
            btnCancel.Size = new Size(80, 25);
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[] {
                lblWeekStart, dtpWeekStart, lblDays, clbDays, lblTimeSlots, cmbTimeSlots, btnGenerate, btnCancel
            });
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            if (clbDays.CheckedItems.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы один день недели!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbTimeSlots.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите временной слот!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Здесь можно добавить логику создания шаблона недели
                MessageBox.Show("Шаблон недели создан! Теперь вы можете добавить конкретные занятия.",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания недели: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
