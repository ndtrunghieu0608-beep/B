namespace SchoolFacilities
{
    partial class TransferForm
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
            lblToRoom = new Label();
            cboToRoom = new ComboBox();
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
            tlpFields.Controls.Add(lblToRoom, 0, 0);
            tlpFields.Controls.Add(cboToRoom, 1, 0);
            tlpFields.Controls.Add(lblNote, 0, 1);
            tlpFields.Controls.Add(txtNote, 1, 1);
            tlpFields.Dock = DockStyle.Fill;
            tlpFields.Location = new Point(0, 52);
            tlpFields.Name = "tlpFields";
            tlpFields.Padding = new Padding(18, 4, 18, 4);
            tlpFields.RowCount = 2;
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            tlpFields.Size = new Size(500, 138);
            tlpFields.TabIndex = 0;

            lblToRoom.Anchor = AnchorStyles.Left;
            lblToRoom.AutoSize = true;
            lblToRoom.ForeColor = Color.FromArgb(55, 65, 81);
            lblToRoom.Location = new Point(18, 4);
            lblToRoom.Margin = new Padding(0, 0, 8, 0);
            lblToRoom.Name = "lblToRoom";
            lblToRoom.Size = new Size(139, 40);
            lblToRoom.TabIndex = 0;
            lblToRoom.Text = "Chuyển đến phòng *";

            cboToRoom.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboToRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboToRoom.FormattingEnabled = true;
            cboToRoom.Location = new Point(168, 5);
            cboToRoom.Margin = new Padding(0);
            cboToRoom.Name = "cboToRoom";
            cboToRoom.Size = new Size(314, 39);
            cboToRoom.TabIndex = 1;
     
            lblNote.AutoSize = true;
            lblNote.ForeColor = Color.FromArgb(55, 65, 81);
            lblNote.Location = new Point(18, 54);
            lblNote.Margin = new Padding(0, 10, 8, 0);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(96, 32);
            lblNote.TabIndex = 2;
            lblNote.Text = "Ghi chú";
     
            txtNote.Dock = DockStyle.Fill;
            txtNote.Location = new Point(168, 48);
            txtNote.Margin = new Padding(0, 4, 0, 4);
            txtNote.Multiline = true;
            txtNote.Name = "txtNote";
            txtNote.ScrollBars = ScrollBars.Vertical;
            txtNote.Size = new Size(314, 82);
            txtNote.TabIndex = 3;
      
            pnlButtons.Controls.Add(btnOk);
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(0, 190);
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
            lblHeading.Text = "Điều chuyển thiết bị";
            lblHeading.TextAlign = ContentAlignment.MiddleLeft;
      
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(500, 254);
            Controls.Add(tlpFields);
            Controls.Add(pnlButtons);
            Controls.Add(lblHeading);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TransferForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Điều chuyển thiết bị";
            tlpFields.ResumeLayout(false);
            tlpFields.PerformLayout();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpFields;
        private System.Windows.Forms.Label lblToRoom;
        private System.Windows.Forms.ComboBox cboToRoom;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblHeading;
    }
}
