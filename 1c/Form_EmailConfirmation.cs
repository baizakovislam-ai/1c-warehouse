using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace _1c
{
    public partial class Form_EmailConfirmation : Form
    {
        private readonly string _name;
        private readonly string _email;
        private readonly string _password;
        private readonly Class_RegistrationService _registrationService;
        private readonly Class_PasswordRecoveryService _recoveryService;

        private string _sentCode;

        public Form_EmailConfirmation(string connectionString, string name, string email, string password)
        {
            InitializeComponent();

            _name = name;
            _email = email;
            _password = password;

            _registrationService = new Class_RegistrationService(connectionString);
            _recoveryService = new Class_PasswordRecoveryService(connectionString);

            lblInfo.Text = $"Код отправлен на {_email}";
            SendCode();
        }

        private void SendCode()
        {
            _sentCode = _recoveryService.GenerateAndSendConfirmationCode(_email);

            if (_sentCode == null)
            {
                MessageBox.Show("Не удалось отправить код на почту.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }
        private void Form_EmailConfirmation_Load(object sender, EventArgs e)
        {

        }

        private void btnConfirm_Click_1(object sender, EventArgs e)
        {
            string enteredCode = txtCode.Text.Trim();

            if (enteredCode == _sentCode)
            {
                if (_registrationService.RegisterUser(_name, _email, _password))
                {
                    MessageBox.Show("Регистрация успешно завершена. Ожидайте одобрения администратора.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ошибка регистрации. Возможно, пользователь уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Неверный код подтверждения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            SendCode();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}
