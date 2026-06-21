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
    public partial class Form_StartMenu : Form
    {
        private readonly string _connectionStr;
        private Button btnRegister;
        private Button btnLogin;
        private Button btnExit;
        

        public Form_StartMenu(string connectionStr)
        {
            _connectionStr = connectionStr;
            InitializeComponent();
            InitializeLayout();
        }

        private void InitializeLayout()
        {
            this.Text = "Стартовое меню";
            this.Size = new Size(350, 250);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;

            btnRegister = new Button()
            {
                Text = "Регистрация",
                Location = new Point(50, 30),
                Size = new Size(230, 40)
            };
            btnRegister.Click += BtnRegister_Click;

            btnLogin = new Button()
            {
                Text = "Авторизация",
                Location = new Point(50, 80),
                Size = new Size(230, 40)
            };
            btnLogin.Click += BtnLogin_Click;

            btnExit = new Button()
            {
                Text = "Выход",
                Location = new Point(50, 130),
                Size = new Size(230, 40)
            };
            btnExit.Click += (s, e) => Application.Exit();

            this.Controls.Add(btnRegister);
            this.Controls.Add(btnLogin);
            this.Controls.Add(btnExit);
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            var form = new Form_Registration(_connectionStr);
            form.ShowDialog();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            var loginForm = new Form_Login(_connectionStr);
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                int userId = loginForm.LoggedInUserId;
                bool isAdmin = loginForm.IsAdmin;

                // Переход в главное меню
                this.Hide();
                var mainMenu = new Form_MainMenu(_connectionStr, userId, isAdmin);
                mainMenu.FormClosed += (s, args) => this.Close();
                mainMenu.Show();
            }
        }
    }
}