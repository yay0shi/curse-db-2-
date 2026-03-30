namespace Land_administrationApp
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.addMember = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.FIO = new System.Windows.Forms.ComboBox();
            this.findINN = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.chng = new System.Windows.Forms.Button();
            this.кодвладельцаDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.типсобственностиDataGridViewComboBoxColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.наименованиевладельцаDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.иННDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.контактнаяинформацияDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.владельцыBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.land_administrationDataSet = new Land_administrationApp.Land_administrationDataSet();
            this.владельцыTableAdapter = new Land_administrationApp.Land_administrationDataSetTableAdapters.ВладельцыTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.владельцыBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.land_administrationDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView2
            // 
            this.dataGridView2.AllowUserToDeleteRows = false;
            this.dataGridView2.AllowUserToOrderColumns = true;
            this.dataGridView2.AutoGenerateColumns = false;
            this.dataGridView2.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dataGridView2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView2.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dataGridView2.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.кодвладельцаDataGridViewTextBoxColumn,
            this.типсобственностиDataGridViewComboBoxColumn,
            this.наименованиевладельцаDataGridViewTextBoxColumn,
            this.иННDataGridViewTextBoxColumn,
            this.контактнаяинформацияDataGridViewTextBoxColumn});
            this.dataGridView2.DataSource = this.владельцыBindingSource;
            this.dataGridView2.EnableHeadersVisualStyles = false;
            this.dataGridView2.Location = new System.Drawing.Point(12, 60);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 25;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(961, 405);
            this.dataGridView2.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(989, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(155, 23);
            this.label2.TabIndex = 3;
            this.label2.Text = "Поиск по ФИО";
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(989, 96);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(201, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Найти владельца по ИНН";
            // 
            // addMember
            // 
            this.addMember.AllowDrop = true;
            this.addMember.Location = new System.Drawing.Point(12, 471);
            this.addMember.Name = "addMember";
            this.addMember.Size = new System.Drawing.Size(194, 45);
            this.addMember.TabIndex = 5;
            this.addMember.Text = "Добавить Владельца";
            this.addMember.UseVisualStyleBackColor = true;
            this.addMember.Click += new System.EventHandler(this.addMember_click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(715, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(196, 48);
            this.label1.TabIndex = 6;
            this.label1.Text = "Владельцы";
            // 
            // FIO
            // 
            this.FIO.FormattingEnabled = true;
            this.FIO.Location = new System.Drawing.Point(1123, 60);
            this.FIO.Name = "FIO";
            this.FIO.Size = new System.Drawing.Size(384, 24);
            this.FIO.TabIndex = 7;
            this.FIO.SelectedIndexChanged += new System.EventHandler(this.FIO_SelectedIndexChanged);
            // 
            // findINN
            // 
            this.findINN.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.findINN.Location = new System.Drawing.Point(1390, 93);
            this.findINN.Name = "findINN";
            this.findINN.Size = new System.Drawing.Size(117, 23);
            this.findINN.TabIndex = 8;
            this.findINN.Text = "Поиск";
            this.findINN.UseVisualStyleBackColor = true;
            this.findINN.Click += new System.EventHandler(this.findINN_click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(1196, 93);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(188, 22);
            this.textBox1.TabIndex = 9;
            // 
            // chng
            // 
            this.chng.Location = new System.Drawing.Point(212, 471);
            this.chng.Name = "chng";
            this.chng.Size = new System.Drawing.Size(194, 45);
            this.chng.TabIndex = 10;
            this.chng.Text = "Изменить";
            this.chng.UseVisualStyleBackColor = true;
            this.chng.Click += new System.EventHandler(this.chng_Click);
            // 
            // кодвладельцаDataGridViewTextBoxColumn
            // 
            this.кодвладельцаDataGridViewTextBoxColumn.DataPropertyName = "Код_владельца";
            this.кодвладельцаDataGridViewTextBoxColumn.HeaderText = "id";
            this.кодвладельцаDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.кодвладельцаDataGridViewTextBoxColumn.Name = "кодвладельцаDataGridViewTextBoxColumn";
            this.кодвладельцаDataGridViewTextBoxColumn.ReadOnly = true;
            this.кодвладельцаDataGridViewTextBoxColumn.Visible = false;
            this.кодвладельцаDataGridViewTextBoxColumn.Width = 25;
            // 
            // типсобственностиDataGridViewComboBoxColumn
            // 
            this.типсобственностиDataGridViewComboBoxColumn.DataPropertyName = "Тип_собственности";
            this.типсобственностиDataGridViewComboBoxColumn.HeaderText = "Тип собственности";
            this.типсобственностиDataGridViewComboBoxColumn.MinimumWidth = 150;
            this.типсобственностиDataGridViewComboBoxColumn.Name = "типсобственностиDataGridViewComboBoxColumn";
            this.типсобственностиDataGridViewComboBoxColumn.ReadOnly = true;
            this.типсобственностиDataGridViewComboBoxColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.типсобственностиDataGridViewComboBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.типсобственностиDataGridViewComboBoxColumn.Width = 150;
            // 
            // наименованиевладельцаDataGridViewTextBoxColumn
            // 
            this.наименованиевладельцаDataGridViewTextBoxColumn.DataPropertyName = "Наименование_владельца";
            this.наименованиевладельцаDataGridViewTextBoxColumn.HeaderText = "Наименование";
            this.наименованиевладельцаDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.наименованиевладельцаDataGridViewTextBoxColumn.Name = "наименованиевладельцаDataGridViewTextBoxColumn";
            this.наименованиевладельцаDataGridViewTextBoxColumn.Width = 250;
            // 
            // иННDataGridViewTextBoxColumn
            // 
            this.иННDataGridViewTextBoxColumn.DataPropertyName = "ИНН";
            this.иННDataGridViewTextBoxColumn.HeaderText = "ИНН";
            this.иННDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.иННDataGridViewTextBoxColumn.Name = "иННDataGridViewTextBoxColumn";
            this.иННDataGridViewTextBoxColumn.ReadOnly = true;
            this.иННDataGridViewTextBoxColumn.Width = 125;
            // 
            // контактнаяинформацияDataGridViewTextBoxColumn
            // 
            this.контактнаяинформацияDataGridViewTextBoxColumn.DataPropertyName = "Контактная_информация";
            this.контактнаяинформацияDataGridViewTextBoxColumn.HeaderText = "Номер телефона";
            this.контактнаяинформацияDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.контактнаяинформацияDataGridViewTextBoxColumn.Name = "контактнаяинформацияDataGridViewTextBoxColumn";
            this.контактнаяинформацияDataGridViewTextBoxColumn.Width = 125;
            // 
            // владельцыBindingSource
            // 
            this.владельцыBindingSource.DataMember = "Владельцы";
            this.владельцыBindingSource.DataSource = this.land_administrationDataSet;
            // 
            // land_administrationDataSet
            // 
            this.land_administrationDataSet.DataSetName = "Land_administrationDataSet";
            this.land_administrationDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // владельцыTableAdapter
            // 
            this.владельцыTableAdapter.ClearBeforeFill = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1542, 551);
            this.Controls.Add(this.chng);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.findINN);
            this.Controls.Add(this.FIO);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.addMember);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dataGridView2);
            this.Name = "Form1";
            this.Text = "Владельцы";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.владельцыBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.land_administrationDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dataGridView2;
        private Land_administrationDataSet land_administrationDataSet;
        private System.Windows.Forms.BindingSource владельцыBindingSource;
        private Land_administrationDataSetTableAdapters.ВладельцыTableAdapter владельцыTableAdapter;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button addMember;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox FIO;
        private System.Windows.Forms.Button findINN;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button chng;
        private System.Windows.Forms.DataGridViewTextBoxColumn кодвладельцаDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn типсобственностиDataGridViewComboBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn наименованиевладельцаDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn иННDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn контактнаяинформацияDataGridViewTextBoxColumn;
    }
}

