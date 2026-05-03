using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApplication1
{
    public partial class Form10 : Form
    {
        public Form10()
        {
            InitializeComponent();
            textBox1.PasswordChar = '*';
            textBox2.PasswordChar = '*';
            textBox3.PasswordChar = '*';
            WireEvents();
        }

        private void WireEvents()
        {
            button1.Click += (s, e) => ChangePassword(); // تحديث
            button5.Click += (s, e) => this.Close();     // رجوع
        }

        private void ChangePassword()
        {
            string oldPass     = textBox1.Text.Trim();
            string newPass     = textBox2.Text.Trim();
            string confirmPass = textBox3.Text.Trim();

            if (string.IsNullOrEmpty(oldPass) || string.IsNullOrEmpty(newPass) || string.IsNullOrEmpty(confirmPass))
            {
                MessageBox.Show("الرجاء تعبئة جميع الحقول.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (newPass != confirmPass)
            {
                MessageBox.Show("كلمة المرور الجديدة وتأكيدها غير متطابقتين.", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (newPass.Length < 4)
            {
                MessageBox.Show("كلمة المرور الجديدة يجب أن تكون 4 أحرف على الأقل.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    // التحقق من كلمة المرور القديمة (نأخذ أي مستخدم يطابقها)
                    int count = 0;
                    using (var cmd = new MySqlCommand(
                        "SELECT COUNT(*) FROM users WHERE password=@op", con))
                    {
                        cmd.Parameters.AddWithValue("@op", oldPass);
                        count = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    if (count == 0)
                    {
                        MessageBox.Show("كلمة المرور القديمة غير صحيحة.", "خطأ",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    // تحديث كلمة المرور
                    using (var cmd = new MySqlCommand(
                        "UPDATE users SET password=@np WHERE password=@op", con))
                    {
                        cmd.Parameters.AddWithValue("@np", newPass);
                        cmd.Parameters.AddWithValue("@op", oldPass);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("تم تغيير كلمة المرور بنجاح.", "نجاح",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox1.Clear(); textBox2.Clear(); textBox3.Clear();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form10_Load(object sender, EventArgs e) { }
    }
}
