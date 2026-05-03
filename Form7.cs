using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApplication1
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
            LoadData();
            WireEvents();
        }

        private void WireEvents()
        {
            button1.Click += (s, e) => AddTenant();    // إضافة
            button2.Click += (s, e) => EditTenant();   // تعديل
            button3.Click += (s, e) => DeleteTenant(); // حذف
            dataGridView1.CellClick += (s, e) => FillFromGrid(e.RowIndex);
        }

        private void LoadData()
        {
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"SELECT id, full_name AS 'الاسم الكامل',
                                   id_number AS 'رقم الهوية',
                                   phone AS 'الهاتف'
                                   FROM tenants WHERE is_archived=0
                                   ORDER BY id DESC";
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
                MessageBox.Show("خطأ: " + ex.Message);
            }
        }

        private void FillFromGrid(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dataGridView1.Rows.Count) return;
            var row = dataGridView1.Rows[rowIndex];
            textBox1.Text = row.Cells["الاسم الكامل"].Value?.ToString();
            textBox3.Text = row.Cells["رقم الهوية"].Value?.ToString();
            textBox2.Text = row.Cells["الهاتف"].Value?.ToString();
        }

        private void AddTenant()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("الرجاء إدخال الاسم الكامل ورقم الهوية.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string sql = "INSERT INTO tenants (full_name, id_number, phone) VALUES (@n, @id, @ph)";
                    using (var cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@n",  textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@id", textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@ph", textBox2.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("تمت إضافة المستأجر بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearAndRefresh();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("رقم الهوية موجود مسبقاً.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message);
            }
        }

        private void EditTenant()
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string sql = "UPDATE tenants SET full_name=@n, id_number=@idn, phone=@ph WHERE id=@id";
                    using (var cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@n",   textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@idn", textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@ph",  textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@id",  id);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("تم التعديل بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearAndRefresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message);
            }
        }

        private void DeleteTenant()
        {
            if (dataGridView1.CurrentRow == null) return;
            var confirm = MessageBox.Show("هل تريد حذف هذا المستأجر؟", "تأكيد",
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
                ClearAndRefresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message);
            }
        }

        private void ClearAndRefresh()
        {
            textBox1.Clear(); textBox2.Clear(); textBox3.Clear();
            LoadData();
        }
    }
}
