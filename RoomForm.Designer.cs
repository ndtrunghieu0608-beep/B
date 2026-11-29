namespace SchoolFacilities
{
    partial class RoomForm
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
            lblCode = new Label();
            txtCode = new TextBox();
            lblName = new Label();
            txtName = new TextBox();
            lblBuilding = new Label();
            cboBuilding = new ComboBox();
            lblFloor = new Label();
            txtFloor = new TextBox();
            lblRoomType = new Label();
            cboRoomType = new ComboBox();
            lblCapacity = new Label();
            txtCapacity = new TextBox();
            lblStatus = new Label();
            cboStatus = new ComboBox();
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
            tlpFields.Controls.Add(lblCode, 0, 0);
            tlpFields.Controls.Add(txtCode, 1, 0);
            tlpFields.Controls.Add(lblName, 0, 1);
            tlpFields.Controls.Add(txtName, 1, 1);
            tlpFields.Controls.Add(lblBuilding, 0, 2);
            tlpFields.Controls.Add(cboBuilding, 1, 2);
            tlpFields.Controls.Add(lblFloor, 0, 3);
            tlpFields.Controls.Add(txtFloor, 1, 3);
            tlpFields.Controls.Add(lblRoomType, 0, 4);
            tlpFields.Controls.Add(cboRoomType, 1, 4);
            tlpFields.Controls.Add(lblCapacity, 0, 5);
            tlpFields.Controls.Add(txtCapacity, 1, 5);
            tlpFields.Controls.Add(lblStatus, 0, 6);
            tlpFields.Controls.Add(cboStatus, 1, 6);
            tlpFields.Dock = DockStyle.Fill;
            tlpFields.Location = new Point(0, 52);
            tlpFields.Name = "tlpFields";
            tlpFields.Padding = new Padding(18, 4, 18, 4);
            tlpFields.RowCount = 7;
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.Size = new Size(500, 288);
            tlpFields.TabIndex = 0;
            // 
            // lblCode
            // 
            lblCode.Anchor = AnchorStyles.Left;
            lblCode.AutoSize = true;
            lblCode.ForeColor = Color.FromArgb(55, 65, 81);
            lblCode.Location = new Point(18, 8);
            lblCode.Margin = new Padding(0, 0, 8, 0);
            lblCode.Name = "lblCode";
            lblCode.Size = new Size(142, 32);
            lblCode.TabIndex = 0;
            lblCode.Text = "Mã phòng *";
            txtCode.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCode.Location = new Point(168, 4);
            txtCode.Margin = new Padding(0);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(314, 39);
            txtCode.TabIndex = 1;
            lblName.Anchor = AnchorStyles.Left;
            lblName.AutoSize = true;
            lblName.ForeColor = Color.FromArgb(55, 65, 81);
            lblName.Location = new Point(18, 44);
            lblName.Margin = new Padding(0, 0, 8, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(136, 40);
            lblName.TabIndex = 2;
            lblName.Text = "Tên phòng *";
            txtName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtName.Location = new Point(168, 44);
            txtName.Margin = new Padding(0);
            txtName.Name = "txtName";
            txtName.Size = new Size(314, 39);
            txtName.TabIndex = 3;
            lblBuilding.Anchor = AnchorStyles.Left;
            lblBuilding.AutoSize = true;
            lblBuilding.ForeColor = Color.FromArgb(55, 65, 81);
            lblBuilding.Location = new Point(18, 88);
            lblBuilding.Margin = new Padding(0, 0, 8, 0);
            lblBuilding.Name = "lblBuilding";
            lblBuilding.Size = new Size(115, 32);
            lblBuilding.TabIndex = 4;
            lblBuilding.Text = "Tòa nhà *";
            cboBuilding.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboBuilding.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBuilding.FormattingEnabled = true;
            cboBuilding.Location = new Point(168, 85);
            cboBuilding.Margin = new Padding(0);
            cboBuilding.Name = "cboBuilding";
            cboBuilding.Size = new Size(314, 39);
            cboBuilding.TabIndex = 5;
            lblFloor.Anchor = AnchorStyles.Left;
            lblFloor.AutoSize = true;
            lblFloor.ForeColor = Color.FromArgb(55, 65, 81);
            lblFloor.Location = new Point(18, 128);
            lblFloor.Margin = new Padding(0, 0, 8, 0);
            lblFloor.Name = "lblFloor";
            lblFloor.Size = new Size(84, 32);
            lblFloor.TabIndex = 6;
            lblFloor.Text = "Tầng *";
            txtFloor.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtFloor.Location = new Point(168, 124);
            txtFloor.Margin = new Padding(0);
            txtFloor.Name = "txtFloor";
            txtFloor.Size = new Size(314, 39);
            txtFloor.TabIndex = 7;
            lblRoomType.Anchor = AnchorStyles.Left;
            lblRoomType.AutoSize = true;
            lblRoomType.ForeColor = Color.FromArgb(55, 65, 81);
            lblRoomType.Location = new Point(18, 164);
            lblRoomType.Margin = new Padding(0, 0, 8, 0);
            lblRoomType.Name = "lblRoomType";
            lblRoomType.Size = new Size(141, 40);
            lblRoomType.TabIndex = 8;
            lblRoomType.Text = "Loại phòng *";
            cboRoomType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoomType.FormattingEnabled = true;
            cboRoomType.Location = new Point(168, 165);
            cboRoomType.Margin = new Padding(0);
            cboRoomType.Name = "cboRoomType";
            cboRoomType.Size = new Size(314, 39);
            cboRoomType.TabIndex = 9;
            lblCapacity.Anchor = AnchorStyles.Left;
            lblCapacity.AutoSize = true;
            lblCapacity.ForeColor = Color.FromArgb(55, 65, 81);
            lblCapacity.Location = new Point(18, 208);
            lblCapacity.Margin = new Padding(0, 0, 8, 0);
            lblCapacity.Name = "lblCapacity";
            lblCapacity.Size = new Size(110, 32);
            lblCapacity.TabIndex = 10;
            lblCapacity.Text = "Sức chứa";
            txtCapacity.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCapacity.Location = new Point(168, 204);
            txtCapacity.Margin = new Padding(0);
            txtCapacity.Name = "txtCapacity";
            txtCapacity.Size = new Size(314, 39);
            txtCapacity.TabIndex = 11;
            lblStatus.Anchor = AnchorStyles.Left;
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.FromArgb(55, 65, 81);
            lblStatus.Location = new Point(18, 248);
            lblStatus.Margin = new Padding(0, 0, 8, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(141, 32);
            lblStatus.TabIndex = 12;
            lblStatus.Text = "Tình trạng *";
            cboStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.FormattingEnabled = true;
            cboStatus.Location = new Point(168, 245);
            cboStatus.Margin = new Padding(0);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(314, 39);
            cboStatus.TabIndex = 13;
            pnlButtons.Controls.Add(btnOk);
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(0, 340);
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
            lblHeading.Text = "Phòng";
            lblHeading.TextAlign = ContentAlignment.MiddleLeft;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(500, 404);
            Controls.Add(tlpFields);
            Controls.Add(pnlButtons);
            Controls.Add(lblHeading);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RoomForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Phòng";
            tlpFields.ResumeLayout(false);
            tlpFields.PerformLayout();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpFields;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblBuilding;
        private System.Windows.Forms.ComboBox cboBuilding;
        private System.Windows.Forms.Label lblFloor;
        private System.Windows.Forms.TextBox txtFloor;
        private System.Windows.Forms.Label lblRoomType;
        private System.Windows.Forms.ComboBox cboRoomType;
        private System.Windows.Forms.Label lblCapacity;
        private System.Windows.Forms.TextBox txtCapacity;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblHeading;
    }
}
