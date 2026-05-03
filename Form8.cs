using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApplication1
{
    public partial class Form8 : Form
    {
        public Form8()
        {
            InitializeComponent();
            LoadData();
            WireEvents();
        }

        private void WireEvents()
        {
            button1.Click += (s, e) => ArchiveTenant();   // إضافة للأرشيف
            button2.Click += (s, e) => RestoreTenant();   // تعديل / استعادة
            button3.Click += (s, e) => DeleteTenant();    // حذف
            button5.Click += (s, e) => this.Close();      // رجوع
            dataGridView1.CellClick += (s, e) => FillFromGrid(e.RowIndex);
        }

        private void LoadData()
        {
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"SELECT id, full_name AS 'الاسم', id_number AS 'رقم الهوية', phone AS 'الهاتف'
                                   FROM tenants WHERE is_archived=1 ORDER BY id DESC";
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
            catch (Exception ex) { MessageBox.Show("خطأ: " + ex.Message); }
        }

        private void FillFromGrid(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dataGridView1.Rows.Count) return;
            var row = dataGridView1.Rows[rowIndex];
            textBox1.Text = row.Cells["الاسم"].Value?.ToString();
            textBox3.Text = row.Cells["رقم الهوية"].Value?.ToString();
            textBox2.Text = row.Cells["الهاتف"].Value?.ToString();
        }

        // نقل مستأجر نشط إلى الأرشيف باستخدام رقم الهوية
        private void ArchiveTenant()
        {
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("أدخل رقم هوية المستأجر المراد أرشفته.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    using (var cmd = new MySqlCommand(
                        "UPDATE tenants SET is_archived=1 WHERE id_number=@idn", con))
                    {
                        cmd.Parameters.AddWithValue("@idn", textBox3.Text.Trim());
                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0)
                            MessageBox.Show("لم يتم إيجاد المستأجر.", "تنبيه",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        else
                            MessageBox.Show("تمت أرشفة المستأجر بنجاح.", "نجاح",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                textBox1.Clear(); textBox2.Clear(); textBox3.Clear();
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("خطأ: " + ex.Message); }
        }

        // استعادة مستأجر من الأرشيف
        private void RestoreTenant()
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);
            var confirm = MessageBox.Show("هل تريد استعادة هذا المستأجر من الأرشيف؟", "تأكيد",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    using (var cmd = new MySqlCommand(
                        "UPDATE tenants SET is_archived=0 WHERE id=@id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("تمت الاستعادة بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("خطأ: " + ex.Message); }
        }

        private void DeleteTenant()
        {
            if (dataGridView1.CurrentRow == null) return;
            var confirm = MessageBox.Show("هل تريد حذف هذا المستأجر نهائياً؟", "تأكيد",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    using (var cmd = new MySqlCommand("DELETE FROM tenants WHERE id=@id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("تم الحذف بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("خطأ: " + ex.Message); }
        }

        private void Form8_Load(object sender, EventArgs e) { }
    }
}
