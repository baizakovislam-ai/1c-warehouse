using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace FormAIHelper
{
    public partial class FormConnect : Form
    {
        private string? selectedDatabase;
        private string? selectedTable;
        private string? serverName;
        public FormConnect()
        {
            InitializeComponent();
        }

        private void FormConnect_Load(object sender, EventArgs e)
        {

        }

        private void buttonConnectServer_Click(object sender, EventArgs e)
        {
            serverName = textBoxServer.Text.Trim();
            string connStr = $"Server={serverName};Database=master;Trusted_Connection=True;TrustServerCertificate=True;";
            try
            {
                using var conn = new SqlConnection(connStr);
                conn.Open();

                SqlCommand cmd = new SqlCommand("SELECT name FROM sys.databases WHERE name NOT IN ('master','tempdb','model','msdb')", conn);
                var reader = cmd.ExecuteReader();

                comboBoxDatabases.Items.Clear();
                while (reader.Read())
                {
                    comboBoxDatabases.Items.Add(reader.GetString(0));
                }
                reader.Close();

                MessageBox.Show("Сервер подключен. Выберите базу данных.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения: " + ex.Message);
            }
        }

        private void comboBoxTables_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void buttonNext_Click(object sender, EventArgs e)
        {
            if (comboBoxDatabases.SelectedItem == null || comboBoxTables.SelectedItem == null)
            {
                MessageBox.Show("Выберите базу данных и таблицу.");
                
                return;
            }

            selectedDatabase = comboBoxDatabases.SelectedItem.ToString();
            selectedTable = comboBoxTables.SelectedItem.ToString();

            string connStr = $"Server={serverName};Database={selectedDatabase};Trusted_Connection=True;TrustServerCertificate=True;";
            var formAnalyzer = new FormAnalyzer(connStr, selectedTable!);
            formAnalyzer.Show();
        }

        private void textBoxServer_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboboxDateBases_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedDatabase = comboBoxDatabases.SelectedItem.ToString();
            string connStr = $"Server={serverName};Database={selectedDatabase};Trusted_Connection=True;TrustServerCertificate=True;";
            try
            {
                using var conn = new SqlConnection(connStr);
                conn.Open();
                DataTable tables = conn.GetSchema("Tables");

                comboBoxTables.Items.Clear();
                foreach (DataRow row in tables.Rows)
                {
                    comboBoxTables.Items.Add(row["TABLE_NAME"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке таблиц: " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы точно хотите выйти?", "Подтверждение",
        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Например, закрыть текущую форму:
                this.Close();

                // Или открыть главную форму, если она у тебя есть:
                // new MainForm().Show();
            }
        }
    }
}

