namespace FormAIHelper
{
    partial class FormAnalyzer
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
            dataGridViewTable = new DataGridView();
            textBoxUserPrompt = new TextBox();
            checkBoxUseUserPrompt = new CheckBox();
            buttonAsk = new Button();
            richTextBoxResult = new RichTextBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTable).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewTable
            // 
            dataGridViewTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTable.Location = new Point(12, 12);
            dataGridViewTable.Name = "dataGridViewTable";
            dataGridViewTable.RowHeadersWidth = 51;
            dataGridViewTable.Size = new Size(776, 92);
            dataGridViewTable.TabIndex = 0;
            dataGridViewTable.CellContentClick += dataGridViewTable_CellContentClick;
            // 
            // textBoxUserPrompt
            // 
            textBoxUserPrompt.Location = new Point(12, 140);
            textBoxUserPrompt.Multiline = true;
            textBoxUserPrompt.Name = "textBoxUserPrompt";
            textBoxUserPrompt.Size = new Size(315, 274);
            textBoxUserPrompt.TabIndex = 1;
            textBoxUserPrompt.TextChanged += textBoxUserPrompt_TextChanged;
            // 
            // checkBoxUseUserPrompt
            // 
            checkBoxUseUserPrompt.AutoSize = true;
            checkBoxUseUserPrompt.Location = new Point(12, 110);
            checkBoxUseUserPrompt.Name = "checkBoxUseUserPrompt";
            checkBoxUseUserPrompt.Size = new Size(234, 24);
            checkBoxUseUserPrompt.TabIndex = 2;
            checkBoxUseUserPrompt.Text = "Своя формулировка запроса";
            checkBoxUseUserPrompt.UseVisualStyleBackColor = true;
            // 
            // buttonAsk
            // 
            buttonAsk.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            buttonAsk.Location = new Point(351, 236);
            buttonAsk.Name = "buttonAsk";
            buttonAsk.Size = new Size(121, 29);
            buttonAsk.TabIndex = 3;
            buttonAsk.Text = "Задать вопрос";
            buttonAsk.TextAlign = ContentAlignment.TopCenter;
            buttonAsk.UseVisualStyleBackColor = true;
            buttonAsk.Click += buttonAsk_Click;
            // 
            // richTextBoxResult
            // 
            richTextBoxResult.Location = new Point(501, 140);
            richTextBoxResult.Name = "richTextBoxResult";
            richTextBoxResult.Size = new Size(287, 274);
            richTextBoxResult.TabIndex = 4;
            richTextBoxResult.Text = "";
            // 
            // button1
            // 
            button1.Location = new Point(351, 385);
            button1.Name = "button1";
            button1.Size = new Size(121, 29);
            button1.TabIndex = 5;
            button1.Text = "Выход";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // FormAnalyzer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(richTextBoxResult);
            Controls.Add(buttonAsk);
            Controls.Add(checkBoxUseUserPrompt);
            Controls.Add(textBoxUserPrompt);
            Controls.Add(dataGridViewTable);
            Name = "FormAnalyzer";
            Text = "FormAnalyzer";
            Load += FormAnalyzer_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewTable).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewTable;
        private TextBox textBoxUserPrompt;
        private CheckBox checkBoxUseUserPrompt;
        private Button buttonAsk;
        private RichTextBox richTextBoxResult;
        private Button button1;
    }
}