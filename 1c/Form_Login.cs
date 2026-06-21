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
    public partial class Form_Login : Form
    {
        private readonly Class_LoginService _loginService;
        
        private Label labelEmail;
        private TextBox textBoxEmail;
        private Label labelPassword;
        private TextBox textBoxPassword;
        private Button buttonLogin;
        private Label labelMessage;

        public int LoggedInUserId { get; private set; }


        public string LoggedInUserName { get; private set; }
        public bool IsAdmin { get; private set; }

        public Form_Login(string connectionString)
        {
            InitializeComponents();
            _loginService = new Class_LoginService(connectionString);
        }

        private void InitializeComponents()
        {
            this.labelEmail = new Label() { Text = "Email:", Location = new Point(20, 20), AutoSize = true };
            this.textBoxEmail = new TextBox() { Location = new Point(20, 45), Width = 250 };

            this.labelPassword = new Label() { Text = "Пароль:", Location = new Point(20, 85), AutoSize = true };
            this.textBoxPassword = new TextBox() { Location = new Point(20, 110), Width = 250, UseSystemPasswordChar = true };

            this.buttonLogin = new Button() { Text = "Войти", Location = new Point(20, 150), Width = 250 };
            this.buttonLogin.Click += ButtonLogin_Click;

            this.labelMessage = new Label() { Location = new Point(20, 190), AutoSize = true, ForeColor = Color.Red };

            this.Controls.Add(labelEmail);
            this.Controls.Add(textBoxEmail);
            this.Controls.Add(labelPassword);
            this.Controls.Add(textBoxPassword);
            this.Controls.Add(buttonLogin);
            this.Controls.Add(labelMessage);

            this.Text = "Авторизация";
            this.Size = new Size(320, 270);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void ButtonLogin_Click(object sender, EventArgs e)
        {
            string email = textBoxEmail.Text.Trim();
            string password = textBoxPassword.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите email и пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId;
            string userName;
            bool isAdmin, isApproved;

            bool success = _loginService.Authenticate(email, password, out userId, out userName, out isAdmin, out isApproved);

            if (!success)
            {
                MessageBox.Show("Неверный email или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!isApproved)
            {
                MessageBox.Show("Ваша учетная запись ожидает одобрения администратора.", "Доступ запрещен", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoggedInUserName = userName;
            IsAdmin = isAdmin;
            LoggedInUserId = userId;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}