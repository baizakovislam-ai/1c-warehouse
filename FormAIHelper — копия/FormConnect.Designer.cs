namespace FormAIHelper
{
    partial class FormConnect
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBoxServer = new TextBox();
            buttonConnectServer = new Button();
            buttonNext = new Button();
            comboBoxDatabases = new ComboBox();
            comboBoxTables = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            Table = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // textBoxServer
            // 
            textBoxServer.Location = new Point(170, 50);
            textBoxServer.Name = "textBoxServer";
            textBoxServer.Size = new Size(151, 27);
            textBoxServer.TabIndex = 0;
            textBoxServer.TextChanged += textBoxServer_TextChanged;
            // 
            // buttonConnectServer
            // 
            buttonConnectServer.Location = new Point(394, 53);
            buttonConnectServer.Name = "buttonConnectServer";
            buttonConnectServer.Size = new Size(94, 29);
            buttonConnectServer.TabIndex = 1;
            buttonConnectServer.Text = "Соединить";
            buttonConnectServer.UseVisualStyleBackColor = true;
            buttonConnectServer.Click += buttonConnectServer_Click;
            // 
            // buttonNext
            // 
            buttonNext.Location = new Point(394, 212);
            buttonNext.Name = "buttonNext";
            buttonNext.Size = new Size(94, 29);
            buttonNext.TabIndex = 2;
            buttonNext.Text = "Далее";
            buttonNext.UseVisualStyleBackColor = true;
            buttonNext.Click += buttonNext_Click;
            // 
            // comboBoxDatabases
            // 
            comboBoxDatabases.FormattingEnabled = true;
            comboBoxDatabases.Location = new Point(170, 106);
            comboBoxDatabases.Name = "comboBoxDatabases";
            comboBoxDatabases.Size = new Size(151, 28);
            comboBoxDatabases.TabIndex = 3;
            comboBoxDatabases.SelectedIndexChanged += comboboxDateBases_SelectedIndexChanged;
            // 
            // comboBoxTables
            // 
            comboBoxTables.FormattingEnabled = true;
            comboBoxTables.Location = new Point(170, 166);
            comboBoxTables.Name = "comboBoxTables";
            comboBoxTables.Size = new Size(151, 28);
            comboBoxTables.TabIndex = 4;
            comboBoxTables.SelectedIndexChanged += comboBoxTables_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 53);
            label1.Name = "label1";
            label1.Size = new Size(93, 20);
            label1.TabIndex = 5;
            label1.Text = "Сервер SQL:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 109);
            label2.Name = "label2";
            label2.Size = new Size(103, 20);
            label2.TabIndex = 6;
            label2.Text = "Базы данных:";
            // 
            // Table
            // 
            Table.AutoSize = true;
            Table.Location = new Point(12, 174);
            Table.Name = "Table";
            Table.Size = new Size(71, 20);
            Table.TabIndex = 7;
            Table.Text = "Таблица:";
            // 
            // button1
            // 
            button1.Location = new Point(12, 212);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 8;
            button1.Text = "Выход";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // FormConnect
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(Table);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(comboBoxTables);
            Controls.Add(comboBoxDatabases);
            Controls.Add(buttonNext);
            Controls.Add(buttonConnectServer);
            Controls.Add(textBoxServer);
            Name = "FormConnect";
            Text = "FormConnect";
            Load += FormConnect_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxServer;
        private Button buttonConnectServer;
        private Button buttonNext;
        private ComboBox comboBoxDatabases;
        private ComboBox comboBoxTables;
        private Label label1;
        private Label label2;
        private Label Table;
        private Button button1;
    }
}