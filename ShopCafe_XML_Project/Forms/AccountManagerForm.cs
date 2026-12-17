
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ShopCafeXML.Class;

namespace ShopCafeXML.Forms
{
    public class AccountManagerForm : Form
    {
        DataGridView grid;
        TextBox username, password, employeeId;
        ComboBox role;
        CheckBox active;

        readonly Color brown = Color.FromArgb(83, 53, 38);
        readonly Color cream = Color.FromArgb(248, 245, 240);

        public AccountManagerForm()
        {
            Text = "Quản lý tài khoản - Mộc Coffee";
            StartPosition = FormStartPosition.CenterParent;

            Size = new Size(1000, 720);
            MinimumSize = new Size(900, 650);

            BackColor = cream;
            Font = new Font("Segoe UI", 9.5f);

            Build();
            LoadData();
        }

        // ==========================================
        // XAY DUNG GIAO DIEN
        // ==========================================

        void Build()
        {
            // FORM LAYOUT
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = cream,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            root.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 72));

            root.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            Controls.Add(root);

            // ======================================
            // HEADER
            // ======================================

            var header = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = brown,
                Margin = Padding.Empty
            };

            var title = new Label
            {
                Text = "QUẢN LÝ TÀI KHOẢN & PHÂN QUYỀN",
                ForeColor = Color.White,
                Font = new Font(
                    "Segoe UI",
                    17,
                    FontStyle.Bold
                ),
                AutoSize = true,
                Location = new Point(25, 21)
            };

            header.Controls.Add(title);
            root.Controls.Add(header, 0, 0);

            // ======================================
            // MAIN CONTENT
            // ======================================

            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(22),
                AutoScroll = true,
                BackColor = cream
            };

            root.Controls.Add(panel, 0, 1);

            // ======================================
            // ACCOUNT DATAGRIDVIEW
            // ======================================

            grid = new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 245,

                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,

                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,

                MultiSelect = false,

                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,

                BackgroundColor = Color.White,
                RowHeadersVisible = false,

                BorderStyle = BorderStyle.FixedSingle,

                GridColor = Color.FromArgb(225, 220, 214),

                EnableHeadersVisualStyles = false,

                ColumnHeadersHeight = 40,

                RowTemplate = { Height = 34 },

                Font = new Font("Segoe UI", 9.5f),

                DefaultCellStyle =
                {
                    SelectionBackColor =
                        Color.FromArgb(237, 222, 205),

                    SelectionForeColor = brown,

                    Padding = new Padding(5)
                },

                ColumnHeadersDefaultCellStyle =
                {
                    BackColor = brown,
                    ForeColor = Color.White,

                    Font = new Font(
                        "Segoe UI",
                        9,
                        FontStyle.Bold
                    ),

                    Alignment =
                        DataGridViewContentAlignment.MiddleCenter
                }
            };

            panel.Controls.Add(grid);

            // ======================================
            // USERNAME
            // ======================================

            AddLabel(
                panel,
                "Tên đăng nhập",
                0,
                270
            );

            username = new TextBox
            {
                Location = new Point(0, 295),
                Size = new Size(220, 30),
                Font = new Font("Segoe UI", 10)
            };

            panel.Controls.Add(username);

            // ======================================
            // PASSWORD
            // ======================================

            AddLabel(
                panel,
                "Mật khẩu mới",
                260,
                270
            );

            password = new TextBox
            {
                Location = new Point(260, 295),
                Size = new Size(220, 30),
                Font = new Font("Segoe UI", 10),
                UseSystemPasswordChar = true
            };

            panel.Controls.Add(password);

            // ======================================
            // ROLE
            // ======================================

            AddLabel(
                panel,
                "Vai trò",
                520,
                270
            );

            role = new ComboBox
            {
                Location = new Point(520, 295),
                Size = new Size(180, 30),

                DropDownStyle =
                    ComboBoxStyle.DropDownList,

                Font = new Font("Segoe UI", 10)
            };

            role.Items.AddRange(new object[]
            {
                "ADMIN",
                "QUANLY",
                "NHANVIEN"
            });

            role.SelectedIndex = 2;

            panel.Controls.Add(role);

            // ======================================
            // EMPLOYEE ID
            // ======================================

            AddLabel(
                panel,
                "Mã nhân viên (để trống nếu Admin)",
                0,
                340
            );

            employeeId = new TextBox
            {
                Location = new Point(0, 365),
                Size = new Size(220, 30),
                Font = new Font("Segoe UI", 10)
            };

            panel.Controls.Add(employeeId);

            // ======================================
            // ACCOUNT STATUS
            // ======================================

            active = new CheckBox
            {
                Text = "Tài khoản đang hoạt động",
                Location = new Point(260, 368),

                AutoSize = true,
                Checked = true,

                Font = new Font("Segoe UI", 9.5f)
            };

            panel.Controls.Add(active);

            // ======================================
            // CREATE ACCOUNT
            // ======================================

            var add = Btn(
                "TẠO TÀI KHOẢN",
                520, 355, 180, 42,
                Color.FromArgb(63, 119, 88)
            );

            add.Click += (s, e) => CreateAccount();

            panel.Controls.Add(add);

            // ======================================
            // TOGGLE ACCOUNT
            // ======================================

            var toggle = Btn(
                "BẬT / KHÓA TÀI KHOẢN",
                0, 420, 220, 42,
                Color.FromArgb(94, 107, 130)
            );

            toggle.Click += (s, e) => Toggle();

            panel.Controls.Add(toggle);

            // ======================================
            // RESET PASSWORD
            // ======================================

            var reset = Btn(
                "ĐỔI MẬT KHẨU",
                260, 420, 220, 42,
                Color.FromArgb(94, 107, 130)
            );

            reset.Click += (s, e) => ResetPassword();

            panel.Controls.Add(reset);

            // ======================================
            // DELETE ACCOUNT
            // ======================================

            var del = Btn(
                "XÓA TÀI KHOẢN",
                520, 420, 180, 42,
                Color.FromArgb(166, 76, 64)
            );

            del.Click += (s, e) => Delete();

            panel.Controls.Add(del);

            // ======================================
            // NOTE
            // ======================================

            var note = new Label
            {
                Text =
                    "Lưu ý: Mật khẩu được băm SHA-256 trước khi lưu. " +
                    "Không hiển thị mật khẩu gốc trên bảng.",

                Location = new Point(0, 485),

                AutoSize = true,

                ForeColor = Color.DimGray,

                Font = new Font("Segoe UI", 9)
            };

            panel.Controls.Add(note);
        }

        // ==========================================
        // ADD LABEL
        // ==========================================

        void AddLabel(
            Control parent,
            string text,
            int x,
            int y)
        {
            var label = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font(
                    "Segoe UI",
                    9.5f,
                    FontStyle.Regular
                ),
                ForeColor = Color.FromArgb(70, 60, 52)
            };

            parent.Controls.Add(label);
        }

        // ==========================================
        // CREATE BUTTON
        // ==========================================

        Button Btn(
            string text,
            int x,
            int y,
            int w,
            int h,
            Color color)
        {
            var button = new Button
            {
                Text = text,

                Location = new Point(x, y),

                Size = new Size(w, h),

                BackColor = color,

                ForeColor = Color.White,

                FlatStyle = FlatStyle.Flat,

                Font = new Font(
                    "Segoe UI",
                    8.5f,
                    FontStyle.Bold
                ),

                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;

            return button;
        }

        // ==========================================
        // LOAD ACCOUNT DATA
        // ==========================================

        void LoadData()
        {
            grid.DataSource = Db.Query(
                @"SELECT
                    t.ID_TaiKhoan,
                    t.TenDangNhap,
                    t.VaiTro,
                    t.ID_NhanVien,
                    CASE
                        WHEN t.TrangThai = 1
                        THEN N'Đang hoạt động'
                        ELSE N'Đã khóa'
                    END AS TrangThai
                  FROM TaiKhoan t
                  ORDER BY t.ID_TaiKhoan"
            );

            if (grid.Columns.Contains("ID_TaiKhoan"))
            {
                grid.Columns["ID_TaiKhoan"].HeaderText =
                    "Mã tài khoản";
            }

            if (grid.Columns.Contains("TenDangNhap"))
            {
                grid.Columns["TenDangNhap"].HeaderText =
                    "Tên đăng nhập";
            }

            if (grid.Columns.Contains("VaiTro"))
            {
                grid.Columns["VaiTro"].HeaderText =
                    "Vai trò";
            }

            if (grid.Columns.Contains("ID_NhanVien"))
            {
                grid.Columns["ID_NhanVien"].HeaderText =
                    "Mã nhân viên";
            }

            if (grid.Columns.Contains("TrangThai"))
            {
                grid.Columns["TrangThai"].HeaderText =
                    "Trạng thái";
            }

            grid.ClearSelection();
        }

        // ==========================================
        // CREATE ACCOUNT
        // ==========================================

        void CreateAccount()
        {
            int id;

            object emp = DBNull.Value;

            if (
                string.IsNullOrWhiteSpace(username.Text) ||
                string.IsNullOrWhiteSpace(password.Text)
            )
            {
                MessageBox.Show(
                    "Vui lòng nhập tên đăng nhập và mật khẩu.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (!string.IsNullOrWhiteSpace(employeeId.Text))
            {
                if (!int.TryParse(employeeId.Text, out id))
                {
                    MessageBox.Show(
                        "Mã nhân viên phải là số.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                emp = id;
            }

            if (role.Text == "NHANVIEN" && emp == DBNull.Value)
            {
                MessageBox.Show(
                    "Tài khoản nhân viên cần liên kết mã nhân viên.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (password.Text.Length < 6)
            {
                MessageBox.Show(
                    "Mật khẩu phải có ít nhất 6 ký tự.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                Db.Execute(
                    @"INSERT INTO TaiKhoan
                    (
                        TenDangNhap,
                        MatKhauHash,
                        VaiTro,
                        ID_NhanVien,
                        TrangThai
                    )
                    VALUES
                    (
                        @u, @p, @r, @e, @a
                    )",

                    new SqlParameter(
                        "@u",
                        username.Text.Trim()
                    ),

                    new SqlParameter(
                        "@p",
                        PasswordHasher.Hash(password.Text)
                    ),

                    new SqlParameter(
                        "@r",
                        role.Text
                    ),

                    new SqlParameter(
                        "@e",
                        emp
                    ),

                    new SqlParameter(
                        "@a",
                        active.Checked
                    )
                );

                username.Clear();
                password.Clear();
                employeeId.Clear();

                role.SelectedIndex = 2;
                active.Checked = true;

                LoadData();

                MessageBox.Show(
                    "Đã tạo tài khoản thành công.",
                    "Mộc Coffee",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tạo tài khoản.\n\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // GET SELECTED ACCOUNT ID
        // ==========================================

        int? SelectedId()
        {
            if (
                grid.CurrentRow == null ||
                grid.CurrentRow.IsNewRow ||
                !grid.Columns.Contains("ID_TaiKhoan")
            )
            {
                return null;
            }

            object value =
                grid.CurrentRow.Cells["ID_TaiKhoan"].Value;

            if (value == null || value == DBNull.Value)
            {
                return null;
            }

            return Convert.ToInt32(value);
        }

        // ==========================================
        // LOCK / UNLOCK ACCOUNT
        // ==========================================

        void Toggle()
        {
            var id = SelectedId();

            if (!id.HasValue)
            {
                MessageBox.Show(
                    "Vui lòng chọn tài khoản cần thay đổi trạng thái.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                Db.Execute(
                    @"UPDATE TaiKhoan
                      SET TrangThai = 1 - TrangThai
                      WHERE ID_TaiKhoan = @id
                      AND TenDangNhap <> N'admin'",

                    new SqlParameter("@id", id.Value)
                );

                LoadData();

                MessageBox.Show(
                    "Đã cập nhật trạng thái tài khoản.",
                    "Mộc Coffee",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ==========================================
        // RESET PASSWORD
        // ==========================================

        void ResetPassword()
        {
            var id = SelectedId();

            if (!id.HasValue)
            {
                MessageBox.Show(
                    "Vui lòng chọn tài khoản cần đổi mật khẩu."
                );

                return;
            }

            if (string.IsNullOrWhiteSpace(password.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập mật khẩu mới."
                );

                return;
            }

            if (password.Text.Length < 6)
            {
                MessageBox.Show(
                    "Mật khẩu phải có ít nhất 6 ký tự."
                );

                return;
            }

            try
            {
                Db.Execute(
                    @"UPDATE TaiKhoan
                      SET MatKhauHash = @p
                      WHERE ID_TaiKhoan = @id",

                    new SqlParameter(
                        "@p",
                        PasswordHasher.Hash(password.Text)
                    ),

                    new SqlParameter(
                        "@id",
                        id.Value
                    )
                );

                password.Clear();

                MessageBox.Show(
                    "Đã cập nhật mật khẩu thành công.",
                    "Mộc Coffee",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ==========================================
        // DELETE ACCOUNT
        // ==========================================

        void Delete()
        {
            var id = SelectedId();

            if (!id.HasValue)
            {
                MessageBox.Show(
                    "Vui lòng chọn tài khoản cần xóa."
                );

                return;
            }

            if (
                MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa tài khoản đang chọn?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                ) != DialogResult.Yes
            )
            {
                return;
            }

            try
            {
                int result = Db.Execute(
                    @"DELETE FROM TaiKhoan
                      WHERE ID_TaiKhoan = @id
                      AND TenDangNhap <> N'admin'",

                    new SqlParameter("@id", id.Value)
                );

                LoadData();

                if (result > 0)
                {
                    MessageBox.Show(
                        "Đã xóa tài khoản thành công.",
                        "Mộc Coffee",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    MessageBox.Show(
                        "Không thể xóa tài khoản Admin mặc định."
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể xóa tài khoản.\n\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
