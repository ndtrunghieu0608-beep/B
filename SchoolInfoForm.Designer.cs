namespace SchoolFacilities
{
    partial class SchoolInfoForm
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
            this.tlpFields = new System.Windows.Forms.TableLayoutPanel();
            this.lblSchoolName = new System.Windows.Forms.Label();
            this.txtSchoolName = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblSchoolYear = new System.Windows.Forms.Label();
            this.txtSchoolYear = new System.Windows.Forms.TextBox();
            this.lblPrincipal = new System.Windows.Forms.Label();
            this.txtPrincipal = new System.Windows.Forms.TextBox();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblHeading = new System.Windows.Forms.Label();
            this.tlpFields.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();

            this.tlpFields.ColumnCount = 2;
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFields.RowCount = 4;
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFields.Padding = new System.Windows.Forms.Padding(18, 4, 18, 4);
            this.tlpFields.Size = new System.Drawing.Size(500, 8);
            this.tlpFields.Name = "tlpFields";
            this.tlpFields.Controls.Add(this.lblSchoolName, 0, 0);
            this.tlpFields.Controls.Add(this.txtSchoolName, 1, 0);
            this.tlpFields.Controls.Add(this.lblAddress, 0, 1);
            this.tlpFields.Controls.Add(this.txtAddress, 1, 1);
            this.tlpFields.Controls.Add(this.lblSchoolYear, 0, 2);
            this.tlpFields.Controls.Add(this.txtSchoolYear, 1, 2);
            this.tlpFields.Controls.Add(this.lblPrincipal, 0, 3);
            this.tlpFields.Controls.Add(this.txtPrincipal, 1, 3);
            this.lblSchoolName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSchoolName.AutoSize = true;
            this.lblSchoolName.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblSchoolName.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblSchoolName.Text = "Tên trường *";
            this.lblSchoolName.Name = "lblSchoolName";
            this.txtSchoolName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSchoolName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.txtSchoolName.Size = new System.Drawing.Size(300, 29);
            this.txtSchoolName.Name = "txtSchoolName";
            this.lblAddress.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAddress.AutoSize = true;
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblAddress.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblAddress.Text = "Địa chỉ";
            this.lblAddress.Name = "lblAddress";
            this.txtAddress.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAddress.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.txtAddress.Size = new System.Drawing.Size(300, 29);
            this.txtAddress.Name = "txtAddress";
            this.lblSchoolYear.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSchoolYear.AutoSize = true;
            this.lblSchoolYear.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblSchoolYear.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblSchoolYear.Text = "Năm học";
            this.lblSchoolYear.Name = "lblSchoolYear";
            this.txtSchoolYear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSchoolYear.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.txtSchoolYear.Size = new System.Drawing.Size(300, 29);
            this.txtSchoolYear.Name = "txtSchoolYear";
            this.lblPrincipal.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPrincipal.AutoSize = true;
            this.lblPrincipal.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblPrincipal.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblPrincipal.Text = "Hiệu trưởng";
            this.lblPrincipal.Name = "lblPrincipal";
            this.txtPrincipal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPrincipal.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.txtPrincipal.Size = new System.Drawing.Size(300, 29);
            this.txtPrincipal.Name = "txtPrincipal";
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Size = new System.Drawing.Size(500, 64);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Controls.Add(this.btnOk);
            this.pnlButtons.Controls.Add(this.btnCancel);
            this.btnOk.BackColor = System.Drawing.Color.FromArgb(24, 160, 245);
            this.btnOk.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOk.FlatAppearance.BorderSize = 0;
            this.btnOk.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(65, 177, 246);
            this.btnOk.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOk.ForeColor = System.Drawing.Color.White;
            this.btnOk.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnOk.Size = new System.Drawing.Size(104, 38);
            this.btnOk.Text = "Lưu";
            this.btnOk.UseVisualStyleBackColor = false;
            this.btnOk.Location = new System.Drawing.Point(274, 12);
            this.btnOk.Name = "btnOk";
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(127, 141, 159);
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnCancel.Size = new System.Drawing.Size(96, 38);
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(386, 12);
            this.btnCancel.Name = "btnCancel";
            this.lblHeading.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblHeading.Padding = new System.Windows.Forms.Padding(18, 10, 0, 0);
            this.lblHeading.Size = new System.Drawing.Size(500, 52);
            this.lblHeading.Text = "Thông tin trường";
            this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeading.Name = "lblHeading";
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(500, 284);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SchoolInfoForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thông tin trường";
            this.Controls.Add(this.tlpFields);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.lblHeading);
            this.pnlButtons.ResumeLayout(false);
            this.tlpFields.ResumeLayout(false);
            this.tlpFields.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpFields;
        private System.Windows.Forms.Label lblSchoolName;
        private System.Windows.Forms.TextBox txtSchoolName;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblSchoolYear;
        private System.Windows.Forms.TextBox txtSchoolYear;
        private System.Windows.Forms.Label lblPrincipal;
        private System.Windows.Forms.TextBox txtPrincipal;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblHeading;
    }
}
