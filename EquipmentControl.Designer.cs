namespace SchoolFacilities
{
    partial class EquipmentControl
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
            this.btnTransfer = new System.Windows.Forms.Button();
            this.btnBroken = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.btnTransfer.BackColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.btnTransfer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTransfer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTransfer.FlatAppearance.BorderSize = 0;
            this.btnTransfer.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(127, 129, 243);
            this.btnTransfer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTransfer.ForeColor = System.Drawing.Color.White;
            this.btnTransfer.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnTransfer.Size = new System.Drawing.Size(168, 36);
            this.btnTransfer.Text = "Điều chuyển phòng";
            this.btnTransfer.UseVisualStyleBackColor = false;
            this.btnTransfer.Name = "btnTransfer";
            this.btnTransfer.Click += new System.EventHandler(this.btnTransfer_Click);

            this.btnBroken.BackColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.btnBroken.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBroken.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBroken.FlatAppearance.BorderSize = 0;
            this.btnBroken.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 175, 54);
            this.btnBroken.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBroken.ForeColor = System.Drawing.Color.White;
            this.btnBroken.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnBroken.Size = new System.Drawing.Size(100, 36);
            this.btnBroken.Text = "Báo hỏng";
            this.btnBroken.UseVisualStyleBackColor = false;
            this.btnBroken.Name = "btnBroken";
            this.btnBroken.Click += new System.EventHandler(this.btnBroken_Click);

            this.Name = "EquipmentControl";
            this.flowToolbar.Controls.Add(this.btnTransfer);
            this.flowToolbar.Controls.Add(this.btnBroken);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnTransfer;
        private System.Windows.Forms.Button btnBroken;
    }
}
