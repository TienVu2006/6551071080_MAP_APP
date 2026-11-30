using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using HotelManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.ThongKe
{
    public partial class FormThongKe : Form
    {
        private sealed class ThongKeLoaiPhong
        {
            public string TenLoaiPhong { get; set; } = "";
            public decimal DoanhThu { get; set; }
            public int SoLuot { get; set; }
        }

        private sealed class ThongKeDichVu
        {
            public string TenDichVu { get; set; } = "";
            public int SoLuong { get; set; }
            public decimal DoanhThu { get; set; }
        }

        private sealed class BarHitRegion
        {
            public RectangleF Rect { get; set; }
            public string Tooltip { get; set; } = "";
        }

        private sealed class PieSliceRegion
        {
            public RectangleF Bounds { get; set; }
            public float StartAngle { get; set; }
            public float SweepAngle { get; set; }
            public string Tooltip { get; set; } = "";
        }

        private static readonly Color[] PiePalette =
        {
            Color.FromArgb(65, 140, 240),
            Color.FromArgb(252, 180, 65),
            Color.FromArgb(224, 64, 10),
            Color.FromArgb(5, 100, 146),
            Color.FromArgb(120, 180, 80),
            Color.FromArgb(155, 89, 182),
            Color.FromArgb(26, 188, 156),
            Color.FromArgb(231, 76, 60)
        };

        private readonly CultureInfo _viVN = new CultureInfo("vi-VN");
        private List<ThongKeLoaiPhong> _dsLoaiPhong = new();
        private List<ThongKeDichVu> _dsDichVu = new();
        private readonly List<BarHitRegion> _barDoanhThuHits = new();
        private readonly List<BarHitRegion> _barSoPhongHits = new();
        private readonly List<PieSliceRegion> _pieHits = new();
        private string _lastTooltip = "";

        public FormThongKe()
        {
            InitializeComponent();
        }

        private void FormThongKe_Load(object? sender, EventArgs e)
        {
            dtpTuNgay.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpDenNgay.Value = DateTime.Today;
            TaiDuLieuThongKe();
        }

        private void btnXemThongKe_Click(object? sender, EventArgs e)
        {
            TaiDuLieuThongKe();
        }

        private string DinhDangTien(decimal soTien)
        {
            return soTien.ToString("N0", _viVN) + " VND";
        }

        private void TaiDuLieuThongKe()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;

            if (tuNgay > denNgay)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime denNgaySau = denNgay.AddDays(1);

            try
            {
                using var db = new HotelManagementContext();

                var dsChiTietPhong = db.Ctdps
                    .AsNoTracking()
                    .Where(c => c.DaXoa != true && c.CheckIn >= tuNgay && c.CheckIn < denNgaySau)
                    .Select(c => new
                    {
                        c.MaCtdp,
                        TenLph = c.MaPhNavigation.MaLphNavigation.TenLph,
                        ThanhTien = c.ThanhTien ?? 0m
                    })
                    .ToList();

                var dsMaCtdp = dsChiTietPhong.Select(c => c.MaCtdp).ToList();

                var dsChiTietDichVu = dsMaCtdp.Count == 0
                    ? new List<(string TenDv, int Sl, decimal ThanhTien)>()
                    : db.Ctdvs
                        .AsNoTracking()
                        .Where(v => v.DaXoa != true && dsMaCtdp.Contains(v.MaCtdp))
                        .Select(v => new
                        {
                            TenDv = v.MaDvNavigation.TenDv,
                            v.Sl,
                            ThanhTien = v.ThanhTien ?? (v.Sl * v.MaDvNavigation.DonGia)
                        })
                        .AsEnumerable()
                        .Select(v => (v.TenDv, v.Sl, v.ThanhTien))
                        .ToList();

                decimal doanhThuPhong = dsChiTietPhong.Sum(x => x.ThanhTien);
                decimal doanhThuDichVu = dsChiTietDichVu.Sum(x => x.ThanhTien);
                int soPhongDat = dsChiTietPhong.Count;

                lblDoanhThuPhong.Text = DinhDangTien(doanhThuPhong);
                lblDoanhThuDichVu.Text = DinhDangTien(doanhThuDichVu);
                lblSoPhongDat.Text = soPhongDat.ToString("N0", _viVN);

                _dsLoaiPhong = dsChiTietPhong
                    .GroupBy(x => x.TenLph)
                    .Select(g => new ThongKeLoaiPhong
                    {
                        TenLoaiPhong = g.Key,
                        DoanhThu = g.Sum(x => x.ThanhTien),
                        SoLuot = g.Count()
                    })
                    .OrderByDescending(x => x.DoanhThu)
                    .ToList();

                _dsDichVu = dsChiTietDichVu
                    .GroupBy(x => x.TenDv)
                    .Select(g => new ThongKeDichVu
                    {
                        TenDichVu = g.Key,
                        SoLuong = g.Sum(x => x.Sl),
                        DoanhThu = g.Sum(x => x.ThanhTien)
                    })
                    .OrderByDescending(x => x.DoanhThu)
                    .ToList();

                var topPhongDT = _dsLoaiPhong.OrderByDescending(x => x.DoanhThu).FirstOrDefault();
                lblTopLoaiPhongDoanhThu.Text = topPhongDT != null
                    ? $"{topPhongDT.TenLoaiPhong} ({DinhDangTien(topPhongDT.DoanhThu)})"
                    : "Chưa có dữ liệu";

                var topPhongLuot = _dsLoaiPhong.OrderByDescending(x => x.SoLuot).FirstOrDefault();
                lblTopLoaiPhongDat.Text = topPhongLuot != null
                    ? $"{topPhongLuot.TenLoaiPhong} ({topPhongLuot.SoLuot} lượt)"
                    : "Chưa có dữ liệu";

                var topDv = _dsDichVu.OrderByDescending(x => x.DoanhThu).FirstOrDefault();
                lblTopDichVuDoanhThu.Text = topDv != null
                    ? $"{topDv.TenDichVu} ({DinhDangTien(topDv.DoanhThu)})"
                    : "Chưa có dữ liệu";

                pnlBarDoanhThu.Invalidate();
                pnlBarSoPhong.Invalidate();
                pnlPieChart.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu thống kê: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pnlBarDoanhThu_Paint(object? sender, PaintEventArgs e)
        {
            var items = _dsLoaiPhong
                .Select(x => (Label: x.TenLoaiPhong, Value: (double)x.DoanhThu, Tip: $"{x.TenLoaiPhong}: {DinhDangTien(x.DoanhThu)}"))
                .ToList();
            VeBieuDoCot(e.Graphics, pnlBarDoanhThu.ClientRectangle, items, "Doanh thu theo loại phòng", true, _barDoanhThuHits);
        }

        private void pnlBarSoPhong_Paint(object? sender, PaintEventArgs e)
        {
            var items = _dsLoaiPhong
                .Select(x => (Label: x.TenLoaiPhong, Value: (double)x.SoLuot, Tip: $"{x.TenLoaiPhong}: {x.SoLuot} lượt đặt"))
                .ToList();
            VeBieuDoCot(e.Graphics, pnlBarSoPhong.ClientRectangle, items, "Số lượng đặt", false, _barSoPhongHits);
        }

        private void VeBieuDoCot(
            Graphics g,
            Rectangle bounds,
            List<(string Label, double Value, string Tip)> data,
            string legendText,
            bool isCurrency,
            List<BarHitRegion> hits)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            hits.Clear();

            using var fontAxis = new Font("Segoe UI", 8.5F);
            using var fontLegend = new Font("Segoe UI", 8.5F);
            using var brushText = new SolidBrush(Color.FromArgb(60, 60, 60));
            using var penGrid = new Pen(Color.FromArgb(215, 215, 215), 1F);
            using var penAxis = new Pen(Color.FromArgb(110, 110, 110), 1.2F);
            using var brushBar = new SolidBrush(Color.FromArgb(65, 140, 240));

            if (data.Count == 0)
            {
                using var sfEmpty = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("Không có dữ liệu trong khoảng thời gian này", fontAxis, brushText, bounds, sfEmpty);
                return;
            }

            int leftMargin = isCurrency ? 84 : 44;
            int rightMargin = 165;
            int topMargin = 20;
            int bottomMargin = 38;

            RectangleF plot = new RectangleF(
                leftMargin,
                topMargin,
                Math.Max(60, bounds.Width - leftMargin - rightMargin),
                Math.Max(40, bounds.Height - topMargin - bottomMargin));

            double rawMax = data.Max(x => x.Value);
            double maxVal = TinhMocToiDa(rawMax, isCurrency);
            int gridLines = 5;

            using var sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
            for (int i = 0; i <= gridLines; i++)
            {
                double val = maxVal * i / gridLines;
                float y = plot.Bottom - (float)(plot.Height * i / gridLines);
                g.DrawLine(penGrid, plot.Left, y, plot.Right, y);

                string label = isCurrency ? ((decimal)val).ToString("N0", _viVN) : val.ToString("0.#", _viVN);
                g.DrawString(label, fontAxis, brushText, new RectangleF(4, y - 10, leftMargin - 10, 20), sfRight);
            }

            g.DrawRectangle(penAxis, plot.X, plot.Y, plot.Width, plot.Height);

            float slotWidth = plot.Width / data.Count;
            float barWidth = Math.Min(68F, slotWidth * 0.55F);

            using var sfCenter = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Near,
                Trimming = StringTrimming.EllipsisCharacter
            };

            for (int i = 0; i < data.Count; i++)
            {
                float xCenter = plot.Left + slotWidth * (i + 0.5F);
                float barHeight = maxVal > 0 ? (float)(plot.Height * (data[i].Value / maxVal)) : 0;
                RectangleF barRect = new RectangleF(xCenter - barWidth / 2F, plot.Bottom - barHeight, barWidth, barHeight);

                g.FillRectangle(brushBar, barRect);
                hits.Add(new BarHitRegion { Rect = barRect, Tooltip = data[i].Tip });

                RectangleF lblRect = new RectangleF(xCenter - slotWidth / 2F, plot.Bottom + 4, slotWidth, bottomMargin - 6);
                g.DrawString(data[i].Label, fontAxis, brushText, lblRect, sfCenter);
            }

            // Legend on right
            float legX = plot.Right + 14;
            float legY = plot.Top + 4;
            g.FillRectangle(brushBar, legX, legY + 3, 14, 10);
            g.DrawString(legendText, fontLegend, brushText, legX + 20, legY);
        }

        private static double TinhMocToiDa(double rawMax, bool isCurrency)
        {
            if (rawMax <= 0) return isCurrency ? 100000 : 5;
            double magnitude = Math.Pow(10, Math.Floor(Math.Log10(rawMax)));
            double normalized = rawMax / magnitude;
            double nice = normalized <= 1 ? 1
                        : normalized <= 2 ? 2
                        : normalized <= 5 ? 5
                        : 10;
            double result = nice * magnitude;
            return result < rawMax ? result * 1.2 : result;
        }

        private void pnlPieChart_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            _pieHits.Clear();

            Rectangle bounds = pnlPieChart.ClientRectangle;
            using var font = new Font("Segoe UI", 8.5F);
            using var brushText = new SolidBrush(Color.FromArgb(50, 50, 50));

            int totalQty = _dsDichVu.Sum(x => x.SoLuong);
            if (_dsDichVu.Count == 0 || totalQty <= 0)
            {
                using var sfEmpty = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("Chưa có dịch vụ nào được sử dụng", font, brushText, bounds, sfEmpty);
                return;
            }

            int legendWidth = Math.Min(175, bounds.Width / 2 - 10);
            int pieAreaW = Math.Max(80, bounds.Width - legendWidth - 20);
            int diameter = Math.Max(60, Math.Min(pieAreaW - 44, bounds.Height - 44));
            RectangleF pieRect = new RectangleF(
                10 + (pieAreaW - diameter) / 2F,
                (bounds.Height - diameter) / 2F,
                diameter,
                diameter);

            float startAngle = -90F;
            float cx = pieRect.X + pieRect.Width / 2F;
            float cy = pieRect.Y + pieRect.Height / 2F;
            float labelRadius = diameter / 2F + 14F;

            using var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            for (int i = 0; i < _dsDichVu.Count; i++)
            {
                var dv = _dsDichVu[i];
                float sweep = 360F * dv.SoLuong / totalQty;
                Color sliceColor = PiePalette[i % PiePalette.Length];

                using var brush = new SolidBrush(sliceColor);
                g.FillPie(brush, pieRect.X, pieRect.Y, pieRect.Width, pieRect.Height, startAngle, sweep);

                _pieHits.Add(new PieSliceRegion
                {
                    Bounds = pieRect,
                    StartAngle = startAngle,
                    SweepAngle = sweep,
                    Tooltip = $"{dv.TenDichVu}: {dv.SoLuong} lượt ({DinhDangTien(dv.DoanhThu)})"
                });

                double midRad = (startAngle + sweep / 2F) * Math.PI / 180.0;
                float lx = cx + (float)(Math.Cos(midRad) * labelRadius);
                float ly = cy + (float)(Math.Sin(midRad) * labelRadius);
                g.DrawString(dv.SoLuong.ToString(), font, brushText, lx, ly, sfCenter);

                startAngle += sweep;
            }

            // Legend on right
            float legX = pieAreaW + 14;
            float legY = 16;
            for (int i = 0; i < _dsDichVu.Count; i++)
            {
                if (legY + 18 > bounds.Height) break;
                Color c = PiePalette[i % PiePalette.Length];
                using var brush = new SolidBrush(c);
                g.FillRectangle(brush, legX, legY + 3, 12, 10);
                RectangleF textRect = new RectangleF(legX + 18, legY, legendWidth - 22, 18);
                g.DrawString(_dsDichVu[i].TenDichVu, font, brushText, textRect);
                legY += 20;
            }
        }

        private void pnlBarDoanhThu_MouseMove(object? sender, MouseEventArgs e)
        {
            CapNhatTooltipBar(pnlBarDoanhThu, _barDoanhThuHits, e.Location);
        }

        private void pnlBarSoPhong_MouseMove(object? sender, MouseEventArgs e)
        {
            CapNhatTooltipBar(pnlBarSoPhong, _barSoPhongHits, e.Location);
        }

        private void CapNhatTooltipBar(Control target, List<BarHitRegion> hits, Point pt)
        {
            var hit = hits.FirstOrDefault(h => h.Rect.Contains(pt));
            string tip = hit?.Tooltip ?? "";
            if (tip != _lastTooltip)
            {
                _lastTooltip = tip;
                toolTipChart.SetToolTip(target, tip);
            }
        }

        private void pnlPieChart_MouseMove(object? sender, MouseEventArgs e)
        {
            string tip = "";
            if (_pieHits.Count > 0)
            {
                RectangleF r = _pieHits[0].Bounds;
                float cx = r.X + r.Width / 2F;
                float cy = r.Y + r.Height / 2F;
                float dx = e.X - cx;
                float dy = e.Y - cy;
                float radius = r.Width / 2F;
                if (dx * dx + dy * dy <= radius * radius)
                {
                    double angle = Math.Atan2(dy, dx) * 180.0 / Math.PI;
                    if (angle < -90) angle += 360;
                    foreach (var s in _pieHits)
                    {
                        if (angle >= s.StartAngle && angle <= s.StartAngle + s.SweepAngle)
                        {
                            tip = s.Tooltip;
                            break;
                        }
                    }
                }
            }

            if (tip != _lastTooltip)
            {
                _lastTooltip = tip;
                toolTipChart.SetToolTip(pnlPieChart, tip);
            }
        }
    }
}
