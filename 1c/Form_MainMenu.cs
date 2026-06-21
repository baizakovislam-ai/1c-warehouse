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
    public partial class Form_MainMenu : Form
    {
        private readonly string _connectionString;
        private readonly int _userId;
        private readonly bool _isAdmin;

        public Form_MainMenu(string connectionString, int userId, bool isAdmin)
        {
            InitializeComponent();
            _connectionString = connectionString;
            _userId = userId;
            _isAdmin = isAdmin;

            InitializeButtons();
        }

        private void InitializeButtons()
        {
            this.Text = "Главное меню";
            this.Size = new Size(400, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int btnWidth = 300;
            int btnHeight = 40;
            int marginTop = 20;
            int startY = 20;

            var buttons = new[]
            {
                new { Text = "Создать таблицу", Action = new EventHandler((s, e) => new Form_CreateTable().ShowDialog()) },
                new { Text = "Создание документа", Action = new EventHandler((s, e) => new Form_DocumentCreator(_connectionString).ShowDialog()) },
                new { Text = "Управление таблицами", Action = new EventHandler((s, e) => new Form_ManageTable(_connectionString).ShowDialog()) },
                new { Text = "AI-помощник", Action = new EventHandler((s, e) => new FormAIHelper().ShowDialog()) }
            };

            foreach (var btnInfo in buttons)
            {
                Button button = new Button
                {
                    Text = btnInfo.Text,
                    Size = new Size(btnWidth, btnHeight),
                    Location = new Point((this.ClientSize.Width - btnWidth) / 2, startY),
                    Font = new Font("Segoe UI", 10)
                };
                button.Click += btnInfo.Action;
                this.Controls.Add(button);
                startY += btnHeight + marginTop;
            }

            if (_isAdmin)
            {
                Button btnUserAdmin = new Button
                {
                    Text = "Управление пользователями",
                    Size = new Size(btnWidth, btnHeight),
                    Location = new Point((this.ClientSize.Width - btnWidth) / 2, startY),
                    Font = new Font("Segoe UI", 10)
                };
                btnUserAdmin.Click += (s, e) => new Form_UserAdmin(_connectionString, _userId).ShowDialog();
                this.Controls.Add(btnUserAdmin);
                startY += btnHeight + marginTop;
            }

            Button btnExit = new Button
            {
                Text = "Выход",
                Size = new Size(btnWidth, btnHeight),
                Location = new Point((this.ClientSize.Width - btnWidth) / 2, startY),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.IndianRed,
                ForeColor = Color.White
            };
            btnExit.Click += (s, e) => Application.Exit();
            this.Controls.Add(btnExit);
        }
    }
}