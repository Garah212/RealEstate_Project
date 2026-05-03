using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApplication1
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
            LoadTenants();
            LoadData();
            WireEvents();
        }

        private void WireEvents()
        {
            button1.Click += (s, e) => AddReceipt();    // إضافة
            button2.Click += (s, e) => EditReceipt();   // تعديل
            button3.Click += (s, e) => DeleteReceipt(); // حذف
            button4.Click += (s, e) => ClearFields();   // تفريغ
            button5.Click += (s, e) => this.Close();    // رجوع
            dataGridView1.CellClick += (s, e) => FillFromGrid(e.RowIndex);
        }

        private void LoadTenants()
        {
            comboBox1.Items.Clear();
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    using (var cmd = new MySqlCommand("SELECT full_name FROM tenants WHERE is_archived=0", con))
                    using (var reader = cmd.ExecuteReader())
                        while (reader.Read())
                            comboBox1.Items.Add(reader.GetString(0));
                }
            }
            catch { }
        }

        private void LoadData()
        {
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"SELECT r.id, r.receipt_number AS 'رقم السند',
                                   t.full_name AS 'المستأجر',
                                   r.amount AS 'المبلغ',
                                   r.month_name AS 'الشهر',
                                   r.receipt_date AS 'التاريخ'
                                   FROM receipts r
                                   JOIN tenants t ON r.tenant_id=t.id
                                   ORDER BY r.id DESC";
                    using (var adapter = new MySqlDataAdapter(sql, con))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt;
                        if (dt.Columns.Contains("id"))
                            dataGridView1.Columns["id"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل البيانات: " + ex.Message);
            }
        }

        private void FillFromGrid(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dataGridView1.Rows.Count) return;
            var row = dataGridView1.Rows[rowIndex];
            textBox1.Text = row.Cells["رقم السند"].Value?.ToString();
            string tenant = row.Cells["المستأجر"].Value?.ToString();
            int idx = comboBox1.Items.IndexOf(tenant);
            if (idx >= 0) comboBox1.SelectedIndex = idx;
            if (decimal.TryParse(row.Cells["المبلغ"].Value?.ToString(), out decimal amt))
                numericUpDown1.Value = amt;
            string month = row.Cells["الشهر"].Value?.ToString();
            int midx = comboBox2.Items.IndexOf(month);
            if (midx >= 0) comboBox2.SelectedIndex = midx;
        }

        private void AddReceipt()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || comboBox1.SelectedIndex < 0)
            {
                MessageBox.Show("الرجاء إدخال رقم السند واختيار المستأجر.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    int tenantId = 0;
                    using (var cmd = new MySqlCommand("SELECT id FROM tenants WHERE full_name=@n", con))
                    {
                        cmd.Parameters.AddWithValue("@n", comboBox1.SelectedItem.ToString());
                        var res = cmd.ExecuteScalar();
                        if (res == null) { MessageBox.Show("المستأجر غير موجود."); return; }
                        tenantId = Convert.ToInt32(res);
                    }
                    // نحتاج contract_id: نأخذ أول عقد نشط للمستأجر
                    int contractId = 0;
                    using (var cmd = new MySqlCommand(
                        "SELECT id FROM contracts WHERE tenant_id=@tid AND is_active=1 LIMIT 1", con))
                    {
                        cmd.Parameters.AddWithValue("@tid", tenantId);
                        var res = cmd.ExecuteScalar();
                        if (res == null) { MessageBox.Show("لا يوجد عقد نشط لهذا المستأجر."); return; }
                        contractId = Convert.ToInt32(res);
                    }
                    string sql = "INSERT INTO receipts (receipt_number, contract_id, tenant_id, amount, month_name, receipt_date) " +
                                 "VALUES (@rn, @cid, @tid, @amt, @mon, @dt)";
                    using (var cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@rn",  textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@cid", contractId);
                        cmd.Parameters.AddWithValue("@tid", tenantId);
                        cmd.Parameters.AddWithValue("@amt", numericUpDown1.Value);
                        cmd.Parameters.AddWithValue("@mon", comboBox2.SelectedItem?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@dt",  DateTime.Now.Date);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("تمت الإضافة بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadData();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("رقم السند موجود مسبقاً.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EditReceipt()
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string sql = "UPDATE receipts SET amount=@amt, month_name=@mon WHERE id=@id";
                    using (var cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@amt", numericUpDown1.Value);
                        cmd.Parameters.AddWithValue("@mon", comboBox2.SelectedItem?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@id",  id);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("تم التعديل بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteReceipt()
        {
            if (dataGridView1.CurrentRow == null) return;
            var confirm = MessageBox.Show("هل تريد حذف هذا السند؟", "تأكيد",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    using (var cmd = new MySqlCommand("DELETE FROM receipts WHERE id=@id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("تم الحذف بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            textBox1.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            numericUpDown1.Value = 0;
        }
    }
}
