using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1c
{
    public partial class Form_UserAdmin : Form
    {
        private readonly Class_UserAdminService _adminService;
        private readonly int _currentAdminId;

        private DataGridView dataGridViewUsers;
        private Button btnApprove;
        private Button btnDelete;
        private Button btnRefresh;
        private Label lblStatus;

        public Form_UserAdmin(string connectionString, int currentAdminId)
        {
            _adminService = new Class_UserAdminService(connectionString);
            _currentAdminId = currentAdminId;

            InitializeComponents();
            LoadUsers();
        }

        private void InitializeComponents()
        {
            this.Text = "Управление пользователями";
            this.Size = new Size(700, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            dataGridViewUsers = new DataGridView
            {
                Location = new Point(20, 20),
                Size = new Size(640, 300),
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            this.Controls.Add(dataGridViewUsers);

            btnApprove = new Button
            {
                Text = "Одобрить",
                Location = new Point(20, 330),
                Size = new Size(100, 35)
            };
            btnApprove.Click += BtnApprove_Click;
            this.Controls.Add(btnApprove);

            btnDelete = new Button
            {
                Text = "Удалить",
                Location = new Point(140, 330),
                Size = new Size(100, 35)
            };
            btnDelete.Click += BtnDelete_Click;
            this.Controls.Add(btnDelete);

            btnRefresh = new Button
            {
                Text = "Обновить",
                Location = new Point(260, 330),
                Size = new Size(100, 35)
            };
            btnRefresh.Click += (s, e) => LoadUsers();
            this.Controls.Add(btnRefresh);

            lblStatus = new Label
            {
                Location = new Point(20, 380),
                Size = new Size(640, 30),
                ForeColor = Color.DarkGreen
            };
            this.Controls.Add(lblStatus);
        }

        private void LoadUsers()
        {
            try
            {
                DataTable dt = _adminService.GetAllUsers();
                dataGridViewUsers.DataSource = dt;

                dataGridViewUsers.Columns["Id"].Visible = false;
                dataGridViewUsers.Columns["IsApproved"].HeaderText = "Одобрен";
                dataGridViewUsers.Columns["CreatedAt"].HeaderText = "Зарегистрирован";

                lblStatus.Text = $"Всего пользователей: {dt.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки пользователей:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnApprove_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count == 0)
                return;

            int userId = Convert.ToInt32(dataGridViewUsers.SelectedRows[0].Cells["Id"].Value);
            bool isApproved = Convert.ToBoolean(dataGridViewUsers.SelectedRows[0].Cells["IsApproved"].Value);

            if (isApproved)
            {
                MessageBox.Show("Пользователь уже одобрен.", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!_adminService.ApproveUser(userId, _currentAdminId))
            {
                MessageBox.Show("Вы не можете одобрить сами себя.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadUsers();
            lblStatus.Text = "Пользователь одобрен.";
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count == 0)
                return;

            int userId = Convert.ToInt32(dataGridViewUsers.SelectedRows[0].Cells["Id"].Value);
            string userName = dataGridViewUsers.SelectedRows[0].Cells["Name"].Value.ToString();

            if (userId == _currentAdminId)
            {
                MessageBox.Show("Нельзя удалить себя!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Удалить пользователя: {userName}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                if (_adminService.DeleteUser(userId, _currentAdminId))
                {
                    LoadUsers();
                    lblStatus.Text = $"Пользователь {userName} удален.";
                }
                else
                {
                    MessageBox.Show("Ошибка при удалении.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}