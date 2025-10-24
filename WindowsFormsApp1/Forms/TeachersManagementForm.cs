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
    public partial class TeachersManagementForm : Form
    {
        private bool isEditing = false;
        private int currentTeacherId = 0;
        private DataTable teachersData;
        private DatabaseHelper dbHelper; // Add this line

        public TeachersManagementForm()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper(); // Вы создали экземпляр
            LoadTeachers();
        }

        private void LoadTeachers()
        {
            try
            {
                string query = @"SELECT id, full_name as ""ФИО"", phone as ""Телефон"", 
                               email as ""Email"", specialization as ""Специализация"", 
                               salary as ""Зарплата"", created_at as ""Дата создания""
                               FROM teachers ORDER BY full_name";
                
                teachersData = dbHelper.ExecuteQuery(query);
                dgvTeachers.DataSource = teachersData;
                
                // Скрываем колонку ID
                if (dgvTeachers.Columns["id"] != null)
                    dgvTeachers.Columns["id"].Visible = false;
                
                // Форматируем колонки
                if (dgvTeachers.Columns["Зарплата"] != null)
                    dgvTeachers.Columns["Зарплата"].DefaultCellStyle.Format = "C2";
                if (dgvTeachers.Columns["Дата создания"] != null)
                    dgvTeachers.Columns["Дата создания"].DefaultCellStyle.Format = "dd.MM.yyyy";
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
            if (dgvTeachers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для редактирования!", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            StartEditing(true);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTeachers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для удаления!", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Вы уверены, что хотите удалить выбранную запись?", 
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int teacherId = Convert.ToInt32(dgvTeachers.SelectedRows[0].Cells["id"].Value);
                    
                    string query = "DELETE FROM teachers WHERE id = @id";
                    var parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@id", teacherId)
                    };

                    dbHelper.ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Запись успешно удалена!", "Успех", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTeachers();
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
            LoadTeachers();
            MessageBox.Show("Данные обновлены!", "Информация", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (teachersData != null)
            {
                string filter = string.Empty;
                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    filter = $"ФИО LIKE '%{txtSearch.Text}%' OR Специализация LIKE '%{txtSearch.Text}%' OR Телефон LIKE '%{txtSearch.Text}%'";
                }
                
                teachersData.DefaultView.RowFilter = filter;
            }
        }

        private void dgvTeachers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTeachers.SelectedRows.Count > 0 && !isEditing)
            {
                var row = dgvTeachers.SelectedRows[0];
                currentTeacherId = Convert.ToInt32(row.Cells["id"].Value);
            }
        }

        private void StartEditing(bool editMode)
        {
            isEditing = true;
            groupBoxDetails.Visible = true;
            
            if (editMode && dgvTeachers.SelectedRows.Count > 0)
            {
                var row = dgvTeachers.SelectedRows[0];
                currentTeacherId = Convert.ToInt32(row.Cells["id"].Value);
                txtFullName.Text = row.Cells["ФИО"].Value?.ToString() ?? "";
                txtPhone.Text = row.Cells["Телефон"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                txtSpecialization.Text = row.Cells["Специализация"].Value?.ToString() ?? "";
                
                if (row.Cells["Зарплата"].Value != DBNull.Value)
                    numSalary.Value = Convert.ToDecimal(row.Cells["Зарплата"].Value);
                else
                    numSalary.Value = 0;
            }
            else
            {
                currentTeacherId = 0;
                ClearFields();
            }
            
            txtFullName.Focus();
        }

        private void ClearFields()
        {
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtSpecialization.Clear();
            numSalary.Value = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Поле ФИО обязательно для заполнения!", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSpecialization.Text))
            {
                MessageBox.Show("Поле Специализация обязательно для заполнения!", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSpecialization.Focus();
                return;
            }

            try
            {
                string query;
                NpgsqlParameter[] parameters;

                if (currentTeacherId == 0) // Добавление
                {
                    query = @"INSERT INTO teachers (full_name, phone, email, specialization, salary) 
                             VALUES (@full_name, @phone, @email, @specialization, @salary)";
                    parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@full_name", txtFullName.Text.Trim()),
                        new NpgsqlParameter("@phone", txtPhone.Text.Trim()),
                        new NpgsqlParameter("@email", txtEmail.Text.Trim()),
                        new NpgsqlParameter("@specialization", txtSpecialization.Text.Trim()),
                        new NpgsqlParameter("@salary", numSalary.Value)
                    };
                }
                else // Редактирование
                {
                    query = @"UPDATE teachers SET full_name = @full_name, phone = @phone, 
                             email = @email, specialization = @specialization, salary = @salary 
                             WHERE id = @id";
                    parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@full_name", txtFullName.Text.Trim()),
                        new NpgsqlParameter("@phone", txtPhone.Text.Trim()),
                        new NpgsqlParameter("@email", txtEmail.Text.Trim()),
                        new NpgsqlParameter("@specialization", txtSpecialization.Text.Trim()),
                        new NpgsqlParameter("@salary", numSalary.Value),
                        new NpgsqlParameter("@id", currentTeacherId)
                    };
                }

                dbHelper.ExecuteNonQuery(query, parameters);
                
                MessageBox.Show("Данные успешно сохранены!", "Успех", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                StopEditing();
                LoadTeachers();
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
            currentTeacherId = 0;
        }
    }
}