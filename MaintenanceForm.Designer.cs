
namespace SchoolFacilities
{
    partial class MaintenanceForm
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
            lblEquipment = new Label();
            cboEquipment = new ComboBox();
            lblReport = new Label();
            dtpReport = new DateTimePicker();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            lblCompleted = new Label();
            dtpCompleted = new DateTimePicker();
            lblCost = new Label();
            txtCost = new TextBox();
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
            tlpFields.Controls.Add(lblEquipment, 0, 0);
            tlpFields.Controls.Add(cboEquipment, 1, 0);
            tlpFields.Controls.Add(lblReport, 0, 1);
            tlpFields.Controls.Add(dtpReport, 1, 1);
            tlpFields.Controls.Add(lblDescription, 0, 2);
            tlpFields.Controls.Add(txtDescription, 1, 2);
            tlpFields.Controls.Add(lblStatus, 0, 3);
            tlpFields.Controls.Add(cboStatus, 1, 3);
            tlpFields.Controls.Add(lblCompleted, 0, 4);
            tlpFields.Controls.Add(dtpCompleted, 1, 4);
            tlpFields.Controls.Add(lblCost, 0, 5);
            tlpFields.Controls.Add(txtCost, 1, 5);
            tlpFields.Dock = DockStyle.Fill;
            tlpFields.Location = new Point(0, 52);
            tlpFields.Name = "tlpFields";
            tlpFields.Padding = new Padding(18, 4, 18, 4);
            tlpFields.RowCount = 6;
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.Size = new Size(500, 298);
            tlpFields.TabIndex = 0;

            lblEquipment.Anchor = AnchorStyles.Left;
            lblEquipment.AutoSize = true;
            lblEquipment.ForeColor = Color.FromArgb(55, 65, 81);
            lblEquipment.Location = new Point(18, 8);
            lblEquipment.Margin = new Padding(0, 0, 8, 0);
            lblEquipment.Name = "lblEquipment";
            lblEquipment.Size = new Size(112, 32);
            lblEquipment.TabIndex = 0;
            lblEquipment.Text = "Thiết bị *";

            cboEquipment.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboEquipment.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEquipment.FormattingEnabled = true;
            cboEquipment.Location = new Point(168, 5);
            cboEquipment.Margin = new Padding(0);
            cboEquipment.Name = "cboEquipment";
            cboEquipment.Size = new Size(314, 39);
            cboEquipment.TabIndex = 1;

            lblReport.Anchor = AnchorStyles.Left;
            lblReport.AutoSize = true;
            lblReport.ForeColor = Color.FromArgb(55, 65, 81);
            lblReport.Location = new Point(18, 48);
            lblReport.Margin = new Padding(0, 0, 8, 0);
            lblReport.Name = "lblReport";
            lblReport.Size = new Size(134, 32);
            lblReport.TabIndex = 2;
            lblReport.Text = "Ngày báo *";

            dtpReport.Anchor = AnchorStyles.Left;
            dtpReport.Format = DateTimePickerFormat.Short;
            dtpReport.Location = new Point(168, 44);
            dtpReport.Margin = new Padding(0);
            dtpReport.Name = "dtpReport";
            dtpReport.Size = new Size(170, 39);
            dtpReport.TabIndex = 3;

            lblDescription.AutoSize = true;
            lblDescription.ForeColor = Color.FromArgb(55, 65, 81);
            lblDescription.Location = new Point(18, 94);
            lblDescription.Margin = new Padding(0, 10, 8, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(140, 64);
            lblDescription.TabIndex = 4;
            lblDescription.Text = "Mô tả sự cố *";

            txtDescription.Dock = DockStyle.Fill;
            txtDescription.Location = new Point(168, 88);
            txtDescription.Margin = new Padding(0, 4, 0, 4);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(314, 82);
            txtDescription.TabIndex = 5;

            lblStatus.Anchor = AnchorStyles.Left;
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.FromArgb(55, 65, 81);
            lblStatus.Location = new Point(18, 178);
            lblStatus.Margin = new Padding(0, 0, 8, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(137, 32);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Trạng thái *";

            cboStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.FormattingEnabled = true;
            cboStatus.Location = new Point(168, 175);
            cboStatus.Margin = new Padding(0);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(314, 39);
            cboStatus.TabIndex = 7;

            lblCompleted.Anchor = AnchorStyles.Left;
            lblCompleted.AutoSize = true;
            lblCompleted.ForeColor = Color.FromArgb(55, 65, 81);
            lblCompleted.Location = new Point(18, 214);
            lblCompleted.Margin = new Padding(0, 0, 8, 0);
            lblCompleted.Name = "lblCompleted";
            lblCompleted.Size = new Size(138, 40);
            lblCompleted.TabIndex = 8;
            lblCompleted.Text = "Ngày hoàn thành";

            dtpCompleted.Anchor = AnchorStyles.Left;
            dtpCompleted.Format = DateTimePickerFormat.Short;
            dtpCompleted.Location = new Point(168, 214);
            dtpCompleted.Margin = new Padding(0);
            dtpCompleted.Name = "dtpCompleted";
            dtpCompleted.ShowCheckBox = true;
            dtpCompleted.Size = new Size(170, 39);
            dtpCompleted.TabIndex = 9;
            // 
            // lblCost
            // 
            lblCost.Anchor = AnchorStyles.Left;
            lblCost.AutoSize = true;
            lblCost.ForeColor = Color.FromArgb(55, 65, 81);
            lblCost.Location = new Point(18, 258);
            lblCost.Margin = new Padding(0, 0, 8, 0);
            lblCost.Name = "lblCost";
            lblCost.Size = new Size(125, 32);
            lblCost.TabIndex = 10;
            lblCost.Text = "Chi phí (đ)";

            txtCost.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCost.Location = new Point(168, 254);
            txtCost.Margin = new Padding(0);
            txtCost.Name = "txtCost";
            txtCost.Size = new Size(314, 39);
            txtCost.TabIndex = 11;

            pnlButtons.Controls.Add(btnOk);
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(0, 350);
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
            lblHeading.Text = "Yêu cầu bảo trì";
            lblHeading.TextAlign = ContentAlignment.MiddleLeft;

            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(500, 414);
            Controls.Add(tlpFields);
            Controls.Add(pnlButtons);
            Controls.Add(lblHeading);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MaintenanceForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Yêu cầu bảo trì";
            tlpFields.ResumeLayout(false);
            tlpFields.PerformLayout();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpFields;
        private System.Windows.Forms.Label lblEquipment;
        private System.Windows.Forms.ComboBox cboEquipment;
        private System.Windows.Forms.Label lblReport;
        private System.Windows.Forms.DateTimePicker dtpReport;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Label lblCompleted;
        private System.Windows.Forms.DateTimePicker dtpCompleted;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.TextBox txtCost;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblHeading;
    }
}
