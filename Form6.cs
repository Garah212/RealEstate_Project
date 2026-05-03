using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApplication1
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
            LoadTenants();
            LoadProperties();
            LoadPreviousContracts();
            WireEvents();
        }

        private void WireEvents()
        {
            button4.Click += (s, e) => SaveContract(); // اعتماد وتوقيع العقد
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

        private void LoadProperties()
        {
            comboBox2.Items.Clear();
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    using (var cmd = new MySqlCommand(
                        "SELECT property_number FROM properties WHERE status='available'", con))
                    using (var reader = cmd.ExecuteReader())
                        while (reader.Read())
                            comboBox2.Items.Add(reader.GetString(0));
                }
            }
            catch { }
        }

        private void LoadPreviousContracts()
        {
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"SELECT c.id AS 'رقم العقد',
                                   t.full_name AS 'المستأجر',
                                   p.property_number AS 'رقم العقار',
                                   c.rent_amount AS 'الإيجار',
                                   c.start_date AS 'البداية',
                                   c.end_date AS 'النهاية'
                                   FROM contracts c
                                   JOIN tenants t ON c.tenant_id=t.id
                                   JOIN properties p ON c.property_id=p.id
                                   ORDER BY c.id DESC LIMIT 20";
                    using (var adapter = new MySqlDataAdapter(sql, con))
                    {
                        var dt = new System.Data.DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
            }
            catch { }
        }

        private void SaveContract()
        {
            if (comboBox1.SelectedIndex < 0 || comboBox2.SelectedIndex < 0)
            {
                MessageBox.Show("الرجاء اختيار المستأجر والعقار.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dateTimePicker1.Value >= dateTimePicker2.Value)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    int tenantId = 0, propertyId = 0;
                    using (var cmd = new MySqlCommand("SELECT id FROM tenants WHERE full_name=@n", con))
                    {
                        cmd.Parameters.AddWithValue("@n", comboBox1.SelectedItem.ToString());
                        tenantId = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    using (var cmd = new MySqlCommand("SELECT id FROM properties WHERE property_number=@n", con))
                    {
                        cmd.Parameters.AddWithValue("@n", comboBox2.SelectedItem.ToString());
                        propertyId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // إنشاء العقد
                    string sql = "INSERT INTO contracts (tenant_id, property_id, rent_amount, insurance_amount, " +
                                 "start_date, end_date, deposit_paid, is_active) " +
                                 "VALUES (@tid, @pid, @rent, @ins, @sd, @ed, @dep, 1)";
                    using (var cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@tid",  tenantId);
                        cmd.Parameters.AddWithValue("@pid",  propertyId);
                        cmd.Parameters.AddWithValue("@rent", numericUpDown1.Value);
                        cmd.Parameters.AddWithValue("@ins",  textBox1.Text == "" ? 0 : decimal.Parse(textBox1.Text));
                        cmd.Parameters.AddWithValue("@sd",   dateTimePicker1.Value.Date);
                        cmd.Parameters.AddWithValue("@ed",   dateTimePicker2.Value.Date);
                        cmd.Parameters.AddWithValue("@dep",  checkBox1.Checked ? 1 : 0);
                        cmd.ExecuteNonQuery();
                    }
                    // تحديث حالة العقار إلى مؤجر
                    using (var cmd = new MySqlCommand(
                        "UPDATE properties SET status='rented' WHERE id=@id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", propertyId);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("تم إنشاء عقد الإيجار بنجاح وتوقيعه.", "نجاح",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProperties();
                LoadPreviousContracts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
