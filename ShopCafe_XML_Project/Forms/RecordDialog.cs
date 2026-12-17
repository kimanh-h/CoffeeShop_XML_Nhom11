using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace ShopCafeXML.Forms
{
    public class RecordDialog : Form
    {
        readonly Dictionary<string, Control> inputs = new Dictionary<string, Control>();
        readonly Color brown = Color.FromArgb(75, 48, 35);
        readonly Color cream = Color.FromArgb(248, 245, 240);
        public Dictionary<string, string> Values { get; private set; }

        public RecordDialog(string table, string[] fields, DataRow row)
        {
            Text = row == null ? "Thêm mới dữ liệu · Mộc Coffee" : "Chỉnh sửa dữ liệu · Mộc Coffee";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = false;
            BackColor = cream; Font = new Font("Segoe UI", 9.5f);
            Width = 560; Height = Math.Max(360, 190 + fields.Length * 82);

            var heading = new Panel { Dock = DockStyle.Top, Height = 88, BackColor = brown };
            heading.Controls.Add(new Label { Text = row == null ? "THÊM MỚI " + table.ToUpper() : "CẬP NHẬT " + table.ToUpper(), AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 16, FontStyle.Bold), Location = new Point(24, 18) });
            heading.Controls.Add(new Label { Text = "Nhập thông tin bên dưới rồi chọn Lưu dữ liệu.", AutoSize = true, ForeColor = Color.FromArgb(224, 205, 187), Font = new Font("Segoe UI", 9), Location = new Point(26, 51) });
            var body = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(24, 18, 24, 10), BackColor = cream };
            var footer = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(18, 12, 18, 12) };
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Margin = Padding.Empty };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            layout.Controls.Add(heading, 0, 0); layout.Controls.Add(body, 0, 1); layout.Controls.Add(footer, 0, 2);
            Controls.Add(layout);

            int y = 12;
            foreach (string field in fields)
            {
                body.Controls.Add(new Label { Text = Friendly(field), AutoSize = true, ForeColor = Color.FromArgb(91, 76, 65), Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(4, y) });
                Control control;
                if (field == "LoaiMon" || field == "ChucVu")
                {
                    var combo = new ComboBox { Location = new Point(4, y + 24), Width = 465, Height = 34, DropDownStyle = ComboBoxStyle.DropDown };
                    if (field == "LoaiMon") combo.Items.AddRange(new object[] { "Cà phê", "Trà", "Đồ uống", "Bánh ngọt", "Đồ ăn", "Khác" });
                    else combo.Items.AddRange(new object[] { "Quản lý", "Nhân viên", "Thu ngân", "Pha chế" });
                    combo.Text = row == null ? DefaultValue(field) : Convert.ToString(row[field]);
                    control = combo;
                }
                else
                {
                    var text = new TextBox { Location = new Point(4, y + 24), Width = 465, Height = 34, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle, Text = row == null ? DefaultValue(field) : Convert.ToString(row[field]) };
                    control = text;
                }
                inputs[field] = control; body.Controls.Add(control); y += 82;
            }
            var save = new Button { Text = "LƯU DỮ LIỆU", Size = new Size(160, 42), Dock = DockStyle.Right, BackColor = Color.FromArgb(55, 125, 91), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
            save.FlatAppearance.BorderSize = 0; save.Click += (s, e) => Save(); footer.Controls.Add(save);
            var cancel = new Button { Text = "HỦY", Size = new Size(110, 42), Dock = DockStyle.Right, BackColor = Color.FromArgb(235, 230, 224), ForeColor = brown, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), DialogResult = DialogResult.Cancel, Cursor = Cursors.Hand, Margin = new Padding(0, 0, 10, 0) };
            cancel.FlatAppearance.BorderSize = 0; footer.Controls.Add(cancel); AcceptButton = save; CancelButton = cancel;
        }

        string Friendly(string field)
        {
            switch (field)
            {
                case "TenMon": return "Tên món *";
                case "Gia": return "Giá bán (VNĐ) *";
                case "LoaiMon": return "Danh mục món *";
                case "TenNhanVien": return "Họ và tên nhân viên *";
                case "ChucVu": return "Chức vụ *";
                case "TenKhachHang": return "Tên khách hàng *";
                case "SoDienThoai": return "Số điện thoại *";
                case "DiemTichLuy": return "Điểm tích lũy *";
                default: return field;
            }
        }
        string DefaultValue(string field)
        {
            if (field == "Gia" || field == "DiemTichLuy") return "0";
            if (field == "LoaiMon") return "Cà phê";
            if (field == "ChucVu") return "Nhân viên";
            return "";
        }
        void Save()
        {
            Values = new Dictionary<string, string>();
            foreach (var item in inputs)
            {
                string value = item.Value is ComboBox ? ((ComboBox)item.Value).Text.Trim() : item.Value.Text.Trim();
                if (string.IsNullOrWhiteSpace(value)) { MessageBox.Show("Vui lòng nhập " + Friendly(item.Key) + ".", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning); item.Value.Focus(); return; }
                Values[item.Key] = value;
            }
            decimal money = 0; int number;
            if (Values.ContainsKey("Gia") && (!TryDecimal(Values["Gia"], out money) || money < 0)) { MessageBox.Show("Giá bán phải là số hợp lệ và không âm."); return; }
            if (Values.ContainsKey("DiemTichLuy") && (!int.TryParse(Values["DiemTichLuy"], out number) || number < 0)) { MessageBox.Show("Điểm tích lũy phải là số nguyên không âm."); return; }
            if (Values.ContainsKey("SoDienThoai"))
            {
                string phone = Values["SoDienThoai"].Replace(" ", "").Replace("-", "");
                if (phone.Length < 9 || phone.Length > 15) { MessageBox.Show("Số điện thoại cần có từ 9 đến 15 chữ số."); return; }
                foreach (char ch in phone) if (!char.IsDigit(ch)) { MessageBox.Show("Số điện thoại chỉ được chứa chữ số."); return; }
                Values["SoDienThoai"] = phone;
            }
            if (Values.ContainsKey("Gia")) Values["Gia"] = money.ToString(CultureInfo.InvariantCulture);
            DialogResult = DialogResult.OK; Close();
        }
        bool TryDecimal(string value, out decimal number)
        {
            return decimal.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out number) || decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out number);
        }
    }
}
