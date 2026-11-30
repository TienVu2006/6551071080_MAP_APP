using HotelManagement.DangNhap;

namespace HotelManagement

{

    public partial class FormMain : Form

    {

        private const int SidebarExpandedWidth = 304;
        private const int SidebarCollapsedWidth = 64;
        private const int SidebarAnimStep = 32;

        private Panel panelSidebar = null!;
        private System.Windows.Forms.Timer sidebarTimer = null!;
        private ToolTip sidebarToolTip = null!;
        private readonly Dictionary<Button, string> menuButtonTexts = new();
        private bool targetSidebarExpanded = true;

        public FormMain()

        {

            InitializeComponent();

            CauHinhSidebar();

            HienThiThongTinNguoiDung();

        }

        private void CauHinhSidebar()
        {
            AutoScroll = false;

            // Header luôn bám trên cùng
            panel1.Dock = DockStyle.Top;
            panel1.Height = 84;
            pictureBox1.Cursor = Cursors.Hand;
            pictureBox1.Size = new Size(48, 48);
            pictureBox1.Location = new Point(8, (panel1.Height - pictureBox1.Height) / 2);
            labelTenKhachSan.Location = new Point(66, (panel1.Height - labelTenKhachSan.Height) / 2);
            pictureBox1.Click += pictureBox1_Click;

            // Gom panel2 (user info) + panel4 (menu) vào panelSidebar bên trái
            panelSidebar = new Panel
            {
                Name = "panelSidebar",
                BackColor = Color.DarkCyan,
                Dock = DockStyle.Left,
                Width = SidebarExpandedWidth
            };

            Controls.Remove(panel2);
            Controls.Remove(panel4);

            panel2.Dock = DockStyle.Top;
            panel2.Height = 198;

            panel4.Dock = DockStyle.Fill;
            panel4.AutoScroll = true;
            panel4.HorizontalScroll.Enabled = false;
            panel4.HorizontalScroll.Visible = false;
            panel4.Padding = new Padding(0, 0, 0, 12);

            panelSidebar.Controls.Add(panel4);
            panelSidebar.Controls.Add(panel2);

            // panelMain luôn lấp đầy phần còn lại khi resize hoặc thu gọn sidebar
            panelMain.Dock = DockStyle.Fill;

            // Đảm bảo thứ tự Dock đúng: Top (panel1) -> Left (panelSidebar) -> Fill (panelMain)
            Controls.Clear();
            Controls.Add(panelMain);
            Controls.Add(panelSidebar);
            Controls.Add(panel1);

            sidebarToolTip = new ToolTip();
            foreach (Button btn in panel4.Controls.OfType<Button>())
            {
                menuButtonTexts[btn] = btn.Text;
                btn.Left = 0;
                btn.Cursor = Cursors.Hand;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.Teal;
                btn.FlatAppearance.MouseDownBackColor = Color.DarkSlateGray;
                btn.TextImageRelation = TextImageRelation.ImageBeforeText;
                btn.Padding = new Padding(10, 0, 0, 0);
                sidebarToolTip.SetToolTip(btn, btn.Text);
            }

            panel4.SizeChanged += (s, e) => CapNhatChieuRongNutMenu();
            CapNhatChieuRongNutMenu();

            sidebarTimer = new System.Windows.Forms.Timer { Interval = 15 };
            sidebarTimer.Tick += SidebarTimer_Tick;

            FormClosed += (s, e) =>
            {
                sidebarTimer?.Stop();
                sidebarTimer?.Dispose();
                sidebarToolTip?.Dispose();
            };
        }

        private void CapNhatChieuRongNutMenu()
        {
            int w = Math.Max(40, panel4.ClientSize.Width);
            foreach (Button btn in panel4.Controls.OfType<Button>())
            {
                btn.Left = 0;
                btn.Width = w;
            }
        }

        private void pictureBox1_Click(object? sender, EventArgs e)
        {
            targetSidebarExpanded = !targetSidebarExpanded;
            if (!targetSidebarExpanded)
            {
                // Bắt đầu thu gọn: ẩn chữ & panel2 trước để animation không bị vỡ chữ
                panel2.Visible = false;
                CapNhatTrangThaiNutMenu(expanded: false);
            }
            sidebarTimer.Start();
        }

        private void SidebarTimer_Tick(object? sender, EventArgs e)
        {
            if (!targetSidebarExpanded)
            {
                int nextWidth = panelSidebar.Width - SidebarAnimStep;
                if (nextWidth <= SidebarCollapsedWidth)
                {
                    panelSidebar.Width = SidebarCollapsedWidth;
                    sidebarTimer.Stop();
                    CapNhatChieuRongNutMenu();
                }
                else
                {
                    panelSidebar.Width = nextWidth;
                }
            }
            else
            {
                int nextWidth = panelSidebar.Width + SidebarAnimStep;
                if (nextWidth >= SidebarExpandedWidth)
                {
                    panelSidebar.Width = SidebarExpandedWidth;
                    sidebarTimer.Stop();
                    panel2.Visible = true;
                    CapNhatTrangThaiNutMenu(expanded: true);
                    HienThiThongTinNguoiDung();
                    CapNhatChieuRongNutMenu();
                }
                else
                {
                    panelSidebar.Width = nextWidth;
                }
            }
        }

        private void CapNhatTrangThaiNutMenu(bool expanded)
        {
            foreach (var kv in menuButtonTexts)
            {
                Button btn = kv.Key;
                if (expanded)
                {
                    btn.Text = kv.Value;
                    btn.ImageAlign = ContentAlignment.MiddleLeft;
                    btn.TextAlign = ContentAlignment.MiddleCenter;
                    btn.Padding = new Padding(10, 0, 0, 0);
                }
                else
                {
                    btn.Text = string.Empty;
                    btn.ImageAlign = ContentAlignment.MiddleCenter;
                    btn.Padding = Padding.Empty;
                }
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)

        {

            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Đăng xuất",

                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)

                return;

            this.Hide();

            using (var formLogin = new FormDangNhap())

            {

                if (formLogin.ShowDialog() == DialogResult.OK)

                {

                    HienThiThongTinNguoiDung();

                    HienThiTrangChu();

                    this.Show();

                }

                else

                {

                    this.Close();

                }

            }

        }

        private void button13_Click(object sender, EventArgs e)
        {
            Form formCon = new ThongKe.FormThongKe();
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;
            XoaNoiDungPanelMain();
            panelMain.Controls.Add(formCon);
            formCon.Show();
        }

        private void btnTrangChu_Click(object sender, EventArgs e)

        {

            HienThiTrangChu();

            // Bấm "Trang chủ" thì quay lại màn hình UserControl FormTrangChu

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form formCon = new TaiKhoan.FormDanhSachTaiKhoan();
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;
            XoaNoiDungPanelMain();
            panelMain.Controls.Add(formCon);
            formCon.Show();
        }

        private void button4_Click(object sender, EventArgs e)

        {
            Form formCon = new LoaiPhong.FormDanhSachLoaiPhong();
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;
            XoaNoiDungPanelMain();
            panelMain.Controls.Add(formCon);
            formCon.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form formCon = new NhanVien.FormDanhSachNhanVien();
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;
            XoaNoiDungPanelMain();
            panelMain.Controls.Add(formCon);
            formCon.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form formCon = new KhachHang.FormDanhSachKhachHang();
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;
            XoaNoiDungPanelMain();
            panelMain.Controls.Add(formCon);
            formCon.Show();
        }

        private void btnQuanLyPhong_Click(object sender, EventArgs e)

        {
            Form formCon = new Phong.FormDanhSachPhong();
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;
            XoaNoiDungPanelMain();
            panelMain.Controls.Add(formCon);
            formCon.Show();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            Form formCon = new TienNghi.FormDanhSachTienNghi();
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;
            XoaNoiDungPanelMain();
            panelMain.Controls.Add(formCon);
            formCon.Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            Form formCon = new DichVu.FormDanhSachDichVu();
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;
            XoaNoiDungPanelMain();
            panelMain.Controls.Add(formCon);
            formCon.Show();
        }

        private void btnSoDoPhong_Click(object sender, EventArgs e)

        {
            Form formCon = new SoDoPhong.FormSoDoPhong();
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;
            XoaNoiDungPanelMain();
            panelMain.Controls.Add(formCon);
            formCon.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form formCon = new PhieuThue.FormDanhSachPhieuThue();
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;
            XoaNoiDungPanelMain();
            panelMain.Controls.Add(formCon);
            formCon.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Form formCon = new HoaDon.FormDanhSachHoaDon();
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;
            XoaNoiDungPanelMain();
            panelMain.Controls.Add(formCon);
            formCon.Show();
        }

        private void FormMain_Load(object sender, EventArgs e)

        {

            HienThiTrangChu();

        }

        private void HienThiThongTinNguoiDung()

        {

            lblTenNguoiDung.Text = FormDangNhap.TenNV_DangNhap;

            lblTenNguoiDung.Left = (panel2.Width - lblTenNguoiDung.PreferredWidth) / 2;

        }

        private void XoaNoiDungPanelMain()

        {

            foreach (Control c in panelMain.Controls.Cast<Control>().ToList())

            {

                panelMain.Controls.Remove(c);

                c.Dispose();

            }

        }

        private void LoadUserControl(UserControl uc)

        {

            XoaNoiDungPanelMain();

            uc.Dock = DockStyle.Fill;

            panelMain.Controls.Add(uc);

            uc.BringToFront();

        }

        private void LoadFormCon(Form formCon)

        {

            XoaNoiDungPanelMain();

            formCon.TopLevel = false;

            formCon.FormBorderStyle = FormBorderStyle.None;

            formCon.Dock = DockStyle.Fill;

            panelMain.Controls.Add(formCon);

            formCon.Show();

        }

        private void HienThiTrangChu()

        {

            if (panelMain.Controls.Count == 1 && panelMain.Controls[0] is FormTrangChu)

                return;

            LoadUserControl(new FormTrangChu());

        }

        private void HienThiDangPhatTrien(string tenChucNang)

        {

            XoaNoiDungPanelMain();

            panelMain.Controls.Add(new Label

            {

                Dock = DockStyle.Fill,

                Text = tenChucNang + Environment.NewLine + "(chức năng đang được xây dựng)",

                Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Italic),

                ForeColor = Color.DarkCyan,

                TextAlign = ContentAlignment.MiddleCenter

            });

        }

    }

}

