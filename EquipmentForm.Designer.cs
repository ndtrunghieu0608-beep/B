namespace SchoolFacilities
{
    partial class EquipmentForm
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
            lblAssetCode = new Label();
            txtAssetCode = new TextBox();
            lblName = new Label();
            txtName = new TextBox();
            lblType = new Label();
            cboType = new ComboBox();
            lblRoom = new Label();
            cboRoom = new ComboBox();
            lblPurchase = new Label();
            dtpPurchase = new DateTimePicker();
            lblPrice = new Label();
            txtPrice = new TextBox();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            lblNote = new Label();
            txtNote = new TextBox();
            pnlButtons = new Panel();
            btnOk = new Button();
            btnCancel = new Button();
            lblHeading = new Label();
            tlpFields.SuspendLayout();
            pnlButtons.SuspendLayout();
            SuspendLayout();

            tlpFields.ColumnCount = 2;
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFields.Controls.Add(lblAssetCode, 0, 0);
            tlpFields.Controls.Add(txtAssetCode, 1, 0);
            tlpFields.Controls.Add(lblName, 0, 1);
            tlpFields.Controls.Add(txtName, 1, 1);
            tlpFields.Controls.Add(lblType, 0, 2);
            tlpFields.Controls.Add(cboType, 1, 2);
            tlpFields.Controls.Add(lblRoom, 0, 3);
            tlpFields.Controls.Add(cboRoom, 1, 3);
            tlpFields.Controls.Add(lblPurchase, 0, 4);
            tlpFields.Controls.Add(dtpPurchase, 1, 4);
            tlpFields.Controls.Add(lblPrice, 0, 5);
            tlpFields.Controls.Add(txtPrice, 1, 5);
            tlpFields.Controls.Add(lblStatus, 0, 6);
            tlpFields.Controls.Add(cboStatus, 1, 6);
            tlpFields.Controls.Add(lblNote, 0, 7);
            tlpFields.Controls.Add(txtNote, 1, 7);
            tlpFields.Dock = DockStyle.Fill;
            tlpFields.Location = new Point(0, 52);
            tlpFields.Name = "tlpFields";
            tlpFields.Padding = new Padding(18, 4, 18, 4);
            tlpFields.RowCount = 8;
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            tlpFields.Size = new Size(500, 378);
            tlpFields.TabIndex = 0;

            lblAssetCode.Anchor = AnchorStyles.Left;
            lblAssetCode.AutoSize = true;
            lblAssetCode.ForeColor = Color.FromArgb(55, 65, 81);
            lblAssetCode.Location = new Point(18, 8);
            lblAssetCode.Margin = new Padding(0, 0, 8, 0);
            lblAssetCode.Name = "lblAssetCode";
            lblAssetCode.Size = new Size(141, 32);
            lblAssetCode.TabIndex = 0;
            lblAssetCode.Text = "Mã tài sản *";

            txtAssetCode.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtAssetCode.Location = new Point(168, 4);
            txtAssetCode.Margin = new Padding(0);
            txtAssetCode.Name = "txtAssetCode";
            txtAssetCode.Size = new Size(314, 39);
            txtAssetCode.TabIndex = 1;

            lblName.Anchor = AnchorStyles.Left;
            lblName.AutoSize = true;
            lblName.ForeColor = Color.FromArgb(55, 65, 81);
            lblName.Location = new Point(18, 44);
            lblName.Margin = new Padding(0, 0, 8, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(142, 40);
            lblName.TabIndex = 2;
            lblName.Text = "Tên thiết bị *";

            txtName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtName.Location = new Point(168, 44);
            txtName.Margin = new Padding(0);
            txtName.Name = "txtName";
            txtName.Size = new Size(314, 39);
            txtName.TabIndex = 3;

            lblType.Anchor = AnchorStyles.Left;
            lblType.AutoSize = true;
            lblType.ForeColor = Color.FromArgb(55, 65, 81);
            lblType.Location = new Point(18, 84);
            lblType.Margin = new Padding(0, 0, 8, 0);
            lblType.Name = "lblType";
            lblType.Size = new Size(140, 40);
            lblType.TabIndex = 4;
            lblType.Text = "Loại thiết bị *";

            cboType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboType.FormattingEnabled = true;
            cboType.Location = new Point(168, 85);
            cboType.Margin = new Padding(0);
            cboType.Name = "cboType";
            cboType.Size = new Size(314, 39);
            cboType.TabIndex = 5;

            lblRoom.Anchor = AnchorStyles.Left;
            lblRoom.AutoSize = true;
            lblRoom.ForeColor = Color.FromArgb(55, 65, 81);
            lblRoom.Location = new Point(18, 124);
            lblRoom.Margin = new Padding(0, 0, 8, 0);
            lblRoom.Name = "lblRoom";
            lblRoom.Size = new Size(109, 40);
            lblRoom.TabIndex = 6;
            lblRoom.Text = "Phòng đang đặt";

            cboRoom.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoom.FormattingEnabled = true;
            cboRoom.Location = new Point(168, 125);
            cboRoom.Margin = new Padding(0);
            cboRoom.Name = "cboRoom";
            cboRoom.Size = new Size(314, 39);
            cboRoom.TabIndex = 7;

            lblPurchase.Anchor = AnchorStyles.Left;
            lblPurchase.AutoSize = true;
            lblPurchase.ForeColor = Color.FromArgb(55, 65, 81);
            lblPurchase.Location = new Point(18, 168);
            lblPurchase.Margin = new Padding(0, 0, 8, 0);
            lblPurchase.Name = "lblPurchase";
            lblPurchase.Size = new Size(124, 32);
            lblPurchase.TabIndex = 8;
            lblPurchase.Text = "Ngày mua";

            dtpPurchase.Anchor = AnchorStyles.Left;
            dtpPurchase.Format = DateTimePickerFormat.Short;
            dtpPurchase.Location = new Point(168, 164);
            dtpPurchase.Margin = new Padding(0);
            dtpPurchase.Name = "dtpPurchase";
            dtpPurchase.ShowCheckBox = true;
            dtpPurchase.Size = new Size(170, 39);
            dtpPurchase.TabIndex = 9;

            lblPrice.Anchor = AnchorStyles.Left;
            lblPrice.AutoSize = true;
            lblPrice.ForeColor = Color.FromArgb(55, 65, 81);
            lblPrice.Location = new Point(18, 208);
            lblPrice.Margin = new Padding(0, 0, 8, 0);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(112, 32);
            lblPrice.TabIndex = 10;
            lblPrice.Text = "Giá trị (đ)";

            txtPrice.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPrice.Location = new Point(168, 204);
            txtPrice.Margin = new Padding(0);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(314, 39);
            txtPrice.TabIndex = 11;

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

            lblNote.AutoSize = true;
            lblNote.ForeColor = Color.FromArgb(55, 65, 81);
            lblNote.Location = new Point(18, 294);
            lblNote.Margin = new Padding(0, 10, 8, 0);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(96, 32);
            lblNote.TabIndex = 14;
            lblNote.Text = "Ghi chú";

            txtNote.Dock = DockStyle.Fill;
            txtNote.Location = new Point(168, 288);
            txtNote.Margin = new Padding(0, 4, 0, 4);
            txtNote.Multiline = true;
            txtNote.Name = "txtNote";
            txtNote.ScrollBars = ScrollBars.Vertical;
            txtNote.Size = new Size(314, 82);
            txtNote.TabIndex = 15;

            pnlButtons.Controls.Add(btnOk);
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(0, 430);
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
            lblHeading.Text = "Thiết bị";
            lblHeading.TextAlign = ContentAlignment.MiddleLeft;

            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(500, 494);
            Controls.Add(tlpFields);
            Controls.Add(pnlButtons);
            Controls.Add(lblHeading);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EquipmentForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thiết bị";
            tlpFields.ResumeLayout(false);
            tlpFields.PerformLayout();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpFields;
        private System.Windows.Forms.Label lblAssetCode;
        private System.Windows.Forms.TextBox txtAssetCode;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cboType;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.ComboBox cboRoom;
        private System.Windows.Forms.Label lblPurchase;
        private System.Windows.Forms.DateTimePicker dtpPurchase;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblHeading;
    }
}
