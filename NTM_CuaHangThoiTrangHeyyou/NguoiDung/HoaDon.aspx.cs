using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NTM_CuaHangThoiTrangHeyyou.NguoiDung
{
    public partial class HoaDon : System.Web.UI.Page
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter sda;
        DataTable dt;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["MaNguoiDung"] == null)
                {
                    Response.Redirect("DangNhap.aspx");
                }
                else if (Request.QueryString["id"] != null)
                {
                    rOrderItem.DataSource = GetOrderDetails();
                    rOrderItem.DataBind();
                }
                else
                {
                    ShowErrorAlert("Không tìm thấy hóa đơn!");
                }
                if (Request.QueryString["status"] == "success")
                {
                    ShowSuccessAlert("Thanh toán thành công!");
                }

            }
        }
        DataTable GetOrderDetails()
        {
            int orderId = Convert.ToInt32(Request.QueryString["id"]);
            using (var con = new SqlConnection(KN.GetConnectionString()))
            using (var cmd = new SqlCommand("Invoice", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "INVOICEBYID");
                cmd.Parameters.AddWithValue("@OrderId", orderId);
                var dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }
        void ShowSuccessAlert(string message)
        {
            string script = $@"
        Swal.fire({{
            title: 'Thành công!',
            html: '{message}',
            icon: 'success',
            confirmButtonText: 'OK'
        }});";
            ScriptManager.RegisterStartupScript(this, GetType(), "SuccessAlert", script, true);
        }

        class HoaDonInfo
        {
            public string MaDonHang { get; set; }
            public string TenKhach { get; set; }
            public string SoDienThoai { get; set; }
            public string DiaChi { get; set; }
            public DateTime NgayXuat { get; set; }
            public DataTable ChiTiet { get; set; }
        }

        HoaDonInfo GetFullOrderInfo()
        {
            int orderId = Convert.ToInt32(Request.QueryString["id"]);
            var info = new HoaDonInfo();
            using (var con = new SqlConnection(KN.GetConnectionString()))
            {
                string sql = @"
    SELECT 
        d.MaDonHang, 
        tt.HoTen, 
        tt.SoDienThoai, 
        tt.DiaChi, 
        d.NgayDatHang
    FROM DonHang d
    INNER JOIN ThanhToan tt ON d.MaThanhToan = tt.MaThanhToan
    WHERE tt.MaThanhToan = @PaymentId";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@PaymentId", orderId);
                    con.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            info.MaDonHang = dr["MaDonHang"].ToString();
                            info.TenKhach = dr["HoTen"].ToString();
                            info.SoDienThoai = dr["SoDienThoai"].ToString();
                            info.DiaChi = dr["DiaChi"].ToString();
                            info.NgayXuat = dr["NgayDatHang"] != DBNull.Value ? Convert.ToDateTime(dr["NgayDatHang"]) : DateTime.Now;
                        }
                    }
                    con.Close();
                }
                // Lấy chi tiết đơn hàng
                using (var cmd = new SqlCommand("Invoice", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", "INVOICEBYID");
                    cmd.Parameters.AddWithValue("@OrderId", orderId);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    info.ChiTiet = dt;
                }
            }
            return info;
        }

        void ShowErrorAlert(string message)
        {
            string script = $@"
                Swal.fire({{
                    title: 'Lỗi!',
                    html: '{message}',
                    icon: 'error',
                }});
            ";
            ScriptManager.RegisterStartupScript(this, GetType(), "ErrorAlert", script, true);
        }

        void ExportToPdf(HoaDonInfo hd, string strPdfPath, string strHeader)
        {
            try
            {
                using (FileStream fs = new FileStream(strPdfPath, FileMode.Create, FileAccess.Write, FileShare.None))
                using (Document document = new Document(PageSize.A4, 35, 35, 40, 40))
                {
                    PdfWriter writer = PdfWriter.GetInstance(document, fs);
                    document.Open();

                    // Logo
                    string logoPath = HttpContext.Current.Server.MapPath("~/HinhAnh/logo_dep.png");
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
                    document.Add(new Paragraph("Chất lượng là đam mê! ", fontItalic) { Alignment = Element.ALIGN_CENTER, SpacingAfter = 2f });

                    // Tiêu đề
                    document.Add(new Paragraph(strHeader.ToUpper(), fontTitle)
                    {
                        Alignment = Element.ALIGN_CENTER,
                        SpacingAfter = 10f
                    });

                    // Thông tin khách hàng
                    PdfPTable tblInfo = new PdfPTable(2) { WidthPercentage = 100, SpacingAfter = 5f };
                    tblInfo.SetWidths(new float[] { 0.2f, 0.8f });
                    tblInfo.DefaultCell.Border = Rectangle.NO_BORDER;
                    tblInfo.AddCell(new Phrase("Số:", fontCell));
                    tblInfo.AddCell(new Phrase(hd.MaDonHang ?? "", fontCell));
                    tblInfo.AddCell(new Phrase("Khách hàng:", fontCell));
                    tblInfo.AddCell(new Phrase(hd.TenKhach ?? "", fontCell));
                    tblInfo.AddCell(new Phrase("Điện thoại:", fontCell));
                    tblInfo.AddCell(new Phrase(hd.SoDienThoai ?? "", fontCell));
                    tblInfo.AddCell(new Phrase("Địa chỉ:", fontCell));
                    tblInfo.AddCell(new Phrase(hd.DiaChi ?? "", fontCell));
                    document.Add(tblInfo);

                    // Bảng sản phẩm
                    PdfPTable table = new PdfPTable(5)
                    {
                        WidthPercentage = 100,
                        SpacingAfter = 10f
                    };
                    table.SetWidths(new float[] { 0.08f, 0.40f, 0.20f, 0.18f, 0.22f });

                    string[] headers = { "STT", "TÊN HÀNG", "SỐ LƯỢNG", "ĐƠN GIÁ", "THÀNH TIỀN" };
                    foreach (var h in headers)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(h, fontHeader))
                        {
                            BackgroundColor = BaseColor.LIGHT_GRAY,
                            HorizontalAlignment = Element.ALIGN_CENTER,
                            Padding = 5,
                            BorderWidth = 1
                        };
                        table.AddCell(cell);
                    }

                    double grandTotal = 0;
                    int stt = 1;
                    foreach (DataRow row in hd.ChiTiet.Rows)
                    {
                        table.AddCell(new PdfPCell(new Phrase(stt.ToString(), fontCell)) { HorizontalAlignment = Element.ALIGN_CENTER });
                        table.AddCell(new PdfPCell(new Phrase(row["TenSanPham"].ToString(), fontCell)));
                        table.AddCell(new PdfPCell(new Phrase(row["SoLuong"].ToString(), fontCell)) { HorizontalAlignment = Element.ALIGN_CENTER });

                        string gia = row["Gia"] != DBNull.Value ? string.Format("{0:#,0}", row["Gia"]) : "";
                        string tong = row["TotalPrice"] != DBNull.Value ? string.Format("{0:#,0}", row["TotalPrice"]) : "";

                        table.AddCell(new PdfPCell(new Phrase(gia, fontCell)) { HorizontalAlignment = Element.ALIGN_RIGHT });
                        table.AddCell(new PdfPCell(new Phrase(tong, fontCell)) { HorizontalAlignment = Element.ALIGN_RIGHT });

                        if (double.TryParse(row["TotalPrice"]?.ToString(), out double tien))
                            grandTotal += tien;

                        stt++;
                    }

                    for (; stt <= 9; stt++)
                    {
                        for (int i = 0; i < 5; i++)
                            table.AddCell(new PdfPCell(new Phrase(" ", fontCell)) { FixedHeight = 18 });
                    }

                    double shippingFee = grandTotal >= 280000 ? 0 : 38000;
                    string phiShipText = shippingFee > 0 ? string.Format("{0:#,0}", shippingFee) : "0";

                    PdfPCell cellShip = new PdfPCell(new Phrase("Phí ship", fontCell))
                    {
                        Colspan = 4,
                        Border = 1,
                        HorizontalAlignment = Element.ALIGN_RIGHT,
                        Padding = 5
                    };
                    table.AddCell(cellShip);
                    table.AddCell(new PdfPCell(new Phrase(phiShipText, fontCell)) { HorizontalAlignment = Element.ALIGN_RIGHT });

                    double tongCuoi = grandTotal + shippingFee;
                    System.Diagnostics.Debug.WriteLine("tongCuoi = " + tongCuoi);

                    PdfPCell totalLabel1 = new PdfPCell(new Phrase("Ngày " + DateTime.Now.ToString("dd/MM/yyyy"), fontItalic))
                    {                    
                        Colspan = 4,
                        HorizontalAlignment = Element.ALIGN_LEFT,
                        Padding = 5,
                        Border = 1
                    };
                    table.AddCell(totalLabel1);
                    table.AddCell(new PdfPCell(new Phrase("", fontHeader)) { Border = 1 });
                    PdfPCell totalLabel = new PdfPCell(new Phrase("TỔNG CỘNG", fontHeader))
                    {
                        Colspan = 4,
                        HorizontalAlignment = Element.ALIGN_RIGHT,
                        Padding = 5,
                        Border = 1
                    };
                    table.AddCell(totalLabel);
                    PdfPCell totalValue = new PdfPCell(new Phrase(string.Format("{0:#,0}", tongCuoi), fontHeader))
                    {
                        HorizontalAlignment = Element.ALIGN_RIGHT,
                        Padding = 5,
                        Border = 1
                    };
                    table.AddCell(totalValue);

                    document.Add(table);

                    // Font cho chữ ký số
                    string symbolFontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "seguisym.ttf");
                    BaseFont bfSymbol = BaseFont.CreateFont(symbolFontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                    Font fontGreenCheck = new Font(bfSymbol, 30, Font.NORMAL, new BaseColor(0, 160, 0));
                    Font fontRed = new Font(bfVietnamese, 9, Font.BOLD, BaseColor.RED);

                    // Chữ ký số
                    Paragraph digitalSign = new Paragraph();
                    digitalSign.Alignment = Element.ALIGN_LEFT;
                    digitalSign.SpacingBefore = 1f;
                    digitalSign.SetLeading(0, 1.5f);
                    Chunk checkChunk = new Chunk("✔ ", fontGreenCheck);
                    checkChunk.SetTextRise(3);
                    digitalSign.Add(checkChunk);
                    digitalSign.Add(new Chunk("Signature valid\n", fontRed));
                    digitalSign.Add(new Chunk("\nĐược ký bởi: ", fontRed));
                    digitalSign.Add(new Chunk("CÔNG TY TNHH MTV HEYYOU STUDIO", fontRed));
                    digitalSign.Add(Chunk.NEWLINE);
                    digitalSign.Add(new Chunk("\nNgày ký: ", fontRed));
                    digitalSign.Add(new Chunk(DateTime.Now.ToString("dd/MM/yyyy"), fontRed));

                    // Bảng ký tên
                    PdfPTable signTable = new PdfPTable(2)
                    {
                        WidthPercentage = 100,
                        SpacingBefore = 20f
                    };
                    signTable.SetWidths(new float[] { 0.5f, 0.5f });

                    PdfPTable leftColumn = new PdfPTable(1);
                    leftColumn.DefaultCell.Border = Rectangle.NO_BORDER;

                    PdfPCell cell1 = new PdfPCell(new Phrase("Người mua hàng", fontCell));
                    cell1.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell1.Border = Rectangle.NO_BORDER;
                    leftColumn.AddCell(cell1);

                    PdfPCell cell2 = new PdfPCell(new Phrase("Ký, ghi rõ họ tên", fontItalic));
                    cell2.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell2.Border = Rectangle.NO_BORDER;
                    leftColumn.AddCell(cell2);
                    PdfPCell cell3 = new PdfPCell(new Phrase("\n\n\n" + (hd.TenKhach ?? ""), fontCell));
                    cell3.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell3.Border = Rectangle.NO_BORDER;
                    leftColumn.AddCell(cell3);


                    PdfPTable rightColumn = new PdfPTable(1);
                    rightColumn.DefaultCell.Border = Rectangle.NO_BORDER;

                    PdfPCell cell4 = new PdfPCell(new Phrase("Người bán hàng", fontCell));
                    cell4.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell4.Border = Rectangle.NO_BORDER;
                    rightColumn.AddCell(cell4);

                    PdfPCell cell5 = new PdfPCell(new Phrase("Ký, ghi rõ họ tên", fontItalic));
                    cell5.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell5.Border = Rectangle.NO_BORDER;
                    rightColumn.AddCell(cell5);

                    PdfPCell cellSign = new PdfPCell(digitalSign)
                    {
                        Border = Rectangle.BOX,
                        BorderColor = BaseColor.RED,
                        Padding = 10f,
                        BackgroundColor = new BaseColor(255, 250, 250)
                    };
                    rightColumn.AddCell(cellSign);

                    signTable.AddCell(new PdfPCell(leftColumn) { Border = Rectangle.NO_BORDER });
                    signTable.AddCell(new PdfPCell(rightColumn) { Border = Rectangle.NO_BORDER });

                    document.Add(signTable);

                    document.Close();
                    writer.Close();
                }
            }
            catch (Exception ex)
            {
                ShowErrorAlert("Lỗi khi tạo file PDF: " + ex.Message);
            }
        }


        protected void lbDownloadInvoice_Click(object sender, EventArgs e)
        {
            try
            {
                string downloadPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    "Downloads", "hoadon.pdf"
                );
                var info = GetFullOrderInfo();
                ExportToPdf(info, downloadPath, "HÓA ĐƠN BÁN LẺ");
                Response.ContentType = "application/pdf";
                Response.AppendHeader("Content-Disposition", "attachment; filename=hoadon.pdf");
                Response.TransmitFile(downloadPath);
                Response.Flush();
            }
            catch (Exception ex)
            {
                ShowErrorAlert("Lỗi khi tải hóa đơn: " + ex.Message);
            }
        }

    }
}