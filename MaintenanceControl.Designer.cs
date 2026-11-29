
namespace SchoolFacilities
{
    partial class MaintenanceControl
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
            this.btnComplete = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.btnComplete.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.btnComplete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnComplete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnComplete.FlatAppearance.BorderSize = 0;
            this.btnComplete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(59, 197, 151);
            this.btnComplete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnComplete.ForeColor = System.Drawing.Color.White;
            this.btnComplete.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnComplete.Size = new System.Drawing.Size(184, 36);
            this.btnComplete.Text = "Đánh dấu hoàn thành";
            this.btnComplete.UseVisualStyleBackColor = false;
            this.btnComplete.Name = "btnComplete";
            this.btnComplete.Click += new System.EventHandler(this.btnComplete_Click);

            this.Name = "MaintenanceControl";
            this.flowToolbar.Controls.Add(this.btnComplete);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnComplete;
    }
}
