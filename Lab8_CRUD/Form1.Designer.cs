namespace Lab8_CRUD
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridViewStudents = new DataGridView();
            labelName = new Label();
            labelAge = new Label();
            labelGroup = new Label();
            labelGrade = new Label();
            labelStatus = new Label();
            buttonAdd = new Button();
            buttonUpdate = new Button();
            buttonDelete = new Button();
            buttonClear = new Button();
            buttonCancel = new Button();
            buttonExport = new Button();
            numericGrade = new NumericUpDown();
            numericAge = new NumericUpDown();
            textBoxName = new TextBox();
            textBoxGroup = new TextBox();
            textBox1 = new TextBox();
            textBoxSearch = new TextBox();
            buttonSearch = new Button();
            buttonShowLog = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericGrade).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericAge).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewStudents
            // 
            dataGridViewStudents.AllowUserToAddRows = false;
            dataGridViewStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewStudents.Location = new Point(12, 12);
            dataGridViewStudents.Name = "dataGridViewStudents";
            dataGridViewStudents.ReadOnly = true;
            dataGridViewStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewStudents.Size = new Size(960, 323);
            dataGridViewStudents.TabIndex = 0;
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(12, 380);
            labelName.Name = "labelName";
            labelName.Size = new Size(34, 15);
            labelName.TabIndex = 1;
            labelName.Text = "ФИО";
            // 
            // labelAge
            // 
            labelAge.AutoSize = true;
            labelAge.Location = new Point(12, 404);
            labelAge.Name = "labelAge";
            labelAge.Size = new Size(50, 15);
            labelAge.TabIndex = 2;
            labelAge.Text = "Возраст";
            // 
            // labelGroup
            // 
            labelGroup.AutoSize = true;
            labelGroup.Location = new Point(12, 430);
            labelGroup.Name = "labelGroup";
            labelGroup.Size = new Size(46, 15);
            labelGroup.TabIndex = 3;
            labelGroup.Text = "Группа";
            // 
            // labelGrade
            // 
            labelGrade.AutoSize = true;
            labelGrade.Location = new Point(12, 454);
            labelGrade.Name = "labelGrade";
            labelGrade.Size = new Size(85, 15);
            labelGrade.TabIndex = 4;
            labelGrade.Text = "Средний балл";
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(12, 537);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(45, 15);
            labelStatus.TabIndex = 5;
            labelStatus.Text = "Готово";
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(12, 492);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(75, 23);
            buttonAdd.TabIndex = 6;
            buttonAdd.Text = "Добавить";
            buttonAdd.UseVisualStyleBackColor = true;
            // 
            // buttonUpdate
            // 
            buttonUpdate.Location = new Point(93, 492);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(75, 23);
            buttonUpdate.TabIndex = 7;
            buttonUpdate.Text = "Обновить";
            buttonUpdate.UseVisualStyleBackColor = true;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(174, 492);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(75, 23);
            buttonDelete.TabIndex = 8;
            buttonDelete.Text = "Удалить";
            buttonDelete.UseVisualStyleBackColor = true;
            // 
            // buttonClear
            // 
            buttonClear.Location = new Point(255, 492);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(75, 23);
            buttonClear.TabIndex = 9;
            buttonClear.Text = "Очистить";
            buttonClear.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(336, 492);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(75, 23);
            buttonCancel.TabIndex = 10;
            buttonCancel.Text = "Отменить";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonExport
            // 
            buttonExport.Location = new Point(417, 492);
            buttonExport.Name = "buttonExport";
            buttonExport.Size = new Size(75, 23);
            buttonExport.TabIndex = 11;
            buttonExport.Text = "Экспорт";
            buttonExport.UseVisualStyleBackColor = true;
            // 
            // numericGrade
            // 
            numericGrade.DecimalPlaces = 2;
            numericGrade.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numericGrade.Location = new Point(103, 452);
            numericGrade.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            numericGrade.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numericGrade.Name = "numericGrade";
            numericGrade.Size = new Size(120, 23);
            numericGrade.TabIndex = 12;
            numericGrade.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // numericAge
            // 
            numericAge.Location = new Point(103, 402);
            numericAge.Minimum = new decimal(new int[] { 15, 0, 0, 0 });
            numericAge.Name = "numericAge";
            numericAge.Size = new Size(120, 23);
            numericAge.TabIndex = 13;
            numericAge.Value = new decimal(new int[] { 15, 0, 0, 0 });
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(103, 377);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(120, 23);
            textBoxName.TabIndex = 14;
            // 
            // textBoxGroup
            // 
            textBoxGroup.Location = new Point(103, 427);
            textBoxGroup.Name = "textBoxGroup";
            textBoxGroup.Size = new Size(120, 23);
            textBoxGroup.TabIndex = 15;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(-279, 372);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 16;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(310, 377);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(100, 23);
            textBoxSearch.TabIndex = 17;
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(229, 377);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(75, 23);
            buttonSearch.TabIndex = 18;
            buttonSearch.Text = "Поиск";
            buttonSearch.UseVisualStyleBackColor = true;
            // 
            // buttonShowLog
            // 
            buttonShowLog.Location = new Point(498, 492);
            buttonShowLog.Name = "buttonShowLog";
            buttonShowLog.Size = new Size(96, 23);
            buttonShowLog.TabIndex = 19;
            buttonShowLog.Text = "Показать лог";
            buttonShowLog.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 561);
            Controls.Add(buttonShowLog);
            Controls.Add(buttonSearch);
            Controls.Add(textBoxSearch);
            Controls.Add(textBox1);
            Controls.Add(textBoxGroup);
            Controls.Add(textBoxName);
            Controls.Add(numericAge);
            Controls.Add(numericGrade);
            Controls.Add(buttonExport);
            Controls.Add(buttonCancel);
            Controls.Add(buttonClear);
            Controls.Add(buttonDelete);
            Controls.Add(buttonUpdate);
            Controls.Add(buttonAdd);
            Controls.Add(labelStatus);
            Controls.Add(labelGrade);
            Controls.Add(labelGroup);
            Controls.Add(labelAge);
            Controls.Add(labelName);
            Controls.Add(dataGridViewStudents);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Лабораторная работа №8 — CRUD";
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudents).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericGrade).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericAge).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewStudents;
        private Label labelName;
        private Label labelAge;
        private Label labelGroup;
        private Label labelGrade;
        private Label labelStatus;
        private Button buttonAdd;
        private Button buttonUpdate;
        private Button buttonDelete;
        private Button buttonClear;
        private Button buttonCancel;
        private Button buttonExport;
        private NumericUpDown numericGrade;
        private NumericUpDown numericAge;
        private TextBox textBoxName;
        private TextBox textBoxGroup;
        private TextBox textBox1;
        private TextBox textBoxSearch;
        private Button buttonSearch;
        private Button buttonShowLog;
    }
}
