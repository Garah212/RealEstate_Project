using System;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form11 : Form
    {
        public Form11()
        {
            InitializeComponent();
            LoadCurrentSettings();
            WireEvents();
        }

        private void LoadCurrentSettings()
        {
            textBox1.Text = DBHelper.Server;
            textBox2.Text = DBHelper.Database;
            textBox3.Text = DBHelper.User;
            textBox4.Text = DBHelper.Password;
        }

        private void WireEvents()
        {
            button1.Click += (s, e) => TestConnection();  // فحص الاتصال
            button2.Click += (s, e) => SaveSettings();    // حفظ الإعدادات
        }

        private void TestConnection()
        {
            // تطبيق القيم الجديدة مؤقتاً للاختبار
            string oldServer = DBHelper.Server;
            string oldDB     = DBHelper.Database;
            string oldUser   = DBHelper.User;
            string oldPass   = DBHelper.Password;

            DBHelper.Server   = textBox1.Text.Trim();
            DBHelper.Database = textBox2.Text.Trim();
            DBHelper.User     = textBox3.Text.Trim();
            DBHelper.Password = textBox4.Text.Trim();

            if (DBHelper.TestConnection())
            {
                MessageBox.Show("✔ الاتصال بقاعدة البيانات ناجح!", "نجاح",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("✘ فشل الاتصال. تحقق من الإعدادات.", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                // استعادة القيم القديمة
                DBHelper.Server   = oldServer;
                DBHelper.Database = oldDB;
                DBHelper.User     = oldUser;
                DBHelper.Password = oldPass;
            }
        }

        private void SaveSettings()
        {
            DBHelper.Server   = textBox1.Text.Trim();
            DBHelper.Database = textBox2.Text.Trim();
            DBHelper.User     = textBox3.Text.Trim();
            DBHelper.Password = textBox4.Text.Trim();

            MessageBox.Show("تم حفظ الإعدادات بنجاح.\nستُطبق عند الاتصال القادم.", "نجاح",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
