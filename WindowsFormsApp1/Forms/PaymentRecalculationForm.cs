using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using Npgsql;

namespace ChildrenCenter.Forms
{
    public partial class PaymentRecalculationForm : Form
    {
        private DataGridView dgvPayments;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private ComboBox cmbChild;
        private ComboBox cmbService;
        private Button btnCalculate;
        private Button btnSave;
        private Button btnExport;
        private Button btnPrint;
        private Label lblTotalAmount;
        private Label lblDiscountAmount;
        private Label lblFinalAmount;
        private GroupBox groupBoxControls;
        private GroupBox groupBoxSummary;
        private CheckBox chkAutoDiscount;
        private NumericUpDown nudDiscountPercent;
        private string connectionString = "Host=localhost;Database=children_center;Username=postgres;Password=0907;";

        public PaymentRecalculationForm()
        {
            InitializeComponent();
            LoadFilterData();
            LoadPaymentData();
        }

        private void InitializeComponent()
        {
            this.Text = "Перерасчет оплаты";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Верхняя панель с заголовком
            var panelTop = new Panel();
            panelTop.Height = 60;
            panelTop.Dock = DockStyle.Top;
            panelTop.BackColor = Color.LightBlue;

            var lblTitle = new Label();
            lblTitle.Text = "Перерасчет оплаты на основе посещаемости";
            lblTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.Location = new Point(12, 15);
            lblTitle.Size = new Size(500, 30);

            panelTop.Controls.Add(lblTitle);

            // Панель управления
            CreateControlPanel();

            // DataGridView для отображения списка платежей
            dgvPayments = new DataGridView();
            dgvPayments.Dock = DockStyle.Fill;
            dgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPayments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPayments.MultiSelect = true;
            dgvPayments.ReadOnly = false;
            dgvPayments.AllowUserToAddRows = false;
            dgvPayments.AllowUserToDeleteRows = false;
            dgvPayments.BackgroundColor = Color.White;
            dgvPayments.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            dgvPayments.CellValueChanged += DgvPayments_CellValueChanged;

            // Панель итогов
            CreateSummaryPanel();

            this.Controls.Add(dgvPayments);
            this.Controls.Add(groupBoxSummary);
            this.Controls.Add(groupBoxControls);
            this.Controls.Add(panelTop);
        }

        private void CreateControlPanel()
        {
            groupBoxControls = new GroupBox();
            groupBoxControls.Text = "Параметры расчета";
            groupBoxControls.Font = new Font("Arial", 10, FontStyle.Bold);
            groupBoxControls.Height = 140;
            groupBoxControls.Dock = DockStyle.Top;
            groupBoxControls.BackColor = Color.WhiteSmoke;

            // Период
            var lblPeriod = new Label();
            lblPeriod.Text = "Период с:";
            lblPeriod.Location = new Point(15, 30);
            lblPeriod.Size = new Size(75, 20);

            dtpStartDate = new DateTimePicker();
            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpStartDate.Location = new Point(100, 27);
            dtpStartDate.Size = new Size(120, 23);
            dtpStartDate.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            var lblTo = new Label();
            lblTo.Text = "по:";
            lblTo.Location = new Point(230, 30);
            lblTo.Size = new Size(25, 20);

            dtpEndDate = new DateTimePicker();
            dtpEndDate.Format = DateTimePickerFormat.Short;
            dtpEndDate.Location = new Point(260, 27);
            dtpEndDate.Size = new Size(120, 23);
            dtpEndDate.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));

            // Ребенок
            var lblChild = new Label();
            lblChild.Text = "Ребенок:";
            lblChild.Location = new Point(390, 30);
            lblChild.Size = new Size(75, 20);

            cmbChild = new ComboBox();
            cmbChild.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbChild.Location = new Point(465, 27);
            cmbChild.Size = new Size(200, 23);

            // Услуга
            var lblService = new Label();
            lblService.Text = "Услуга:";
            lblService.Location = new Point(680, 30);
            lblService.Size = new Size(60, 20);

            cmbService = new ComboBox();
            cmbService.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbService.Location = new Point(750, 27);
            cmbService.Size = new Size(180, 23);

            // Автоматическая скидка
            chkAutoDiscount = new CheckBox();
            chkAutoDiscount.Text = "Автоматическая скидка за пропуски:";
            chkAutoDiscount.Location = new Point(20, 70);
            chkAutoDiscount.Size = new Size(288, 20);
            chkAutoDiscount.Checked = true;
            chkAutoDiscount.CheckedChanged += ChkAutoDiscount_CheckedChanged;

            nudDiscountPercent = new NumericUpDown();
            nudDiscountPercent.Minimum = 0;
            nudDiscountPercent.Maximum = 100;
            nudDiscountPercent.Value = 50;
            nudDiscountPercent.Location = new Point(308, 68);
            nudDiscountPercent.Size = new Size(55, 23);
            nudDiscountPercent.ValueChanged += NudDiscountPercent_ValueChanged;

            var lblPercent = new Label();
            lblPercent.Text = "% от стоимости пропущенных занятий";
            lblPercent.Location = new Point(365, 70);
            lblPercent.Size = new Size(250, 20);

            // Кнопки управления
            btnCalculate = new Button();
            btnCalculate.Text = "Рассчитать";
            btnCalculate.BackColor = Color.LightBlue;
            btnCalculate.Location = new Point(20, 100);
            btnCalculate.Size = new Size(100, 30);
            btnCalculate.Click += BtnCalculate_Click;

            btnSave = new Button();
            btnSave.Text = "Сохранить";
            btnSave.BackColor = Color.LightGreen;
            btnSave.Location = new Point(130, 100);
            btnSave.Size = new Size(100, 30);
            btnSave.Click += BtnSave_Click;

            btnExport = new Button();
            btnExport.Text = "Экспорт";
            btnExport.BackColor = Color.LightYellow;
            btnExport.Location = new Point(240, 100);
            btnExport.Size = new Size(100, 30);
            btnExport.Click += BtnExport_Click;

            btnPrint = new Button();
            btnPrint.Text = "Печать";
            btnPrint.BackColor = Color.LightCyan;
            btnPrint.Location = new Point(350, 100);
            btnPrint.Size = new Size(100, 30);
            btnPrint.Click += BtnPrint_Click;

            groupBoxControls.Controls.AddRange(new Control[] {
                lblPeriod, dtpStartDate, lblTo, dtpEndDate, lblChild, cmbChild, lblService, cmbService,
                chkAutoDiscount, nudDiscountPercent, lblPercent,
                btnCalculate, btnSave, btnExport, btnPrint
            });
        }

        private void CreateSummaryPanel()
        {
            groupBoxSummary = new GroupBox();
            groupBoxSummary.Text = "Итоги";
            groupBoxSummary.Font = new Font("Arial", 10, FontStyle.Bold);
            groupBoxSummary.Height = 80;
            groupBoxSummary.Dock = DockStyle.Bottom;
            groupBoxSummary.BackColor = Color.WhiteSmoke;

            lblTotalAmount = new Label();
            lblTotalAmount.Text = "Общая сумма: 0.00 руб.";
            lblTotalAmount.Font = new Font("Arial", 10, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.DarkBlue;
            lblTotalAmount.Location = new Point(20, 25);
            lblTotalAmount.Size = new Size(200, 20);

            lblDiscountAmount = new Label();
            lblDiscountAmount.Text = "Сумма скидки: 0.00 руб.";
            lblDiscountAmount.Location = new Point(250, 25);
            lblDiscountAmount.Size = new Size(200, 20);

            lblFinalAmount = new Label();
            lblFinalAmount.Text = "К оплате: 0.00 руб.";
            lblFinalAmount.ForeColor = Color.Green;
            lblFinalAmount.Font = new Font("Arial", 10, FontStyle.Bold);
            lblFinalAmount.Location = new Point(480, 25);
            lblFinalAmount.Size = new Size(200, 20);

            var lblNote = new Label();
            lblNote.Text = "* Перерасчет производится на основе данных о посещаемости";
            lblNote.Font = new Font("Arial", 8, FontStyle.Italic);
            lblNote.ForeColor = Color.Gray;
            lblNote.Location = new Point(20, 50);
            lblNote.Size = new Size(400, 20);

            groupBoxSummary.Controls.AddRange(new Control[] {
                lblTotalAmount, lblDiscountAmount, lblFinalAmount, lblNote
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

                LoadChildrenFromDatabase();
                LoadServicesFromDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadTestFilterData();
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

        private void LoadTestFilterData()
        {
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
        }

        private void LoadPaymentData()
        {
            try
            {
                if (!TestDatabaseConnection())
                {
                    LoadTestPaymentData();
                    return;
                }

                LoadPaymentDataFromDatabase();
                UpdateSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                
            }
        }

        private void LoadPaymentDataFromDatabase()
        {
            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                        SELECT 
                            p.id,
                            TO_CHAR(p.period_start, 'DD.MM.YYYY') || '-' || TO_CHAR(p.period_end, 'DD.MM.YYYY') as period,
                            c.full_name as child_name,
                            s.name as service_name,
                            s.price as lesson_cost,
                            p.total_lessons,
                            p.attended_lessons,
                            p.missed_lessons,
                            p.absence_reason,
                            p.discount_percent,
                            p.discount_amount,
                            p.final_amount
                        FROM payments p
                        JOIN children c ON p.child_id = c.id
                        JOIN services s ON p.service_id = s.id
                        WHERE 1=1";

                    var parameters = new List<NpgsqlParameter>();

                    // Применяем фильтры
                    if (dtpStartDate.Value.Date <= dtpEndDate.Value.Date)
                    {
                        query += " AND p.period_start >= @start_date AND p.period_end <= @end_date";
                        parameters.Add(new NpgsqlParameter("@start_date", dtpStartDate.Value.Date));
                        parameters.Add(new NpgsqlParameter("@end_date", dtpEndDate.Value.Date));
                    }

                    if (cmbChild.SelectedValue != null && Convert.ToInt32(cmbChild.SelectedValue) > 0)
                    {
                        query += " AND p.child_id = @child_id";
                        parameters.Add(new NpgsqlParameter("@child_id", Convert.ToInt32(cmbChild.SelectedValue)));
                    }

                    if (cmbService.SelectedValue != null && Convert.ToInt32(cmbService.SelectedValue) > 0)
                    {
                        query += " AND p.service_id = @service_id";
                        parameters.Add(new NpgsqlParameter("@service_id", Convert.ToInt32(cmbService.SelectedValue)));
                    }

                    query += " ORDER BY p.period_start DESC, c.full_name";

                    var paymentData = new DataTable();
                    paymentData.Columns.Add("ID", typeof(int));
                    paymentData.Columns.Add("Период", typeof(string));
                    paymentData.Columns.Add("Ребенок", typeof(string));
                    paymentData.Columns.Add("Услуга", typeof(string));
                    paymentData.Columns.Add("Стоимость занятия", typeof(decimal));
                    paymentData.Columns.Add("Всего занятий", typeof(int));
                    paymentData.Columns.Add("Посещено", typeof(int));
                    paymentData.Columns.Add("Пропущено", typeof(int));
                    paymentData.Columns.Add("Причина пропуска", typeof(string));
                    paymentData.Columns.Add("Скидка %", typeof(decimal));
                    paymentData.Columns.Add("Сумма скидки", typeof(decimal));
                    paymentData.Columns.Add("К оплате", typeof(decimal));

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddRange(parameters.ToArray());

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var row = paymentData.NewRow();
                                row["ID"] = reader["id"];
                                row["Период"] = reader["period"];
                                row["Ребенок"] = reader["child_name"];
                                row["Услуга"] = reader["service_name"];
                                row["Стоимость занятия"] = reader["lesson_cost"];
                                row["Всего занятий"] = reader["total_lessons"];
                                row["Посещено"] = reader["attended_lessons"];
                                row["Пропущено"] = reader["missed_lessons"];
                                row["Причина пропуска"] = reader["absence_reason"] ?? "";
                                row["Скидка %"] = reader["discount_percent"];
                                row["Сумма скидки"] = reader["discount_amount"];
                                row["К оплате"] = reader["final_amount"];

                                paymentData.Rows.Add(row);
                            }
                        }
                    }

                    dgvPayments.DataSource = paymentData;
                    ConfigurePaymentColumns();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка загрузки данных из базы: {ex.Message}");
            }
        }

        private void LoadTestPaymentData()
        {
            var paymentData = new DataTable();
            paymentData.Columns.Add("ID", typeof(int));
            paymentData.Columns.Add("Период", typeof(string));
            paymentData.Columns.Add("Ребенок", typeof(string));
            paymentData.Columns.Add("Услуга", typeof(string));
            paymentData.Columns.Add("Стоимость занятия", typeof(decimal));
            paymentData.Columns.Add("Всего занятий", typeof(int));
            paymentData.Columns.Add("Посещено", typeof(int));
            paymentData.Columns.Add("Пропущено", typeof(int));
            paymentData.Columns.Add("Причина пропуска", typeof(string));
            paymentData.Columns.Add("Скидка %", typeof(decimal));
            paymentData.Columns.Add("Сумма скидки", typeof(decimal));
            paymentData.Columns.Add("К оплате", typeof(decimal));

            

            dgvPayments.DataSource = paymentData;
            ConfigurePaymentColumns();
        }

        private void ConfigurePaymentColumns()
        {
            try
            {
                if (dgvPayments.Columns.Contains("ID"))
                    dgvPayments.Columns["ID"].Visible = false;

                if (dgvPayments.Columns.Contains("Период"))
                    

                if (dgvPayments.Columns.Contains("Стоимость занятия"))
                    dgvPayments.Columns["Стоимость занятия"].DefaultCellStyle.Format = "N2";

                if (dgvPayments.Columns.Contains("Скидка %"))
                    dgvPayments.Columns["Скидка %"].DefaultCellStyle.Format = "N0";

                if (dgvPayments.Columns.Contains("Сумма скидки"))
                    dgvPayments.Columns["Сумма скидки"].DefaultCellStyle.Format = "N2";

                if (dgvPayments.Columns.Contains("К оплате"))
                {
                    dgvPayments.Columns["К оплате"].DefaultCellStyle.Format = "N2";
                    dgvPayments.Columns["К оплате"].DefaultCellStyle.Font = new Font(dgvPayments.DefaultCellStyle.Font, FontStyle.Bold);
                }

                // Делаем некоторые колонки редактируемыми
                foreach (DataGridViewColumn column in dgvPayments.Columns)
                {
                    if (column.Name != "Скидка %" && column.Name != "Причина пропуска")
                    {
                        column.ReadOnly = true;
                    }
                }
            }
            catch (Exception ex)
            {
                // Игнорируем ошибки настройки колонок
            }
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                LoadPaymentData();

                if (chkAutoDiscount.Checked)
                {
                    ApplyAutoDiscount();
                }

                MessageBox.Show("Перерасчет выполнен успешно!", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка расчета: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyAutoDiscount()
        {
            try
            {
                decimal discountPercent = nudDiscountPercent.Value;

                foreach (DataGridViewRow row in dgvPayments.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        // Устанавливаем процент скидки
                        row.Cells["Скидка %"].Value = discountPercent;

                        // Пересчитываем сумму скидки
                        decimal costPerLesson = Convert.ToDecimal(row.Cells["Стоимость занятия"].Value);
                        int missedLessons = Convert.ToInt32(row.Cells["Пропущено"].Value);
                        decimal discountAmount = costPerLesson * missedLessons * (discountPercent / 100);
                        row.Cells["Сумма скидки"].Value = discountAmount;

                        // Пересчитываем сумму к оплате
                        int totalLessons = Convert.ToInt32(row.Cells["Всего занятий"].Value);
                        decimal totalAmount = costPerLesson * totalLessons;
                        row.Cells["К оплате"].Value = totalAmount - discountAmount;
                    }
                }

                UpdateSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка применения скидки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!TestDatabaseConnection())
                {
                    MessageBox.Show("Нет подключения к базе данных!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SavePaymentRecalculationsToDatabase();
                MessageBox.Show("Данные перерасчета успешно сохранены!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SavePaymentRecalculationsToDatabase()
        {
            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();

                    foreach (DataGridViewRow row in dgvPayments.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            int id = Convert.ToInt32(row.Cells["ID"].Value);
                            decimal discountPercent = Convert.ToDecimal(row.Cells["Скидка %"].Value);
                            decimal discountAmount = Convert.ToDecimal(row.Cells["Сумма скидки"].Value);
                            decimal finalAmount = Convert.ToDecimal(row.Cells["К оплате"].Value);
                            string absenceReason = row.Cells["Причина пропуска"].Value?.ToString() ?? "";

                            if (id > 0)
                            {
                                // Обновляем существующую запись
                                string updateQuery = @"
                                    UPDATE payments 
                                    SET discount_percent = @discount_percent,
                                        discount_amount = @discount_amount,
                                        final_amount = @final_amount,
                                        absence_reason = @absence_reason,
                                        updated_at = @updated_at
                                    WHERE id = @id";

                                using (var command = new NpgsqlCommand(updateQuery, connection))
                                {
                                    command.Parameters.AddWithValue("@discount_percent", discountPercent);
                                    command.Parameters.AddWithValue("@discount_amount", discountAmount);
                                    command.Parameters.AddWithValue("@final_amount", finalAmount);
                                    command.Parameters.AddWithValue("@absence_reason", absenceReason);
                                    command.Parameters.AddWithValue("@updated_at", DateTime.Now);
                                    command.Parameters.AddWithValue("@id", id);
                                    command.ExecuteNonQuery();
                                }
                            }
                        }
                    }
                }

                // Перезагружаем данные после сохранения
                LoadPaymentData();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка сохранения в базу данных: {ex.Message}");
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            try
            {
                var saveDialog = new SaveFileDialog();
                saveDialog.Filter = "CSV файлы (*.csv)|*.csv|HTML файлы (*.html)|*.html|Все файлы (*.*)|*.*";
                saveDialog.FileName = $"Перерасчет_{DateTime.Now:dd.MM.yyyy}.csv";
                saveDialog.Title = "Экспорт перерасчета";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    string fileName = saveDialog.FileName;
                    string ext = System.IO.Path.GetExtension(fileName).ToLower();

                    if (ext == ".csv")
                    {
                        ExportToCsv(fileName);
                    }
                    else if (ext == ".html")
                    {
                        ExportToHtml(fileName);
                    }

                    MessageBox.Show($"Данные успешно экспортированы в файл:\n{fileName}",
                        "Экспорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Предлагаем открыть файл
                    var result = MessageBox.Show("Открыть файл сейчас?", "Открыть файл",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            System.Diagnostics.Process.Start(fileName);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Не удалось открыть файл: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToCsv(string fileName)
        {
            try
            {
                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(fileName, false, System.Text.Encoding.UTF8))
                {
                    // Заголовки
                    List<string> headers = new List<string>();
                    foreach (DataGridViewColumn column in dgvPayments.Columns)
                    {
                        if (column.Visible)
                        {
                            headers.Add($"\"{column.HeaderText}\"");
                        }
                    }
                    sw.WriteLine(string.Join(",", headers));

                    // Данные
                    foreach (DataGridViewRow row in dgvPayments.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            List<string> values = new List<string>();
                            foreach (DataGridViewColumn column in dgvPayments.Columns)
                            {
                                if (column.Visible)
                                {
                                    string value = row.Cells[column.Index].Value?.ToString() ?? "";
                                    value = value.Replace("\"", "\"\"");
                                    values.Add($"\"{value}\"");
                                }
                            }
                            sw.WriteLine(string.Join(",", values));
                        }
                    }

                    // Итоги
                    sw.WriteLine();
                    sw.WriteLine($"\"Общая сумма:\",\"{GetTotalAmount():N2} руб.\"");
                    sw.WriteLine($"\"Сумма скидки:\",\"{GetDiscountAmount():N2} руб.\"");
                    sw.WriteLine($"\"К оплате:\",\"{GetFinalAmount():N2} руб.\"");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка экспорта в CSV: {ex.Message}");
            }
        }

        private void ExportToHtml(string fileName)
        {
            try
            {
                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(fileName, false, System.Text.Encoding.UTF8))
                {
                    sw.WriteLine("<!DOCTYPE html>");
                    sw.WriteLine("<html>");
                    sw.WriteLine("<head>");
                    sw.WriteLine("<meta charset='utf-8'>");
                    sw.WriteLine("<title>Перерасчет оплаты</title>");
                    sw.WriteLine("<style>");
                    sw.WriteLine("body { font-family: Arial, sans-serif; margin: 20px; }");
                    sw.WriteLine("h1 { color: #333; text-align: center; }");
                    sw.WriteLine("table { border-collapse: collapse; width: 100%; margin-top: 20px; }");
                    sw.WriteLine("th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }");
                    sw.WriteLine("th { background-color: #f2f2f2; font-weight: bold; }");
                    sw.WriteLine("tr:nth-child(even) { background-color: #f9f9f9; }");
                    sw.WriteLine(".summary { margin-top: 20px; font-weight: bold; }");
                    sw.WriteLine(".total { color: green; }");
                    sw.WriteLine("</style>");
                    sw.WriteLine("</head>");
                    sw.WriteLine("<body>");

                    sw.WriteLine("<h1>Перерасчет оплаты</h1>");
                    sw.WriteLine($"<p>Период: {dtpStartDate.Value:dd.MM.yyyy} - {dtpEndDate.Value:dd.MM.yyyy}</p>");

                    // Таблица
                    sw.WriteLine("<table>");

                    // Заголовки
                    sw.WriteLine("<thead><tr>");
                    foreach (DataGridViewColumn column in dgvPayments.Columns)
                    {
                        if (column.Visible)
                        {
                            sw.WriteLine($"<th>{column.HeaderText}</th>");
                        }
                    }
                    sw.WriteLine("</tr></thead>");

                    // Данные
                    sw.WriteLine("<tbody>");
                    foreach (DataGridViewRow row in dgvPayments.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            sw.WriteLine("<tr>");
                            foreach (DataGridViewColumn column in dgvPayments.Columns)
                            {
                                if (column.Visible)
                                {
                                    string value = row.Cells[column.Index].Value?.ToString() ?? "";
                                    sw.WriteLine($"<td>{value}</td>");
                                }
                            }
                            sw.WriteLine("</tr>");
                        }
                    }
                    sw.WriteLine("</tbody>");
                    sw.WriteLine("</table>");

                    // Итоги
                    sw.WriteLine("<div class='summary'>");
                    sw.WriteLine($"<p>Общая сумма: {GetTotalAmount():N2} руб.</p>");
                    sw.WriteLine($"<p>Сумма скидки: {GetDiscountAmount():N2} руб.</p>");
                    sw.WriteLine($"<p class='total'>К оплате: {GetFinalAmount():N2} руб.</p>");
                    sw.WriteLine("</div>");

                    sw.WriteLine("</body>");
                    sw.WriteLine("</html>");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка экспорта в HTML: {ex.Message}");
            }
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("Функция печати будет реализована в следующей версии.",
                    "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvPayments_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                try
                {
                    var column = dgvPayments.Columns[e.ColumnIndex];

                    if (column.Name == "Скидка %")
                    {
                        // Пересчитываем сумму скидки и сумму к оплате
                        var row = dgvPayments.Rows[e.RowIndex];

                        decimal discountPercent = Convert.ToDecimal(row.Cells["Скидка %"].Value);
                        decimal costPerLesson = Convert.ToDecimal(row.Cells["Стоимость занятия"].Value);
                        int missedLessons = Convert.ToInt32(row.Cells["Пропущено"].Value);

                        decimal discountAmount = costPerLesson * missedLessons * (discountPercent / 100);
                        row.Cells["Сумма скидки"].Value = discountAmount;

                        int totalLessons = Convert.ToInt32(row.Cells["Всего занятий"].Value);
                        decimal totalAmount = costPerLesson * totalLessons;
                        row.Cells["К оплате"].Value = totalAmount - discountAmount;

                        UpdateSummary();
                    }
                }
                catch (Exception ex)
                {
                    // Игнорируем ошибки пересчета
                }
            }
        }

        private void ChkAutoDiscount_CheckedChanged(object sender, EventArgs e)
        {
            nudDiscountPercent.Enabled = chkAutoDiscount.Checked;
        }

        private void NudDiscountPercent_ValueChanged(object sender, EventArgs e)
        {
            if (chkAutoDiscount.Checked)
            {
                ApplyAutoDiscount();
            }
        }

        private void UpdateSummary()
        {
            try
            {
                decimal totalAmount = GetTotalAmount();
                decimal discountAmount = GetDiscountAmount();
                decimal finalAmount = GetFinalAmount();

                lblTotalAmount.Text = $"Общая сумма: {totalAmount:N2} руб.";
                lblDiscountAmount.Text = $"Сумма скидки: {discountAmount:N2} руб.";
                lblFinalAmount.Text = $"К оплате: {finalAmount:N2} руб.";
            }
            catch (Exception ex)
            {
                // Игнорируем ошибки обновления итогов
            }
        }

        private decimal GetTotalAmount()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvPayments.Rows)
            {
                if (!row.IsNewRow)
                {
                    decimal costPerLesson = Convert.ToDecimal(row.Cells["Стоимость занятия"].Value);
                    int totalLessons = Convert.ToInt32(row.Cells["Всего занятий"].Value);
                    total += costPerLesson * totalLessons;
                }
            }

            return total;
        }

        private decimal GetDiscountAmount()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvPayments.Rows)
            {
                if (!row.IsNewRow)
                {
                    total += Convert.ToDecimal(row.Cells["Сумма скидки"].Value);
                }
            }

            return total;
        }

        private decimal GetFinalAmount()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvPayments.Rows)
            {
                if (!row.IsNewRow)
                {
                    total += Convert.ToDecimal(row.Cells["К оплате"].Value);
                }
            }

            return total;
        }
    }
}
