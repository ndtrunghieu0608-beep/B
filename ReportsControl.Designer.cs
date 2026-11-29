namespace SchoolFacilities
{
    partial class ReportsControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.cardMain = new SchoolFacilities.CardPanel();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.flowToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.cboReport = new System.Windows.Forms.ComboBox();
            this.btnView = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.hdr = new SchoolFacilities.SectionHeader();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.cardMain.SuspendLayout();
            this.flowToolbar.SuspendLayout();
            this.SuspendLayout();
            this.cardMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardMain.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cardMain.Size = new System.Drawing.Size(800, 500);
            this.cardMain.Name = "cardMain";
            this.cardMain.Controls.Add(this.dgv);
            this.cardMain.Controls.Add(this.flowToolbar);
            this.cardMain.Controls.Add(this.hdr);
            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.Size = new System.Drawing.Size(600, 300);
            this.dgv.Name = "dgv";
            this.flowToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowToolbar.Padding = new System.Windows.Forms.Padding(0, 12, 0, 6);
            this.flowToolbar.Size = new System.Drawing.Size(600, 62);
            this.flowToolbar.WrapContents = false;
            this.flowToolbar.Name = "flowToolbar";
            this.flowToolbar.Controls.Add(this.cboReport);
            this.flowToolbar.Controls.Add(this.btnView);
            this.flowToolbar.Controls.Add(this.btnExport);
            this.cboReport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboReport.FormattingEnabled = true;
            this.cboReport.Margin = new System.Windows.Forms.Padding(0, 5, 16, 0);
            this.cboReport.Size = new System.Drawing.Size(320, 29);
            this.cboReport.Name = "cboReport";
            this.cboReport.SelectedIndexChanged += new System.EventHandler(this.cboReport_SelectedIndexChanged);
            this.btnView.BackColor = System.Drawing.Color.FromArgb(24, 160, 245);
            this.btnView.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnView.FlatAppearance.BorderSize = 0;
            this.btnView.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(65, 177, 246);
            this.btnView.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnView.ForeColor = System.Drawing.Color.White;
            this.btnView.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnView.Size = new System.Drawing.Size(132, 36);
            this.btnView.Text = "Xem báo cáo";
            this.btnView.UseVisualStyleBackColor = false;
            this.btnView.Name = "btnView";
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(59, 197, 151);
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnExport.Size = new System.Drawing.Size(168, 36);
            this.btnExport.Text = "Xuất CSV (Excel)";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Name = "btnExport";
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            this.hdr.Dock = System.Windows.Forms.DockStyle.Top;
            this.hdr.LineY = 42;
            this.hdr.Size = new System.Drawing.Size(200, 43);
            this.hdr.Title = "Báo cáo thống kê";
            this.hdr.Name = "hdr";
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BackColor = System.Drawing.Color.FromArgb(233, 238, 243);
            this.Name = "ReportsControl";
            this.Padding = new System.Windows.Forms.Padding(16, 12, 16, 14);
            this.Size = new System.Drawing.Size(832, 526);
            this.Controls.Add(this.cardMain);
            this.flowToolbar.ResumeLayout(false);
            this.cardMain.ResumeLayout(false);
            this.flowToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private SchoolFacilities.CardPanel cardMain;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.FlowLayoutPanel flowToolbar;
        private System.Windows.Forms.ComboBox cboReport;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnExport;
        private SchoolFacilities.SectionHeader hdr;
    }
}
