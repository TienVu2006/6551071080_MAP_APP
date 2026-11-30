namespace HotelManagement.ThongKe
{
    partial class FormThongKe
    {
        private System.ComponentModel.IContainer? components = null;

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
            this.components = new System.ComponentModel.Container();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.btnXemThongKe = new System.Windows.Forms.Button();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.tlpCards = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCardPhong = new System.Windows.Forms.Panel();
            this.picCardPhong = new System.Windows.Forms.PictureBox();
            this.lblCardPhongTitle = new System.Windows.Forms.Label();
            this.lblDoanhThuPhong = new System.Windows.Forms.Label();
            this.pnlCardDichVu = new System.Windows.Forms.Panel();
            this.picCardDichVu = new System.Windows.Forms.PictureBox();
            this.lblCardDichVuTitle = new System.Windows.Forms.Label();
            this.lblDoanhThuDichVu = new System.Windows.Forms.Label();
            this.pnlCardSoPhong = new System.Windows.Forms.Panel();
            this.picCardSoPhong = new System.Windows.Forms.PictureBox();
            this.lblCardSoPhongTitle = new System.Windows.Forms.Label();
            this.lblSoPhongDat = new System.Windows.Forms.Label();
            this.tlpBody = new System.Windows.Forms.TableLayoutPanel();
            this.tlpLeft = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTopHighlights = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTop1 = new System.Windows.Forms.Panel();
            this.picTop1 = new System.Windows.Forms.PictureBox();
            this.lblTop1Title = new System.Windows.Forms.Label();
            this.lblTopLoaiPhongDoanhThu = new System.Windows.Forms.Label();
            this.pnlTop2 = new System.Windows.Forms.Panel();
            this.picTop2 = new System.Windows.Forms.PictureBox();
            this.lblTop2Title = new System.Windows.Forms.Label();
            this.lblTopLoaiPhongDat = new System.Windows.Forms.Label();
            this.pnlTop3 = new System.Windows.Forms.Panel();
            this.picTop3 = new System.Windows.Forms.PictureBox();
            this.lblTop3Title = new System.Windows.Forms.Label();
            this.lblTopDichVuDoanhThu = new System.Windows.Forms.Label();
            this.pnlPieContainer = new System.Windows.Forms.Panel();
            this.lblPieTitle = new System.Windows.Forms.Label();
            this.pnlPieChart = new DoubleBufferedPanel();
            this.tlpRight = new System.Windows.Forms.TableLayoutPanel();
            this.pnlBarDoanhThuContainer = new System.Windows.Forms.Panel();
            this.lblBarDoanhThuTitle = new System.Windows.Forms.Label();
            this.pnlBarDoanhThu = new DoubleBufferedPanel();
            this.pnlBarSoPhongContainer = new System.Windows.Forms.Panel();
            this.lblBarSoPhongTitle = new System.Windows.Forms.Label();
            this.pnlBarSoPhong = new DoubleBufferedPanel();
            this.toolTipChart = new System.Windows.Forms.ToolTip(this.components);

            this.pnlTop.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.tlpCards.SuspendLayout();
            this.pnlCardPhong.SuspendLayout();
            this.pnlCardDichVu.SuspendLayout();
            this.pnlCardSoPhong.SuspendLayout();
            this.tlpBody.SuspendLayout();
            this.tlpLeft.SuspendLayout();
            this.pnlTopHighlights.SuspendLayout();
            this.pnlTop1.SuspendLayout();
            this.pnlTop2.SuspendLayout();
            this.pnlTop3.SuspendLayout();
            this.pnlPieContainer.SuspendLayout();
            this.tlpRight.SuspendLayout();
            this.pnlBarDoanhThuContainer.SuspendLayout();
            this.pnlBarSoPhongContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCardPhong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCardDichVu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCardSoPhong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTop1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTop2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTop3)).BeginInit();
            this.SuspendLayout();

            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(232, 238, 250);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height = 56;
            this.pnlTop.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.pnlTop.Controls.Add(this.btnXemThongKe);
            this.pnlTop.Controls.Add(this.dtpDenNgay);
            this.pnlTop.Controls.Add(this.lblDenNgay);
            this.pnlTop.Controls.Add(this.dtpTuNgay);
            this.pnlTop.Controls.Add(this.lblTuNgay);

            // lblTuNgay
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTuNgay.Location = new System.Drawing.Point(16, 16);
            this.lblTuNgay.Text = "Từ ngày";

            // dtpTuNgay
            this.dtpTuNgay.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpTuNgay.Location = new System.Drawing.Point(92, 12);
            this.dtpTuNgay.Size = new System.Drawing.Size(250, 31);

            // lblDenNgay
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblDenNgay.Location = new System.Drawing.Point(375, 16);
            this.lblDenNgay.Text = "Đến ngày";

            // dtpDenNgay
            this.dtpDenNgay.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpDenNgay.Location = new System.Drawing.Point(460, 12);
            this.dtpDenNgay.Size = new System.Drawing.Size(250, 31);

            // btnXemThongKe
            this.btnXemThongKe.BackColor = System.Drawing.Color.FromArgb(205, 224, 245);
            this.btnXemThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemThongKe.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnXemThongKe.Location = new System.Drawing.Point(740, 10);
            this.btnXemThongKe.Size = new System.Drawing.Size(145, 34);
            this.btnXemThongKe.Text = "Xem thống kê";
            this.btnXemThongKe.UseVisualStyleBackColor = false;
            this.btnXemThongKe.Click += btnXemThongKe_Click;

            // 
            // tlpMain
            // 
            this.tlpMain.BackColor = System.Drawing.Color.FromArgb(232, 238, 250);
            this.tlpMain.ColumnCount = 1;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Padding = new System.Windows.Forms.Padding(12, 4, 12, 12);
            this.tlpMain.RowCount = 2;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Controls.Add(this.tlpCards, 0, 0);
            this.tlpMain.Controls.Add(this.tlpBody, 0, 1);

            // 
            // tlpCards
            // 
            this.tlpCards.ColumnCount = 3;
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tlpCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCards.RowCount = 1;
            this.tlpCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCards.Controls.Add(this.pnlCardPhong, 0, 0);
            this.tlpCards.Controls.Add(this.pnlCardDichVu, 1, 0);
            this.tlpCards.Controls.Add(this.pnlCardSoPhong, 2, 0);

            // Card 1: Doanh thu thuê phòng
            this.pnlCardPhong.BackColor = System.Drawing.Color.FromArgb(245, 130, 120);
            this.pnlCardPhong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardPhong.Margin = new System.Windows.Forms.Padding(4, 6, 12, 6);
            this.pnlCardPhong.Controls.Add(this.lblDoanhThuPhong);
            this.pnlCardPhong.Controls.Add(this.lblCardPhongTitle);
            this.pnlCardPhong.Controls.Add(this.picCardPhong);

            this.picCardPhong.Image = Properties.Resources.ThuePhongChart;
            this.picCardPhong.Location = new System.Drawing.Point(16, 16);
            this.picCardPhong.Size = new System.Drawing.Size(60, 60);
            this.picCardPhong.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCardPhong.TabStop = false;

            this.lblCardPhongTitle.AutoSize = true;
            this.lblCardPhongTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCardPhongTitle.ForeColor = System.Drawing.Color.White;
            this.lblCardPhongTitle.Location = new System.Drawing.Point(90, 18);
            this.lblCardPhongTitle.Text = "Doanh thu thuê phòng";

            this.lblDoanhThuPhong.AutoSize = true;
            this.lblDoanhThuPhong.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblDoanhThuPhong.ForeColor = System.Drawing.Color.White;
            this.lblDoanhThuPhong.Location = new System.Drawing.Point(90, 48);
            this.lblDoanhThuPhong.Text = "0 VND";

            // Card 2: Doanh thu dịch vụ
            this.pnlCardDichVu.BackColor = System.Drawing.Color.FromArgb(182, 178, 108);
            this.pnlCardDichVu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardDichVu.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlCardDichVu.Controls.Add(this.lblDoanhThuDichVu);
            this.pnlCardDichVu.Controls.Add(this.lblCardDichVuTitle);
            this.pnlCardDichVu.Controls.Add(this.picCardDichVu);

            this.picCardDichVu.Image = Properties.Resources.DichVuChart;
            this.picCardDichVu.Location = new System.Drawing.Point(16, 16);
            this.picCardDichVu.Size = new System.Drawing.Size(60, 60);
            this.picCardDichVu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCardDichVu.TabStop = false;

            this.lblCardDichVuTitle.AutoSize = true;
            this.lblCardDichVuTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCardDichVuTitle.ForeColor = System.Drawing.Color.White;
            this.lblCardDichVuTitle.Location = new System.Drawing.Point(90, 18);
            this.lblCardDichVuTitle.Text = "Doanh thu dịch vụ";

            this.lblDoanhThuDichVu.AutoSize = true;
            this.lblDoanhThuDichVu.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblDoanhThuDichVu.ForeColor = System.Drawing.Color.White;
            this.lblDoanhThuDichVu.Location = new System.Drawing.Point(90, 48);
            this.lblDoanhThuDichVu.Text = "0 VND";

            // Card 3: Số phòng đặt
            this.pnlCardSoPhong.BackColor = System.Drawing.Color.FromArgb(148, 200, 134);
            this.pnlCardSoPhong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardSoPhong.Margin = new System.Windows.Forms.Padding(12, 6, 4, 6);
            this.pnlCardSoPhong.Controls.Add(this.lblSoPhongDat);
            this.pnlCardSoPhong.Controls.Add(this.lblCardSoPhongTitle);
            this.pnlCardSoPhong.Controls.Add(this.picCardSoPhong);

            this.picCardSoPhong.Image = Properties.Resources.SoPhongDat;
            this.picCardSoPhong.Location = new System.Drawing.Point(16, 16);
            this.picCardSoPhong.Size = new System.Drawing.Size(60, 60);
            this.picCardSoPhong.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCardSoPhong.TabStop = false;

            this.lblCardSoPhongTitle.AutoSize = true;
            this.lblCardSoPhongTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCardSoPhongTitle.ForeColor = System.Drawing.Color.White;
            this.lblCardSoPhongTitle.Location = new System.Drawing.Point(90, 18);
            this.lblCardSoPhongTitle.Text = "Số phòng đặt";

            this.lblSoPhongDat.AutoSize = true;
            this.lblSoPhongDat.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblSoPhongDat.ForeColor = System.Drawing.Color.White;
            this.lblSoPhongDat.Location = new System.Drawing.Point(90, 48);
            this.lblSoPhongDat.Text = "0";

            // 
            // tlpBody
            // 
            this.tlpBody.ColumnCount = 2;
            this.tlpBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBody.RowCount = 1;
            this.tlpBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBody.Controls.Add(this.tlpLeft, 0, 0);
            this.tlpBody.Controls.Add(this.tlpRight, 1, 0);

            // 
            // tlpLeft
            // 
            this.tlpLeft.ColumnCount = 1;
            this.tlpLeft.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpLeft.RowCount = 2;
            this.tlpLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this.tlpLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.tlpLeft.Controls.Add(this.pnlTopHighlights, 0, 0);
            this.tlpLeft.Controls.Add(this.pnlPieContainer, 0, 1);

            // pnlTopHighlights
            this.pnlTopHighlights.BackColor = System.Drawing.Color.FromArgb(228, 212, 224);
            this.pnlTopHighlights.ColumnCount = 1;
            this.pnlTopHighlights.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlTopHighlights.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTopHighlights.Margin = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.pnlTopHighlights.Padding = new System.Windows.Forms.Padding(8);
            this.pnlTopHighlights.RowCount = 3;
            this.pnlTopHighlights.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.pnlTopHighlights.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.pnlTopHighlights.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.pnlTopHighlights.Controls.Add(this.pnlTop1, 0, 0);
            this.pnlTopHighlights.Controls.Add(this.pnlTop2, 0, 1);
            this.pnlTopHighlights.Controls.Add(this.pnlTop3, 0, 2);

            // Top 1
            this.pnlTop1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTop1.Controls.Add(this.lblTopLoaiPhongDoanhThu);
            this.pnlTop1.Controls.Add(this.lblTop1Title);
            this.pnlTop1.Controls.Add(this.picTop1);

            this.picTop1.Image = Properties.Resources.top1;
            this.picTop1.Location = new System.Drawing.Point(8, 12);
            this.picTop1.Size = new System.Drawing.Size(44, 44);
            this.picTop1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picTop1.TabStop = false;

            this.lblTop1Title.AutoSize = true;
            this.lblTop1Title.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTop1Title.ForeColor = System.Drawing.Color.FromArgb(40, 60, 110);
            this.lblTop1Title.Location = new System.Drawing.Point(64, 10);
            this.lblTop1Title.Text = "Loại phòng doanh thu cao nhất";

            this.lblTopLoaiPhongDoanhThu.AutoSize = true;
            this.lblTopLoaiPhongDoanhThu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTopLoaiPhongDoanhThu.ForeColor = System.Drawing.Color.FromArgb(20, 40, 120);
            this.lblTopLoaiPhongDoanhThu.Location = new System.Drawing.Point(64, 34);
            this.lblTopLoaiPhongDoanhThu.Text = "Chưa có dữ liệu";

            // Top 2
            this.pnlTop2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTop2.Controls.Add(this.lblTopLoaiPhongDat);
            this.pnlTop2.Controls.Add(this.lblTop2Title);
            this.pnlTop2.Controls.Add(this.picTop2);

            this.picTop2.Image = Properties.Resources.top2;
            this.picTop2.Location = new System.Drawing.Point(8, 12);
            this.picTop2.Size = new System.Drawing.Size(44, 44);
            this.picTop2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picTop2.TabStop = false;

            this.lblTop2Title.AutoSize = true;
            this.lblTop2Title.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTop2Title.ForeColor = System.Drawing.Color.FromArgb(40, 60, 110);
            this.lblTop2Title.Location = new System.Drawing.Point(64, 10);
            this.lblTop2Title.Text = "Loại phòng được đặt nhiều nhất";

            this.lblTopLoaiPhongDat.AutoSize = true;
            this.lblTopLoaiPhongDat.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTopLoaiPhongDat.ForeColor = System.Drawing.Color.FromArgb(20, 40, 120);
            this.lblTopLoaiPhongDat.Location = new System.Drawing.Point(64, 34);
            this.lblTopLoaiPhongDat.Text = "Chưa có dữ liệu";

            // Top 3
            this.pnlTop3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTop3.Controls.Add(this.lblTopDichVuDoanhThu);
            this.pnlTop3.Controls.Add(this.lblTop3Title);
            this.pnlTop3.Controls.Add(this.picTop3);

            this.picTop3.Image = Properties.Resources.top3;
            this.picTop3.Location = new System.Drawing.Point(8, 12);
            this.picTop3.Size = new System.Drawing.Size(44, 44);
            this.picTop3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picTop3.TabStop = false;

            this.lblTop3Title.AutoSize = true;
            this.lblTop3Title.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTop3Title.ForeColor = System.Drawing.Color.FromArgb(40, 60, 110);
            this.lblTop3Title.Location = new System.Drawing.Point(64, 10);
            this.lblTop3Title.Text = "Dịch vụ doanh thu cao nhất";

            this.lblTopDichVuDoanhThu.AutoSize = true;
            this.lblTopDichVuDoanhThu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTopDichVuDoanhThu.ForeColor = System.Drawing.Color.FromArgb(20, 40, 120);
            this.lblTopDichVuDoanhThu.Location = new System.Drawing.Point(64, 34);
            this.lblTopDichVuDoanhThu.Text = "Chưa có dữ liệu";

            // pnlPieContainer
            this.pnlPieContainer.BackColor = System.Drawing.Color.FromArgb(228, 212, 224);
            this.pnlPieContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPieContainer.Margin = new System.Windows.Forms.Padding(4, 6, 8, 4);
            this.pnlPieContainer.Padding = new System.Windows.Forms.Padding(10, 8, 10, 10);
            this.pnlPieContainer.Controls.Add(this.pnlPieChart);
            this.pnlPieContainer.Controls.Add(this.lblPieTitle);

            this.lblPieTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPieTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblPieTitle.ForeColor = System.Drawing.Color.FromArgb(30, 50, 110);
            this.lblPieTitle.Height = 30;
            this.lblPieTitle.Text = "Các dịch vụ được sử dụng";

            this.pnlPieChart.BackColor = System.Drawing.Color.White;
            this.pnlPieChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPieChart.Paint += pnlPieChart_Paint;
            this.pnlPieChart.MouseMove += pnlPieChart_MouseMove;
            this.pnlPieChart.Resize += (s, e) => this.pnlPieChart.Invalidate();

            // 
            // tlpRight
            // 
            this.tlpRight.ColumnCount = 1;
            this.tlpRight.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRight.RowCount = 2;
            this.tlpRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRight.Controls.Add(this.pnlBarDoanhThuContainer, 0, 0);
            this.tlpRight.Controls.Add(this.pnlBarSoPhongContainer, 0, 1);

            // pnlBarDoanhThuContainer
            this.pnlBarDoanhThuContainer.BackColor = System.Drawing.Color.FromArgb(228, 212, 224);
            this.pnlBarDoanhThuContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBarDoanhThuContainer.Margin = new System.Windows.Forms.Padding(8, 6, 4, 6);
            this.pnlBarDoanhThuContainer.Padding = new System.Windows.Forms.Padding(12, 8, 12, 12);
            this.pnlBarDoanhThuContainer.Controls.Add(this.pnlBarDoanhThu);
            this.pnlBarDoanhThuContainer.Controls.Add(this.lblBarDoanhThuTitle);

            this.lblBarDoanhThuTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBarDoanhThuTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblBarDoanhThuTitle.ForeColor = System.Drawing.Color.FromArgb(30, 50, 110);
            this.lblBarDoanhThuTitle.Height = 30;
            this.lblBarDoanhThuTitle.Text = "Doanh thu thuê phòng";

            this.pnlBarDoanhThu.BackColor = System.Drawing.Color.White;
            this.pnlBarDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBarDoanhThu.Paint += pnlBarDoanhThu_Paint;
            this.pnlBarDoanhThu.MouseMove += pnlBarDoanhThu_MouseMove;
            this.pnlBarDoanhThu.Resize += (s, e) => this.pnlBarDoanhThu.Invalidate();

            // pnlBarSoPhongContainer
            this.pnlBarSoPhongContainer.BackColor = System.Drawing.Color.FromArgb(228, 212, 224);
            this.pnlBarSoPhongContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBarSoPhongContainer.Margin = new System.Windows.Forms.Padding(8, 6, 4, 4);
            this.pnlBarSoPhongContainer.Padding = new System.Windows.Forms.Padding(12, 8, 12, 12);
            this.pnlBarSoPhongContainer.Controls.Add(this.pnlBarSoPhong);
            this.pnlBarSoPhongContainer.Controls.Add(this.lblBarSoPhongTitle);

            this.lblBarSoPhongTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBarSoPhongTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblBarSoPhongTitle.ForeColor = System.Drawing.Color.FromArgb(30, 50, 110);
            this.lblBarSoPhongTitle.Height = 30;
            this.lblBarSoPhongTitle.Text = "Số phòng được đặt";

            this.pnlBarSoPhong.BackColor = System.Drawing.Color.White;
            this.pnlBarSoPhong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBarSoPhong.Paint += pnlBarSoPhong_Paint;
            this.pnlBarSoPhong.MouseMove += pnlBarSoPhong_MouseMove;
            this.pnlBarSoPhong.Resize += (s, e) => this.pnlBarSoPhong.Invalidate();

            // 
            // FormThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1152, 760);
            this.Controls.Add(this.tlpMain);
            this.Controls.Add(this.pnlTop);
            this.Name = "FormThongKe";
            this.Text = "Báo cáo thống kê kinh doanh";
            this.Load += FormThongKe_Load;

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.tlpMain.ResumeLayout(false);
            this.tlpCards.ResumeLayout(false);
            this.pnlCardPhong.ResumeLayout(false);
            this.pnlCardPhong.PerformLayout();
            this.pnlCardDichVu.ResumeLayout(false);
            this.pnlCardDichVu.PerformLayout();
            this.pnlCardSoPhong.ResumeLayout(false);
            this.pnlCardSoPhong.PerformLayout();
            this.tlpBody.ResumeLayout(false);
            this.tlpLeft.ResumeLayout(false);
            this.pnlTopHighlights.ResumeLayout(false);
            this.pnlTop1.ResumeLayout(false);
            this.pnlTop1.PerformLayout();
            this.pnlTop2.ResumeLayout(false);
            this.pnlTop2.PerformLayout();
            this.pnlTop3.ResumeLayout(false);
            this.pnlTop3.PerformLayout();
            this.pnlPieContainer.ResumeLayout(false);
            this.tlpRight.ResumeLayout(false);
            this.pnlBarDoanhThuContainer.ResumeLayout(false);
            this.pnlBarSoPhongContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCardPhong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCardDichVu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCardSoPhong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTop1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTop2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTop3)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private sealed class DoubleBufferedPanel : System.Windows.Forms.Panel
        {
            public DoubleBufferedPanel()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
            }
        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Button btnXemThongKe;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.TableLayoutPanel tlpCards;
        private System.Windows.Forms.Panel pnlCardPhong;
        private System.Windows.Forms.PictureBox picCardPhong;
        private System.Windows.Forms.Label lblCardPhongTitle;
        private System.Windows.Forms.Label lblDoanhThuPhong;
        private System.Windows.Forms.Panel pnlCardDichVu;
        private System.Windows.Forms.PictureBox picCardDichVu;
        private System.Windows.Forms.Label lblCardDichVuTitle;
        private System.Windows.Forms.Label lblDoanhThuDichVu;
        private System.Windows.Forms.Panel pnlCardSoPhong;
        private System.Windows.Forms.PictureBox picCardSoPhong;
        private System.Windows.Forms.Label lblCardSoPhongTitle;
        private System.Windows.Forms.Label lblSoPhongDat;
        private System.Windows.Forms.TableLayoutPanel tlpBody;
        private System.Windows.Forms.TableLayoutPanel tlpLeft;
        private System.Windows.Forms.TableLayoutPanel pnlTopHighlights;
        private System.Windows.Forms.Panel pnlTop1;
        private System.Windows.Forms.PictureBox picTop1;
        private System.Windows.Forms.Label lblTop1Title;
        private System.Windows.Forms.Label lblTopLoaiPhongDoanhThu;
        private System.Windows.Forms.Panel pnlTop2;
        private System.Windows.Forms.PictureBox picTop2;
        private System.Windows.Forms.Label lblTop2Title;
        private System.Windows.Forms.Label lblTopLoaiPhongDat;
        private System.Windows.Forms.Panel pnlTop3;
        private System.Windows.Forms.PictureBox picTop3;
        private System.Windows.Forms.Label lblTop3Title;
        private System.Windows.Forms.Label lblTopDichVuDoanhThu;
        private System.Windows.Forms.Panel pnlPieContainer;
        private System.Windows.Forms.Label lblPieTitle;
        private DoubleBufferedPanel pnlPieChart;
        private System.Windows.Forms.TableLayoutPanel tlpRight;
        private System.Windows.Forms.Panel pnlBarDoanhThuContainer;
        private System.Windows.Forms.Label lblBarDoanhThuTitle;
        private DoubleBufferedPanel pnlBarDoanhThu;
        private System.Windows.Forms.Panel pnlBarSoPhongContainer;
        private System.Windows.Forms.Label lblBarSoPhongTitle;
        private DoubleBufferedPanel pnlBarSoPhong;
        private System.Windows.Forms.ToolTip toolTipChart;
    }
}
