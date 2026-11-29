namespace SchoolFacilities
{
    partial class UserForm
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
            tlpFields = new TableLayoutPanel();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblRole = new Label();
            cboRole = new ComboBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblActive = new Label();
            chkActive = new CheckBox();
            pnlButtons = new Panel();
            btnOk = new Button();
            btnCancel = new Button();
            lblHeading = new Label();
            tlpFields.SuspendLayout();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            // 
            // tlpFields
            // 
            tlpFields.ColumnCount = 2;
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFields.Controls.Add(lblUsername, 0, 0);
            tlpFields.Controls.Add(txtUsername, 1, 0);
            tlpFields.Controls.Add(lblFullName, 0, 1);
            tlpFields.Controls.Add(txtFullName, 1, 1);
            tlpFields.Controls.Add(lblRole, 0, 2);
            tlpFields.Controls.Add(cboRole, 1, 2);
            tlpFields.Controls.Add(lblPassword, 0, 3);
            tlpFields.Controls.Add(txtPassword, 1, 3);
            tlpFields.Controls.Add(lblActive, 0, 4);
            tlpFields.Controls.Add(chkActive, 1, 4);
            tlpFields.Dock = DockStyle.Fill;
            tlpFields.Location = new Point(0, 52);
            tlpFields.Name = "tlpFields";
            tlpFields.Padding = new Padding(18, 4, 18, 4);
            tlpFields.RowCount = 5;
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.Size = new Size(500, 208);
            tlpFields.TabIndex = 0;
            // 
            // lblUsername
            // 
            lblUsername.Anchor = AnchorStyles.Left;
            lblUsername.AutoSize = true;
            lblUsername.ForeColor = Color.FromArgb(55, 65, 81);
            lblUsername.Location = new Point(18, 4);
            lblUsername.Margin = new Padding(0, 0, 8, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(120, 40);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Tên đăng nhập *";
            txtUsername.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtUsername.Location = new Point(168, 4);
            txtUsername.Margin = new Padding(0);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(314, 39);
            txtUsername.TabIndex = 1;
            lblFullName.Anchor = AnchorStyles.Left;
            lblFullName.AutoSize = true;
            lblFullName.ForeColor = Color.FromArgb(55, 65, 81);
            lblFullName.Location = new Point(18, 48);
            lblFullName.Margin = new Padding(0, 0, 8, 0);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(104, 32);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "Họ tên *";
            txtFullName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtFullName.Location = new Point(168, 44);
            txtFullName.Margin = new Padding(0);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(314, 39);
            txtFullName.TabIndex = 3;
            lblRole.Anchor = AnchorStyles.Left;
            lblRole.AutoSize = true;
            lblRole.ForeColor = Color.FromArgb(55, 65, 81);
            lblRole.Location = new Point(18, 88);
            lblRole.Margin = new Padding(0, 0, 8, 0);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(99, 32);
            lblRole.TabIndex = 4;
            lblRole.Text = "Vai trò *";
            cboRole.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.FormattingEnabled = true;
            cboRole.Location = new Point(168, 85);
            cboRole.Margin = new Padding(0);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(314, 39);
            cboRole.TabIndex = 5;
            lblPassword.Anchor = AnchorStyles.Left;
            lblPassword.AutoSize = true;
            lblPassword.ForeColor = Color.FromArgb(55, 65, 81);
            lblPassword.Location = new Point(18, 128);
            lblPassword.Margin = new Padding(0, 0, 8, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(115, 32);
            lblPassword.TabIndex = 6;
            lblPassword.Text = "Mật khẩu";
            txtPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.Location = new Point(168, 124);
            txtPassword.Margin = new Padding(0);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(314, 39);
            txtPassword.TabIndex = 7;
            txtPassword.UseSystemPasswordChar = true;
            lblActive.Anchor = AnchorStyles.Left;
            lblActive.AutoSize = true;
            lblActive.ForeColor = Color.FromArgb(55, 65, 81);
            lblActive.Location = new Point(18, 164);
            lblActive.Margin = new Padding(0, 0, 8, 0);
            lblActive.Name = "lblActive";
            lblActive.Size = new Size(133, 40);
            lblActive.TabIndex = 8;
            lblActive.Text = "Đang hoạt động";
            chkActive.Anchor = AnchorStyles.Left;
            chkActive.AutoSize = true;
            chkActive.Checked = true;
            chkActive.CheckState = CheckState.Checked;
            chkActive.Location = new Point(168, 166);
            chkActive.Margin = new Padding(0);
            chkActive.Name = "chkActive";
            chkActive.Size = new Size(69, 36);
            chkActive.TabIndex = 9;
            chkActive.Text = "Có";
            pnlButtons.Controls.Add(btnOk);
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(0, 260);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(500, 64);
            pnlButtons.TabIndex = 1;
            btnOk.BackColor = Color.FromArgb(24, 160, 245);
            btnOk.Cursor = Cursors.Hand;
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.FlatAppearance.MouseOverBackColor = Color.FromArgb(65, 177, 246);
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnOk.ForeColor = Color.White;
            btnOk.Location = new Point(274, 12);
            btnOk.Margin = new Padding(0);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(104, 38);
            btnOk.TabIndex = 0;
            btnOk.Text = "Lưu";
            btnOk.UseVisualStyleBackColor = false;
            btnOk.Click += btnOk_Click;
            btnCancel.BackColor = Color.FromArgb(100, 116, 139);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(127, 141, 159);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(386, 12);
            btnCancel.Margin = new Padding(0);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(96, 38);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = false;
            lblHeading.Dock = DockStyle.Top;
            lblHeading.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeading.ForeColor = Color.FromArgb(71, 85, 105);
            lblHeading.Location = new Point(0, 0);
            lblHeading.Name = "lblHeading";
            lblHeading.Padding = new Padding(18, 10, 0, 0);
            lblHeading.Size = new Size(500, 52);
            lblHeading.TabIndex = 2;
            lblHeading.Text = "Người dùng";
            lblHeading.TextAlign = ContentAlignment.MiddleLeft;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(500, 324);
            Controls.Add(tlpFields);
            Controls.Add(pnlButtons);
            Controls.Add(lblHeading);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "UserForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Người dùng";
            tlpFields.ResumeLayout(false);
            tlpFields.PerformLayout();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpFields;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cboRole;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblActive;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblHeading;
    }
}
