using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ShopCafeXML.Class;

namespace ShopCafeXML.Forms
{
    public class SaleForm : Form
    {
        ComboBox menu, customer;
        NumericUpDown qty;
        DataGridView grid;
        Label totalLabel;
        DataTable cart;
        readonly Color brown = Color.FromArgb(75, 48, 35);
        readonly Color cream = Color.FromArgb(248, 245, 240);
        readonly Color green = Color.FromArgb(55, 125, 91);

        public SaleForm()
        {
            Text = "Bán hàng · Mộc Coffee"; StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1080, 740); MinimumSize = new Size(920, 650); BackColor = cream; Font = new Font("Segoe UI", 9.5f);
            cart = new DataTable(); cart.Columns.Add("ID_Mon", typeof(int)); cart.Columns.Add("Món", typeof(string)); cart.Columns.Add("Đơn giá", typeof(decimal)); cart.Columns.Add("Số lượng", typeof(int)); cart.Columns.Add("Thành tiền", typeof(decimal));
            Build(); LoadChoices(); BindCart();
        }
        void Build()
        {
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = cream, Padding = new Padding(18) };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 132));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
            Controls.Add(root);

            var header = new Panel { Dock = DockStyle.Fill, BackColor = brown, Padding = new Padding(20, 12, 20, 10) };
            header.Controls.Add(new Label { Text = "TẠO ĐƠN HÀNG MỚI", AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 19, FontStyle.Bold), Location = new Point(18, 12) });
            header.Controls.Add(new Label { Text = "Chọn món · Thêm vào giỏ · Hoàn tất thanh toán", AutoSize = true, ForeColor = Color.FromArgb(224, 205, 187), Font = new Font("Segoe UI", 9), Location = new Point(21, 45) });
            root.Controls.Add(header, 0, 0);

            var selector = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 2, BackColor = Color.White, Padding = new Padding(14, 12, 14, 10), Margin = new Padding(0, 8, 0, 8) };
            selector.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48)); selector.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110)); selector.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190)); selector.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
            selector.RowStyles.Add(new RowStyle(SizeType.Absolute, 26)); selector.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.Controls.Add(selector, 0, 1);
            selector.Controls.Add(FieldLabel("CHỌN MÓN"), 0, 0); selector.Controls.Add(FieldLabel("SỐ LƯỢNG"), 1, 0); selector.Controls.Add(FieldLabel("THAO TÁC"), 2, 0); selector.Controls.Add(FieldLabel("KHÁCH HÀNG"), 3, 0);
            menu = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10), Margin = new Padding(2, 4, 10, 2) }; selector.Controls.Add(menu, 0, 1);
            qty = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 1, Maximum = 100, Value = 1, Font = new Font("Segoe UI", 10), Margin = new Padding(2, 4, 10, 2) }; selector.Controls.Add(qty, 1, 1);
            var add = ActionButton("＋ THÊM VÀO GIỎ", green); add.Dock = DockStyle.Fill; add.Margin = new Padding(2, 4, 12, 2); add.Click += (s, e) => AddCart(); selector.Controls.Add(add, 2, 1);
            customer = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10), Margin = new Padding(2, 4, 2, 2) }; selector.Controls.Add(customer, 3, 1);

            var gridPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(1) }; root.Controls.Add(gridPanel, 0, 2);
            grid = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            StyleGrid(grid); gridPanel.Controls.Add(grid);

            var footer = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = cream, Padding = new Padding(0, 12, 0, 0) };
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40)); footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35)); footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            root.Controls.Add(footer, 0, 3);
            var remove = ActionButton("XÓA MÓN ĐÃ CHỌN", Color.FromArgb(166, 76, 64)); remove.Width = 190; remove.Height = 42; remove.Anchor = AnchorStyles.Left; remove.Click += (s, e) => RemoveCart(); footer.Controls.Add(remove, 0, 0);
            totalLabel = new Label { Text = "TỔNG CỘNG: 0 VNĐ", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = brown }; footer.Controls.Add(totalLabel, 1, 0);
            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Padding = new Padding(0, 5, 0, 0) }; footer.Controls.Add(actions, 2, 0);
            var save = ActionButton("HOÀN TẤT & LƯU", green); save.Size = new Size(170, 44); save.Click += (s, e) => SaveInvoice(); actions.Controls.Add(save);
            var cancel = ActionButton("ĐÓNG", brown); cancel.Size = new Size(82, 44); cancel.Click += (s, e) => Close(); actions.Controls.Add(cancel);
        }
        Label FieldLabel(string text) { return new Label { Text = text, Dock = DockStyle.Fill, ForeColor = Color.FromArgb(104, 88, 75), Font = new Font("Segoe UI", 8, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft }; }
        Button ActionButton(string text, Color color)
        {
            var b = new Button { Text = text, BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0; return b;
        }
        void StyleGrid(DataGridView g)
        {
            g.EnableHeadersVisualStyles = false; g.ColumnHeadersDefaultCellStyle.BackColor = brown; g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold); g.ColumnHeadersHeight = 42; g.RowTemplate.Height = 38;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 9); g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 226, 213); g.DefaultCellStyle.SelectionForeColor = brown;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 248, 245);
        }
        void LoadChoices()
        {
            var items = Db.Query("SELECT ID_Mon,TenMon,Gia FROM Mon ORDER BY TenMon"); menu.DataSource = items; menu.DisplayMember = "TenMon"; menu.ValueMember = "ID_Mon";
            var customers = Db.Query("SELECT ID_KhachHang,TenKhachHang + N' · ' + SoDienThoai AS HienThi FROM KhachHang ORDER BY TenKhachHang");
            var blank = customers.NewRow(); blank["ID_KhachHang"] = DBNull.Value; blank["HienThi"] = "Khách lẻ"; customers.Rows.InsertAt(blank, 0);
            customer.DataSource = customers; customer.DisplayMember = "HienThi"; customer.ValueMember = "ID_KhachHang";
        }
        void BindCart() { grid.DataSource = cart; UpdateTotal(); }
        decimal Total() { decimal sum = 0; foreach (DataRow row in cart.Rows) sum += Convert.ToDecimal(row["Thành tiền"]); return sum; }
        void UpdateTotal() { totalLabel.Text = "TỔNG CỘNG: " + Total().ToString("N0") + " VNĐ"; }
        void AddCart()
        {
            if (menu.SelectedItem == null) return;
            var row = ((DataRowView)menu.SelectedItem).Row; int id = Convert.ToInt32(row["ID_Mon"]); string name = Convert.ToString(row["TenMon"]); decimal price = Convert.ToDecimal(row["Gia"]); int amount = Convert.ToInt32(qty.Value);
            foreach (DataRow line in cart.Rows)
                if (Convert.ToInt32(line["ID_Mon"]) == id) { line["Số lượng"] = Convert.ToInt32(line["Số lượng"]) + amount; line["Thành tiền"] = Convert.ToDecimal(line["Đơn giá"]) * Convert.ToInt32(line["Số lượng"]); BindCart(); return; }
            cart.Rows.Add(id, name, price, amount, price * amount); BindCart();
        }
        void RemoveCart()
        {
            if (grid.CurrentRow == null) return; int index = grid.CurrentRow.Index;
            if (index >= 0 && index < cart.Rows.Count) cart.Rows.RemoveAt(index); UpdateTotal();
        }
        void SaveInvoice()
        {
            if (cart.Rows.Count == 0) { MessageBox.Show("Bạn chưa thêm món vào đơn hàng."); return; }
            using (var connection = Db.Open()) using (var transaction = connection.BeginTransaction())
            {
                try
                {
                    decimal total = Total(); int? customerId = null;
                    if (customer.SelectedValue != null && customer.SelectedValue != DBNull.Value) customerId = Convert.ToInt32(customer.SelectedValue);
                    int invoiceId;
                    using (var command = new SqlCommand("INSERT dbo.HoaDon(NgayLap,TongTien,ID_NhanVien) VALUES(GETDATE(),@total,@staff); SELECT CAST(SCOPE_IDENTITY() AS INT);", connection, transaction))
                    {
                        command.Parameters.AddWithValue("@total", total); command.Parameters.AddWithValue("@staff", (object)Session.EmployeeId ?? DBNull.Value); invoiceId = Convert.ToInt32(command.ExecuteScalar());
                    }
                    foreach (DataRow line in cart.Rows)
                    {
                        using (var command = new SqlCommand("INSERT dbo.ChiTietHoaDon(ID_HoaDon,ID_Mon,SoLuong,ThanhTien,ID_KhachHang) VALUES(@invoice,@menu,@qty,@amount,@customer)", connection, transaction))
                        {
                            command.Parameters.AddWithValue("@invoice", invoiceId); command.Parameters.AddWithValue("@menu", Convert.ToInt32(line["ID_Mon"]));
                            command.Parameters.AddWithValue("@qty", Convert.ToInt32(line["Số lượng"])); command.Parameters.AddWithValue("@amount", Convert.ToDecimal(line["Thành tiền"]));
                            command.Parameters.AddWithValue("@customer", (object)customerId ?? DBNull.Value); command.ExecuteNonQuery();
                        }
                    }
                    if (customerId.HasValue)
                    {
                        using (var command = new SqlCommand("UPDATE KhachHang SET DiemTichLuy=DiemTichLuy+@points WHERE ID_KhachHang=@id", connection, transaction))
                        { command.Parameters.AddWithValue("@points", (int)(total / 10000m)); command.Parameters.AddWithValue("@id", customerId.Value); command.ExecuteNonQuery(); }
                    }
                    transaction.Commit(); MessageBox.Show("Đã lưu hóa đơn #" + invoiceId + "\r\nTổng tiền: " + total.ToString("N0") + " VNĐ", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK; Close();
                }
                catch (Exception ex) { try { transaction.Rollback(); } catch { } MessageBox.Show("Không thể lưu hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }
    }
}
