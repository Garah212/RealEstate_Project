using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApplication1
{
    public partial class Form9 : Form
    {
        public Form9()
        {
            InitializeComponent();
            LoadAllProperties();
            WireEvents();
        }

        private void WireEvents()
        {
            radioButton1.CheckedChanged += (s, e) => { if (radioButton1.Checked) SearchProperties(); };
            radioButton2.CheckedChanged += (s, e) => { if (radioButton2.Checked) SearchTenants(); };
            textBox1.TextChanged        += (s, e) => PerformSearch();
        }

        private void LoadAllProperties()
        {
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"SELECT id, property_number AS 'رقم العقار',
                                   property_type AS 'النوع',
                                   address AS 'العنوان',
                                   price AS 'السعر',
                                   status AS 'الحالة'
                                   FROM properties ORDER BY id DESC";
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

        private void SearchProperties()
        {
            string keyword = textBox1.Text.Trim();
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"SELECT id, property_number AS 'رقم العقار',
                                   property_type AS 'النوع',
                                   address AS 'العنوان',
                                   price AS 'السعر',
                                   status AS 'الحالة'
                                   FROM properties
                                   WHERE property_number LIKE @k OR address LIKE @k OR property_type LIKE @k
                                   ORDER BY id DESC";
                    using (var cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@k", "%" + keyword + "%");
                        using (var adapter = new MySqlDataAdapter(cmd))
                        {
                            var dt = new DataTable();
                            adapter.Fill(dt);
                            dataGridView1.DataSource = dt;
                            if (dt.Columns.Contains("id"))
                                dataGridView1.Columns["id"].Visible = false;
                        }
                    }
                }
            }
            catch { }
        }

        private void SearchTenants()
        {
            string keyword = textBox1.Text.Trim();
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"SELECT id, full_name AS 'الاسم',
                                   id_number AS 'رقم الهوية',
                                   phone AS 'الهاتف'
                                   FROM tenants
                                   WHERE full_name LIKE @k OR id_number LIKE @k OR phone LIKE @k
                                   ORDER BY id DESC";
                    using (var cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@k", "%" + keyword + "%");
                        using (var adapter = new MySqlDataAdapter(cmd))
                        {
                            var dt = new DataTable();
                            adapter.Fill(dt);
                            dataGridView1.DataSource = dt;
                            if (dt.Columns.Contains("id"))
                                dataGridView1.Columns["id"].Visible = false;
                        }
                    }
                }
            }
            catch { }
        }

        private void PerformSearch()
        {
            if (radioButton1.Checked) SearchProperties();
            else if (radioButton2.Checked) SearchTenants();
            else LoadAllProperties();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
