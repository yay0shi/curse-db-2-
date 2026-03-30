using Land_administrationApp.Land_administrationDataSetTableAdapters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Land_administrationApp
{
    public partial class Form2 : Form
    {
        public static string connectString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=Land_administration.accdb";
        private OleDbConnection connection;
        public Form2()
        {
            InitializeComponent();
            connection = new OleDbConnection(connectString);
            connection.Open();
        }
        private void Form2_Load(object sender, EventArgs e)
        {
            setupPhoneNumber();
            setupComboBox1();
        }
        private void setupPhoneNumber()
        {
            maskedTextBox1.Mask = "+7 (999) 000-00-00";
            maskedTextBox1.PromptChar = '_';
            maskedTextBox1.TextMaskFormat = MaskFormat.IncludePromptAndLiterals;
        }
        private void setupComboBox1()
        {
            DataTable lookupTable = new DataTable();
            lookupTable.Columns.Add("Value", typeof(int));
            lookupTable.Columns.Add("Display", typeof(string));

            lookupTable.Rows.Add(0, "Физ.лицо");
            lookupTable.Rows.Add(1, "Юр.лицо");

            comboBox1.DataSource = lookupTable;
            comboBox1.DisplayMember = "Display";
            comboBox1.ValueMember = "Value";
            comboBox1.SelectedIndex = 0;
        }

        private void addMember_Click(object sender, EventArgs e)
        {
            int tip;
            if (comboBox1.SelectedValue != null)
            {
                tip = (int)comboBox1.SelectedValue;
            }
            else
            {
                if (!int.TryParse(comboBox1.Text, out tip))
                {
                    MessageBox.Show("Выберите тип собственности", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    comboBox1.Focus();
                    return;
                }
            }
            string FIO = textBox2.Text;

            if (string.IsNullOrWhiteSpace(FIO))
            {
                MessageBox.Show("Введите ФИО или наименование владельца", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Focus();
                return;
            }
            string INN = textBox3.Text;

            if (string.IsNullOrWhiteSpace(INN))
            {
                MessageBox.Show("Введите ИНН", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox3.Focus();
                return;
            }

            if (tip == 1) 
            {
                if (INN.Length != 10)
                {
                    MessageBox.Show("Для юр.лица ИНН должен содержать 10 цифр", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBox3.Focus();
                    textBox3.SelectAll();
                    return;
                }
            }
            else 
            {
                if (INN.Length != 12)
                {
                    MessageBox.Show("Для физ.лица ИНН должен содержать 12 цифр", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBox3.Focus();
                    textBox3.SelectAll();
                    return;
                }
            }

            if (!IsINNUnique(INN))
            {
                MessageBox.Show("Владелец с таким ИНН уже существует", "Ошибка",  MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox3.Focus();
                textBox3.SelectAll();
                return;
            }
            string phNum = maskedTextBox1.Text;

            if (!maskedTextBox1.MaskCompleted)
            {
                MessageBox.Show("Введите полностью номер телефона", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                maskedTextBox1.Focus();
                return;
            }

            string query = "INSERT INTO Владельцы ([Тип_собственности], [Наименование_владельца], [ИНН], [Контактная_информация])  VALUES ( "+ tip +", '" + FIO + "', '" + INN + "', '" + phNum +"')";
            OleDbCommand command  = new OleDbCommand(query,connection);
            int result = command.ExecuteNonQuery();
            if (result > 0)
            {
                MessageBox.Show("Владелец успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (this.Owner is Form1 mainForm)
                {
                    mainForm.RefreshData();
                }
                Close();
            }
            else
            {
                MessageBox.Show("Не удалось добавить владельца", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsINNUnique(string inn)
        {
            string checkQuery = "SELECT COUNT(*) FROM Владельцы WHERE [ИНН] = '" + inn + "'";
            OleDbCommand command = new OleDbCommand(checkQuery, connection);
            object result = command.ExecuteScalar();
            int count = Convert.ToInt32(result);
            return count == 0; 
        }

        private void Close_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
