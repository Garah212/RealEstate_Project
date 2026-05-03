using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApplication1
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            LoadContracts();
            LoadTenants();
            WireEvents();
        }

        private void WireEvents()
        {
            button1.Click += (s, e) => AddReceipt();    // إضافة
            button2.Click += (s, e) => EditReceipt();   // تعديل
            button3.Click += (s, e) => DeleteReceipt(); // حذف
            button4.Click += (s, e) => ClearFields();   // تفريغ
            button5.Click += (s, e) => this.Close();    // رجوع
        }

        private void LoadContracts()
        {
            comboBox1.Items.Clear();
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string sql = "SELECT id FROM contracts WHERE is_active=1";
                    using (var cmd = new MySqlCommand(sql, con))
                    using (var reader = cmd.ExecuteReader())
                        while (reader.Read())
                            comboBox1.Items.Add(reader.GetInt32(0).ToString());
                }
            }
            catch { }
        }

        private void LoadTenants()
        {
            comboBox2.Items.Clear();
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string sql = "SELECT full_name FROM tenants WHERE is_archived=0";
                    using (var cmd = new MySqlCommand(sql, con))
                    using (var reader = cmd.ExecuteReader())
                        while (reader.Read())
                            comboBox2.Items.Add(reader.GetString(0));
                }
            }
            catch { }
        }

        private void AddReceipt()
        {
            if (comboBox1.SelectedIndex < 0 || comboBox2.SelectedIndex < 0)
            {
                MessageBox.Show("الرجاء اختيار العقد والمستأجر.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    // الحصول على tenant_id
                    int tenantId = 0;
                    string sqlTenant = "SELECT id FROM tenants WHERE full_name=@n";
                    using (var cmd = new MySqlCommand(sqlTenant, con))
                    {
                        cmd.Parameters.AddWithValue("@n", comboBox2.SelectedItem.ToString());
                        var res = cmd.ExecuteScalar();
                        if (res == null) { MessageBox.Show("المستأجر غير موجود."); return; }
                        tenantId = Convert.ToInt32(res);
                    }

                    int contractId = int.Parse(comboBox1.SelectedItem.ToString());
                    string receiptNum = "RCP-" + DateTime.Now.ToString("yyyyMMddHHmmss");

                    string sql = "INSERT INTO receipts (receipt_number, contract_id, tenant_id, amount, receipt_date) " +
                                 "VALUES (@rn, @cid, @tid, @amt, @dt)";
                    using (var cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@rn",  receiptNum);
                        cmd.Parameters.AddWithValue("@cid", contractId);
                        cmd.Parameters.AddWithValue("@tid", tenantId);
                        cmd.Parameters.AddWithValue("@amt", numericUpDown1.Value);
                        cmd.Parameters.AddWithValue("@dt",  dateTimePicker1.Value.Date);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("تمت إضافة سند القبض بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EditReceipt()
        {
            MessageBox.Show("لتعديل سند، يرجى استخدام واجهة السندات (Form5).", "معلومة",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DeleteReceipt()
        {
            MessageBox.Show("لحذف سند، يرجى استخدام واجهة السندات (Form5).", "معلومة",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ClearFields()
        {
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            numericUpDown1.Value = 0;
            dateTimePicker1.Value = DateTime.Now;
        }
    }
}
