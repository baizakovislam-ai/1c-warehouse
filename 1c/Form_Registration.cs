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
    enum RegistrationStep
    {
        InputData,
        ConfirmEmail
    }

    public partial class Form_Registration : Form
    {
        private readonly Class_RegistrationService _registrationService;
        private readonly Class_PasswordRecoveryService _recoveryService;
        private string _email, _name, _password;
        private readonly string _connectionString;
        private RegistrationStep _step = RegistrationStep.InputData;

        public Form_Registration(string connectionString)
        {
            _connectionString = connectionString;
            InitializeComponent();
            _registrationService = new Class_RegistrationService(connectionString);
            _recoveryService = new Class_PasswordRecoveryService(connectionString);
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click_1(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Все поля должны быть заполнены", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Form_EmailConfirmation confirmForm = new Form_EmailConfirmation(_connectionString, name, email, password);
            confirmForm.Show();
        }

        private void Form_Registration_Load(object sender, EventArgs e)
        {

        }
    }
}
