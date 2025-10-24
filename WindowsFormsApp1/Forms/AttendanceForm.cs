using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using Npgsql;
using ChildrenCenter.Data;

namespace ChildrenCenter.Forms
{
    public partial class AttendanceForm : Form
    {
        private DataGridView dgvAttendance;
        private DateTimePicker dtpDate;
        private ComboBox cmbTeacher;
        private ComboBox cmbService;
        private ComboBox cmbChild;
        private Button btnLoadSchedule;
        private Button btnSaveAttendance;
        private Button btnMarkAllPresent;
        private Button btnMarkAllAbsent;
        private Button btnClearFilters;
        private Label lblSelectedDate;
        private Label lblTotalStudents;
        private Label lblPresentCount;
        private Label lblAbsentCount;
        private GroupBox groupBoxControls;
        private GroupBox groupBoxStatistics;
        private string connectionString = "Host=localhost;Database=children_center;Username=postgres;Password=0907;";

        public AttendanceForm()
        {
            InitializeComponent();
            LoadFilterData();
            LoadTodaySchedule();
        }

        private void InitializeComponent()
        {
            this.Text = "Отметка посещаемости";
            this.Size = new Size(1400, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Верхняя панель с заголовком
            var panelTop = new Panel();
            panelTop.Height = 60;
            panelTop.Dock = DockStyle.Top;
            panelTop.BackColor = Color.LightBlue;

            var lblTitle = new Label();
            lblTitle.Text = "Отметка посещаемости занятий";
            lblTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.Location = new Point(12, 15);
            lblTitle.Size = new Size(400, 30);

            panelTop.Controls.Add(lblTitle);

            // Панель управления
            CreateControlPanel();

            // DataGridView для отображения списка занятий
            dgvAttendance = new DataGridView();
            dgvAttendance.Dock = DockStyle.Fill;
            dgvAttendance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAttendance.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAttendance.MultiSelect = false;
            dgvAttendance.ReadOnly = false;
            dgvAttendance.AllowUserToAddRows = false;
            dgvAttendance.AllowUserToDeleteRows = false;
            dgvAttendance.BackgroundColor = Color.White;
            dgvAttendance.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            dgvAttendance.CellValueChanged += DgvAttendance_CellValueChanged;

            // Панель статистики
            CreateStatisticsPanel();

            this.Controls.Add(dgvAttendance);
            this.Controls.Add(groupBoxStatistics);
            this.Controls.Add(groupBoxControls);
            this.Controls.Add(panelTop);
        }

        private void CreateControlPanel()
        {
            groupBoxControls = new GroupBox();
            groupBoxControls.Text = "Фильтры и управление";
            groupBoxControls.Font = new Font("Arial", 10, FontStyle.Bold);
            groupBoxControls.Height = 120;
            groupBoxControls.Dock = DockStyle.Top;
            groupBoxControls.BackColor = Color.WhiteSmoke;

            // Дата
            var lblDate = new Label();
            lblDate.Text = "Дата занятий:";
            lblDate.Location = new Point(10, 30);
            lblDate.Size = new Size(105, 20);

            dtpDate = new DateTimePicker();
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(115, 27);
            dtpDate.Size = new Size(120, 23);
            dtpDate.Value = DateTime.Now;

            // Преподаватель
            var lblTeacher = new Label();
            lblTeacher.Text = "Преподаватель:";
            lblTeacher.Location = new Point(240, 30);
            lblTeacher.Size = new Size(124, 20);

            cmbTeacher = new ComboBox();
            cmbTeacher.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTeacher.Location = new Point(370, 27);
            cmbTeacher.Size = new Size(180, 23);

            // Услуга
            var lblService = new Label();
            lblService.Text = "Услуга:";
            lblService.Location = new Point(555, 30);
            lblService.Size = new Size(60, 20);

            cmbService = new ComboBox();
            cmbService.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbService.Location = new Point(620, 27);
            cmbService.Size = new Size(150, 23);

            // Ребенок
            var lblChild = new Label();
            lblChild.Text = "Ребенок:";
            lblChild.Location = new Point(780, 30);
            lblChild.Size = new Size(80, 20);

            cmbChild = new ComboBox();
            cmbChild.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbChild.Location = new Point(860, 27);
            cmbChild.Size = new Size(180, 23);

            // Кнопки управления
            btnLoadSchedule = new Button();
            btnLoadSchedule.Text = "Загрузить расписание";
            btnLoadSchedule.BackColor = Color.LightBlue;
            btnLoadSchedule.Location = new Point(20, 70);
            btnLoadSchedule.Size = new Size(140, 30);
            btnLoadSchedule.Click += BtnLoadSchedule_Click;

            btnClearFilters = new Button();
            btnClearFilters.Text = "Сбросить фильтры";
            btnClearFilters.BackColor = Color.LightGray;
            btnClearFilters.Location = new Point(170, 70);
            btnClearFilters.Size = new Size(120, 30);
            btnClearFilters.Click += BtnClearFilters_Click;

            btnMarkAllPresent = new Button();
            btnMarkAllPresent.Text = "Все присутствуют";
            btnMarkAllPresent.BackColor = Color.LightGreen;
            btnMarkAllPresent.Location = new Point(300, 70);
            btnMarkAllPresent.Size = new Size(120, 30);
            btnMarkAllPresent.Click += BtnMarkAllPresent_Click;

            btnMarkAllAbsent = new Button();
            btnMarkAllAbsent.Text = "Все отсутствуют";
            btnMarkAllAbsent.BackColor = Color.LightCoral;
            btnMarkAllAbsent.Location = new Point(430, 70);
            btnMarkAllAbsent.Size = new Size(120, 30);
            btnMarkAllAbsent.Click += BtnMarkAllAbsent_Click;

            btnSaveAttendance = new Button();
            btnSaveAttendance.Text = "Сохранить посещаемость";
            btnSaveAttendance.BackColor = Color.Gold;
            btnSaveAttendance.Location = new Point(880, 70);
            btnSaveAttendance.Size = new Size(180, 30);
            btnSaveAttendance.Click += BtnSaveAttendance_Click;

            groupBoxControls.Controls.AddRange(new Control[] {
                lblDate, dtpDate, lblTeacher, cmbTeacher, lblService, cmbService, lblChild, cmbChild,
                btnLoadSchedule, btnClearFilters, btnMarkAllPresent, btnMarkAllAbsent, btnSaveAttendance
            });
        }

        private void CreateStatisticsPanel()
        {
            groupBoxStatistics = new GroupBox();
            groupBoxStatistics.Text = "Статистика";
            groupBoxStatistics.Font = new Font("Arial", 10, FontStyle.Bold);
            groupBoxStatistics.Height = 80;
            groupBoxStatistics.Dock = DockStyle.Bottom;
            groupBoxStatistics.BackColor = Color.WhiteSmoke;

            lblSelectedDate = new Label();
            lblSelectedDate.Text = $"Выбранная дата: {DateTime.Now:dd.MM.yyyy}";
            lblSelectedDate.Font = new Font("Arial", 10, FontStyle.Bold);
            lblSelectedDate.ForeColor = Color.DarkBlue;
            lblSelectedDate.Location = new Point(20, 25);
            lblSelectedDate.Size = new Size(200, 20);

            lblTotalStudents = new Label();
            lblTotalStudents.Text = "Всего учеников: 0";
            lblTotalStudents.Location = new Point(250, 25);
            lblTotalStudents.Size = new Size(150, 20);

            lblPresentCount = new Label();
            lblPresentCount.Text = "Присутствуют: 0";
            lblPresentCount.ForeColor = Color.Green;
            lblPresentCount.Font = new Font("Arial", 9, FontStyle.Bold);
            lblPresentCount.Location = new Point(420, 25);
            lblPresentCount.Size = new Size(120, 20);

            lblAbsentCount = new Label();
            lblAbsentCount.Text = "Отсутствуют: 0";
            lblAbsentCount.ForeColor = Color.Red;
            lblAbsentCount.Font = new Font("Arial", 9, FontStyle.Bold);
            lblAbsentCount.Location = new Point(560, 25);
            lblAbsentCount.Size = new Size(120, 20);

            groupBoxStatistics.Controls.AddRange(new Control[] {
                lblSelectedDate, lblTotalStudents, lblPresentCount, lblAbsentCount
            });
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

        private void LoadFilterData()
        {
            try
            {
                if (!TestDatabaseConnection())
                {
                    MessageBox.Show("Нет подключения к базе данных. Показаны тестовые данные.",
                        "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadTestFilterData();
                    return;
                }

                LoadTeachersFromDatabase();
                LoadServicesFromDatabase();
                LoadChildrenFromDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных фильтров: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadTestFilterData();
            }
        }

        private void LoadTeachersFromDatabase()
        {
            try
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

                    // Добавляем опцию "Все преподаватели"
                    var allTeachersRow = teachersData.NewRow();
                    allTeachersRow["id"] = 0;
                    allTeachersRow["full_name"] = "Все преподаватели";
                    teachersData.Rows.InsertAt(allTeachersRow, 0);

                    cmbTeacher.DisplayMember = "full_name";
                    cmbTeacher.ValueMember = "id";
                    cmbTeacher.DataSource = teachersData;
                    cmbTeacher.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки преподавателей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadServicesFromDatabase()
        {
            try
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

                    // Добавляем опцию "Все услуги"
                    var allServicesRow = servicesData.NewRow();
                    allServicesRow["id"] = 0;
                    allServicesRow["name"] = "Все услуги";
                    servicesData.Rows.InsertAt(allServicesRow, 0);

                    cmbService.DisplayMember = "name";
                    cmbService.ValueMember = "id";
                    cmbService.DataSource = servicesData;
                    cmbService.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки услуг: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadChildrenFromDatabase()
        {
            try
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

                    // Добавляем опцию "Все дети"
                    var allChildrenRow = childrenData.NewRow();
                    allChildrenRow["id"] = 0;
                    allChildrenRow["full_name"] = "Все дети";
                    childrenData.Rows.InsertAt(allChildrenRow, 0);

                    cmbChild.DisplayMember = "full_name";
                    cmbChild.ValueMember = "id";
                    cmbChild.DataSource = childrenData;
                    cmbChild.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки детей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTestFilterData()
        {
            // Преподаватели
            var teachersData = new DataTable();
            teachersData.Columns.Add("id", typeof(int));
            teachersData.Columns.Add("full_name", typeof(string));
            teachersData.Rows.Add(0, "Все преподаватели");
            teachersData.Rows.Add(1, "Иванова Анна Александровна");
            teachersData.Rows.Add(2, "Сидорова Белла Борисовна");
            teachersData.Rows.Add(3, "Козлова Вера Викторовна");
            teachersData.Rows.Add(4, "Петрова Галина Георгиевна");

            cmbTeacher.DisplayMember = "full_name";
            cmbTeacher.ValueMember = "id";
            cmbTeacher.DataSource = teachersData;
            cmbTeacher.SelectedIndex = 0;

            // Услуги
            var servicesData = new DataTable();
            servicesData.Columns.Add("id", typeof(int));
            servicesData.Columns.Add("name", typeof(string));
            servicesData.Rows.Add(0, "Все услуги");
            servicesData.Rows.Add(1, "Английский язык");
            servicesData.Rows.Add(2, "Математика");
            servicesData.Rows.Add(3, "Рисование");
            servicesData.Rows.Add(4, "Музыка");

            cmbService.DisplayMember = "name";
            cmbService.ValueMember = "id";
            cmbService.DataSource = servicesData;
            cmbService.SelectedIndex = 0;

            // Дети
            var childrenData = new DataTable();
            childrenData.Columns.Add("id", typeof(int));
            childrenData.Columns.Add("full_name", typeof(string));
            childrenData.Rows.Add(0, "Все дети");
            childrenData.Rows.Add(1, "Петров Иван");
            childrenData.Rows.Add(2, "Сидорова Мария");
            childrenData.Rows.Add(3, "Иванов Петр");
            childrenData.Rows.Add(4, "Козлов Андрей");
            childrenData.Rows.Add(5, "Смирнова Анна");

            cmbChild.DisplayMember = "full_name";
            cmbChild.ValueMember = "id";
            cmbChild.DataSource = childrenData;
            cmbChild.SelectedIndex = 0;
        }

        private void LoadTodaySchedule()
        {
            LoadScheduleForDate(DateTime.Now);
        }

        private void LoadScheduleForDate(DateTime date)
        {
            
            try
            {
                if (!TestDatabaseConnection())
                {
                    LoadTestScheduleData(date);
                    return;
                }

                LoadScheduleFromDatabase(date);
                UpdateStatistics();
                lblSelectedDate.Text = $"Выбранная дата: {date:dd.MM.yyyy}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки расписания: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                
            }
        }

        private void LoadScheduleFromDatabase(DateTime selectedDate)
        {
            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();

                    // Определяем день недели (1 = понедельник, 7 = воскресенье)
                    int dayOfWeek = ((int)selectedDate.DayOfWeek == 0) ? 7 : (int)selectedDate.DayOfWeek;

                    // Находим понедельник текущей недели
                    DateTime monday = selectedDate.AddDays(-(dayOfWeek - 1));

                    string query = @"
        SELECT 
            s.id as schedule_id,
            TO_CHAR(s.time_slot, 'HH24:MI') as time_slot,
            t.full_name as teacher_name,
            srv.name as service_name,
            c.id as child_id,
            c.full_name as child_name,
            p.full_name as parent_name,
            p.phone as parent_phone,
            COALESCE(a.status, '') as status,
            COALESCE(a.notes, '') as notes,
            a.id as attendance_id
        FROM schedule s
        LEFT JOIN teachers t ON s.teacher_id = t.id
        LEFT JOIN services srv ON s.service_id = srv.id
        LEFT JOIN children c ON s.child_id = c.id
        LEFT JOIN parents p ON c.parent_id = p.id
        LEFT JOIN attendance a ON s.id = a.schedule_id AND a.attendance_date = @attendance_date
        WHERE s.week_start_date = @week_start_date 
        AND s.day_of_week = @day_of_week";

                    // Применяем фильтры
                    var parameters = new List<NpgsqlParameter>();
                    parameters.Add(new NpgsqlParameter("@week_start_date", monday.Date));
                    parameters.Add(new NpgsqlParameter("@day_of_week", dayOfWeek));
                    parameters.Add(new NpgsqlParameter("@attendance_date", selectedDate.Date));

                    // Фильтр по преподавателю
                    if (cmbTeacher.SelectedValue != null && Convert.ToInt32(cmbTeacher.SelectedValue) > 0)
                    {
                        query += " AND s.teacher_id = @teacher_id";
                        parameters.Add(new NpgsqlParameter("@teacher_id", Convert.ToInt32(cmbTeacher.SelectedValue)));
                    }

                    // Фильтр по услуге
                    if (cmbService.SelectedValue != null && Convert.ToInt32(cmbService.SelectedValue) > 0)
                    {
                        query += " AND s.service_id = @service_id";
                        parameters.Add(new NpgsqlParameter("@service_id", Convert.ToInt32(cmbService.SelectedValue)));
                    }

                    // Фильтр по ребенку
                    if (cmbChild.SelectedValue != null && Convert.ToInt32(cmbChild.SelectedValue) > 0)
                    {
                        query += " AND s.child_id = @child_id";
                        parameters.Add(new NpgsqlParameter("@child_id", Convert.ToInt32(cmbChild.SelectedValue)));
                    }

                    query += " ORDER BY s.time_slot";

                    var attendanceData = new DataTable();
                    attendanceData.Columns.Add("schedule_id", typeof(int));
                    attendanceData.Columns.Add("attendance_id", typeof(int));
                    attendanceData.Columns.Add("Время", typeof(string));
                    attendanceData.Columns.Add("Преподаватель", typeof(string));
                    attendanceData.Columns.Add("Услуга", typeof(string));
                    attendanceData.Columns.Add("child_id", typeof(int));
                    attendanceData.Columns.Add("Ребенок", typeof(string));
                    attendanceData.Columns.Add("Родитель", typeof(string));
                    attendanceData.Columns.Add("Телефон", typeof(string));

                    var statusColumn = new DataColumn("Статус", typeof(string));
                    statusColumn.DefaultValue = "";
                    attendanceData.Columns.Add(statusColumn);

                    attendanceData.Columns.Add("Примечание", typeof(string));

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddRange(parameters.ToArray());

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var row = attendanceData.NewRow();
                                row["schedule_id"] = reader["schedule_id"];
                                row["attendance_id"] = reader["attendance_id"] == DBNull.Value ? 0 : reader["attendance_id"];
                                row["Время"] = reader["time_slot"];
                                row["Преподаватель"] = reader["teacher_name"] ?? "Не указан";
                                row["Услуга"] = reader["service_name"] ?? "Не указана";
                                row["child_id"] = reader["child_id"];
                                row["Ребенок"] = reader["child_name"] ?? "Не указан";
                                row["Родитель"] = reader["parent_name"] ?? "Не указан";
                                row["Телефон"] = reader["parent_phone"] ?? "Не указан";
                                row["Статус"] = reader["status"].ToString();
                                row["Примечание"] = reader["notes"] ?? "";

                                attendanceData.Rows.Add(row);
                            }
                        }
                    }

                    dgvAttendance.DataSource = attendanceData;
                    ConfigureAttendanceColumns();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка загрузки данных из базы: {ex.Message}");
            }
        }

        private void LoadTestScheduleData(DateTime date)
        {
            var attendanceData = new DataTable();
            attendanceData.Columns.Add("schedule_id", typeof(int));
            attendanceData.Columns.Add("attendance_id", typeof(int));
            attendanceData.Columns.Add("Время", typeof(string));
            attendanceData.Columns.Add("Преподаватель", typeof(string));
            attendanceData.Columns.Add("Услуга", typeof(string));
            attendanceData.Columns.Add("child_id", typeof(int));
            attendanceData.Columns.Add("Ребенок", typeof(string));
            attendanceData.Columns.Add("Родитель", typeof(string));
            attendanceData.Columns.Add("Телефон", typeof(string));

            var statusColumn = new DataColumn("Статус", typeof(string));
            statusColumn.DefaultValue = "";
            attendanceData.Columns.Add(statusColumn);

            attendanceData.Columns.Add("Примечание", typeof(string));

            // Добавляем тестовые записи только для текущей даты
            if (date.Date == DateTime.Now.Date)
            {
                attendanceData.Rows.Add(1, 0, "10:00", "Иванова А.А.", "Английский язык", 1, "Петров Иван", "Петрова М.С.", "+7(999)123-45-67", "", "");
                attendanceData.Rows.Add(2, 0, "11:30", "Сидорова Б.Б.", "Математика", 2, "Сидорова Мария", "Сидорова А.И.", "+7(999)234-56-78", "", "");
                attendanceData.Rows.Add(3, 0, "14:00", "Козлова В.В.", "Рисование", 3, "Иванов Петр", "Иванова Е.П.", "+7(999)345-67-89", "", "");
                attendanceData.Rows.Add(4, 0, "15:30", "Иванова А.А.", "Английский язык", 4, "Козлов Андрей", "Козлова Н.В.", "+7(999)456-78-90", "", "");
                attendanceData.Rows.Add(5, 0, "16:00", "Петрова Г.Г.", "Музыка", 5, "Смирнова Анна", "Смирнова О.А.", "+7(999)567-89-01", "", "");
            }

            dgvAttendance.DataSource = attendanceData;
            ConfigureAttendanceColumns();
        }

        private void ConfigureAttendanceColumns()
        {
            try
            {
                // Ждем, пока DataGridView полностью загрузится
                if (dgvAttendance.DataSource == null || dgvAttendance.Columns.Count == 0)
                    return;

                // Скрываем служебные колонки
                foreach (DataGridViewColumn column in dgvAttendance.Columns)
                {
                    if (column.Name == "schedule_id" || column.Name == "attendance_id" || column.Name == "child_id")
                    {
                        column.Visible = false;
                    }
                }

                // Настраиваем видимые колонки с безопасными проверками
                try
                {
                    if (dgvAttendance.Columns.Contains("Время"))
                    {
                        var timeColumn = dgvAttendance.Columns["Время"];
                        
                           
                    }
                }
                catch { /* Игнорируем ошибки настройки колонки Время */ }

                try
                {
                    if (dgvAttendance.Columns.Contains("Телефон"))
                    {
                        var phoneColumn = dgvAttendance.Columns["Телефон"];
                        
                            
                    }
                }
                catch { /* Игнорируем ошибки настройки колонки Телефон */ }

                try
                {
                    if (dgvAttendance.Columns.Contains("Примечание"))
                    {
                        var noteColumn = dgvAttendance.Columns["Примечание"];
                        if (noteColumn != null)
                        {
                            
                            noteColumn.ReadOnly = false;
                        }
                    }
                }
                catch { /* Игнорируем ошибки настройки колонки Примечание */ }

                // Обрабатываем колонку статуса особым образом
                try
                {
                    if (dgvAttendance.Columns.Contains("Статус"))
                    {
                        var statusColumn = dgvAttendance.Columns["Статус"];
                        if (statusColumn != null)
                        {
                            int statusIndex = statusColumn.Index;

                            // Создаем ComboBox для выбора статуса
                            var statusComboBox = new DataGridViewComboBoxColumn();
                            statusComboBox.Name = "Статус";
                            statusComboBox.HeaderText = "Статус";
                            statusComboBox.Items.AddRange(new string[] { "", "Нб", "О", "Б" });
                            statusComboBox.Width = 80;
                            statusComboBox.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;

                            // Заменяем обычную колонку на ComboBox
                            dgvAttendance.Columns.RemoveAt(statusIndex);
                            dgvAttendance.Columns.Insert(statusIndex, statusComboBox);
                        }
                    }
                }
                catch { /* Игнорируем ошибки настройки колонки Статус */ }

                // Делаем остальные колонки только для чтения
                try
                {
                    foreach (DataGridViewColumn column in dgvAttendance.Columns)
                    {
                        if (column != null && column.Name != "Статус" && column.Name != "Примечание")
                        {
                            column.ReadOnly = true;
                        }
                    }
                }
                catch { /* Игнорируем ошибки настройки ReadOnly */ }
            }
            catch (Exception ex)
            {
                // Логируем ошибку, но не показываем пользователю
                System.Diagnostics.Debug.WriteLine($"Ошибка настройки колонок: {ex.Message}");
            }
        }

        private void BtnLoadSchedule_Click(object sender, EventArgs e)
        {
            LoadScheduleForDate(dtpDate.Value);
        }

        private void BtnClearFilters_Click(object sender, EventArgs e)
        {
            dtpDate.Value = DateTime.Now;
            cmbTeacher.SelectedIndex = 0;
            cmbService.SelectedIndex = 0;
            cmbChild.SelectedIndex = 0;
            LoadTodaySchedule();
        }

        private void BtnMarkAllPresent_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row in dgvAttendance.Rows)
                {
                    if (!row.IsNewRow && dgvAttendance.Columns.Contains("Статус"))
                    {
                        row.Cells["Статус"].Value = "";
                    }
                }
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnMarkAllAbsent_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row in dgvAttendance.Rows)
                {
                    if (!row.IsNewRow && dgvAttendance.Columns.Contains("Статус"))
                    {
                        row.Cells["Статус"].Value = "Нб";
                    }
                }
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSaveAttendance_Click(object sender, EventArgs e)
        {
            try
            {
                if (!TestDatabaseConnection())
                {
                    MessageBox.Show("Нет подключения к базе данных!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SaveAttendanceToDatabase();
                MessageBox.Show("Посещаемость успешно сохранена!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveAttendanceToDatabase()
        {
            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();

                    foreach (DataGridViewRow row in dgvAttendance.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            int scheduleId = Convert.ToInt32(row.Cells["schedule_id"].Value);
                            int attendanceId = Convert.ToInt32(row.Cells["attendance_id"].Value);
                            int childId = Convert.ToInt32(row.Cells["child_id"].Value);
                            string status = row.Cells["Статус"].Value?.ToString() ?? "";
                            string notes = row.Cells["Примечание"].Value?.ToString() ?? "";
                            DateTime attendanceDate = dtpDate.Value.Date;

                            // Проверяем, что статус соответствует ограничениям
                            if (!string.IsNullOrEmpty(status) && status != "" && status != "Нб" && status != "О" && status != "Б")
                            {
                                status = ""; // Устанавливаем по умолчанию "присутствовал"
                            }

                            if (attendanceId > 0)
                            {
                                // Обновляем существующую запись
                                string updateQuery = @"
                                    UPDATE attendance 
                                    SET status = @status, notes = @notes 
                                    WHERE id = @attendance_id";

                                using (var command = new NpgsqlCommand(updateQuery, connection))
                                {
                                    command.Parameters.AddWithValue("@status", status);
                                    command.Parameters.AddWithValue("@notes", notes);
                                    command.Parameters.AddWithValue("@attendance_id", attendanceId);
                                    command.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                // Создаем новую запись
                                string insertQuery = @"
                                    INSERT INTO attendance (schedule_id, child_id, attendance_date, status, notes, created_at)
                                    VALUES (@schedule_id, @child_id, @attendance_date, @status, @notes, @created_at)";

                                using (var command = new NpgsqlCommand(insertQuery, connection))
                                {
                                    command.Parameters.AddWithValue("@schedule_id", scheduleId);
                                    command.Parameters.AddWithValue("@child_id", childId);
                                    command.Parameters.AddWithValue("@attendance_date", attendanceDate);
                                    command.Parameters.AddWithValue("@status", status);
                                    command.Parameters.AddWithValue("@notes", notes);
                                    command.Parameters.AddWithValue("@created_at", DateTime.Now);
                                    command.ExecuteNonQuery();
                                }
                            }
                        }
                    }
                }

                // Перезагружаем данные после сохранения
                LoadScheduleForDate(dtpDate.Value);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка сохранения в базу данных: {ex.Message}");
            }
        }

        private void DgvAttendance_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                UpdateStatistics();
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                int totalStudents = 0;
                int presentCount = 0;
                int absentCount = 0;
                int lateCount = 0;
                int sickCount = 0;

                foreach (DataGridViewRow row in dgvAttendance.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        totalStudents++;
                        if (dgvAttendance.Columns.Contains("Статус"))
                        {
                            string status = row.Cells["Статус"].Value?.ToString() ?? "";
                            switch (status)
                            {
                                case "":
                                    presentCount++;
                                    break;
                                case "Нб":
                                    absentCount++;
                                    break;
                                case "О":
                                    lateCount++; // используем для отпуска
                                    break;
                                case "Б":
                                    sickCount++;
                                    break;
                            }
                        }
                    }
                }

                lblTotalStudents.Text = $"Всего учеников: {totalStudents}";
                lblPresentCount.Text = $"Присутствуют: {presentCount} | В отпуске: {lateCount}";
                lblAbsentCount.Text = $"Отсутствуют: {absentCount} | Болеют: {sickCount}";
            }
            catch (Exception ex)
            {
                lblTotalStudents.Text = "Ошибка подсчета статистики";
            }
        }
    }
}
