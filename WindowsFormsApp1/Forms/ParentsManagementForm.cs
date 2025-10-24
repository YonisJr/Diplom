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
    public partial class ParentsManagementForm : Form
    {
        private bool isEditing = false;
        private int currentParentId = 0;
        private DataTable parentsData;
        private DatabaseHelper dbHelper; // Add this line
        

        public ParentsManagementForm()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper(); // Вы создали экземпляр
            LoadParents();
        }

        private void LoadParents()
        {
            try
            {
                string query = @"SELECT id, full_name as ""ФИО"", phone as ""Телефон"", 
                               email as ""Email"", address as ""Адрес"", 
                               created_at as ""Дата создания""
                               FROM parents ORDER BY full_name";
                
                parentsData = dbHelper.ExecuteQuery(query);
                dgvParents.DataSource = parentsData;
                
                // Скрываем колонку ID
                if (dgvParents.Columns["id"] != null)
                    dgvParents.Columns["id"].Visible = false;
                
                // Форматируем колонку даты
                if (dgvParents.Columns["Дата создания"] != null)
                    dgvParents.Columns["Дата создания"].DefaultCellStyle.Format = "dd.MM.yyyy";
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
            if (dgvParents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для редактирования!", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            StartEditing(true);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvParents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для удаления!", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Вы уверены, что хотите удалить выбранную запись?\nВместе с ней будут удалены все связанные дети!", 
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int parentId = Convert.ToInt32(dgvParents.SelectedRows[0].Cells["id"].Value);
                    
                    string query = "DELETE FROM parents WHERE id = @id";
                    var parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@id", parentId)
                    };

                    dbHelper.ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Запись успешно удалена!", "Успех", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadParents();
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
            LoadParents();
            MessageBox.Show("Данные обновлены!", "Информация", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (parentsData != null)
            {
                string filter = string.Empty;
                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    filter = $"ФИО LIKE '%{txtSearch.Text}%' OR Телефон LIKE '%{txtSearch.Text}%' OR Email LIKE '%{txtSearch.Text}%'";
                }
                
                parentsData.DefaultView.RowFilter = filter;
            }
        }

        private void dgvParents_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvParents.SelectedRows.Count > 0 && !isEditing)
            {
                var row = dgvParents.SelectedRows[0];
                currentParentId = Convert.ToInt32(row.Cells["id"].Value);
            }
        }

        private void StartEditing(bool editMode)
        {
            isEditing = true;
            groupBoxDetails.Visible = true;
            
            if (editMode && dgvParents.SelectedRows.Count > 0)
            {
                var row = dgvParents.SelectedRows[0];
                currentParentId = Convert.ToInt32(row.Cells["id"].Value);
                txtFullName.Text = row.Cells["ФИО"].Value?.ToString() ?? "";
                txtPhone.Text = row.Cells["Телефон"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                txtAddress.Text = row.Cells["Адрес"].Value?.ToString() ?? "";
            }
            else
            {
                currentParentId = 0;
                ClearFields();
            }
            
            txtFullName.Focus();
        }

        private void ClearFields()
        {
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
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

            try
            {
                string query;
                NpgsqlParameter[] parameters;

                if (currentParentId == 0) // Добавление
                {
                    query = @"INSERT INTO parents (full_name, phone, email, address) 
                             VALUES (@full_name, @phone, @email, @address)";
                    parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@full_name", txtFullName.Text.Trim()),
                        new NpgsqlParameter("@phone", txtPhone.Text.Trim()),
                        new NpgsqlParameter("@email", txtEmail.Text.Trim()),
                        new NpgsqlParameter("@address", txtAddress.Text.Trim())
                    };
                }
                else // Редактирование
                {
                    query = @"UPDATE parents SET full_name = @full_name, phone = @phone, 
                             email = @email, address = @address WHERE id = @id";
                    parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@full_name", txtFullName.Text.Trim()),
                        new NpgsqlParameter("@phone", txtPhone.Text.Trim()),
                        new NpgsqlParameter("@email", txtEmail.Text.Trim()),
                        new NpgsqlParameter("@address", txtAddress.Text.Trim()),
                        new NpgsqlParameter("@id", currentParentId)
                    };
                }

                dbHelper.ExecuteNonQuery(query, parameters);
                
                MessageBox.Show("Данные успешно сохранены!", "Успех", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                StopEditing();
                LoadParents();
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
            currentParentId = 0;
        }
    }
}