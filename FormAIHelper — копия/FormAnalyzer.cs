using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FormAIHelper
{
    public partial class FormAnalyzer : Form
    {
        private readonly string connStr;
        private readonly string tableName;
        private readonly SqlConnection conn;
        private readonly OllamaHelper ollamaHelper = new OllamaHelper();
        private readonly string connectionString;
        private readonly string selectedTable;
        public FormAnalyzer(string connectionString, string selectedTable)
        {
            InitializeComponent();

            connStr = connectionString;
            tableName = selectedTable;
            conn = new SqlConnection(connStr);
        }

        private void FormAnalyzer_Load(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter($"SELECT * FROM [{tableName}]", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewTable.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки таблицы: " + ex.Message);
            }
        }

        private void textBoxUserPrompt_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridViewTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private async void buttonAsk_Click(object sender, EventArgs e)
        {
            string tableData = CollectTableData();
            string prompt;

            if (checkBoxUseUserPrompt.Checked && !string.IsNullOrWhiteSpace(textBoxUserPrompt.Text))
            {
                prompt = textBoxUserPrompt.Text.Trim() + "\n\nВот таблица:\n" + tableData;
            }
            else
            {
                prompt = tableData + "\n\nПроанализируй и скажи, какие строки требуют внимания.";
            }

            richTextBoxResult.Text = "Анализирую...";
            try
            {
                string answer = await ollamaHelper.Ask(prompt);
                richTextBoxResult.Text = answer;
            }
            catch (Exception ex)
            {
                richTextBoxResult.Text = "Ошибка: " + ex.Message;
            }
        }
        private string CollectTableData()
        {
            StringBuilder sb = new StringBuilder();
            foreach (DataGridViewRow row in dataGridViewTable.Rows)
            {
                if (row.IsNewRow) continue;
                foreach (DataGridViewCell cell in row.Cells)
                {
                    sb.Append($"{cell.OwningColumn.HeaderText}: {cell.Value}  ");
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы точно хотите выйти?", "Подтверждение",
        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
             
            }
        }
    }

}
