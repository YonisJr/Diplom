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
    public partial class ChildrenManagementForm : Form
    {
        private bool isEditing = false;
        private int currentChildId = 0;
        private DataTable childrenData;
        private DatabaseHelper dbHelper; // Add this line

        public ChildrenManagementForm()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper(); // Вы создали экземпляр
            LoadChildren();
            LoadParents();
        }

        private void LoadChildren()
        {
            try
            {
                string query = @"SELECT c.id, c.full_name as ""ФИО ребенка"", 
                               c.birth_date as ""Дата рождения"", 
                               p.full_name as ""Родитель"",
                               c.medical_info as ""Мед. справка"",
                               c.created_at as ""Дата создания"",
                               c.parent_id
                               FROM children c
                               LEFT JOIN parents p ON c.parent_id = p.id
                               ORDER BY c.full_name";
                
                childrenData = dbHelper.ExecuteQuery(query);
                dgvChildren.DataSource = childrenData;
                
                // Скрываем служебные колонки
                if (dgvChildren.Columns["id"] != null)
                    dgvChildren.Columns["id"].Visible = false;
                if (dgvChildren.Columns["parent_id"] != null)
                    dgvChildren.Columns["parent_id"].Visible = false;
                
                // Форматируем колонки дат
                if (dgvChildren.Columns["Дата рождения"] != null)
                    dgvChildren.Columns["Дата рождения"].DefaultCellStyle.Format = "dd.MM.yyyy";
                if (dgvChildren.Columns["Дата создания"] != null)
                    dgvChildren.Columns["Дата создания"].DefaultCellStyle.Format = "dd.MM.yyyy";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadParents()
        {
            try
            {
                string query = "SELECT id, full_name FROM parents ORDER BY full_name";
                var parentsData = dbHelper.ExecuteQuery(query);
                
                cmbParent.DisplayMember = "full_name";
                cmbParent.ValueMember = "id";
                cmbParent.DataSource = parentsData;
                cmbParent.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки родителей: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            StartEditing(false);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvChildren.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для редактирования!", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            StartEditing(true);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvChildren.SelectedRows.Count == 0)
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
                    int childId = Convert.ToInt32(dgvChildren.SelectedRows[0].Cells["id"].Value);
                    
                    string query = "DELETE FROM children WHERE id = @id";
                    var parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@id", childId)
                    };

                    dbHelper.ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Запись успешно удалена!", "Успех", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadChildren();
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
            LoadChildren();
            LoadParents();
            MessageBox.Show("Данные обновлены!", "Информация", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (childrenData != null)
            {
                string filter = string.Empty;
                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    filter = $"[ФИО ребенка] LIKE '%{txtSearch.Text}%' OR Родитель LIKE '%{txtSearch.Text}%'";
                }
                
                childrenData.DefaultView.RowFilter = filter;
            }
        }

        private void dgvChildren_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvChildren.SelectedRows.Count > 0 && !isEditing)
            {
                var row = dgvChildren.SelectedRows[0];
                currentChildId = Convert.ToInt32(row.Cells["id"].Value);
            }
        }

        private void StartEditing(bool editMode)
        {
            isEditing = true;
            groupBoxDetails.Visible = true;
            
            if (editMode && dgvChildren.SelectedRows.Count > 0)
            {
                var row = dgvChildren.SelectedRows[0];
                currentChildId = Convert.ToInt32(row.Cells["id"].Value);
                txtFullName.Text = row.Cells["ФИО ребенка"].Value?.ToString() ?? "";
                
                if (row.Cells["Дата рождения"].Value != DBNull.Value)
                    dtpBirthDate.Value = Convert.ToDateTime(row.Cells["Дата рождения"].Value);
                
                if (row.Cells["parent_id"].Value != DBNull.Value)
                    cmbParent.SelectedValue = Convert.ToInt32(row.Cells["parent_id"].Value);
                else
                    cmbParent.SelectedIndex = -1;
                
                txtMedicalInfo.Text = row.Cells["Мед. справка"].Value?.ToString() ?? "";
            }
            else
            {
                currentChildId = 0;
                ClearFields();
            }
            
            txtFullName.Focus();
        }

        private void ClearFields()
        {
            txtFullName.Clear();
            dtpBirthDate.Value = DateTime.Now.AddYears(-5);
            cmbParent.SelectedIndex = -1;
            txtMedicalInfo.Clear();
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

            if (cmbParent.SelectedValue == null)
            {
                MessageBox.Show("Выберите родителя!", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbParent.Focus();
                return;
            }

            try
            {
                string query;
                NpgsqlParameter[] parameters;

                if (currentChildId == 0) // Добавление
                {
                    query = @"INSERT INTO children (full_name, birth_date, parent_id, medical_info) 
                             VALUES (@full_name, @birth_date, @parent_id, @medical_info)";
                    parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@full_name", txtFullName.Text.Trim()),
                        new NpgsqlParameter("@birth_date", dtpBirthDate.Value.Date),
                        new NpgsqlParameter("@parent_id", Convert.ToInt32(cmbParent.SelectedValue)),
                        new NpgsqlParameter("@medical_info", txtMedicalInfo.Text.Trim())
                    };
                }
                else // Редактирование
                {
                    query = @"UPDATE children SET full_name = @full_name, birth_date = @birth_date, 
                             parent_id = @parent_id, medical_info = @medical_info WHERE id = @id";
                    parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@full_name", txtFullName.Text.Trim()),
                        new NpgsqlParameter("@birth_date", dtpBirthDate.Value.Date),
                        new NpgsqlParameter("@parent_id", Convert.ToInt32(cmbParent.SelectedValue)),
                        new NpgsqlParameter("@medical_info", txtMedicalInfo.Text.Trim()),
                        new NpgsqlParameter("@id", currentChildId)
                    };
                }

                dbHelper.ExecuteNonQuery(query, parameters);
                
                MessageBox.Show("Данные успешно сохранены!", "Успех", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                StopEditing();
                LoadChildren();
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
            currentChildId = 0;
        }
    }
}