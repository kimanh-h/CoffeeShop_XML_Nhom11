using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ShopCafeXML.Class;

namespace ShopCafeXML.Forms
{
    public class MainForm : Form
    {
        readonly Color brown = Color.FromArgb(75, 48, 35);
        readonly Color brownLight = Color.FromArgb(105, 70, 51);
        readonly Color cream = Color.FromArgb(247, 244, 239);
        readonly Color ink = Color.FromArgb(48, 39, 33);
        readonly Color muted = Color.FromArgb(130, 119, 108);
        readonly Color accent = Color.FromArgb(184, 128, 78);
        readonly Color green = Color.FromArgb(55, 125, 91);
        TableLayoutPanel root, rightLayout;
        Panel sidebar, contentHost, topbar;
        Label pageTitle, dbState, info;
        DataGridView grid;
        TextBox search;
        string currentTable = "Mon";
        DataTable currentData;
        bool dbReady;
        readonly string[] allowedTables = { "Mon", "NhanVien", "KhachHang", "HoaDon", "ChiTietHoaDon" };

        public MainForm()
        {
            Text = "Mộc Coffee | Hệ thống quản lý";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1120, 720);
            BackColor = cream;
            Font = new Font("Segoe UI", 9.5f);
            BuildShell();
            Shown += (s, e) => { CheckDb(); ShowDashboard(); };
        }

        void BuildShell()
        {
            root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = cream, Margin = Padding.Empty };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 252));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);

            sidebar = new Panel { Dock = DockStyle.Fill, BackColor = brown, Padding = new Padding(0), AutoScroll = true };
            root.Controls.Add(sidebar, 0, 0);
            BuildSidebar();

            rightLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = cream, Margin = Padding.Empty };
            rightLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.Controls.Add(rightLayout, 1, 0);

            topbar = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(28, 0, 26, 0) };
            rightLayout.Controls.Add(topbar, 0, 0);
            pageTitle = new Label { Text = "Tổng quan", Dock = DockStyle.Left, Width = 430, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 19, FontStyle.Bold), ForeColor = ink };
            topbar.Controls.Add(pageTitle);
            var userPanel = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 420, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Padding = new Padding(0, 25, 0, 0), BackColor = Color.White };
            topbar.Controls.Add(userPanel);
            dbState = new Label { Text = "● Đang kiểm tra SQL", AutoSize = true, ForeColor = Color.DarkOrange, Font = new Font("Segoe UI", 9, FontStyle.Bold), Margin = new Padding(14, 4, 0, 0) };
            var user = new Label { Text = Session.DisplayName + "  ·  " + RoleName(Session.Role), AutoSize = true, ForeColor = muted, Font = new Font("Segoe UI", 9, FontStyle.Bold), Margin = new Padding(14, 4, 0, 0) };
            userPanel.Controls.Add(dbState); userPanel.Controls.Add(user);

            contentHost = new Panel { Dock = DockStyle.Fill, BackColor = cream, Padding = new Padding(28, 22, 28, 24), AutoScroll = true };
            rightLayout.Controls.Add(contentHost, 0, 1);
        }

        void BuildSidebar()
        {
            var sideLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = brown, Margin = Padding.Empty };
            sideLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            sideLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
            sideLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            sideLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            sidebar.Controls.Add(sideLayout);
            var brand = new Panel { Dock = DockStyle.Fill, BackColor = brown };
            brand.Controls.Add(new Label { Text = "MỘC COFFEE", ForeColor = Color.White, Font = new Font("Georgia", 20, FontStyle.Bold), AutoSize = true, Location = new Point(23, 27) });
            brand.Controls.Add(new Label { Text = "COFFEE SHOP MANAGEMENT", ForeColor = Color.FromArgb(220, 194, 170), Font = new Font("Segoe UI", 8, FontStyle.Bold), AutoSize = true, Location = new Point(26, 67) });
            sideLayout.Controls.Add(brand, 0, 0);
            var navScroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = brown };
            sideLayout.Controls.Add(navScroll, 0, 1);
            var nav = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = brown, Padding = new Padding(10, 12, 10, 18) };
            navScroll.Controls.Add(nav);
            AddNav(nav, "⌂", "Tổng quan", ShowDashboard);
            AddNav(nav, "＋", "Bán hàng / Tạo hóa đơn", OpenSale);
            AddSection(nav, "QUẢN LÝ CỬA HÀNG");
            if (Session.IsAdmin || Session.IsManager)
            {
                AddNav(nav, "☕", "Quản lý món", () => ShowTable("Mon"));
                AddNav(nav, "♙", "Nhân viên", () => ShowTable("NhanVien"));
                AddNav(nav, "♡", "Khách hàng", () => ShowTable("KhachHang"));
            }
            AddNav(nav, "▤", "Hóa đơn", () => ShowTable("HoaDon"));
            if (Session.IsAdmin || Session.IsManager) AddNav(nav, "≡", "Chi tiết hóa đơn", () => ShowTable("ChiTietHoaDon"));
            if (Session.IsAdmin) AddNav(nav, "⚙", "Tài khoản & phân quyền", OpenAccounts);
            AddSection(nav, "KHÔNG GIAN XML");
            AddNav(nav, "⇩", "Xuất XML / XSD", ExportCurrent);
            AddNav(nav, "✓", "Kiểm tra XSD", ValidateCurrent);
            AddNav(nav, "▧", "Báo cáo XSLT / HTML", HtmlCurrent);
            if (Session.IsAdmin || Session.IsManager)
            {
                AddNav(nav, "↻", "Đồng bộ XML → SQL", ImportCurrent);
                AddNav(nav, "◉", "Xuất RSS", ExportRss);
            }
            var foot = new Label { Text = "© 2026 MỘC COFFEE  •  XML EDITION", ForeColor = Color.FromArgb(201, 178, 158), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 7.5f, FontStyle.Bold) };
            sideLayout.Controls.Add(foot, 0, 2);
        }

        void AddSection(FlowLayoutPanel nav, string text)
        {
            nav.Controls.Add(new Label { Text = text, Width = 222, Height = 34, TextAlign = ContentAlignment.BottomLeft, ForeColor = Color.FromArgb(210, 179, 151), Font = new Font("Segoe UI", 8, FontStyle.Bold), Padding = new Padding(10, 0, 0, 6), Margin = new Padding(0, 8, 0, 2) });
        }
        void AddNav(FlowLayoutPanel nav, string icon, string text, Action action)
        {
            var b = new Button { Text = "  " + icon + "     " + text, Width = 226, Height = 43, TextAlign = ContentAlignment.MiddleLeft, FlatStyle = FlatStyle.Flat, BackColor = brown, ForeColor = Color.FromArgb(246, 239, 232), Font = new Font("Segoe UI", 9.5f), Cursor = Cursors.Hand, Margin = new Padding(0, 2, 0, 2) };
            b.FlatAppearance.BorderSize = 0; b.FlatAppearance.MouseOverBackColor = brownLight; b.Click += (s, e) => action(); nav.Controls.Add(b);
        }
        string RoleName(string role) { return role == "ADMIN" ? "Quản trị viên" : role == "QUANLY" ? "Quản lý" : "Nhân viên"; }
        void CheckDb()
        {
            string message; dbReady = Db.Test(out message);
            dbState.Text = dbReady ? "● SQL Server đã kết nối" : "● Chưa kết nối SQL Server";
            dbState.ForeColor = dbReady ? green : Color.Firebrick;
        }
        void ResetPage(string title)
        {
            contentHost.Controls.Clear(); pageTitle.Text = title; currentData = null; grid = null; info = null;
        }
        Label TextLabel(string text, int size, FontStyle style, Color color)
        { return new Label { Text = text, AutoSize = true, Font = new Font("Segoe UI", size, style), ForeColor = color }; }
        Panel WhiteCard()
        { return new Panel { BackColor = Color.White, Margin = new Padding(7), Padding = new Padding(16), Dock = DockStyle.Fill }; }

        void ShowDashboard()
        {
            ResetPage("Tổng quan");
            var layout = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 1, RowCount = 4, BackColor = cream, GrowStyle = TableLayoutPanelGrowStyle.AddRows };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 205));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 145));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 245));
            contentHost.Controls.Add(layout);
            var welcome = new Panel { Dock = DockStyle.Fill, BackColor = cream };
            welcome.Controls.Add(new Label { Text = "Xin chào, " + Session.DisplayName + "!", AutoSize = true, Font = new Font("Segoe UI", 17, FontStyle.Bold), ForeColor = ink, Location = new Point(5, 2) });
            welcome.Controls.Add(new Label { Text = "Chúc bạn một ngày làm việc hiệu quả tại Mộc Coffee.", AutoSize = true, Font = new Font("Segoe UI", 9.5f), ForeColor = muted, Location = new Point(7, 31) });
            layout.Controls.Add(welcome, 0, 0);

            var hero = new Panel { Dock = DockStyle.Fill, Margin = new Padding(5, 4, 5, 10), BackColor = brown, Height = 195 };
            var heroImage = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.StretchImage, Image = LoadBanner() };
            hero.Controls.Add(heroImage);
            var shade = new Panel { Dock = DockStyle.Left, Width = 470, BackColor = Color.FromArgb(247, 244, 239) };
            hero.Controls.Add(shade);
            shade.Controls.Add(new Label { Text = "MỘC COFFEE", AutoSize = true, Font = new Font("Georgia", 22, FontStyle.Bold), ForeColor = brown, Location = new Point(24, 32) });
            shade.Controls.Add(new Label { Text = "Một tách cà phê ngon – một ngày trọn vẹn.", AutoSize = true, Font = new Font("Segoe UI", 10), ForeColor = ink, Location = new Point(27, 76) });
            var quick = new Button { Text = "＋  TẠO HÓA ĐƠN", Location = new Point(25, 116), Size = new Size(174, 42), BackColor = green, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
            quick.FlatAppearance.BorderSize = 0; quick.Click += (s, e) => OpenSale(); shade.Controls.Add(quick);
            layout.Controls.Add(hero, 0, 1);

            var stats = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, BackColor = cream, Margin = new Padding(0) };
            for (int i = 0; i < 4; i++) stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            layout.Controls.Add(stats, 0, 2);
            decimal menuCount = 0, staffCount = 0, customerCount = 0, revenue = 0;
            if (dbReady)
            {
                try { menuCount = Convert.ToDecimal(Db.Scalar("SELECT COUNT(*) FROM Mon")); } catch { }
                try { staffCount = Convert.ToDecimal(Db.Scalar("SELECT COUNT(*) FROM NhanVien")); } catch { }
                try { customerCount = Convert.ToDecimal(Db.Scalar("SELECT COUNT(*) FROM KhachHang")); } catch { }
                try { revenue = Convert.ToDecimal(Session.IsStaff ? Db.Scalar("SELECT ISNULL(SUM(TongTien),0) FROM HoaDon WHERE ID_NhanVien=@id", new SqlParameter("@id", (object)Session.EmployeeId ?? DBNull.Value)) : Db.Scalar("SELECT ISNULL(SUM(TongTien),0) FROM HoaDon")); } catch { }
            }
            AddStat(stats, "DANH MỤC MÓN", dbReady ? menuCount.ToString("N0") : "—", "Sản phẩm đang kinh doanh", "☕", 0);
            AddStat(stats, "NHÂN SỰ", dbReady ? staffCount.ToString("N0") : "—", "Hồ sơ nhân viên", "♙", 1);
            AddStat(stats, "KHÁCH HÀNG", dbReady ? customerCount.ToString("N0") : "—", "Khách hàng thành viên", "♡", 2);
            AddStat(stats, "DOANH THU", dbReady ? revenue.ToString("N0") + " đ" : "—", "Tổng theo hóa đơn", "₫", 3);

            var bottom = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = cream, Margin = new Padding(0) };
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56)); bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44));
            layout.Controls.Add(bottom, 0, 3);
            var actions = WhiteCard(); bottom.Controls.Add(actions, 0, 0);
            actions.Controls.Add(new Label { Text = "TRUY CẬP NHANH", AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = brown, Location = new Point(18, 16) });
            AddQuickAction(actions, "Quản lý món", "Thêm mới, cập nhật giá và danh mục", 18, 55, () => ShowTable("Mon"));
            AddQuickAction(actions, "Khách hàng", "Theo dõi thông tin và điểm tích lũy", 18, 112, () => ShowTable("KhachHang"));
            AddQuickAction(actions, "Không gian XML", "Xuất XML, kiểm tra XSD và tạo HTML", 18, 169, ExportCurrent);
            var recent = WhiteCard(); bottom.Controls.Add(recent, 1, 0);
            recent.Controls.Add(new Label { Text = "HOẠT ĐỘNG GẦN ĐÂY", AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = brown, Location = new Point(18, 16) });
            var recentGrid = new DataGridView { Location = new Point(14, 48), Size = new Size(440, 170), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None };
            StyleGrid(recentGrid); recent.Controls.Add(recentGrid);
            if (dbReady)
            {
                try
                {
                    string recentSql = "SELECT TOP 5 ID_HoaDon AS [Mã hóa đơn], CONVERT(varchar(16),NgayLap,103) AS [Ngày lập], TongTien AS [Tổng tiền] FROM HoaDon " + (Session.IsStaff ? "WHERE ID_NhanVien=@id " : "") + "ORDER BY NgayLap DESC";
                    recentGrid.DataSource = Session.IsStaff ? Db.Query(recentSql, new SqlParameter("@id", (object)Session.EmployeeId ?? DBNull.Value)) : Db.Query(recentSql);
                }
                catch { }
            }
            if (!dbReady) contentHost.Controls.Add(new Label { Text = "Không kết nối được SQL Server. Hãy kiểm tra App.config và trạng thái dịch vụ SQL Server.", AutoSize = true, ForeColor = Color.Firebrick, Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(8, 12) });
        }
        Image LoadBanner()
        {
            try { string p = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "cafe-banner.png"); return File.Exists(p) ? Image.FromFile(p) : null; }
            catch { return null; }
        }
        void AddStat(TableLayoutPanel host, string title, string value, string note, string symbol, int col)
        {
            var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(5, 4, 5, 5), Padding = new Padding(15) };
            host.Controls.Add(card, col, 0);
            card.Controls.Add(new Label { Text = symbol, AutoSize = true, Font = new Font("Segoe UI Symbol", 22), ForeColor = accent, Location = new Point(15, 16) });
            card.Controls.Add(new Label { Text = title, AutoSize = true, Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = muted, Location = new Point(62, 18) });
            card.Controls.Add(new Label { Text = value, AutoSize = true, Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = ink, Location = new Point(62, 42) });
            card.Controls.Add(new Label { Text = note, AutoSize = true, Font = new Font("Segoe UI", 8), ForeColor = muted, Location = new Point(62, 88) });
        }
        void AddQuickAction(Panel panel, string title, string note, int x, int y, Action action)
        {
            var b = new Button { Text = "›  " + title + "\r\n     " + note, TextAlign = ContentAlignment.MiddleLeft, Location = new Point(x, y), Size = new Size(470, 48), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(250, 247, 243), ForeColor = ink, Font = new Font("Segoe UI", 9), Cursor = Cursors.Hand, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            b.FlatAppearance.BorderColor = Color.FromArgb(238, 229, 219); b.Click += (s, e) => action(); panel.Controls.Add(b);
        }

        void ShowTable(string table)
        {
            if (!allowedTables.Contains(table)) return;
            currentTable = table; ResetPage("Quản lý " + Vietnamese(table));
            var page = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = cream, Margin = Padding.Empty };
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); page.RowStyles.Add(new RowStyle(SizeType.Absolute, 58)); page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            contentHost.Controls.Add(page);
            var intro = new Panel { Dock = DockStyle.Fill, BackColor = cream };
            intro.Controls.Add(new Label { Text = "Danh sách " + Vietnamese(table) + " trong hệ thống Mộc Coffee", AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = ink, Location = new Point(2, 5) });
            intro.Controls.Add(new Label { Text = "Dữ liệu được đọc từ SQL Server và tự động sao lưu sang XML khi tải lại.", AutoSize = true, Font = new Font("Segoe UI", 8.5f), ForeColor = muted, Location = new Point(3, 29) });
            page.Controls.Add(intro, 0, 0);

            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, BackColor = cream, Padding = new Padding(0, 7, 0, 5), AutoScroll = true };
            page.Controls.Add(toolbar, 0, 1);
            search = new TextBox { Width = 260, Height = 34, Font = new Font("Segoe UI", 10), Margin = new Padding(2, 4, 7, 0) };
            search.TextChanged += (s, e) => FilterGrid(); toolbar.Controls.Add(search);
            AddToolbarButton(toolbar, "⌕  Tìm kiếm", accent, () => FilterGrid());
            AddToolbarButton(toolbar, "↻  Tải lại", brownLight, () => LoadTable(table));
            bool canManage = (Session.IsAdmin || Session.IsManager) && (table == "Mon" || table == "NhanVien" || table == "KhachHang");
            if (canManage)
            {
                AddToolbarButton(toolbar, "＋  Thêm mới", green, AddRecord);
                AddToolbarButton(toolbar, "✎  Sửa", Color.FromArgb(92, 112, 139), EditRecord);
                AddToolbarButton(toolbar, "⌫  Xóa", Color.FromArgb(166, 76, 64), DeleteRecord);
            }
            else
            {
                var note = new Label { Text = table == "HoaDon" ? "Hóa đơn được tạo tại màn hình Bán hàng để bảo đảm đầy đủ chi tiết." : "Chi tiết hóa đơn được tạo tự động khi hoàn tất bán hàng.", AutoSize = true, ForeColor = muted, Font = new Font("Segoe UI", 8.5f), Margin = new Padding(10, 12, 0, 0) };
                toolbar.Controls.Add(note);
            }

            var gridPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(1), Margin = new Padding(2, 2, 2, 0) };
            page.Controls.Add(gridPanel, 0, 2);
            grid = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, RowHeadersVisible = false, AutoGenerateColumns = true, RowTemplate = { Height = 38 } };
            StyleGrid(grid); grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0 && canManage) EditRecord(); };
            gridPanel.Controls.Add(grid);
            info = new Label { Dock = DockStyle.Bottom, Height = 26, ForeColor = muted, BackColor = cream, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 8) };
            gridPanel.Controls.Add(info); info.BringToFront();
            LoadTable(table);
        }
        void AddToolbarButton(FlowLayoutPanel panel, string text, Color color, Action action)
        {
            var b = new Button { Text = text, Width = text.Contains("Thêm") ? 112 : 98, Height = 34, BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), Cursor = Cursors.Hand, Margin = new Padding(4, 2, 3, 0) };
            b.FlatAppearance.BorderSize = 0; b.Click += (s, e) => action(); panel.Controls.Add(b);
        }
        void StyleGrid(DataGridView g)
        {
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = brown;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            g.ColumnHeadersHeight = 42;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            g.DefaultCellStyle.ForeColor = ink;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 226, 213);
            g.DefaultCellStyle.SelectionForeColor = ink;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 248, 245);
            g.RowTemplate.Height = 36;
        }
        string Vietnamese(string table)
        {
            switch (table) { case "Mon": return "món"; case "NhanVien": return "nhân viên"; case "KhachHang": return "khách hàng"; case "HoaDon": return "hóa đơn"; default: return "chi tiết hóa đơn"; }
        }
        void LoadTable(string table)
        {
            try
            {
                if (!dbReady) CheckDb();
                if (!dbReady) throw new Exception("Chưa kết nối SQL Server. Kiểm tra App.config và SQL Server Service.");
                string sql = "SELECT * FROM dbo.[" + table + "]";
                DataTable dt;
                if (Session.IsStaff && table == "HoaDon") dt = Db.Query(sql + " WHERE ID_NhanVien=@staff ORDER BY NgayLap DESC", new SqlParameter("@staff", (object)Session.EmployeeId ?? DBNull.Value));
                else dt = Db.Query(sql);
                XmlService.Export(dt, table);
                currentData = XmlService.Read(table);
                if (grid != null) grid.DataSource = currentData;
                if (info != null) info.Text = "  " + currentData.Rows.Count + " bản ghi     •     XML: Data/" + table + ".xml     •     XSD: Data/" + table + ".xsd";
            }
            catch (Exception ex)
            {
                if (grid != null) grid.DataSource = null;
                if (info != null) info.Text = "Không tải được dữ liệu.";
                MessageBox.Show("Không thể tải dữ liệu " + table + ".\r\n" + ex.Message, "Mộc Coffee", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        void FilterGrid()
        {
            if (currentData == null || grid == null) return;
            string q = search == null ? "" : search.Text.Trim();
            if (q.Length == 0) { grid.DataSource = currentData; return; }
            var view = new DataView(currentData);
            string safe = q.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]");
            string[] columns = currentData.Columns.Cast<DataColumn>().Where(c => c.DataType == typeof(string) || c.DataType == typeof(int) || c.DataType == typeof(decimal) || c.DataType == typeof(double) || c.DataType == typeof(DateTime)).Select(c => "CONVERT([" + c.ColumnName + "], 'System.String') LIKE '%" + safe + "%'").ToArray();
            try { view.RowFilter = string.Join(" OR ", columns); grid.DataSource = view; } catch { grid.DataSource = currentData; }
        }
        string[] Fields()
        {
            switch (currentTable)
            {
                case "Mon": return new[] { "TenMon", "Gia", "LoaiMon" };
                case "NhanVien": return new[] { "TenNhanVien", "ChucVu" };
                case "KhachHang": return new[] { "TenKhachHang", "SoDienThoai", "DiemTichLuy" };
                default: return new string[0];
            }
        }
        string IdField() { return currentTable == "Mon" ? "ID_Mon" : currentTable == "NhanVien" ? "ID_NhanVien" : "ID_KhachHang"; }
        void AddRecord()
        {
            using (var dialog = new RecordDialog(currentTable, Fields(), null))
                if (dialog.ShowDialog(this) == DialogResult.OK) SaveRecord(dialog.Values, null);
        }
        void EditRecord()
        {
            if (grid == null || grid.CurrentRow == null || grid.CurrentRow.DataBoundItem == null) { MessageBox.Show("Vui lòng chọn bản ghi cần sửa."); return; }
            var view = grid.CurrentRow.DataBoundItem as DataRowView;
            if (view == null) return;
            DataRow row = view.Row;
            using (var dialog = new RecordDialog(currentTable, Fields(), row))
                if (dialog.ShowDialog(this) == DialogResult.OK) SaveRecord(dialog.Values, Convert.ToInt32(row[IdField()]));
        }
        void SaveRecord(System.Collections.Generic.Dictionary<string, string> values, int? id)
        {
            try
            {
                string sql; SqlParameter[] parameters;
                if (currentTable == "Mon")
                {
                    sql = id.HasValue ? "UPDATE dbo.Mon SET TenMon=@name,Gia=@price,LoaiMon=@category WHERE ID_Mon=@id" : "INSERT dbo.Mon(TenMon,Gia,LoaiMon) VALUES(@name,@price,@category)";
                    parameters = new[] { new SqlParameter("@name", values["TenMon"]), new SqlParameter("@price", decimal.Parse(values["Gia"], System.Globalization.CultureInfo.CurrentCulture)), new SqlParameter("@category", values["LoaiMon"]) };
                }
                else if (currentTable == "NhanVien")
                {
                    sql = id.HasValue ? "UPDATE dbo.NhanVien SET TenNhanVien=@name,ChucVu=@role WHERE ID_NhanVien=@id" : "INSERT dbo.NhanVien(TenNhanVien,ChucVu,MatKhau) VALUES(@name,@role,N'123456')";
                    parameters = new[] { new SqlParameter("@name", values["TenNhanVien"]), new SqlParameter("@role", values["ChucVu"]) };
                }
                else
                {
                    sql = id.HasValue ? "UPDATE dbo.KhachHang SET TenKhachHang=@name,SoDienThoai=@phone,DiemTichLuy=@points WHERE ID_KhachHang=@id" : "INSERT dbo.KhachHang(TenKhachHang,SoDienThoai,DiemTichLuy) VALUES(@name,@phone,@points)";
                    parameters = new[] { new SqlParameter("@name", values["TenKhachHang"]), new SqlParameter("@phone", values["SoDienThoai"]), new SqlParameter("@points", int.Parse(values["DiemTichLuy"])) };
                }
                if (id.HasValue) parameters = parameters.Concat(new[] { new SqlParameter("@id", id.Value) }).ToArray();
                Db.Execute(sql, parameters);
                LoadTable(currentTable);
                MessageBox.Show("Đã lưu dữ liệu vào SQL Server và tạo lại tệp XML tương ứng.", "Lưu thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Không thể lưu dữ liệu.\r\n" + ex.Message, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        void DeleteRecord()
        {
            if (grid == null || grid.CurrentRow == null || grid.CurrentRow.DataBoundItem == null) { MessageBox.Show("Vui lòng chọn bản ghi cần xóa."); return; }
            var view = grid.CurrentRow.DataBoundItem as DataRowView; if (view == null) return;
            int id = Convert.ToInt32(view.Row[IdField()]);
            if (MessageBox.Show("Bạn chắc chắn muốn xóa " + Vietnamese(currentTable) + " có mã #" + id + "?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try { Db.Execute("DELETE FROM dbo.[" + currentTable + "] WHERE [" + IdField() + "]=@id", new SqlParameter("@id", id)); LoadTable(currentTable); }
            catch (Exception ex) { MessageBox.Show("Không thể xóa bản ghi. Nếu dữ liệu đang được hóa đơn hoặc tài khoản tham chiếu, hãy xử lý liên kết liên quan trước.\r\n" + ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        void OpenSale()
        {
            try { using (var form = new SaleForm()) if (form.ShowDialog(this) == DialogResult.OK) { CheckDb(); ShowDashboard(); } }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Bán hàng", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        void OpenAccounts() { using (var form = new AccountManagerForm()) form.ShowDialog(this); }
        void ExportCurrent()
        {
            try { var dt = Db.Query("SELECT * FROM dbo.[" + currentTable + "]"); XmlService.Export(dt, currentTable); currentData = XmlService.Read(currentTable); MessageBox.Show("Đã xuất thành công:\r\nData/" + currentTable + ".xml\r\nData/" + currentTable + ".xsd", "Xuất XML / XSD", MessageBoxButtons.OK, MessageBoxIcon.Information); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Xuất XML", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        void ValidateCurrent()
        {
            try { string result; bool ok = XmlService.Validate(currentTable, out result); MessageBox.Show(result, "Kiểm tra XSD", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        void HtmlCurrent()
        {
            try { if (!File.Exists(XmlService.PathFor(currentTable))) ExportCurrent(); var path = XmlService.TransformToHtml(currentTable); Process.Start(new ProcessStartInfo(path) { UseShellExecute = true }); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Báo cáo XSLT", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        void ImportCurrent()
        {
            try { int count = XmlService.ImportToDatabase(currentTable); LoadTable(currentTable); MessageBox.Show("Đã đồng bộ " + count + " bản ghi từ XML vào SQL Server.", "Đồng bộ XML → SQL", MessageBoxButtons.OK, MessageBoxIcon.Information); }
            catch (Exception ex) { MessageBox.Show("Không thể đồng bộ XML.\r\n" + ex.Message, "Đồng bộ XML", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        void ExportRss()
        {
            try { string path = XmlService.CreateRssFeed(); Process.Start(new ProcessStartInfo(path) { UseShellExecute = true }); MessageBox.Show("Đã tạo RSS 2.0 tại:\r\n" + path, "Xuất RSS", MessageBoxButtons.OK, MessageBoxIcon.Information); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "RSS", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
