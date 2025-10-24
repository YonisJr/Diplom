using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using ChildrenCenter.Helpers;
using System.Collections.Generic;
using Npgsql;
using System.Reflection;
using System.Runtime.InteropServices.ComTypes;

namespace ChildrenCenter.Forms
{
    public partial class ScheduleViewForm : Form
    {
        private ScheduleManagementForm forma;
        private DataGridView dgvSchedule;
        private DateTimePicker dtpWeekStart;
        private DateTimePicker dtpWeekEnd;
        private ComboBox cmbTeacher;
        private ComboBox cmbService;
        private ComboBox cmbChild;
        private Button btnFilter;
        private Button btnClearFilter;
        private Button btnExportExcel;
        private Button btnExportCSV;
        private Button btnExportHtml;
        private Button btnPrint;
        private Button btnPrintPreview;
        private Label lblTotalLessons;
        private GroupBox groupBoxFilter;
        
        public ScheduleViewForm()
        {
            InitializeComponent();
            LoadScheduleData();
            LoadFilterData();
            UpdateStatistics();
        }

        

    private void InitializeComponent()
        {
            

            this.Text = "Просмотр расписания";
            this.Size = new Size(1400, 800);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Верхняя панель с заголовком
            var panelTop = new Panel();
            panelTop.Height = 60;
            panelTop.Dock = DockStyle.Top;
            panelTop.BackColor = Color.LightBlue;

            var lblTitle = new Label();
            lblTitle.Text = "Просмотр расписания занятий";
            lblTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.Location = new Point(12, 15);
            lblTitle.Size = new Size(400, 30);

            panelTop.Controls.Add(lblTitle);

            // Панель фильтров
            CreateFilterPanel();

            // DataGridView для отображения расписания
            dgvSchedule = new DataGridView();
            dgvSchedule.Dock = DockStyle.Fill;
            dgvSchedule.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSchedule.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSchedule.MultiSelect = true;
            dgvSchedule.ReadOnly = true;
            dgvSchedule.AllowUserToAddRows = false;
            dgvSchedule.AllowUserToDeleteRows = false;
            dgvSchedule.BackgroundColor = Color.White;
            dgvSchedule.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

            // Нижняя панель со статистикой
            var panelBottom = new Panel();
            panelBottom.Height = 50;
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.BackColor = Color.WhiteSmoke;

            lblTotalLessons = new Label();
            lblTotalLessons.Text = "Всего занятий: 0";
            lblTotalLessons.Font = new Font("Arial", 10, FontStyle.Bold);
            lblTotalLessons.ForeColor = Color.DarkBlue;
            lblTotalLessons.Location = new Point(12, 15);
            lblTotalLessons.Size = new Size(200, 20);

            btnExportExcel = new Button();
            btnExportExcel.Text = "Excel (XLS)";
            btnExportExcel.BackColor = Color.LightGreen;
            btnExportExcel.Location = new Point(220, 10);
            btnExportExcel.Size = new Size(90, 30);
            btnExportExcel.Click += BtnExportExcel_Click;

            btnExportCSV = new Button();
            btnExportCSV.Text = "CSV";
            btnExportCSV.BackColor = Color.LightSeaGreen;
            btnExportCSV.Location = new Point(320, 10);
            btnExportCSV.Size = new Size(60, 30);
            btnExportCSV.Click += BtnExportCSV_Click;

            btnExportHtml = new Button();
            btnExportHtml.Text = "HTML";
            btnExportHtml.BackColor = Color.LightBlue;
            btnExportHtml.Location = new Point(390, 10);
            btnExportHtml.Size = new Size(70, 30);
            btnExportHtml.Click += BtnExportHtml_Click;

            btnPrintPreview = new Button();
            btnPrintPreview.Text = "Предпросмотр";
            btnPrintPreview.BackColor = Color.LightCyan;
            btnPrintPreview.Location = new Point(470, 10);
            btnPrintPreview.Size = new Size(100, 30);
            btnPrintPreview.Click += BtnPrintPreview_Click;

            btnPrint = new Button();
            btnPrint.Text = "Печать";
            btnPrint.BackColor = Color.LightYellow;
            btnPrint.Location = new Point(580, 10);
            btnPrint.Size = new Size(80, 30);
            btnPrint.Click += BtnPrint_Click;

            panelBottom.Controls.AddRange(new Control[] { lblTotalLessons, btnExportExcel, btnExportCSV, btnExportHtml, btnPrintPreview, btnPrint });

            this.Controls.Add(dgvSchedule);
            this.Controls.Add(panelBottom);
            this.Controls.Add(groupBoxFilter);
            this.Controls.Add(panelTop);
        }

        private void CreateFilterPanel()
        {
            groupBoxFilter = new GroupBox();
            groupBoxFilter.Text = "Фильтры";
            groupBoxFilter.Font = new Font("Arial", 10, FontStyle.Bold);
            groupBoxFilter.Height = 120;
            groupBoxFilter.Dock = DockStyle.Top;
            groupBoxFilter.BackColor = Color.WhiteSmoke;

            // Период
            var lblPeriod = new Label();
            lblPeriod.Text = "Период с:";
            lblPeriod.Location = new Point(20, 30);
            lblPeriod.Size = new Size(70, 20);

            dtpWeekStart = new DateTimePicker();
            dtpWeekStart.Format = DateTimePickerFormat.Short;
            dtpWeekStart.Location = new Point(100, 27);
            dtpWeekStart.Size = new Size(120, 23);
            dtpWeekStart.Value = DateTime.Now.AddDays(-7);

            var lblTo = new Label();
            lblTo.Text = "по:";
            lblTo.Location = new Point(230, 30);
            lblTo.Size = new Size(25, 20);

            dtpWeekEnd = new DateTimePicker();
            dtpWeekEnd.Format = DateTimePickerFormat.Short;
            dtpWeekEnd.Location = new Point(260, 27);
            dtpWeekEnd.Size = new Size(120, 23);
            dtpWeekEnd.Value = DateTime.Now.AddDays(7);

            // Преподаватель
            var lblTeacher = new Label();
            lblTeacher.Text = "Преподаватель:";
            lblTeacher.Location = new Point(400, 30);
            lblTeacher.Size = new Size(120, 20);

            cmbTeacher = new ComboBox();
            cmbTeacher.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTeacher.Location = new Point(530, 27);
            cmbTeacher.Size = new Size(200, 23);

            // Услуга
            var lblService = new Label();
            lblService.Text = "Услуга:";
            lblService.Location = new Point(20, 70);
            lblService.Size = new Size(75, 20);

            cmbService = new ComboBox();
            cmbService.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbService.Location = new Point(95, 67);
            cmbService.Size = new Size(180, 23);

            // Ребенок
            var lblChild = new Label();
            lblChild.Text = "Ребенок:";
            lblChild.Location = new Point(300, 70);
            lblChild.Size = new Size(80, 20);

            cmbChild = new ComboBox();
            cmbChild.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbChild.Location = new Point(380, 67);
            cmbChild.Size = new Size(200, 23);

            // Кнопки фильтрации
            btnFilter = new Button();
            btnFilter.Text = "Применить";
            btnFilter.BackColor = Color.LightBlue;
            btnFilter.Location = new Point(590, 65);
            btnFilter.Size = new Size(120, 27);
            btnFilter.Click += BtnFilter_Click;

            btnClearFilter = new Button();
            btnClearFilter.Text = "Сбросить";
            btnClearFilter.BackColor = Color.LightGray;
            btnClearFilter.Location = new Point(720, 65);
            btnClearFilter.Size = new Size(80, 27);
            btnClearFilter.Click += BtnClearFilter_Click;

            groupBoxFilter.Controls.AddRange(new Control[] {
                lblPeriod, dtpWeekStart, lblTo, dtpWeekEnd, lblTeacher, cmbTeacher,
                lblService, cmbService, lblChild, cmbChild, btnFilter, btnClearFilter
            });
        }

        private void LoadScheduleData()
        {
            try
            {
                // Создаем расширенные тестовые данные
                var scheduleData = new DataTable();
                scheduleData.Columns.Add("ID", typeof(int));
                scheduleData.Columns.Add("Дата", typeof(string));
                scheduleData.Columns.Add("День недели", typeof(string));
                scheduleData.Columns.Add("Время", typeof(string));
                scheduleData.Columns.Add("Преподаватель", typeof(string));
                scheduleData.Columns.Add("Услуга", typeof(string));
                scheduleData.Columns.Add("Ребенок", typeof(string));
                scheduleData.Columns.Add("Родитель", typeof(string));
                scheduleData.Columns.Add("Телефон", typeof(string));
                scheduleData.Columns.Add("Стоимость", typeof(string));
                scheduleData.Columns.Add("Статус", typeof(string));

                

                // Подписываемся на событие завершения привязки данных
                dgvSchedule.DataBindingComplete += DgvSchedule_DataBindingComplete;

                // СНАЧАЛА устанавливаем DataSource
                dgvSchedule.DataSource = scheduleData;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки расписания: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureColumns()
        {
            try
            {
                // Ждем, пока DataGridView обновится

                if (dgvSchedule.Columns.Count > 0)
                {
                    if (dgvSchedule.Columns.Contains("ID"))
                        dgvSchedule.Columns["ID"].Visible = false;

                    if (dgvSchedule.Columns.Contains("Дата"))
                        dgvSchedule.Columns["Дата"].Width = 80;

                    if (dgvSchedule.Columns.Contains("День недели"))
                        dgvSchedule.Columns["День недели"].Width = 100;

                    if (dgvSchedule.Columns.Contains("Время"))
                        dgvSchedule.Columns["Время"].Width = 100;

                    if (dgvSchedule.Columns.Contains("Телефон"))
                        dgvSchedule.Columns["Телефон"].Width = 120;

                    if (dgvSchedule.Columns.Contains("Стоимость"))
                        dgvSchedule.Columns["Стоимость"].Width = 80;

                    if (dgvSchedule.Columns.Contains("Статус"))
                        dgvSchedule.Columns["Статус"].Width = 100;
                }
            }
            catch (Exception ex)
            {
                // Игнорируем ошибки настройки колонок
            }
        }

        private void DgvSchedule_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            try
            {
                // Отписываемся от события чтобы избежать повторных вызовов
                dgvSchedule.DataBindingComplete -= DgvSchedule_DataBindingComplete;

                // Теперь безопасно настраиваем колонки
                ConfigureColumns();
            }
            catch (Exception ex)
            {
                // Игнорируем ошибки настройки колонок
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

                LoadTeachersFilter();
                LoadServicesFilter();
                LoadChildrenFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных фильтров: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadTestFilterData();
            }
        }

        private bool TestDatabaseConnection()
        {
            try
            {
                using (var connection = new NpgsqlConnection("Host=localhost;Database=children_center;Username=postgres;Password=0907;"))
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

        private void LoadTeachersFilter()
        {
            using (var connection = new NpgsqlConnection("Host=localhost;Database=children_center;Username=postgres;Password=0907;"))
            {
                connection.Open();
                string query = "SELECT id, full_name FROM teachers ORDER BY full_name";

                var teachersData = new DataTable();
                using (var adapter = new NpgsqlDataAdapter(query, connection))
                {
                    adapter.Fill(teachersData);
                }

                // Добавляем опцию \"Все преподаватели\"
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

        private void LoadServicesFilter()
        {
            using (var connection = new NpgsqlConnection("Host=localhost;Database=children_center;Username=postgres;Password=0907;"))
            {
                connection.Open();
                string query = "SELECT id, name FROM services ORDER BY name";

                var servicesData = new DataTable();
                using (var adapter = new NpgsqlDataAdapter(query, connection))
                {
                    adapter.Fill(servicesData);
                }

                // Добавляем опцию \"Все услуги\"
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

        private void LoadChildrenFilter()
        {
            using (var connection = new NpgsqlConnection("Host=localhost;Database=children_center;Username=postgres;Password=0907;"))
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

                // Добавляем опцию \"Все дети\"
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

        private void BtnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                LoadScheduleWithFilters();
                UpdateStatistics();
                MessageBox.Show("Фильтр применен!", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка применения фильтра: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadScheduleWithFilters()
        {
            try
            {
                if (!TestDatabaseConnection())
                {
                    LoadScheduleData(); // Загружаем тестовые данные
                    return;
                }

                var scheduleData = GetFilteredScheduleFromDatabase();

                // Подписываемся на событие завершения привязки данных
                dgvSchedule.DataBindingComplete += DgvSchedule_DataBindingComplete;

                dgvSchedule.DataSource = scheduleData;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки расписания с фильтрами: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadScheduleData(); // Загружаем данные без фильтров
            }
        }

        private DataTable GetFilteredScheduleFromDatabase()
        {
            var dataTable = new DataTable();

            using (var connection = new NpgsqlConnection("Host=localhost;Database=children_center;Username=postgres;Password=0907;"))
            {
                connection.Open();

                string query = @"SELECT s.id as ID, 
                               TO_CHAR(s.week_start_date + (s.day_of_week - 1), 'DD.MM.YYYY') as ""Дата"", 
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
                               COALESCE(p.phone, 'Не указан') as ""Телефон"",
                               COALESCE(srv.price::text, '0') || ' руб.' as ""Стоимость"",
                               'Запланировано' as ""Статус""
                        FROM schedule s
                        LEFT JOIN teachers t ON s.teacher_id = t.id
                        LEFT JOIN services srv ON s.service_id = srv.id
                        LEFT JOIN children c ON s.child_id = c.id
                        LEFT JOIN parents p ON c.parent_id = p.id
                        WHERE 1=1";

                var parameters = new List<NpgsqlParameter>();

                // Фильтр по периоду
                DateTime startDate = dtpWeekStart.Value.Date;
                DateTime endDate = dtpWeekEnd.Value.Date;
                query += " AND (s.week_start_date + (s.day_of_week - 1)) BETWEEN @start_date AND @end_date";
                parameters.Add(new NpgsqlParameter("@start_date", startDate));
                parameters.Add(new NpgsqlParameter("@end_date", endDate));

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

                query += " ORDER BY s.week_start_date + (s.day_of_week - 1), s.time_slot";

                using (var command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddRange(parameters.ToArray());
                    using (var adapter = new NpgsqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }

            return dataTable;
        }

        private void BtnClearFilter_Click(object sender, EventArgs e)
        {
            dtpWeekStart.Value = DateTime.Now.AddDays(-7);
            dtpWeekEnd.Value = DateTime.Now.AddDays(7);
            cmbTeacher.SelectedIndex = 0;
            cmbService.SelectedIndex = 0;
            cmbChild.SelectedIndex = 0;

            LoadScheduleData();
            UpdateStatistics();
            MessageBox.Show("Фильтры сброшены!", "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                var saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Excel файлы (*.xls)|*.xls|Все файлы (*.*)|*.*";
                saveDialog.FileName = $"Расписание_{DateTime.Now:dd.MM.yyyy}.xls";
                saveDialog.Title = "Сохранить расписание в Excel";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    ExcelExportHelper.ExportDataGridViewToExcel(dgvSchedule, saveDialog.FileName, "Расписание");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExportCSV_Click(object sender, EventArgs e)
        {
            try
            {
                var saveDialog = new SaveFileDialog();
                saveDialog.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
                saveDialog.FileName = $"Расписание_{DateTime.Now:dd.MM.yyyy}.csv";
                saveDialog.Title = "Сохранить расписание в CSV";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    ExcelExportHelper.ExportDataGridViewToCSV(dgvSchedule, saveDialog.FileName, "Расписание");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExportHtml_Click(object sender, EventArgs e)
        {
            try
            {
                var saveDialog = new SaveFileDialog();
                saveDialog.Filter = "HTML файлы (*.html)|*.html|Все файлы (*.*)|*.*";
                saveDialog.FileName = $"Расписание_{DateTime.Now:dd.MM.yyyy}.html";
                saveDialog.Title = "Сохранить расписание в HTML";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    ExcelExportHelper.ExportDataGridViewToHtml(dgvSchedule, saveDialog.FileName, "Расписание занятий детского центра");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPrintPreview_Click(object sender, EventArgs e)
        {
            try
            {
                var printHelper = new PrintHelper(dgvSchedule, "Расписание занятий детского центра");
                printHelper.PrintPreview();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка предварительного просмотра: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                var printHelper = new PrintHelper(dgvSchedule, "Расписание занятий детского центра");
                printHelper.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка печати: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                if (dgvSchedule.DataSource is DataTable dt)
                {
                    lblTotalLessons.Text = $"Всего занятий: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                lblTotalLessons.Text = "Ошибка подсчета статистики";
            }
        }
    }
}
