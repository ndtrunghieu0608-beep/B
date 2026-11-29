namespace SchoolFacilities
{
    partial class CrudControl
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
            this.txtSearch = new SchoolFacilities.PillTextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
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
            this.dgv.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellDoubleClick);

            this.flowToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowToolbar.Padding = new System.Windows.Forms.Padding(0, 12, 0, 6);
            this.flowToolbar.Size = new System.Drawing.Size(600, 62);
            this.flowToolbar.WrapContents = false;
            this.flowToolbar.Name = "flowToolbar";
            this.flowToolbar.Controls.Add(this.txtSearch);
            this.flowToolbar.Controls.Add(this.btnAdd);
            this.flowToolbar.Controls.Add(this.btnEdit);
            this.flowToolbar.Controls.Add(this.btnDelete);
            this.flowToolbar.Controls.Add(this.btnRefresh);

            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.txtSearch.PlaceholderText = "Tìm kiếm...";
            this.txtSearch.RightIcon = SchoolFacilities.IconKind.Search;
            this.txtSearch.Size = new System.Drawing.Size(280, 38);
            this.txtSearch.Name = "txtSearch";

            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(24, 160, 245);
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(65, 177, 246);
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnAdd.Size = new System.Drawing.Size(104, 36);
            this.btnAdd.Text = "Thêm mới";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(20, 160, 150);
            this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(62, 177, 168);
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnEdit.Size = new System.Drawing.Size(80, 36);
            this.btnEdit.Text = "Sửa";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(226, 89, 102);
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnDelete.Size = new System.Drawing.Size(80, 36);
            this.btnDelete.Text = "Xóa";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(127, 141, 159);
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnRefresh.Size = new System.Drawing.Size(104, 36);
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.hdr.Dock = System.Windows.Forms.DockStyle.Top;
            this.hdr.LineY = 42;
            this.hdr.Size = new System.Drawing.Size(200, 43);
            this.hdr.Title = "";
            this.hdr.Name = "hdr";

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BackColor = System.Drawing.Color.FromArgb(233, 238, 243);
            this.Name = "CrudControl";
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
        protected System.Windows.Forms.FlowLayoutPanel flowToolbar;
        private SchoolFacilities.PillTextBox txtSearch;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;
        private SchoolFacilities.SectionHeader hdr;
    }
}
