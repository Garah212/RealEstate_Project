using System;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            WireMenuEvents();
        }

        private void WireMenuEvents()
        {
            // ملف
            تغييركلمةالمرورToolStripMenuItem.Click  += (s,e) => new Form10().ShowDialog();
            تسجيلالدخولToolStripMenuItem.Click       += (s,e) => { new Form1().Show(); this.Close(); };
            خروجExitToolStripMenuItem.Click          += (s,e) => Application.Exit();

            // إدارة العقارات
            اضافةعقارجديدToolStripMenuItem.Click     += (s,e) => new Form3().ShowDialog();
            عرضجميعالعقاراتToolStripMenuItem.Click   += (s,e) => new Form9().ShowDialog();

            // المستأجرون
            بياناتالمستأجرينToolStripMenuItem.Click  += (s,e) => new Form7().ShowDialog();
            الأرشيفToolStripMenuItem.Click            += (s,e) => new Form8().ShowDialog();

            // العقود
            انشاءعقدجديدToolStripMenuItem.Click      += (s,e) => new Form6().ShowDialog();

            // المالية
            سنداتالقبضToolStripMenuItem.Click        += (s,e) => new Form4().ShowDialog();
            واجهةالسنداتToolStripMenuItem.Click      += (s,e) => new Form5().ShowDialog();

            // الإعدادات والأمان
            تغييركلمةالمرورToolStripMenuItem1.Click  += (s,e) => new Form10().ShowDialog();
            اعداداتالسيرفرToolStripMenuItem.Click     += (s,e) => new Form11().ShowDialog();
            ادارةالمستخدمينToolStripMenuItem.Click   += (s,e) => new Form12().ShowDialog();
        }

        private void الأرشيفToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Form8().ShowDialog();
        }

        private void تسجيلالدخولToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Form1().Show();
            this.Close();
        }

        private void تغييركلمةالمرورToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Form10().ShowDialog();
        }
    }
}
