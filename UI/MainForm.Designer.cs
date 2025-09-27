namespace AkcentTest.UI
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.WorkersList = new System.Windows.Forms.TabPage();
            this.workersTable = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.searchField = new System.Windows.Forms.TextBox();
            this.canselButton = new System.Windows.Forms.Button();
            this.filterButton = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.postPicker = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.depPicker = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.statusPicker = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.highlightFiredCheck = new System.Windows.Forms.CheckBox();
            this.colorPanel = new System.Windows.Forms.Panel();
            this.Stats = new System.Windows.Forms.TabPage();
            this.statsTable = new System.Windows.Forms.DataGridView();
            this.panel3 = new System.Windows.Forms.Panel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.showButton = new System.Windows.Forms.Button();
            this.hiredPicker = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.statusPickerStats = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.endTimePicker = new System.Windows.Forms.DateTimePicker();
            this.startTimePicker = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tabControl.SuspendLayout();
            this.WorkersList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.workersTable)).BeginInit();
            this.panel1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.Stats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.statsTable)).BeginInit();
            this.panel3.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.WorkersList);
            this.tabControl.Controls.Add(this.Stats);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.Padding = new System.Drawing.Point(0, 0);
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(820, 530);
            this.tabControl.TabIndex = 0;
            // 
            // WorkersList
            // 
            this.WorkersList.Controls.Add(this.workersTable);
            this.WorkersList.Controls.Add(this.panel1);
            this.WorkersList.Location = new System.Drawing.Point(4, 22);
            this.WorkersList.Name = "WorkersList";
            this.WorkersList.Padding = new System.Windows.Forms.Padding(3);
            this.WorkersList.Size = new System.Drawing.Size(812, 504);
            this.WorkersList.TabIndex = 0;
            this.WorkersList.Text = "Список сотрудников";
            this.WorkersList.UseVisualStyleBackColor = true;
            // 
            // workersTable
            // 
            this.workersTable.AllowUserToAddRows = false;
            this.workersTable.AllowUserToDeleteRows = false;
            this.workersTable.AllowUserToOrderColumns = true;
            this.workersTable.AllowUserToResizeRows = false;
            this.workersTable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.workersTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.workersTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.workersTable.Location = new System.Drawing.Point(3, 3);
            this.workersTable.Name = "workersTable";
            this.workersTable.ReadOnly = true;
            this.workersTable.RowHeadersVisible = false;
            this.workersTable.Size = new System.Drawing.Size(529, 498);
            this.workersTable.TabIndex = 1;
            this.workersTable.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.WorkersTable_CellFormatting);
            this.workersTable.SelectionChanged += new System.EventHandler(this.Table_SelectionChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(532, 3);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(4);
            this.panel1.Size = new System.Drawing.Size(277, 498);
            this.panel1.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.searchField);
            this.groupBox2.Controls.Add(this.canselButton);
            this.groupBox2.Controls.Add(this.filterButton);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.postPicker);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.depPicker);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.statusPicker);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(4, 4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(269, 329);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Фильтры";
            // 
            // searchField
            // 
            this.searchField.Location = new System.Drawing.Point(80, 110);
            this.searchField.Name = "searchField";
            this.searchField.Size = new System.Drawing.Size(130, 20);
            this.searchField.TabIndex = 9;
            // 
            // canselButton
            // 
            this.canselButton.Location = new System.Drawing.Point(121, 152);
            this.canselButton.Name = "canselButton";
            this.canselButton.Size = new System.Drawing.Size(75, 23);
            this.canselButton.TabIndex = 8;
            this.canselButton.Text = "Сбросить";
            this.canselButton.UseVisualStyleBackColor = true;
            this.canselButton.Click += new System.EventHandler(this.CanselButton_Click);
            // 
            // filterButton
            // 
            this.filterButton.Location = new System.Drawing.Point(21, 152);
            this.filterButton.Name = "filterButton";
            this.filterButton.Size = new System.Drawing.Size(94, 23);
            this.filterButton.TabIndex = 7;
            this.filterButton.Text = "Фильтровать";
            this.filterButton.UseVisualStyleBackColor = true;
            this.filterButton.Click += new System.EventHandler(this.FilterButton_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(18, 113);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Фамилия";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 81);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Должность";
            // 
            // postPicker
            // 
            this.postPicker.FormattingEnabled = true;
            this.postPicker.Location = new System.Drawing.Point(89, 78);
            this.postPicker.Name = "postPicker";
            this.postPicker.Size = new System.Drawing.Size(121, 21);
            this.postPicker.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Отдел";
            // 
            // depPicker
            // 
            this.depPicker.FormattingEnabled = true;
            this.depPicker.Location = new System.Drawing.Point(65, 51);
            this.depPicker.Name = "depPicker";
            this.depPicker.Size = new System.Drawing.Size(121, 21);
            this.depPicker.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Статус";
            // 
            // statusPicker
            // 
            this.statusPicker.FormattingEnabled = true;
            this.statusPicker.Location = new System.Drawing.Point(65, 24);
            this.statusPicker.Name = "statusPicker";
            this.statusPicker.Size = new System.Drawing.Size(121, 21);
            this.statusPicker.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.highlightFiredCheck);
            this.groupBox1.Controls.Add(this.colorPanel);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox1.Location = new System.Drawing.Point(4, 333);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(269, 161);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Легенда";
            // 
            // highlightFiredCheck
            // 
            this.highlightFiredCheck.AutoSize = true;
            this.highlightFiredCheck.Location = new System.Drawing.Point(65, 29);
            this.highlightFiredCheck.Name = "highlightFiredCheck";
            this.highlightFiredCheck.Size = new System.Drawing.Size(64, 17);
            this.highlightFiredCheck.TabIndex = 2;
            this.highlightFiredCheck.Text = "Уволен";
            this.highlightFiredCheck.UseVisualStyleBackColor = true;
            this.highlightFiredCheck.CheckedChanged += new System.EventHandler(this.HighlightFiredCheck_CheckedChanged);
            // 
            // colorPanel
            // 
            this.colorPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.colorPanel.Location = new System.Drawing.Point(8, 26);
            this.colorPanel.Name = "colorPanel";
            this.colorPanel.Size = new System.Drawing.Size(50, 22);
            this.colorPanel.TabIndex = 0;
            // 
            // Stats
            // 
            this.Stats.Controls.Add(this.statsTable);
            this.Stats.Controls.Add(this.panel3);
            this.Stats.Location = new System.Drawing.Point(4, 22);
            this.Stats.Name = "Stats";
            this.Stats.Padding = new System.Windows.Forms.Padding(3);
            this.Stats.Size = new System.Drawing.Size(812, 504);
            this.Stats.TabIndex = 1;
            this.Stats.Text = "Статистика";
            this.Stats.UseVisualStyleBackColor = true;
            // 
            // statsTable
            // 
            this.statsTable.AllowUserToAddRows = false;
            this.statsTable.AllowUserToDeleteRows = false;
            this.statsTable.AllowUserToOrderColumns = true;
            this.statsTable.AllowUserToResizeRows = false;
            this.statsTable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.statsTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.statsTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statsTable.Location = new System.Drawing.Point(3, 3);
            this.statsTable.Name = "statsTable";
            this.statsTable.ReadOnly = true;
            this.statsTable.RowHeadersVisible = false;
            this.statsTable.ShowRowErrors = false;
            this.statsTable.Size = new System.Drawing.Size(549, 498);
            this.statsTable.TabIndex = 3;
            this.statsTable.SelectionChanged += new System.EventHandler(this.Table_SelectionChanged);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.groupBox3);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel3.Location = new System.Drawing.Point(552, 3);
            this.panel3.Name = "panel3";
            this.panel3.Padding = new System.Windows.Forms.Padding(3);
            this.panel3.Size = new System.Drawing.Size(257, 498);
            this.panel3.TabIndex = 2;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.showButton);
            this.groupBox3.Controls.Add(this.hiredPicker);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.statusPickerStats);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.groupBox4);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(3, 3);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(251, 492);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Опции";
            // 
            // showButton
            // 
            this.showButton.Location = new System.Drawing.Point(12, 170);
            this.showButton.Name = "showButton";
            this.showButton.Size = new System.Drawing.Size(75, 23);
            this.showButton.TabIndex = 5;
            this.showButton.Text = "Показать";
            this.showButton.UseVisualStyleBackColor = true;
            this.showButton.Click += new System.EventHandler(this.Show_Click);
            // 
            // hiredPicker
            // 
            this.hiredPicker.FormattingEnabled = true;
            this.hiredPicker.Items.AddRange(new object[] {
            "Нанятые",
            "Уволенные"});
            this.hiredPicker.Location = new System.Drawing.Point(76, 126);
            this.hiredPicker.Name = "hiredPicker";
            this.hiredPicker.Size = new System.Drawing.Size(121, 21);
            this.hiredPicker.TabIndex = 4;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(9, 129);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(61, 13);
            this.label8.TabIndex = 3;
            this.label8.Text = "Состояние";
            // 
            // statusPickerStats
            // 
            this.statusPickerStats.FormattingEnabled = true;
            this.statusPickerStats.Location = new System.Drawing.Point(56, 99);
            this.statusPickerStats.Name = "statusPickerStats";
            this.statusPickerStats.Size = new System.Drawing.Size(121, 21);
            this.statusPickerStats.TabIndex = 2;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(9, 102);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 13);
            this.label7.TabIndex = 1;
            this.label7.Text = "Статус";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.endTimePicker);
            this.groupBox4.Controls.Add(this.startTimePicker);
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox4.Location = new System.Drawing.Point(3, 16);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(245, 73);
            this.groupBox4.TabIndex = 0;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Период";
            // 
            // endTimePicker
            // 
            this.endTimePicker.Location = new System.Drawing.Point(36, 45);
            this.endTimePicker.Name = "endTimePicker";
            this.endTimePicker.Size = new System.Drawing.Size(200, 20);
            this.endTimePicker.TabIndex = 3;
            this.endTimePicker.Value = new System.DateTime(2100, 1, 1, 0, 0, 0, 0);
            // 
            // startTimePicker
            // 
            this.startTimePicker.Location = new System.Drawing.Point(36, 19);
            this.startTimePicker.Name = "startTimePicker";
            this.startTimePicker.Size = new System.Drawing.Size(200, 20);
            this.startTimePicker.TabIndex = 2;
            this.startTimePicker.Value = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 51);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(24, 13);
            this.label6.TabIndex = 1;
            this.label6.Text = "По:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 25);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(17, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "С:";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 530);
            this.Controls.Add(this.tabControl);
            this.MinimumSize = new System.Drawing.Size(548, 426);
            this.Name = "MainForm";
            this.Text = "AkcentTest";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.tabControl.ResumeLayout(false);
            this.WorkersList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.workersTable)).EndInit();
            this.panel1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.Stats.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.statsTable)).EndInit();
            this.panel3.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage WorkersList;
        private System.Windows.Forms.TabPage Stats;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView workersTable;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox depPicker;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox statusPicker;
        private System.Windows.Forms.TextBox searchField;
        private System.Windows.Forms.Button canselButton;
        private System.Windows.Forms.Button filterButton;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox postPicker;
        private System.Windows.Forms.Panel colorPanel;
        private System.Windows.Forms.CheckBox highlightFiredCheck;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.DateTimePicker endTimePicker;
        private System.Windows.Forms.DateTimePicker startTimePicker;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox statusPickerStats;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button showButton;
        private System.Windows.Forms.ComboBox hiredPicker;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView statsTable;
        private System.Windows.Forms.Panel panel3;
    }
}

