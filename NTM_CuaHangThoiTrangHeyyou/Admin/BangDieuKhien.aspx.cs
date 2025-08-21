using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;

namespace NTM_CuaHangThoiTrangHeyyou.Admin
{
    public partial class BangDieuKhien : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["breadCrumbTitle"] = "Trang chủ";
                Session["breadCrumbPage"] = "Bảng điều khiển";
                LoadThongKe();
                LoadDuLieuDoanhThuTheoThang();
                LoadDuLieuDonHangTheoThang();
                LoadDuLieuSanPhamBanChay();
                LoadDuLieuSanPhamTheoDanhMuc();
            }
        }

        private void LoadThongKe()
        {
            using (var con = new SqlConnection(KN.GetConnectionString()))
            {
                con.Open();
                lblTongDanhMuc.Text = GetCount("DanhMuc", con).ToString();
                lblTongSanPham.Text = GetCount("SanPham", con).ToString();
                lblTongNguoiDung.Text = GetCount("NguoiDung", con).ToString();
                lblTongDonHang.Text = GetCount("DonHang", con).ToString();
            }
        }

        private int GetCount(string tableName, SqlConnection conn)
        {
            using (var cmd = new SqlCommand($"SELECT COUNT(*) FROM {tableName}", conn))
            {
                return (int)cmd.ExecuteScalar();
            }
        }

        private void LoadDuLieuDoanhThuTheoThang()
        {
            var labels = new List<string>();
            var values = new List<decimal>();
            using (var con = new SqlConnection(KN.GetConnectionString()))
            {
                con.Open();
                string sql = @"
                    SELECT FORMAT(d.NgayDatHang, 'yyyy-MM') AS Thang,
                        SUM(sp.GiaBan * ct.SoLuong) AS DoanhThu
                    FROM DonHang d
                    JOIN ChiTietDonHang ct ON d.MaDonHang = ct.MaDonHang
                    JOIN SanPham sp ON ct.MaSanPham = sp.MaSanPham
                    WHERE d.HuyDon = 0
                    GROUP BY FORMAT(d.NgayDatHang, 'yyyy-MM')
                    ORDER BY Thang";
                using (var cmd = new SqlCommand(sql, con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        labels.Add(reader.IsDBNull(0) ? "Unknown" : reader.GetString(0));
                        values.Add(reader.IsDBNull(1) ? 0m : reader.GetDecimal(1));
                    }
                }
            }
            hdnLabels.Value = string.Join(",", labels);
            hdnValues.Value = string.Join(",", values.Select(v => v.ToString("F2")));
        }

        private void LoadDuLieuDonHangTheoThang()
        {
            var labels = new List<string>();
            var values = new List<int>();
            using (var con = new SqlConnection(KN.GetConnectionString()))
            {
                con.Open();
                string sql = @"
                    SELECT FORMAT(NgayDatHang, 'yyyy-MM') AS Thang, COUNT(*) AS SoDon
                    FROM DonHang
                    WHERE HuyDon = 0
                    GROUP BY FORMAT(NgayDatHang, 'yyyy-MM')
                    ORDER BY Thang";
                using (var cmd = new SqlCommand(sql, con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        labels.Add(reader.IsDBNull(0) ? "Unknown" : reader.GetString(0));
                        values.Add(reader.IsDBNull(1) ? 0 : reader.GetInt32(1));
                    }
                }
            }
            hdnOrderLabels.Value = string.Join(",", labels);
            hdnOrderValues.Value = string.Join(",", values.Select(v => v.ToString()));
        }

        private void LoadDuLieuSanPhamBanChay()
        {
            var labels = new List<string>();
            var values = new List<int>();
            using (var con = new SqlConnection(KN.GetConnectionString()))
            {
                con.Open();
                string sql = @"
                    SELECT TOP 7 sp.TenSanPham, SUM(ct.SoLuong) AS TongBan
                    FROM ChiTietDonHang ct
                    JOIN SanPham sp ON ct.MaSanPham = sp.MaSanPham
                    GROUP BY sp.TenSanPham
                    ORDER BY TongBan DESC";
                using (var cmd = new SqlCommand(sql, con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        labels.Add(reader.IsDBNull(0) ? "Unknown" : reader.GetString(0));
                        values.Add(reader.IsDBNull(1) ? 0 : reader.GetInt32(1));
                    }
                }
            }
            hdnProductLabels.Value = string.Join(",", labels);
            hdnProductValues.Value = string.Join(",", values.Select(v => v.ToString()));
        }

        private void LoadDuLieuSanPhamTheoDanhMuc()
        {
            var labels = new List<string>();
            var values = new List<int>();
            using (var con = new SqlConnection(KN.GetConnectionString()))
            {
                con.Open();
                string sql = @"
                    SELECT dm.TenDanhMuc, COUNT(sp.MaSanPham) AS SoLuong
                    FROM DanhMuc dm
                    LEFT JOIN SanPham sp ON sp.MaDanhMuc = dm.MaDanhMuc
                    GROUP BY dm.TenDanhMuc
                    ORDER BY dm.TenDanhMuc";
                using (var cmd = new SqlCommand(sql, con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        labels.Add(reader.IsDBNull(0) ? "Unknown" : reader.GetString(0));
                        values.Add(reader.IsDBNull(1) ? 0 : reader.GetInt32(1));
                    }
                }
            }
            hdnCatLabels.Value = string.Join(",", labels);
            hdnCatValues.Value = string.Join(",", values.Select(v => v.ToString()));
        }
        private DataTable LayDuLieuDoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            DataTable dt = new DataTable();
            string connStr = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = @"
           SELECT 
        p.MaSanPham AS MaSP,
        p.TenSanPham AS TenSP,
        SUM(ctdh.SoLuong) AS SoLuong,
        p.GiaBan,
        SUM(ctdh.SoLuong * p.GiaBan) AS ThanhTien
    FROM DonHang dh
    JOIN ChiTietDonHang ctdh ON dh.MaDonHang = ctdh.MaDonHang
    JOIN SanPham p ON ctdh.MaSanPham = p.MaSanPham
    WHERE dh.NgayDatHang BETWEEN @TuNgay AND @DenNgay
    GROUP BY p.MaSanPham, p.TenSanPham, p.GiaBan
    ORDER BY p.TenSanPham
";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
                    cmd.Parameters.AddWithValue("@DenNgay", denNgay);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        protected void btnXuatBaoCao_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = DateTime.Parse(txtTuNgay.Text);
            DateTime denNgay = DateTime.Parse(txtDenNgay.Text);
            DataTable dt = LayDuLieuDoanhThu(tuNgay, denNgay);

            string strPdfPath = Server.MapPath("~/BaoCao/DoanhThu.pdf");
            string folderPath = Path.GetDirectoryName(strPdfPath);
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            using (FileStream fs = new FileStream(strPdfPath, FileMode.Create, FileAccess.Write, FileShare.None))
            using (Document document = new Document(PageSize.A4, 35, 35, 40, 40))
            {
                PdfWriter writer = PdfWriter.GetInstance(document, fs);
                document.Open();

                // Logo
                string logoPath = Server.MapPath("~/HinhAnh/logo_dep.png");
                if (File.Exists(logoPath))
                {
                    iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(logoPath);
                    logo.ScaleToFit(90f, 90f);
                    logo.Alignment = Element.ALIGN_LEFT;
                    document.Add(logo);
                }

                // Font setup
                string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                BaseFont bfVietnamese = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                var fontTitle = new Font(bfVietnamese, 18, Font.BOLD);
                var fontHeader = new Font(bfVietnamese, 12, Font.BOLD);
                var fontCell = new Font(bfVietnamese, 11, Font.NORMAL);
                var fontItalic = new Font(bfVietnamese, 10, Font.ITALIC);
 // Thông tin công ty
                document.Add(new Paragraph("CÔNG TY TNHH MTV HEYYOU STUDIO", fontHeader) { Alignment = Element.ALIGN_CENTER });
                document.Add(new Paragraph("MST: 0316739527", fontCell) { Alignment = Element.ALIGN_CENTER });
                document.Add(new Paragraph("Điện thoại: 02822086269", fontCell) { Alignment = Element.ALIGN_CENTER });
                document.Add(new Paragraph("ĐC: 5B Đường Số 2, Khu phố 1, Thủ Đức, Hồ Chí Minh", fontCell) { Alignment = Element.ALIGN_CENTER });

                document.Add(Chunk.NEWLINE);
                // Tiêu đề
                document.Add(new Paragraph("BÁO CÁO DOANH THU", fontTitle) { Alignment = Element.ALIGN_CENTER });
                document.Add(new Paragraph($"Từ ngày {tuNgay:dd/MM/yyyy} đến {denNgay:dd/MM/yyyy}", fontItalic) { Alignment = Element.ALIGN_CENTER });
                document.Add(Chunk.NEWLINE);

               

                // Bảng dữ liệu
                PdfPTable table = new PdfPTable(5) { WidthPercentage = 100 };
                float[] widths = new float[] { 15f, 35f, 15f, 15f, 20f };
                table.SetWidths(widths);

                table.AddCell(new PdfPCell(new Phrase("Mã sản phẩm", fontHeader)));
                table.AddCell(new PdfPCell(new Phrase("Tên sản phẩm", fontHeader)));
                table.AddCell(new PdfPCell(new Phrase("Số lượng", fontHeader)));
                table.AddCell(new PdfPCell(new Phrase("Đơn giá", fontHeader)));
                table.AddCell(new PdfPCell(new Phrase("Thành tiền", fontHeader)));

                decimal tongTien = 0;
                foreach (DataRow row in dt.Rows)
                {
                    table.AddCell(new PdfPCell(new Phrase(row["MaSP"].ToString(), fontCell)));
                    table.AddCell(new PdfPCell(new Phrase(row["TenSP"].ToString(), fontCell)));
                    table.AddCell(new PdfPCell(new Phrase(row["SoLuong"].ToString(), fontCell)));
                    table.AddCell(new PdfPCell(new Phrase(((decimal)row["GiaBan"]).ToString("N0"), fontCell)));
                    table.AddCell(new PdfPCell(new Phrase(((decimal)row["ThanhTien"]).ToString("N0"), fontCell)));

                    tongTien += (decimal)row["ThanhTien"];
                }

                document.Add(table);
                document.Add(Chunk.NEWLINE);

                // Tổng doanh thu
                Paragraph tongDoanhThu = new Paragraph($"TỔNG DOANH THU: {tongTien:N0} VNĐ", fontHeader);
                tongDoanhThu.Alignment = Element.ALIGN_RIGHT;
                document.Add(tongDoanhThu);

                document.Close();
            }

            Response.ContentType = "application/pdf";
            Response.AppendHeader("Content-Disposition", "attachment; filename=DoanhThu.pdf");
            Response.TransmitFile(strPdfPath);
            Response.End();
        }

      
    }
}