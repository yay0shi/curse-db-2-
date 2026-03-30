using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

//строка подключения Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\YACHAMUDAK\Desktop\учеба\5SEM\БД\курсовая\Land_administrationApp\Land_administrationApp\Land_administration.accdb

namespace Land_administrationApp
{
    
    public partial class Form1 : Form
    {
        public static string connectString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=Land_administration.accdb";// возьмет из x64dbg
        private OleDbConnection connection;

        public Form1()
        {
            InitializeComponent();
            connection = new OleDbConnection(connectString);
            connection.Open();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "land_administrationDataSet.Владельцы". При необходимости она может быть перемещена или удалена.
            this.владельцыTableAdapter.Fill(this.land_administrationDataSet.Владельцы);

            SetComBox1();
            SetupComboBoxColumn();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            connection.Close(); 
        }
        public void RefreshData()
        {
            владельцыTableAdapter.Fill(land_administrationDataSet.Владельцы);
            SetComBox1();
        }

        //настройка списка для типа собственнности
        private void SetupComboBoxColumn()
        {
            var comboColumn = dataGridView2.Columns["типсобственностиDataGridViewComboBoxColumn"] as DataGridViewComboBoxColumn;
            if (comboColumn != null)
            {
                comboColumn.Items.Clear();
                DataTable lookupTable = new DataTable();
                lookupTable.Columns.Add("Value", typeof(int));     
                lookupTable.Columns.Add("Display", typeof(string)); 

                lookupTable.Rows.Add(0, "Физ.лицо");
                lookupTable.Rows.Add(1, "Юр.лицо");

                comboColumn.DataSource = lookupTable;
                comboColumn.DisplayMember = "Display";  
                comboColumn.ValueMember = "Value";     
                comboColumn.DataPropertyName = "Тип_собственности"; 
                comboColumn.ValueType = typeof(int);
            }
        }

        //поиск по ИНН
        private void findINN_click(object sender, EventArgs e)
        {
            string inn = Convert.ToString(textBox1.Text);
            if (string.IsNullOrEmpty(inn))
            {
                MessageBox.Show("Введите ИНН для поиска", "Информация",MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox1.Focus();
                return;
            }
            bool found = false;

            dataGridView2.ClearSelection();

            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                DataGridViewCell innCell = row.Cells["иННDataGridViewTextBoxColumn"];
                if (innCell != null && innCell.Value.ToString() == inn)
                {
                    dataGridView2.FirstDisplayedScrollingRowIndex = row.Index;
                    dataGridView2.CurrentCell = row.Cells[1];
                    row.Selected = true;
                    found = true; break;
                }
            }
            if (!found)
            {
                MessageBox.Show($"Владелец с ИНН {inn} не найден", "Результат поиска", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        //поиск по фио список
        private void SetComBox1()
        {
            string query = "SELECT Владельцы.Код_владельца, Владельцы.Наименование_владельца, Владельцы.ИНН FROM Владельцы";
            OleDbDataAdapter adapter = new OleDbDataAdapter(query, connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            FIO.Tag = dt;
            FIO.Items.Clear();

            foreach (DataRow row in dt.Rows)
            {
                string name = row["Наименование_владельца"].ToString();
                string inn = row["ИНН"].ToString();
                FIO.Items.Add($"{name} (ИНН: {inn})");
            }

            FIO.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            FIO.AutoCompleteSource = AutoCompleteSource.CustomSource;

            AutoCompleteStringCollection autoComplete = new AutoCompleteStringCollection();
            foreach (string item in FIO.Items)
            {
                autoComplete.Add(item);
            }

            FIO.AutoCompleteCustomSource = autoComplete;
            FIO.DropDownStyle = ComboBoxStyle.DropDown;
        }

        private string ExtractName(string fullText)
        {
            int bracketIndex = fullText.IndexOf(" (ИНН:");

            if (bracketIndex > 0)
            {
                return fullText.Substring(0, bracketIndex).Trim();
            }
            return fullText;
        }

        private void FIO_SelectedIndexChanged(object sender, EventArgs e)
        {
            string fName = FIO.Items[FIO.SelectedIndex].ToString();
            string sName = ExtractName(fName);
            FIO.Text = sName;

            if (string.IsNullOrEmpty(sName))
            {
                dataGridView2.ClearSelection();
                return;
            }

            bool found = false;
            dataGridView2.ClearSelection();

            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                DataGridViewCell nCell = row.Cells["наименованиевладельцаDataGridViewTextBoxColumn"];
                if (nCell != null && nCell.Value != null)
                {
                    if (nCell.Value.ToString() == sName)
                    {
                        dataGridView2.FirstDisplayedScrollingRowIndex = row.Index;
                        dataGridView2.CurrentCell = row.Cells[1];
                        row.Selected = true;
                        found = true;
                        break;
                    }
                }
            }
        }


        private void chng_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для сохранения изменений", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = Convert.ToInt32(dataGridView2.CurrentRow.Cells["кодвладельцаDataGridViewTextBoxColumn"].Value);
            string name = dataGridView2.CurrentRow.Cells["наименованиевладельцаDataGridViewTextBoxColumn"].Value.ToString();
            string phNumber = dataGridView2.CurrentRow.Cells["контактнаяинформацияDataGridViewTextBoxColumn"].Value.ToString();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Имя не может быть пустым", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!string.IsNullOrWhiteSpace(phNumber))
            { 
                string clPhone = phNumber.Replace("+7 (", "").Replace(")", "").Replace("-", "").Replace(" ", "");
                if (clPhone.Length != 10)
                {
                    MessageBox.Show("Номер телефона должен быть в формате: +7 (999) 000-00-00", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            string updateQuery = "UPDATE Владельцы SET [Наименование_владельца] = '" + name + "', [Контактная_информация] = '" + phNumber + "' WHERE [Код_владельца] = " + id;
            OleDbCommand command = new OleDbCommand(updateQuery, connection);
            int result = command.ExecuteNonQuery();
            MessageBox.Show("Изменения сохранены","Внимание");
            land_administrationDataSet.Владельцы.Clear();
            this.владельцыTableAdapter.Fill(this.land_administrationDataSet.Владельцы);
            SetComBox1();

        }

        private void addMember_click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.Owner = this;
            f2.Show();
            connection.Close();
        }

        
    }
}
