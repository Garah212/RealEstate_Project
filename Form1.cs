using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "وجهة تسجيل الدخول";
            // ربط الأزرار بالأحداث
            button1.Click += new EventHandler(button1_Click);   // دخول
            button2.Click += new EventHandler(button2_Click);   // خروج
            textBox2.PasswordChar = '*';
        }

        // زر دخول
        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("الرجاء إدخال اسم المستخدم وكلمة السر.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string sql = "SELECT id, role FROM users WHERE username=@u AND password=@p";
                    using (var cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@p", password);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // نجح تسجيل الدخول
                                Form2 main = new Form2();
                                main.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("اسم المستخدم أو كلمة السر غير صحيحة.", "خطأ",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                                textBox2.Clear();
                                textBox2.Focus();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في الاتصال بقاعدة البيانات:\n" + ex.Message, "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // زر خروج
        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
