namespace SchoolFacilities
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            pnlBody = new Panel();
            pnlTop = new BufferedPanel();
            pnlSearchHost = new Panel();
            txtSearch = new PillTextBox();
            flowRight = new FlowLayoutPanel();
            navHome = new NavLink();
            navBell = new NavLink();
            userChip = new UserChip();
            logo = new LogoControl();
            pnlMenuHost = new Panel();
            btnMenu = new IconButton();
            pnlTopLine = new Panel();
            ctxUser = new ContextMenuStrip(components);
            mnuChangePassword = new ToolStripMenuItem();
            mnuSchoolInfo = new ToolStripMenuItem();
            sepUser = new ToolStripSeparator();
            mnuLogout = new ToolStripMenuItem();
            ctxModules = new ContextMenuStrip(components);
            mnuHome = new ToolStripMenuItem();
            sepModules = new ToolStripSeparator();
            mnuBuildings = new ToolStripMenuItem();
            mnuRooms = new ToolStripMenuItem();
            mnuTypes = new ToolStripMenuItem();
            mnuEquipment = new ToolStripMenuItem();
            mnuMaintenance = new ToolStripMenuItem();
            mnuReports = new ToolStripMenuItem();
            mnuUsers = new ToolStripMenuItem();
            pnlTop.SuspendLayout();
            pnlSearchHost.SuspendLayout();
            flowRight.SuspendLayout();
            pnlMenuHost.SuspendLayout();
            ctxUser.SuspendLayout();
            ctxModules.SuspendLayout();
            SuspendLayout();

            pnlBody.BackColor = Color.FromArgb(233, 238, 243);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 66);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(1280, 714);
            pnlBody.TabIndex = 2;
            pnlBody.Paint += pnlBody_Paint;

            pnlTop.BackColor = Color.White;
            pnlTop.Controls.Add(pnlSearchHost);
            pnlTop.Controls.Add(flowRight);
            pnlTop.Controls.Add(logo);
            pnlTop.Controls.Add(pnlMenuHost);
            pnlTop.Controls.Add(pnlTopLine);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1280, 66);
            pnlTop.TabIndex = 3;

            pnlSearchHost.Controls.Add(txtSearch);
            pnlSearchHost.Dock = DockStyle.Fill;
            pnlSearchHost.Location = new Point(396, 0);
            pnlSearchHost.Name = "pnlSearchHost";
            pnlSearchHost.Padding = new Padding(16, 13, 16, 13);
            pnlSearchHost.Size = new Size(346, 65);
            pnlSearchHost.TabIndex = 0;

            txtSearch.Dock = DockStyle.Fill;
            txtSearch.LeftIcon = null;
            txtSearch.Location = new Point(16, 13);
            txtSearch.MaximumSize = new Size(460, 0);
            txtSearch.Name = "txtSearch";
            txtSearch.Password = false;
            txtSearch.PlaceholderText = "Tìm chức năng hoặc thiết bị...";
            txtSearch.Radius = 20;
            txtSearch.RightIcon = IconKind.Search;
            txtSearch.Size = new Size(314, 39);
            txtSearch.TabIndex = 0;
            txtSearch.EnterPressed += txtSearch_EnterPressed;

            flowRight.AutoSize = true;
            flowRight.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowRight.Controls.Add(navHome);
            flowRight.Controls.Add(navBell);
            flowRight.Controls.Add(userChip);
            flowRight.Dock = DockStyle.Right;
            flowRight.Location = new Point(742, 0);
            flowRight.Name = "flowRight";
            flowRight.Padding = new Padding(0, 9, 12, 0);
            flowRight.Size = new Size(538, 65);
            flowRight.TabIndex = 1;
            flowRight.WrapContents = false;

            navHome.Badge = 0;
            navHome.Caption = "Trang chủ";
            navHome.Kind = IconKind.Home;
            navHome.Location = new Point(0, 11);
            navHome.Margin = new Padding(0, 2, 0, 0);
            navHome.Name = "navHome";
            navHome.Size = new Size(128, 44);
            navHome.TabIndex = 0;
            navHome.Click += navHome_Click;
 
            navBell.Badge = 0;
            navBell.Caption = "Thông báo";
            navBell.Kind = IconKind.Bell;
            navBell.Location = new Point(128, 11);
            navBell.Margin = new Padding(0, 2, 6, 0);
            navBell.Name = "navBell";
            navBell.Size = new Size(132, 44);
            navBell.TabIndex = 1;
            navBell.Click += navBell_Click;

            userChip.FullName = "";
            userChip.Location = new Point(266, 9);
            userChip.Margin = new Padding(0);
            userChip.Name = "userChip";
            userChip.Size = new Size(260, 48);
            userChip.TabIndex = 2;
            userChip.Click += userChip_Click;

            logo.Dock = DockStyle.Left;
            logo.Location = new Point(66, 0);
            logo.Name = "logo";
            logo.SchoolName = "TRƯỜNG HỌC";
            logo.Size = new Size(330, 65);
            logo.TabIndex = 2;

            pnlMenuHost.Controls.Add(btnMenu);
            pnlMenuHost.Dock = DockStyle.Left;
            pnlMenuHost.Location = new Point(0, 0);
            pnlMenuHost.Name = "pnlMenuHost";
            pnlMenuHost.Padding = new Padding(14, 13, 12, 13);
            pnlMenuHost.Size = new Size(66, 65);
            pnlMenuHost.TabIndex = 3;

            btnMenu.Dock = DockStyle.Fill;
            btnMenu.Kind = IconKind.Grid;
            btnMenu.Location = new Point(14, 13);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(40, 39);
            btnMenu.TabIndex = 0;
            btnMenu.Click += btnMenu_Click;

            pnlTopLine.BackColor = Color.FromArgb(229, 233, 238);
            pnlTopLine.Dock = DockStyle.Bottom;
            pnlTopLine.Location = new Point(0, 65);
            pnlTopLine.Name = "pnlTopLine";
            pnlTopLine.Size = new Size(1280, 1);
            pnlTopLine.TabIndex = 4;

            ctxUser.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ctxUser.ImageScalingSize = new Size(20, 20);
            ctxUser.Items.AddRange(new ToolStripItem[] { mnuChangePassword, mnuSchoolInfo, sepUser, mnuLogout });
            ctxUser.Name = "ctxUser";
            ctxUser.Size = new Size(294, 128);

            mnuChangePassword.Name = "mnuChangePassword";
            mnuChangePassword.Size = new Size(293, 30);
            mnuChangePassword.Text = "Thông tin tài khoản";
            mnuChangePassword.Click += mnuChangePassword_Click;

            mnuSchoolInfo.Name = "mnuSchoolInfo";
            mnuSchoolInfo.Size = new Size(293, 30);
            mnuSchoolInfo.Text = "Cập nhật thông tin trường";
            mnuSchoolInfo.Click += mnuSchoolInfo_Click;

            sepUser.Name = "sepUser";
            sepUser.Size = new Size(290, 6);

            mnuLogout.Name = "mnuLogout";
            mnuLogout.Size = new Size(293, 30);
            mnuLogout.Text = "Đăng xuất";
            mnuLogout.Click += mnuLogout_Click;
            
            ctxModules.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ctxModules.ImageScalingSize = new Size(20, 20);
            ctxModules.Items.AddRange(new ToolStripItem[] { mnuHome, sepModules, mnuBuildings, mnuRooms, mnuTypes, mnuEquipment, mnuMaintenance, mnuReports, mnuUsers });
            ctxModules.Name = "ctxModules";
            ctxModules.Size = new Size(182, 250);

            mnuHome.Name = "mnuHome";
            mnuHome.Size = new Size(181, 30);
            mnuHome.Tag = "home";
            mnuHome.Text = "Trang chủ";
            mnuHome.Click += mnuModule_Click;

            sepModules.Name = "sepModules";
            sepModules.Size = new Size(178, 6);

            mnuBuildings.Name = "mnuBuildings";
            mnuBuildings.Size = new Size(181, 30);
            mnuBuildings.Tag = "buildings";
            mnuBuildings.Text = "Tòa nhà";
            mnuBuildings.Click += mnuModule_Click;

            mnuRooms.Name = "mnuRooms";
            mnuRooms.Size = new Size(181, 30);
            mnuRooms.Tag = "rooms";
            mnuRooms.Text = "Phòng";
            mnuRooms.Click += mnuModule_Click;

            mnuTypes.Name = "mnuTypes";
            mnuTypes.Size = new Size(181, 30);
            mnuTypes.Tag = "types";
            mnuTypes.Text = "Loại thiết bị";
            mnuTypes.Click += mnuModule_Click;

            mnuEquipment.Name = "mnuEquipment";
            mnuEquipment.Size = new Size(181, 30);
            mnuEquipment.Tag = "equipment";
            mnuEquipment.Text = "Thiết bị";
            mnuEquipment.Click += mnuModule_Click;

            mnuMaintenance.Name = "mnuMaintenance";
            mnuMaintenance.Size = new Size(181, 30);
            mnuMaintenance.Tag = "maintenance";
            mnuMaintenance.Text = "Bảo trì";
            mnuMaintenance.Click += mnuModule_Click;

            mnuReports.Name = "mnuReports";
            mnuReports.Size = new Size(181, 30);
            mnuReports.Tag = "reports";
            mnuReports.Text = "Báo cáo";
            mnuReports.Click += mnuModule_Click;

            mnuUsers.Name = "mnuUsers";
            mnuUsers.Size = new Size(181, 30);
            mnuUsers.Tag = "users";
            mnuUsers.Text = "Người dùng";
            mnuUsers.Click += mnuModule_Click;

            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(233, 238, 243);
            ClientSize = new Size(1280, 780);
            Controls.Add(pnlBody);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MinimumSize = new Size(1100, 680);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý cơ sở vật chất";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlSearchHost.ResumeLayout(false);
            flowRight.ResumeLayout(false);
            pnlMenuHost.ResumeLayout(false);
            ctxUser.ResumeLayout(false);
            ctxModules.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlBody;
        private SchoolFacilities.BufferedPanel pnlTop;
        private System.Windows.Forms.Panel pnlSearchHost;
        private SchoolFacilities.PillTextBox txtSearch;
        private System.Windows.Forms.FlowLayoutPanel flowRight;
        private SchoolFacilities.NavLink navHome;
        private SchoolFacilities.NavLink navBell;
        private SchoolFacilities.UserChip userChip;
        private SchoolFacilities.LogoControl logo;
        private System.Windows.Forms.Panel pnlMenuHost;
        private SchoolFacilities.IconButton btnMenu;
        private System.Windows.Forms.Panel pnlTopLine;
        private System.Windows.Forms.ContextMenuStrip ctxUser;
        private System.Windows.Forms.ToolStripMenuItem mnuChangePassword;
        private System.Windows.Forms.ToolStripMenuItem mnuSchoolInfo;
        private System.Windows.Forms.ToolStripSeparator sepUser;
        private System.Windows.Forms.ToolStripMenuItem mnuLogout;
        private System.Windows.Forms.ContextMenuStrip ctxModules;
        private System.Windows.Forms.ToolStripMenuItem mnuHome;
        private System.Windows.Forms.ToolStripSeparator sepModules;
        private System.Windows.Forms.ToolStripMenuItem mnuBuildings;
        private System.Windows.Forms.ToolStripMenuItem mnuRooms;
        private System.Windows.Forms.ToolStripMenuItem mnuTypes;
        private System.Windows.Forms.ToolStripMenuItem mnuEquipment;
        private System.Windows.Forms.ToolStripMenuItem mnuMaintenance;
        private System.Windows.Forms.ToolStripMenuItem mnuReports;
        private System.Windows.Forms.ToolStripMenuItem mnuUsers;
    }
}
