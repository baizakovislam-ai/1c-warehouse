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

    // не работает
    public partial class Form_DatabaseBackup : Form
    {
        private readonly string _connectionString;
        private Class_DatabaseBackupService _backupService;

        private Button btnBackup;
        private Button btnRestore;
        private Label lblStatus;

        public Form_DatabaseBackup(string connectionString)
        {
            _connectionString = connectionString;
            InitializeComponents();
            _backupService = new Class_DatabaseBackupService(_connectionString);
        }

        private void InitializeComponents()
        {
            this.Text = "Резервное копирование и восстановление базы данных";
            this.Size = new System.Drawing.Size(600, 250); // Увеличен размер
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            btnBackup = new Button()
            {
                Text = "Создать копию базы",
                Location = new System.Drawing.Point(30, 30),
                Size = new System.Drawing.Size(520, 40)
            };
            btnBackup.Click += BtnBackup_Click;

            btnRestore = new Button()
            {
                Text = "Восстановить базу из копии",
                Location = new System.Drawing.Point(30, 80),
                Size = new System.Drawing.Size(520, 40)
            };
            btnRestore.Click += BtnRestore_Click;

            lblStatus = new Label()
            {
                Text = "",
                Location = new System.Drawing.Point(30, 130),
                Size = new System.Drawing.Size(520, 60),
                ForeColor = System.Drawing.Color.DarkRed,
                AutoSize = false,
                MaximumSize = new System.Drawing.Size(520, 200),
                BorderStyle = BorderStyle.FixedSingle
            };

            this.Controls.Add(btnBackup);
            this.Controls.Add(btnRestore);
            this.Controls.Add(lblStatus);
        }

        private void BtnBackup_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Резервные копии (*.bak)|*.bak";
                sfd.FileName = $"warehouse_backup_{DateTime.Now:yyyyMMdd_HHmm}.bak";
                sfd.Title = "Сохранить резервную копию базы";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        bool success = _backupService.BackupDatabase();
                        lblStatus.Text = success ? "Копия базы успешно создана!" : "Ошибка при создании копии базы!";
                    }
                    catch (Exception ex)
                    {
                        lblStatus.Text = "Ошибка: " + ex.Message;
                    }
                }
            }
        }

        private void BtnRestore_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Резервные копии (*.bak)|*.bak";
                ofd.Title = "Выберите файл резервной копии";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        bool success = _backupService.RestoreDatabase(ofd.FileName);
                        lblStatus.Text = success ? "База успешно восстановлена!" : "Ошибка при восстановлении базы!";
                    }
                    catch (Exception ex)
                    {
                        lblStatus.Text = "Ошибка: " + ex.Message;
                    }
                }
            }
        }

    }
}