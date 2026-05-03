using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApplication1
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            WireEvents();
        }

        private void WireEvents()
        {
            button1.Click += (s, e) => AddProperty();    // إضافة
            button2.Click += (s, e) => EditProperty();   // تعديل
            button3.Click += (s, e) => DeleteProperty(); // حذف
            button4.Click += (s, e) => ClearFields();    // تفريغ
        }

        private void AddProperty()
        {
            if (!ValidateFields()) return;
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string sql = "INSERT INTO properties (property_number, property_type, address, price) " +
                                 "VALUES (@num, @type, @addr, @price)";
                    using (var cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@num",   textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@type",  textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@addr",  textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@price", numericUpDown1.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("تمت إضافة العقار بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("رقم العقار موجود مسبقاً.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EditProperty()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("أدخل رقم العقار المراد تعديله.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateFields()) return;
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string sql = "UPDATE properties SET property_type=@type, address=@addr, price=@price " +
                                 "WHERE property_number=@num";
                    using (var cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@type",  textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@addr",  textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@price", numericUpDown1.Value);
                        cmd.Parameters.AddWithValue("@num",   textBox1.Text.Trim());
                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0)
                            MessageBox.Show("لم يتم إيجاد العقار.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        else
                            MessageBox.Show("تم تعديل العقار بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteProperty()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("أدخل رقم العقار المراد حذفه.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var confirm = MessageBox.Show("هل أنت متأكد من حذف هذا العقار؟", "تأكيد",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string sql = "DELETE FROM properties WHERE property_number=@num";
                    using (var cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@num", textBox1.Text.Trim());
                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0)
                            MessageBox.Show("لم يتم إيجاد العقار.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        else
                            MessageBox.Show("تم حذف العقار بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("الرجاء تعبئة جميع الحقول.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ClearFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            numericUpDown1.Value = 0;
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e) { }
    }
}
