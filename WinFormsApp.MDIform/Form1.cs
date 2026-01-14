namespace WinFormsApp.MDIform
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private bool CheckAndActivateForm(Type formType)
        {
            foreach (Form f in this.MdiChildren) // วนลูปดูฟอร์มลูกทั้งหมด
            {
                if (f.GetType() == formType) // ถ้าเจอว่าฟอร์มประเภทนี้เปิดอยู่แล้ว
                {
                    f.Activate(); // ให้ Active ขึ้นมาแสดงผล
                    return true;  // บอกว่า "เจอแล้ว"
                }
            }
            return false; // บอกว่า "ยังไม่เปิด"
        }
        private void mnuFormA_Click(object sender, EventArgs e)
        {


            if (!CheckAndActivateForm(typeof(mnuA)))
            {
                mnuA f = new mnuA();
                f.MdiParent = this;
                f.Show();
            }
        }

        private void munFormB_Click(object sender, EventArgs e)
        {
            if (!CheckAndActivateForm(typeof(mnuB)))
            {
                mnuB f = new mnuB();
                f.MdiParent = this;
                f.Show();
            }
        }

        private void munFormC_Click(object sender, EventArgs e)
        {
            if (!CheckAndActivateForm(typeof(mnuC)))
            {
                mnuC f = new mnuC();
                f.MdiParent = this;
                f.Show();
            }
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void mnuFormMax_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void mnuMini_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void mnuCloseActive_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild != null)
            {
                this.ActiveMdiChild.Close();
            }
        }

        private void mnuCloseAll_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in this.MdiChildren)
            {
                childForm.Close();
            }
        }

        private void mnuArrangeHorizontal_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void mnuArrangeVertical_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void mnuArrangeCascade_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }
    }
}
