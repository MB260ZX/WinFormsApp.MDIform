namespace WinFormsApp.MDIform
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            mnu = new ToolStripMenuItem();
            mnuFormMax = new ToolStripMenuItem();
            mnuMini = new ToolStripMenuItem();
            mnuCloseActive = new ToolStripMenuItem();
            mnuCloseAll = new ToolStripMenuItem();
            mnuExit = new ToolStripMenuItem();
            mnuFormA = new ToolStripMenuItem();
            munFormB = new ToolStripMenuItem();
            munFormC = new ToolStripMenuItem();
            จดเรยงฟอรมToolStripMenuItem = new ToolStripMenuItem();
            mnuArrangeHorizontal = new ToolStripMenuItem();
            mnuArrangeVertical = new ToolStripMenuItem();
            mnuArrangeCascade = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnu, mnuFormA, munFormB, munFormC, จดเรยงฟอรมToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnu
            // 
            mnu.DropDownItems.AddRange(new ToolStripItem[] { mnuFormMax, mnuMini, mnuCloseActive, mnuCloseAll, mnuExit });
            mnu.Name = "mnu";
            mnu.Size = new Size(55, 24);
            mnu.Text = "ฟอร์ม";
            // 
            // mnuFormMax
            // 
            mnuFormMax.Name = "mnuFormMax";
            mnuFormMax.Size = new Size(183, 26);
            mnuFormMax.Text = "ขยาย";
            mnuFormMax.Click += mnuFormMax_Click;
            // 
            // mnuMini
            // 
            mnuMini.Name = "mnuMini";
            mnuMini.Size = new Size(183, 26);
            mnuMini.Text = "ย่อ";
            mnuMini.Click += mnuMini_Click;
            // 
            // mnuCloseActive
            // 
            mnuCloseActive.Name = "mnuCloseActive";
            mnuCloseActive.Size = new Size(183, 26);
            mnuCloseActive.Text = "ปิดฟอร์ม";
            mnuCloseActive.Click += mnuCloseActive_Click;
            // 
            // mnuCloseAll
            // 
            mnuCloseAll.Name = "mnuCloseAll";
            mnuCloseAll.Size = new Size(183, 26);
            mnuCloseAll.Text = "ปิดฟอร์มทั้งหมด";
            mnuCloseAll.Click += mnuCloseAll_Click;
            // 
            // mnuExit
            // 
            mnuExit.Name = "mnuExit";
            mnuExit.Size = new Size(183, 26);
            mnuExit.Text = "ปิดโปรมแกรม";
            mnuExit.Click += mnuExit_Click;
            // 
            // mnuFormA
            // 
            mnuFormA.Name = "mnuFormA";
            mnuFormA.Size = new Size(91, 24);
            mnuFormA.Text = "เปิดฟอร์ม A";
            mnuFormA.Click += mnuFormA_Click;
            // 
            // munFormB
            // 
            munFormB.Name = "munFormB";
            munFormB.Size = new Size(90, 24);
            munFormB.Text = "เปิดฟอร์ม B";
            munFormB.Click += munFormB_Click;
            // 
            // munFormC
            // 
            munFormC.Name = "munFormC";
            munFormC.Size = new Size(90, 24);
            munFormC.Text = "เปิดฟอร์ม C";
            munFormC.Click += munFormC_Click;
            // 
            // จดเรยงฟอรมToolStripMenuItem
            // 
            จดเรยงฟอรมToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuArrangeHorizontal, mnuArrangeVertical, mnuArrangeCascade });
            จดเรยงฟอรมToolStripMenuItem.Name = "จดเรยงฟอรมToolStripMenuItem";
            จดเรยงฟอรมToolStripMenuItem.Size = new Size(96, 24);
            จดเรยงฟอรมToolStripMenuItem.Text = "จัดเรียงฟอร์ม";
            // 
            // mnuArrangeHorizontal
            // 
            mnuArrangeHorizontal.Name = "mnuArrangeHorizontal";
            mnuArrangeHorizontal.Size = new Size(224, 26);
            mnuArrangeHorizontal.Text = "จัดแบบแนวนอน";
            mnuArrangeHorizontal.Click += mnuArrangeHorizontal_Click;
            // 
            // mnuArrangeVertical
            // 
            mnuArrangeVertical.Name = "mnuArrangeVertical";
            mnuArrangeVertical.Size = new Size(224, 26);
            mnuArrangeVertical.Text = "จัดแบบแนวตั้ง";
            mnuArrangeVertical.Click += mnuArrangeVertical_Click;
            // 
            // mnuArrangeCascade
            // 
            mnuArrangeCascade.Name = "mnuArrangeCascade";
            mnuArrangeCascade.Size = new Size(224, 26);
            mnuArrangeCascade.Text = "จัดแบบซ้อนกัน";
            mnuArrangeCascade.Click += mnuArrangeCascade_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnu;
        private ToolStripMenuItem mnuFormMax;
        private ToolStripMenuItem mnuMini;
        private ToolStripMenuItem mnuExit;
        private ToolStripMenuItem mnuFormA;
        private ToolStripMenuItem munFormB;
        private ToolStripMenuItem munFormC;
        private ToolStripMenuItem mnuCloseActive;
        private ToolStripMenuItem mnuCloseAll;
        private ToolStripMenuItem จดเรยงฟอรมToolStripMenuItem;
        private ToolStripMenuItem mnuArrangeHorizontal;
        private ToolStripMenuItem mnuArrangeVertical;
        private ToolStripMenuItem mnuArrangeCascade;
    }
}
