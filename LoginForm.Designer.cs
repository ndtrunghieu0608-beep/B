namespace SchoolFacilities
{
    partial class LoginForm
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
            card = new CardPanel();
            icLogo = new IconCircle();
            lblTitle = new Label();
            lblSub = new Label();
            lblUser = new Label();
            txtUser = new PillTextBox();
            lblPass = new Label();
            txtPass = new PillTextBox();
            btnLogin = new Button();
            lblExit = new Label();
            card.SuspendLayout();
            SuspendLayout();

            card.BackColor = Color.White;
            card.Controls.Add(icLogo);
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblSub);
            card.Controls.Add(lblUser);
            card.Controls.Add(txtUser);
            card.Controls.Add(lblPass);
            card.Controls.Add(txtPass);
            card.Controls.Add(btnLogin);
            card.Controls.Add(lblExit);
            card.Location = new Point(20, 20);
            card.Margin = new Padding(8);
            card.Name = "card";
            card.OuterColor = Color.FromArgb(233, 238, 243);
            card.Padding = new Padding(28, 20, 28, 18);
            card.Size = new Size(440, 570);
            card.TabIndex = 0;

            icLogo.Fill = Color.FromArgb(24, 160, 245);
            icLogo.IconColor = Color.White;
            icLogo.Kind = IconKind.Building;
            icLogo.Location = new Point(176, 40);
            icLogo.Name = "icLogo";
            icLogo.Size = new Size(88, 88);
            icLogo.Stroke = Color.FromArgb(24, 160, 245);
            icLogo.TabIndex = 0;

            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblTitle.Location = new Point(15, 142);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(413, 34);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "QUẢN LÝ CƠ SỞ VẬT CHẤT";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            lblSub.ForeColor = Color.FromArgb(120, 130, 145);
            lblSub.Location = new Point(15, 176);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(413, 26);
            lblSub.TabIndex = 2;
            lblSub.Text = "Đăng nhập để tiếp tục";
            lblSub.TextAlign = ContentAlignment.MiddleCenter;

            lblUser.ForeColor = Color.FromArgb(55, 65, 81);
            lblUser.Location = new Point(50, 226);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(340, 24);
            lblUser.TabIndex = 3;
            lblUser.Text = "Tên đăng nhập";

            txtUser.LeftIcon = IconKind.Users;
            txtUser.Location = new Point(50, 252);
            txtUser.Name = "txtUser";
            txtUser.Password = false;
            txtUser.PlaceholderText = "Nhập tên đăng nhập";
            txtUser.Radius = 20;
            txtUser.RightIcon = null;
            txtUser.Size = new Size(340, 44);
            txtUser.TabIndex = 4;
            txtUser.EnterPressed += txtUser_EnterPressed;

            lblPass.ForeColor = Color.FromArgb(55, 65, 81);
            lblPass.Location = new Point(50, 312);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(340, 24);
            lblPass.TabIndex = 5;
            lblPass.Text = "Mật khẩu";

            txtPass.LeftIcon = IconKind.Key;
            txtPass.Location = new Point(50, 338);
            txtPass.Name = "txtPass";
            txtPass.Password = true;
            txtPass.PlaceholderText = "Nhập mật khẩu";
            txtPass.Radius = 20;
            txtPass.RightIcon = null;
            txtPass.Size = new Size(340, 44);
            txtPass.TabIndex = 6;
            txtPass.EnterPressed += txtPass_EnterPressed;

            btnLogin.BackColor = Color.FromArgb(24, 160, 245);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(65, 177, 246);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(50, 414);
            btnLogin.Margin = new Padding(0, 0, 8, 0);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(340, 46);
            btnLogin.TabIndex = 7;
            btnLogin.Text = "ĐĂNG NHẬP";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;

            lblExit.Cursor = Cursors.Hand;
            lblExit.ForeColor = Color.FromArgb(120, 130, 145);
            lblExit.Location = new Point(15, 472);
            lblExit.Name = "lblExit";
            lblExit.Size = new Size(413, 26);
            lblExit.TabIndex = 8;
            lblExit.Text = "Thoát";
            lblExit.TextAlign = ContentAlignment.MiddleCenter;
            lblExit.Click += lblExit_Click;

            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(233, 238, 243);
            ClientSize = new Size(480, 610);
            Controls.Add(card);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Quản lý cơ sở vật chất";
            Shown += LoginForm_Shown;
            card.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SchoolFacilities.CardPanel card;
        private SchoolFacilities.IconCircle icLogo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblUser;
        private SchoolFacilities.PillTextBox txtUser;
        private System.Windows.Forms.Label lblPass;
        private SchoolFacilities.PillTextBox txtPass;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblExit;
    }
}
