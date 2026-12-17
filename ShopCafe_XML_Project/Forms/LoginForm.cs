using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ShopCafeXML.Class;

namespace ShopCafeXML.Forms
{
    public class LoginForm : Form
    {
        TextBox user, pass; Label status;
        public LoginForm()
        {
            Text = "Đăng nhập · Mộc Coffee"; StartPosition = FormStartPosition.CenterScreen; Size = new Size(920, 600); FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false; BackColor = Color.FromArgb(248, 245, 240); Font = new Font("Segoe UI", 10);
            var left = new Panel { Dock = DockStyle.Left, Width = 390, BackColor = Color.FromArgb(67, 43, 31) }; Controls.Add(left);
            left.Controls.Add(new Label { Text = "MỘC\nCOFFEE", ForeColor = Color.White, Font = new Font("Georgia", 35, FontStyle.Bold), AutoSize = true, Location = new Point(58, 150) });
            left.Controls.Add(new Label { Text = "A little pause, a better day.", ForeColor = Color.FromArgb(224, 198, 173), Font = new Font("Segoe UI", 12), AutoSize = true, Location = new Point(62, 265) });
            left.Controls.Add(new Label { Text = "COFFEE SHOP MANAGEMENT", ForeColor = Color.FromArgb(224,198,173), Font = new Font("Segoe UI", 8, FontStyle.Bold), AutoSize = true, Location = new Point(62, 310) });
            var panel = new Panel { Location = new Point(440, 58), Size = new Size(420, 455), BackColor = Color.White }; Controls.Add(panel);
            panel.Controls.Add(new Label { Text = "Chào mừng trở lại", Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = Color.FromArgb(55, 42, 34), AutoSize = true, Location = new Point(35, 35) });
            panel.Controls.Add(new Label { Text = "Đăng nhập bằng tài khoản được cấp", ForeColor = Color.Gray, AutoSize = true, Location = new Point(38, 82) });
            panel.Controls.Add(MakeLabel("TÀI KHOẢN", 40, 140)); user = MakeInput(40, 166); panel.Controls.Add(user);
            panel.Controls.Add(MakeLabel("MẬT KHẨU", 40, 232)); pass = MakeInput(40, 258); pass.PasswordChar = '●'; panel.Controls.Add(pass);
            var login = MakeButton("ĐĂNG NHẬP HỆ THỐNG", 40, 325, 330, 48); login.Click += (s, e) => DoLogin(); panel.Controls.Add(login);
            status = new Label { Text = "Tài khoản demo: admin / 123456", ForeColor = Color.Gray, AutoSize = true, Location = new Point(40, 395) }; panel.Controls.Add(status);
            AcceptButton = login;
        }
        Label MakeLabel(string t, int x, int y) { return new Label { Text = t, Location = new Point(x, y), AutoSize = true, ForeColor = Color.FromArgb(95, 76, 64), Font = new Font("Segoe UI", 9, FontStyle.Bold) }; }
        TextBox MakeInput(int x, int y) { return new TextBox { Location = new Point(x, y), Width = 330, Height = 36, Font = new Font("Segoe UI", 12), BorderStyle = BorderStyle.FixedSingle }; }
        Button MakeButton(string t, int x, int y, int w, int h) { return new Button { Text = t, Location = new Point(x, y), Size = new Size(w, h), BackColor = Color.FromArgb(126, 79, 51), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand }; }
        void DoLogin()
        {
            if (string.IsNullOrWhiteSpace(user.Text) || string.IsNullOrEmpty(pass.Text)) { status.Text = "Vui lòng nhập đầy đủ tài khoản và mật khẩu."; return; }
            try
            {
                var dt = Db.Query("SELECT TOP 1 t.ID_TaiKhoan,t.TenDangNhap,t.VaiTro,t.ID_NhanVien,ISNULL(n.TenNhanVien,t.TenDangNhap) AS TenHienThi FROM TaiKhoan t LEFT JOIN NhanVien n ON t.ID_NhanVien=n.ID_NhanVien WHERE t.TenDangNhap=@u AND t.MatKhauHash=@p AND t.TrangThai=1",
                    new SqlParameter("@u", user.Text.Trim()), new SqlParameter("@p", PasswordHasher.Hash(pass.Text)));
                if (dt.Rows.Count == 0) { status.Text = "Thông tin đăng nhập không chính xác hoặc tài khoản đã khóa."; return; }
                var r = dt.Rows[0]; Session.AccountId = Convert.ToInt32(r["ID_TaiKhoan"]); Session.UserName = Convert.ToString(r["TenDangNhap"]); Session.Role = Convert.ToString(r["VaiTro"]); Session.DisplayName = Convert.ToString(r["TenHienThi"]); Session.EmployeeId = r.IsNull("ID_NhanVien") ? (int?)null : Convert.ToInt32(r["ID_NhanVien"]);
                var f = new MainForm(); f.FormClosed += (s, e) => { Session.Clear(); Close(); }; Hide(); f.Show();
            }
            catch (Exception ex) { status.Text = "Không thể đăng nhập. Hãy chạy SQL_Setup.sql trước."; MessageBox.Show(ex.Message, "Kết nối cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
