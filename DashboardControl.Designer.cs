namespace SchoolFacilities
{
    partial class DashboardControl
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
            this.pnlScroll = new System.Windows.Forms.Panel();
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.tlpRow1 = new System.Windows.Forms.TableLayoutPanel();
            this.cardInfo = new SchoolFacilities.CardPanel();
            this.tlpInfo = new System.Windows.Forms.TableLayoutPanel();
            this.pnlAvatar = new System.Windows.Forms.Panel();
            this.icAvatar = new SchoolFacilities.IconCircle();
            this.lnkBuildings = new System.Windows.Forms.Label();
            this.kvLeft = new SchoolFacilities.KeyValueList();
            this.kvRight = new SchoolFacilities.KeyValueList();
            this.hdrInfo = new SchoolFacilities.SectionHeader();
            this.lnkEditSchool = new System.Windows.Forms.Label();
            this.tlpRight = new System.Windows.Forms.TableLayoutPanel();
            this.cardRemind = new SchoolFacilities.CardPanel();
            this.tlpRemind = new System.Windows.Forms.TableLayoutPanel();
            this.pnlRemindLeft = new System.Windows.Forms.Panel();
            this.lnkRemindMore = new System.Windows.Forms.Label();
            this.lblRemindNumber = new System.Windows.Forms.Label();
            this.lblRemindText = new System.Windows.Forms.Label();
            this.pnlBell = new System.Windows.Forms.Panel();
            this.icBell = new SchoolFacilities.IconCircle();
            this.lblRemindCaption = new System.Windows.Forms.Label();
            this.tlpTiles = new System.Windows.Forms.TableLayoutPanel();
            this.statTotal = new SchoolFacilities.StatTile();
            this.statAttention = new SchoolFacilities.StatTile();
            this.tlpRow2 = new System.Windows.Forms.TableLayoutPanel();
            this.tileBuildings = new SchoolFacilities.ShortcutTile();
            this.tileRooms = new SchoolFacilities.ShortcutTile();
            this.tileTypes = new SchoolFacilities.ShortcutTile();
            this.tileEquipment = new SchoolFacilities.ShortcutTile();
            this.tileMaintenance = new SchoolFacilities.ShortcutTile();
            this.tileReports = new SchoolFacilities.ShortcutTile();
            this.tileLast = new SchoolFacilities.ShortcutTile();
            this.tlpRow3 = new System.Windows.Forms.TableLayoutPanel();
            this.cardStatus = new SchoolFacilities.CardPanel();
            this.donut = new SchoolFacilities.DonutChart();
            this.hdrStatus = new SchoolFacilities.SectionHeader();
            this.cardTypes = new SchoolFacilities.CardPanel();
            this.bars = new SchoolFacilities.BarChart();
            this.hdrTypes = new SchoolFacilities.SectionHeader();
            this.pnlTypesFilter = new System.Windows.Forms.Panel();
            this.cboBuilding = new System.Windows.Forms.ComboBox();
            this.cardRecent = new SchoolFacilities.CardPanel();
            this.dgvRecent = new System.Windows.Forms.DataGridView();
            this.colRecentCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecentTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecentStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblRecentEmpty = new System.Windows.Forms.Label();
            this.hdrRecent = new SchoolFacilities.SectionHeader();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).BeginInit();
            this.pnlScroll.SuspendLayout();
            this.tlpRoot.SuspendLayout();
            this.tlpRow1.SuspendLayout();
            this.cardInfo.SuspendLayout();
            this.tlpInfo.SuspendLayout();
            this.pnlAvatar.SuspendLayout();
            this.hdrInfo.SuspendLayout();
            this.tlpRight.SuspendLayout();
            this.cardRemind.SuspendLayout();
            this.tlpRemind.SuspendLayout();
            this.pnlRemindLeft.SuspendLayout();
            this.pnlBell.SuspendLayout();
            this.tlpTiles.SuspendLayout();
            this.tlpRow2.SuspendLayout();
            this.tlpRow3.SuspendLayout();
            this.cardStatus.SuspendLayout();
            this.cardTypes.SuspendLayout();
            this.hdrTypes.SuspendLayout();
            this.pnlTypesFilter.SuspendLayout();
            this.cardRecent.SuspendLayout();
            this.SuspendLayout();

            this.pnlScroll.AutoScroll = true;
            this.pnlScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlScroll.Size = new System.Drawing.Size(1000, 700);
            this.pnlScroll.Name = "pnlScroll";
            this.pnlScroll.Controls.Add(this.tlpRoot);

            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.RowCount = 3;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 300F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 410F));
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpRoot.Padding = new System.Windows.Forms.Padding(14, 10, 14, 14);
            this.tlpRoot.Size = new System.Drawing.Size(1000, 874);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Controls.Add(this.tlpRow1, 0, 0);
            this.tlpRoot.Controls.Add(this.tlpRow2, 0, 1);
            this.tlpRoot.Controls.Add(this.tlpRow3, 0, 2);

            this.tlpRow1.ColumnCount = 2;
            this.tlpRow1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpRow1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpRow1.RowCount = 1;
            this.tlpRow1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRow1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRow1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.tlpRow1.Name = "tlpRow1";
            this.tlpRow1.Controls.Add(this.cardInfo, 0, 0);
            this.tlpRow1.Controls.Add(this.tlpRight, 1, 0);
 
            this.cardInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardInfo.Size = new System.Drawing.Size(600, 300);
            this.cardInfo.Name = "cardInfo";
            this.cardInfo.Controls.Add(this.tlpInfo);
            this.cardInfo.Controls.Add(this.hdrInfo);

            this.tlpInfo.ColumnCount = 3;
            this.tlpInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tlpInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpInfo.RowCount = 1;
            this.tlpInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpInfo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.tlpInfo.Name = "tlpInfo";
            this.tlpInfo.Controls.Add(this.pnlAvatar, 0, 0);
            this.tlpInfo.Controls.Add(this.kvLeft, 1, 0);
            this.tlpInfo.Controls.Add(this.kvRight, 2, 0);

            this.pnlAvatar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAvatar.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.pnlAvatar.Size = new System.Drawing.Size(170, 200);
            this.pnlAvatar.Name = "pnlAvatar";
            this.pnlAvatar.Controls.Add(this.icAvatar);
            this.pnlAvatar.Controls.Add(this.lnkBuildings);

            this.icAvatar.Fill = System.Drawing.Color.FromArgb(24, 160, 245);
            this.icAvatar.IconColor = System.Drawing.Color.White;
            this.icAvatar.Kind = SchoolFacilities.IconKind.Building;
            this.icAvatar.Location = new System.Drawing.Point(20, 2);
            this.icAvatar.Size = new System.Drawing.Size(130, 130);
            this.icAvatar.Stroke = System.Drawing.Color.FromArgb(24, 160, 245);
            this.icAvatar.Name = "icAvatar";

            this.lnkBuildings.AutoSize = false;
            this.lnkBuildings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lnkBuildings.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkBuildings.ForeColor = System.Drawing.Color.FromArgb(24, 160, 245);
            this.lnkBuildings.Text = "Xem chi tiết";
            this.lnkBuildings.Location = new System.Drawing.Point(0, 142);
            this.lnkBuildings.Size = new System.Drawing.Size(170, 24);
            this.lnkBuildings.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lnkBuildings.Name = "lnkBuildings";
            this.lnkBuildings.Click += new System.EventHandler(this.lnkBuildings_Click);

            this.kvLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kvLeft.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.kvLeft.Size = new System.Drawing.Size(200, 200);
            this.kvLeft.Name = "kvLeft";

            this.kvRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kvRight.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.kvRight.Size = new System.Drawing.Size(200, 200);
            this.kvRight.Name = "kvRight";

            this.hdrInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.hdrInfo.LineY = 42;
            this.hdrInfo.Size = new System.Drawing.Size(200, 54);
            this.hdrInfo.Title = "Thông tin cơ sở vật chất";
            this.hdrInfo.Name = "hdrInfo";
            this.hdrInfo.Controls.Add(this.lnkEditSchool);
            
            this.lnkEditSchool.AutoSize = false;
            this.lnkEditSchool.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lnkEditSchool.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkEditSchool.ForeColor = System.Drawing.Color.FromArgb(24, 160, 245);
            this.lnkEditSchool.Text = "Cập nhật";
            this.lnkEditSchool.Dock = System.Windows.Forms.DockStyle.Right;
            this.lnkEditSchool.Padding = new System.Windows.Forms.Padding(0, 11, 0, 0);
            this.lnkEditSchool.Size = new System.Drawing.Size(90, 54);
            this.lnkEditSchool.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lnkEditSchool.Name = "lnkEditSchool";
            this.lnkEditSchool.Click += new System.EventHandler(this.lnkEditSchool_Click);

            this.tlpRight.ColumnCount = 1;
            this.tlpRight.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRight.RowCount = 2;
            this.tlpRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.tlpRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this.tlpRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRight.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.tlpRight.Name = "tlpRight";
            this.tlpRight.Controls.Add(this.cardRemind, 0, 0);
            this.tlpRight.Controls.Add(this.tlpTiles, 0, 1);
            
            this.cardRemind.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardRemind.Padding = new System.Windows.Forms.Padding(30, 16, 24, 12);
            this.cardRemind.Size = new System.Drawing.Size(400, 140);
            this.cardRemind.Name = "cardRemind";
            this.cardRemind.Controls.Add(this.tlpRemind);
            this.cardRemind.Controls.Add(this.lblRemindCaption);

            this.tlpRemind.ColumnCount = 3;
            this.tlpRemind.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tlpRemind.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRemind.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.tlpRemind.RowCount = 1;
            this.tlpRemind.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRemind.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRemind.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.tlpRemind.Name = "tlpRemind";
            this.tlpRemind.Controls.Add(this.pnlRemindLeft, 0, 0);
            this.tlpRemind.Controls.Add(this.lblRemindText, 1, 0);
            this.tlpRemind.Controls.Add(this.pnlBell, 2, 0);

            this.pnlRemindLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRemindLeft.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.pnlRemindLeft.Size = new System.Drawing.Size(96, 100);
            this.pnlRemindLeft.Name = "pnlRemindLeft";
            this.pnlRemindLeft.Controls.Add(this.lnkRemindMore);
            this.pnlRemindLeft.Controls.Add(this.lblRemindNumber);

            this.lnkRemindMore.AutoSize = false;
            this.lnkRemindMore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lnkRemindMore.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkRemindMore.ForeColor = System.Drawing.Color.FromArgb(24, 160, 245);
            this.lnkRemindMore.Text = "Xem chi tiết";
            this.lnkRemindMore.Dock = System.Windows.Forms.DockStyle.Top;
            this.lnkRemindMore.Size = new System.Drawing.Size(96, 24);
            this.lnkRemindMore.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lnkRemindMore.Name = "lnkRemindMore";
            this.lnkRemindMore.Click += new System.EventHandler(this.lnkRemindMore_Click);

            this.lblRemindNumber.AutoSize = false;
            this.lblRemindNumber.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRemindNumber.Font = new System.Drawing.Font("Segoe UI Light", 34F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemindNumber.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblRemindNumber.Size = new System.Drawing.Size(96, 54);
            this.lblRemindNumber.Text = "0";
            this.lblRemindNumber.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRemindNumber.Name = "lblRemindNumber";

            this.lblRemindText.AutoEllipsis = true;
            this.lblRemindText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRemindText.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemindText.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblRemindText.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblRemindText.Size = new System.Drawing.Size(200, 100);
            this.lblRemindText.Text = "";
            this.lblRemindText.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblRemindText.Name = "lblRemindText";

            this.pnlBell.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBell.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.pnlBell.Size = new System.Drawing.Size(64, 100);
            this.pnlBell.Name = "pnlBell";
            this.pnlBell.Controls.Add(this.icBell);

            this.icBell.IconColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.icBell.Kind = SchoolFacilities.IconKind.Bell;
            this.icBell.Location = new System.Drawing.Point(10, 2);
            this.icBell.Size = new System.Drawing.Size(44, 44);
            this.icBell.Stroke = System.Drawing.Color.FromArgb(55, 65, 81);
            this.icBell.Name = "icBell";

            this.lblRemindCaption.AutoSize = false;
            this.lblRemindCaption.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRemindCaption.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblRemindCaption.Size = new System.Drawing.Size(200, 26);
            this.lblRemindCaption.Text = "Yêu cầu bảo trì chưa hoàn thành";
            this.lblRemindCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRemindCaption.Name = "lblRemindCaption";

            this.tlpTiles.ColumnCount = 2;
            this.tlpTiles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpTiles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpTiles.RowCount = 1;
            this.tlpTiles.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTiles.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.tlpTiles.Name = "tlpTiles";
            this.tlpTiles.Controls.Add(this.statTotal, 0, 0);
            this.tlpTiles.Controls.Add(this.statAttention, 1, 0);

            this.statTotal.Back = System.Drawing.Color.FromArgb(200, 238, 252);
            this.statTotal.Caption = "Tổng số thiết bị";
            this.statTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statTotal.Fore = System.Drawing.Color.FromArgb(14, 150, 215);
            this.statTotal.Kind = SchoolFacilities.IconKind.Device;
            this.statTotal.LinkText = "Xem chi tiết";
            this.statTotal.Value = "0";
            this.statTotal.Name = "statTotal";
            this.statTotal.Click += new System.EventHandler(this.statTotal_Click);

            this.statAttention.Back = System.Drawing.Color.FromArgb(254, 237, 200);
            this.statAttention.Caption = "Cần xử lý (hỏng + bảo trì)";
            this.statAttention.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statAttention.Fore = System.Drawing.Color.FromArgb(240, 150, 20);
            this.statAttention.Kind = SchoolFacilities.IconKind.Wrench;
            this.statAttention.LinkText = "Xem chi tiết";
            this.statAttention.Value = "0";
            this.statAttention.Name = "statAttention";
            this.statAttention.Click += new System.EventHandler(this.statAttention_Click);

            this.tlpRow2.ColumnCount = 7;
            this.tlpRow2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpRow2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpRow2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpRow2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpRow2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpRow2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpRow2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpRow2.RowCount = 1;
            this.tlpRow2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRow2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRow2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.tlpRow2.Name = "tlpRow2";
            this.tlpRow2.Controls.Add(this.tileBuildings, 0, 0);
            this.tlpRow2.Controls.Add(this.tileRooms, 1, 0);
            this.tlpRow2.Controls.Add(this.tileTypes, 2, 0);
            this.tlpRow2.Controls.Add(this.tileEquipment, 3, 0);
            this.tlpRow2.Controls.Add(this.tileMaintenance, 4, 0);
            this.tlpRow2.Controls.Add(this.tileReports, 5, 0);
            this.tlpRow2.Controls.Add(this.tileLast, 6, 0);

            this.tileBuildings.Caption = "Tòa nhà";
            this.tileBuildings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tileBuildings.Kind = SchoolFacilities.IconKind.Building;
            this.tileBuildings.Tag = "buildings";
            this.tileBuildings.Name = "tileBuildings";
            this.tileBuildings.Click += new System.EventHandler(this.tile_Click);

            this.tileRooms.Caption = "Phòng";
            this.tileRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tileRooms.Kind = SchoolFacilities.IconKind.Room;
            this.tileRooms.Tag = "rooms";
            this.tileRooms.Name = "tileRooms";
            this.tileRooms.Click += new System.EventHandler(this.tile_Click);

            this.tileTypes.Caption = "Loại thiết bị";
            this.tileTypes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tileTypes.Kind = SchoolFacilities.IconKind.Category;
            this.tileTypes.Tag = "types";
            this.tileTypes.Name = "tileTypes";
            this.tileTypes.Click += new System.EventHandler(this.tile_Click);

            this.tileEquipment.Caption = "Thiết bị";
            this.tileEquipment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tileEquipment.Kind = SchoolFacilities.IconKind.Device;
            this.tileEquipment.Tag = "equipment";
            this.tileEquipment.Name = "tileEquipment";
            this.tileEquipment.Click += new System.EventHandler(this.tile_Click);

            this.tileMaintenance.Caption = "Bảo trì";
            this.tileMaintenance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tileMaintenance.Kind = SchoolFacilities.IconKind.Wrench;
            this.tileMaintenance.Tag = "maintenance";
            this.tileMaintenance.Name = "tileMaintenance";
            this.tileMaintenance.Click += new System.EventHandler(this.tile_Click);

            this.tileReports.Caption = "Báo cáo";
            this.tileReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tileReports.Kind = SchoolFacilities.IconKind.Chart;
            this.tileReports.Tag = "reports";
            this.tileReports.Name = "tileReports";
            this.tileReports.Click += new System.EventHandler(this.tile_Click);

            this.tileLast.Caption = "Người dùng";
            this.tileLast.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tileLast.Kind = SchoolFacilities.IconKind.Users;
            this.tileLast.Tag = "users";
            this.tileLast.Name = "tileLast";
            this.tileLast.Click += new System.EventHandler(this.tile_Click);

            this.tlpRow3.ColumnCount = 3;
            this.tlpRow3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.tlpRow3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 29F));
            this.tlpRow3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 37F));
            this.tlpRow3.RowCount = 1;
            this.tlpRow3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRow3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRow3.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.tlpRow3.Name = "tlpRow3";
            this.tlpRow3.Controls.Add(this.cardStatus, 0, 0);
            this.tlpRow3.Controls.Add(this.cardTypes, 1, 0);
            this.tlpRow3.Controls.Add(this.cardRecent, 2, 0);

            this.cardStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardStatus.Size = new System.Drawing.Size(300, 400);
            this.cardStatus.Name = "cardStatus";
            this.cardStatus.Controls.Add(this.donut);
            this.cardStatus.Controls.Add(this.hdrStatus);

            this.donut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.donut.Size = new System.Drawing.Size(300, 300);
            this.donut.Name = "donut";

            this.hdrStatus.Dock = System.Windows.Forms.DockStyle.Top;
            this.hdrStatus.LineY = 42;
            this.hdrStatus.Size = new System.Drawing.Size(200, 54);
            this.hdrStatus.Title = "Thiết bị theo tình trạng";
            this.hdrStatus.Name = "hdrStatus";

            this.cardTypes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardTypes.Size = new System.Drawing.Size(300, 400);
            this.cardTypes.Name = "cardTypes";
            this.cardTypes.Controls.Add(this.bars);
            this.cardTypes.Controls.Add(this.pnlTypesFilter);
            this.cardTypes.Controls.Add(this.hdrTypes);

            this.bars.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bars.Size = new System.Drawing.Size(300, 300);
            this.bars.Name = "bars";

            this.hdrTypes.Dock = System.Windows.Forms.DockStyle.Top;
            this.hdrTypes.LineY = 42;
            this.hdrTypes.Size = new System.Drawing.Size(200, 54);
            this.hdrTypes.Title = "Thiết bị theo loại";
            this.hdrTypes.Name = "hdrTypes";

            this.pnlTypesFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTypesFilter.Size = new System.Drawing.Size(200, 46);
            this.pnlTypesFilter.Name = "pnlTypesFilter";
            this.pnlTypesFilter.Controls.Add(this.cboBuilding);

            this.cboBuilding.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cboBuilding.Location = new System.Drawing.Point(0, 10);
            this.cboBuilding.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBuilding.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboBuilding.FormattingEnabled = true;
            this.cboBuilding.Size = new System.Drawing.Size(240, 29);
            this.cboBuilding.Name = "cboBuilding";
            this.cboBuilding.SelectedIndexChanged += new System.EventHandler(this.cboBuilding_SelectedIndexChanged);

            this.cardRecent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardRecent.Size = new System.Drawing.Size(300, 400);
            this.cardRecent.Name = "cardRecent";
            this.cardRecent.Controls.Add(this.dgvRecent);
            this.cardRecent.Controls.Add(this.lblRecentEmpty);
            this.cardRecent.Controls.Add(this.hdrRecent);

            this.dgvRecent.AutoGenerateColumns = false;
            this.dgvRecent.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dgvRecent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecent.Size = new System.Drawing.Size(300, 300);
            this.dgvRecent.Name = "dgvRecent";
            this.dgvRecent.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colRecentCode, this.colRecentTitle, this.colRecentStatus });
            this.dgvRecent.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRecent_CellClick);

            this.colRecentCode.DataPropertyName = "Code";
            this.colRecentCode.FillWeight = 30F;
            this.colRecentCode.HeaderText = "Mã";
            this.colRecentCode.MinimumWidth = 6;
            this.colRecentCode.ReadOnly = true;
            this.colRecentCode.Name = "colRecentCode";

            this.colRecentTitle.DataPropertyName = "Title";
            this.colRecentTitle.FillWeight = 42F;
            this.colRecentTitle.HeaderText = "Thiết bị";
            this.colRecentTitle.MinimumWidth = 6;
            this.colRecentTitle.ReadOnly = true;
            this.colRecentTitle.Name = "colRecentTitle";

            this.colRecentStatus.DataPropertyName = "Status";
            this.colRecentStatus.FillWeight = 28F;
            this.colRecentStatus.HeaderText = "Trạng thái";
            this.colRecentStatus.MinimumWidth = 6;
            this.colRecentStatus.ReadOnly = true;
            this.colRecentStatus.Name = "colRecentStatus";

            this.lblRecentEmpty.AutoSize = false;
            this.lblRecentEmpty.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRecentEmpty.ForeColor = System.Drawing.Color.FromArgb(120, 130, 145);
            this.lblRecentEmpty.Size = new System.Drawing.Size(300, 40);
            this.lblRecentEmpty.Text = "Không có yêu cầu bảo trì nào đang chờ xử lý.";
            this.lblRecentEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRecentEmpty.Visible = false;
            this.lblRecentEmpty.Name = "lblRecentEmpty";

            this.hdrRecent.Dock = System.Windows.Forms.DockStyle.Top;
            this.hdrRecent.LineY = 42;
            this.hdrRecent.Size = new System.Drawing.Size(200, 54);
            this.hdrRecent.Title = "Yêu cầu bảo trì gần đây";
            this.hdrRecent.Name = "hdrRecent";

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BackColor = System.Drawing.Color.FromArgb(233, 238, 243);
            this.Name = "DashboardControl";
            this.Size = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.pnlScroll);
            this.cardRecent.ResumeLayout(false);
            this.pnlTypesFilter.ResumeLayout(false);
            this.hdrTypes.ResumeLayout(false);
            this.cardTypes.ResumeLayout(false);
            this.cardStatus.ResumeLayout(false);
            this.tlpRow3.ResumeLayout(false);
            this.tlpRow2.ResumeLayout(false);
            this.tlpTiles.ResumeLayout(false);
            this.pnlBell.ResumeLayout(false);
            this.pnlRemindLeft.ResumeLayout(false);
            this.tlpRemind.ResumeLayout(false);
            this.cardRemind.ResumeLayout(false);
            this.tlpRight.ResumeLayout(false);
            this.hdrInfo.ResumeLayout(false);
            this.pnlAvatar.ResumeLayout(false);
            this.tlpInfo.ResumeLayout(false);
            this.cardInfo.ResumeLayout(false);
            this.tlpRow1.ResumeLayout(false);
            this.tlpRoot.ResumeLayout(false);
            this.pnlScroll.ResumeLayout(false);
            this.tlpRow3.PerformLayout();
            this.tlpRow2.PerformLayout();
            this.tlpTiles.PerformLayout();
            this.tlpRemind.PerformLayout();
            this.tlpRight.PerformLayout();
            this.tlpInfo.PerformLayout();
            this.tlpRow1.PerformLayout();
            this.tlpRoot.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlScroll;
        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.TableLayoutPanel tlpRow1;
        private SchoolFacilities.CardPanel cardInfo;
        private System.Windows.Forms.TableLayoutPanel tlpInfo;
        private System.Windows.Forms.Panel pnlAvatar;
        private SchoolFacilities.IconCircle icAvatar;
        private System.Windows.Forms.Label lnkBuildings;
        private SchoolFacilities.KeyValueList kvLeft;
        private SchoolFacilities.KeyValueList kvRight;
        private SchoolFacilities.SectionHeader hdrInfo;
        private System.Windows.Forms.Label lnkEditSchool;
        private System.Windows.Forms.TableLayoutPanel tlpRight;
        private SchoolFacilities.CardPanel cardRemind;
        private System.Windows.Forms.TableLayoutPanel tlpRemind;
        private System.Windows.Forms.Panel pnlRemindLeft;
        private System.Windows.Forms.Label lnkRemindMore;
        private System.Windows.Forms.Label lblRemindNumber;
        private System.Windows.Forms.Label lblRemindText;
        private System.Windows.Forms.Panel pnlBell;
        private SchoolFacilities.IconCircle icBell;
        private System.Windows.Forms.Label lblRemindCaption;
        private System.Windows.Forms.TableLayoutPanel tlpTiles;
        private SchoolFacilities.StatTile statTotal;
        private SchoolFacilities.StatTile statAttention;
        private System.Windows.Forms.TableLayoutPanel tlpRow2;
        private SchoolFacilities.ShortcutTile tileBuildings;
        private SchoolFacilities.ShortcutTile tileRooms;
        private SchoolFacilities.ShortcutTile tileTypes;
        private SchoolFacilities.ShortcutTile tileEquipment;
        private SchoolFacilities.ShortcutTile tileMaintenance;
        private SchoolFacilities.ShortcutTile tileReports;
        private SchoolFacilities.ShortcutTile tileLast;
        private System.Windows.Forms.TableLayoutPanel tlpRow3;
        private SchoolFacilities.CardPanel cardStatus;
        private SchoolFacilities.DonutChart donut;
        private SchoolFacilities.SectionHeader hdrStatus;
        private SchoolFacilities.CardPanel cardTypes;
        private SchoolFacilities.BarChart bars;
        private SchoolFacilities.SectionHeader hdrTypes;
        private System.Windows.Forms.Panel pnlTypesFilter;
        private System.Windows.Forms.ComboBox cboBuilding;
        private SchoolFacilities.CardPanel cardRecent;
        private System.Windows.Forms.DataGridView dgvRecent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecentCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecentTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecentStatus;
        private System.Windows.Forms.Label lblRecentEmpty;
        private SchoolFacilities.SectionHeader hdrRecent;
    }
}
