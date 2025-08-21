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

namespace NTM_CuaHangThoiTrangHeyyou.Admin
{
    public partial class BaoCaoDoanhThu : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnXuatBaoCao_Click(object sender, EventArgs e)
        {
            if (!DateTime.TryParse(txtFromDate.Text, out DateTime fromDate) || !DateTime.TryParse(txtToDate.Text, out DateTime toDate))
            {
                lblMessage.Text = "Vui lòng chọn ngày hợp lệ!";
                return;
            }

            var reportData = LayDuLieuDoanhThu(fromDate, toDate);
            if (reportData.Count == 0)
            {
                lblMessage.Text = "Không có đơn hàng nào trong khoảng thời gian đã chọn.";
                return;
            }

            XuatPdf(reportData, fromDate, toDate);
        }

        private List<ThongTinDonHang> LayDuLieuDoanhThu(DateTime from, DateTime to)
        {
            var result = new List<ThongTinDonHang>();
            using (var con = new SqlConnection(KN.GetConnectionString()))
            {
                con.Open();
                string sql = @"
            SELECT d.MaDonHang, d.NgayDatHang, sp.TenSanPham, ct.SoLuong, sp.GiaBan
            FROM DonHang d
            JOIN ChiTietDonHang ct ON d.MaDonHang = ct.MaDonHang
            JOIN SanPham sp ON ct.MaSanPham = sp.MaSanPham
            WHERE d.HuyDon = 0 AND d.NgayDatHang BETWEEN @From AND @To
            ORDER BY d.NgayDatHang, d.MaDonHang";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@From", from);
                    cmd.Parameters.AddWithValue("@To", to);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var dh = new ThongTinDonHang
                            {
                                MaDonHang = reader.GetInt32(0),
                                NgayDatHang = reader.GetDateTime(1),
                                TenSanPham = reader.GetString(2),
                                SoLuong = reader.GetInt32(3),
                                GiaBan = reader.GetDecimal(4)
                            };
                            result.Add(dh);
                        }
                    }
                }
            }
            return result;
        }

        private void XuatPdf(List<ThongTinDonHang> data, DateTime from, DateTime to)
        {
            var grouped = data.GroupBy(x => new { x.MaDonHang, x.NgayDatHang }).ToList();
            using (MemoryStream ms = new MemoryStream())
            {
                Document doc = new Document(PageSize.A4, 30f, 30f, 40f, 30f);
                PdfWriter.GetInstance(doc, ms);
                doc.Open();

                var titleFont = FontFactory.GetFont("Arial", 16, Font.BOLD, BaseColor.BLACK);
                var headerFont = FontFactory.GetFont("Arial", 12, Font.BOLD);
                var bodyFont = FontFactory.GetFont("Arial", 11);
                var bold = FontFactory.GetFont("Arial", 11, Font.BOLD);

                doc.Add(new Paragraph("BÁO CÁO DOANH THU", titleFont) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph($"Từ ngày: {from:dd/MM/yyyy} - Đến ngày: {to:dd/MM/yyyy}\n\n", bodyFont));

                decimal tongDoanhThu = 0;

                foreach (var group in grouped)
                {
                    doc.Add(new Paragraph($"Mã đơn hàng: {group.Key.MaDonHang} - Ngày đặt: {group.Key.NgayDatHang:dd/MM/yyyy}", bold));
                    PdfPTable table = new PdfPTable(4);
                    table.WidthPercentage = 100;
                    table.SetWidths(new float[] { 40, 20, 20, 20 });

                    table.AddCell(new Phrase("Tên sản phẩm", headerFont));
                    table.AddCell(new Phrase("Số lượng", headerFont));
                    table.AddCell(new Phrase("Đơn giá", headerFont));
                    table.AddCell(new Phrase("Thành tiền", headerFont));

                    decimal tong = 0;
                    foreach (var item in group)
                    {
                        decimal thanhTien = item.GiaBan * item.SoLuong;
                        tong += thanhTien;

                        table.AddCell(new Phrase(item.TenSanPham, bodyFont));
                        table.AddCell(new Phrase(item.SoLuong.ToString(), bodyFont));
                        table.AddCell(new Phrase($"{item.GiaBan:N0} đ", bodyFont));
                        table.AddCell(new Phrase($"{thanhTien:N0} đ", bodyFont));
                    }

                    tongDoanhThu += tong;

                    PdfPCell cell = new PdfPCell(new Phrase($"Tổng đơn: {tong:N0} đ", bold))
                    {
                        Colspan = 4,
                        HorizontalAlignment = Element.ALIGN_RIGHT,
                        BackgroundColor = new BaseColor(240, 240, 240)
                    };
                    table.AddCell(cell);

                    doc.Add(table);
                    doc.Add(new Paragraph("\n"));
                }

                doc.Add(new Paragraph($"Tổng doanh thu toàn bộ: {tongDoanhThu:N0} đ", bold));
                doc.Close();

                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", $"attachment;filename=BaoCaoDoanhThu_{DateTime.Now:yyyyMMdd}.pdf");
                Response.Cache.SetCacheability(HttpCacheability.NoCache);
                Response.BinaryWrite(ms.ToArray());
                Response.End();
            }
        }

        public class ThongTinDonHang
        {
            public int MaDonHang { get; set; }
            public DateTime NgayDatHang { get; set; }
            public string TenSanPham { get; set; }
            public int SoLuong { get; set; }
            public decimal GiaBan { get; set; }
        }

    }
}