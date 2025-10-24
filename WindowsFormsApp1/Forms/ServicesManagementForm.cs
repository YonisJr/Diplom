using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Npgsql;
using ChildrenCenter.Models;
using ChildrenCenter.Helpers;
using ChildrenCenter.Data;

namespace ChildrenCenter.Forms
{
    public partial class ServicesManagementForm : Form
    {
        private bool isEditing = false;
        private int currentServiceId = 0;
        private DataTable servicesData;
        private DatabaseHelper dbHelper; // Add this line
        
        public ServicesManagementForm()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper(); // Instantiate DatabaseHelper
            LoadServices();
        }

        private void LoadServices()
        {
            try
            {
                string query = @"SELECT id, name as ""Название"", description as ""Описание"", 
                               price as ""Цена"", duration_minutes as ""Длительность (мин)"", 
                               created_at as ""Дата создания""
                               FROM services ORDER BY name";
                
                servicesData = dbHelper.ExecuteQuery(query);
                dgvServices.DataSource = servicesData;
                
                // Скрываем колонку ID
                if (dgvServices.Columns["id"] != null)
                    dgvServices.Columns["id"].Visible = false;
                
                // Форматируем колонки
                if (dgvServices.Columns["Цена"] != null)
                    dgvServices.Columns["Цена"].DefaultCellStyle.Format = "C2";
                if (dgvServices.Columns["Дата создания"] != null)
                    dgvServices.Columns["Дата создания"].DefaultCellStyle.Format = "dd.MM.yyyy";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            StartEditing(false);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvServices.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для редактирования!", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            StartEditing(true);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvServices.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для удаления!", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Вы уверены, что хотите удалить выбранную услугу?", 
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int serviceId = Convert.ToInt32(dgvServices.SelectedRows[0].Cells["id"].Value);
                    
                    string query = "DELETE FROM services WHERE id = @id";
                    var parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@id", serviceId)
                    };

                    dbHelper.ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Услуга успешно удалена!", "Успех", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadServices();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadServices();
            MessageBox.Show("Данные обновлены!", "Информация", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (servicesData != null)
            {
                string filter = string.Empty;
                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    filter = $"Название LIKE '%{txtSearch.Text}%' OR Описание LIKE '%{txtSearch.Text}%'";
                }
                
                servicesData.DefaultView.RowFilter = filter;
            }
        }

        private void dgvServices_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvServices.SelectedRows.Count > 0 && !isEditing)
            {
                var row = dgvServices.SelectedRows[0];
                currentServiceId = Convert.ToInt32(row.Cells["id"].Value);
            }
        }

        private void StartEditing(bool editMode)
        {
            isEditing = true;
            groupBoxDetails.Visible = true;
            
            if (editMode && dgvServices.SelectedRows.Count > 0)
            {
                var row = dgvServices.SelectedRows[0];
                currentServiceId = Convert.ToInt32(row.Cells["id"].Value);
                txtName.Text = row.Cells["Название"].Value?.ToString() ?? "";
                txtDescription.Text = row.Cells["Описание"].Value?.ToString() ?? "";
                
                if (row.Cells["Цена"].Value != DBNull.Value)
                    numPrice.Value = Convert.ToDecimal(row.Cells["Цена"].Value);
                else
                    numPrice.Value = 0;
                
                if (row.Cells["Длительность (мин)"].Value != DBNull.Value)
                    numDuration.Value = Convert.ToDecimal(row.Cells["Длительность (мин)"].Value);
                else
                    numDuration.Value = 60;
            }
            else
            {
                currentServiceId = 0;
                ClearFields();
            }
            
            txtName.Focus();
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtDescription.Clear();
            numPrice.Value = 0;
            numDuration.Value = 60;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Поле Название обязательно для заполнения!", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (numPrice.Value <= 0)
            {
                MessageBox.Show("Цена должна быть больше нуля!", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numPrice.Focus();
                return;
            }

            try
            {
                string query;
                NpgsqlParameter[] parameters;

                if (currentServiceId == 0) // Добавление
                {
                    query = @"INSERT INTO services (name, description, price, duration_minutes) 
                             VALUES (@name, @description, @price, @duration_minutes)";
                    parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@name", txtName.Text.Trim()),
                        new NpgsqlParameter("@description", txtDescription.Text.Trim()),
                        new NpgsqlParameter("@price", numPrice.Value),
                        new NpgsqlParameter("@duration_minutes", (int)numDuration.Value)
                    };
                }
                else // Редактирование
                {
                    query = @"UPDATE services SET name = @name, description = @description, 
                             price = @price, duration_minutes = @duration_minutes WHERE id = @id";
                    parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@name", txtName.Text.Trim()),
                        new NpgsqlParameter("@description", txtDescription.Text.Trim()),
                        new NpgsqlParameter("@price", numPrice.Value),
                        new NpgsqlParameter("@duration_minutes", (int)numDuration.Value),
                        new NpgsqlParameter("@id", currentServiceId)
                    };
                }

                dbHelper.ExecuteNonQuery(query, parameters);
                
                MessageBox.Show("Данные успешно сохранены!", "Успех", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                StopEditing();
                LoadServices();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            StopEditing();
        }

        private void StopEditing()
        {
            isEditing = false;
            groupBoxDetails.Visible = false;
            ClearFields();
            currentServiceId = 0;
        }
    }
}