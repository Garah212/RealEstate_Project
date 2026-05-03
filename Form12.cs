using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApplication1
{
    public partial class Form12 : Form
    {
        public Form12()
        {
            InitializeComponent();
            LoadUsers();
            WireEvents();
        }

        private void WireEvents()
        {
            button1.Click += (s, e) => AddUser();    // إضافة مستخدم
            button2.Click += (s, e) => DeleteUser(); // حذف مستخدم
        }

        private void LoadUsers()
        {
            string filter = "";
            if (checkBox1.Checked && !checkBox2.Checked)      filter = "WHERE role='admin'";
            else if (!checkBox1.Checked && checkBox2.Checked) filter = "WHERE role='employee'";

            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string sql = string.Format(
                        "SELECT id, username AS 'اسم المستخدم', role AS 'الصلاحية', created_at AS 'تاريخ الإنشاء' " +
                        "FROM users {0} ORDER BY id DESC", filter);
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

        private void AddUser()
        {
            // نفتح dialog بسيط لإضافة مستخدم جديد
            string username = Microsoft.VisualBasic.Interaction.InputBox(
                "أدخل اسم المستخدم الجديد:", "إضافة مستخدم", "");
            if (string.IsNullOrWhiteSpace(username)) return;

            string password = Microsoft.VisualBasic.Interaction.InputBox(
                "أدخل كلمة المرور:", "إضافة مستخدم", "");
            if (string.IsNullOrWhiteSpace(password)) return;

            string role = checkBox1.Checked ? "admin" : "employee";

            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string sql = "INSERT INTO users (username, password, role) VALUES (@u, @p, @r)";
                    using (var cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@u", username.Trim());
                        cmd.Parameters.AddWithValue("@p", password.Trim());
                        cmd.Parameters.AddWithValue("@r", role);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("تمت إضافة المستخدم بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("اسم المستخدم موجود مسبقاً.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message);
            }
        }

        private void DeleteUser()
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("الرجاء اختيار مستخدم من القائمة.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var confirm = MessageBox.Show("هل تريد حذف هذا المستخدم؟", "تأكيد",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    using (var cmd = new MySqlCommand("DELETE FROM users WHERE id=@id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("تم حذف المستخدم بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message);
            }
        }
    }
}
