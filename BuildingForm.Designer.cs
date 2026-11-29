
namespace SchoolFacilities
{
    partial class BuildingForm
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
            this.lblCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblFloors = new System.Windows.Forms.Label();
            this.txtFloors = new System.Windows.Forms.TextBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.txtNote = new System.Windows.Forms.TextBox();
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
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tlpFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFields.Padding = new System.Windows.Forms.Padding(18, 4, 18, 4);
            this.tlpFields.Size = new System.Drawing.Size(500, 8);
            this.tlpFields.Name = "tlpFields";
            this.tlpFields.Controls.Add(this.lblCode, 0, 0);
            this.tlpFields.Controls.Add(this.txtCode, 1, 0);
            this.tlpFields.Controls.Add(this.lblName, 0, 1);
            this.tlpFields.Controls.Add(this.txtName, 1, 1);
            this.tlpFields.Controls.Add(this.lblFloors, 0, 2);
            this.tlpFields.Controls.Add(this.txtFloors, 1, 2);
            this.tlpFields.Controls.Add(this.lblNote, 0, 3);
            this.tlpFields.Controls.Add(this.txtNote, 1, 3);

            this.lblCode.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCode.AutoSize = true;
            this.lblCode.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblCode.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblCode.Text = "Mã tòa nhà *";
            this.lblCode.Name = "lblCode";

            this.txtCode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCode.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.txtCode.Size = new System.Drawing.Size(300, 29);
            this.txtCode.Name = "txtCode";

            this.lblName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblName.AutoSize = true;
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblName.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblName.Text = "Tên tòa nhà *";
            this.lblName.Name = "lblName";

            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.txtName.Size = new System.Drawing.Size(300, 29);
            this.txtName.Name = "txtName";

            this.lblFloors.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblFloors.AutoSize = true;
            this.lblFloors.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblFloors.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblFloors.Text = "Số tầng *";
            this.lblFloors.Name = "lblFloors";
 
            this.txtFloors.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFloors.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.txtFloors.Size = new System.Drawing.Size(300, 29);
            this.txtFloors.Name = "txtFloors";

            this.lblNote.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.lblNote.AutoSize = true;
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblNote.Margin = new System.Windows.Forms.Padding(0, 10, 8, 0);
            this.lblNote.Text = "Ghi chú";
            this.lblNote.Name = "lblNote";

            this.txtNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNote.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.txtNote.Multiline = true;
            this.txtNote.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNote.Size = new System.Drawing.Size(300, 82);
            this.txtNote.Name = "txtNote";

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
            this.lblHeading.Text = "Tòa nhà";
            this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeading.Name = "lblHeading";

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(500, 334);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BuildingForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tòa nhà";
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
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblFloors;
        private System.Windows.Forms.TextBox txtFloors;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblHeading;
    }
}
