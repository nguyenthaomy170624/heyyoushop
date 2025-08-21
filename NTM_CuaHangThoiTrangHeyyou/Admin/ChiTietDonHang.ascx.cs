using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using DinkToPdf;
using DinkToPdf.Contracts;
namespace NTM_CuaHangThoiTrangHeyyou.Admin
{
    public partial class ChiTietDonHang : System.Web.UI.UserControl
    {

        private string connStr = KetNoi.getConnection();

        public int MaDonHang
        {
            get
            {
                int id;
                return int.TryParse(hfMaDonHang.Value, out id) ? id : 0;
            }
            set
            {
                hfMaDonHang.Value = value.ToString();
            }
        }

        public void LoadThongTin(int maDonHang)
        {
            MaDonHang = maDonHang;
            litMaDonHang.Text = maDonHang.ToString();

            LoadThongTinDonHang(maDonHang);
            LoadChiTietSanPham(maDonHang);
        }

        private void LoadThongTinDonHang(int id)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string sql = @"
                    SELECT TOP 1 
                        d.TrangThai,
                        t.HinhThucThanhToan,
                        n.HoTen, n.Email, n.SoDienThoai, n.DiaChi,
                        ct.GhiChu
                    FROM DonHang d
                    JOIN ThanhToan t ON d.MaThanhToan = t.MaThanhToan
                    JOIN NguoiDung n ON d.MaNguoiDung = n.MaNguoiDung
                    LEFT JOIN ChiTietDonHang ct ON d.MaDonHang = ct.MaDonHang
                    WHERE d.MaDonHang = @id";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            litTrangThai.Text = dr["TrangThai"].ToString();
                            litHinhThucThanhToan.Text = dr["HinhThucThanhToan"].ToString();

                            litTenKhachHang.Text = dr["HoTen"].ToString();
                            litSoDienThoai.Text = dr["SoDienThoai"].ToString();
                            litEmail.Text = dr["Email"].ToString();
                            litDiaChi.Text = dr["DiaChi"].ToString();

                            litNguoiNhan.Text = dr["HoTen"].ToString();
                            litSDTNhan.Text = dr["SoDienThoai"].ToString();

                            txtGhiChu.Text = dr["GhiChu"] != DBNull.Value
                                            ? dr["GhiChu"].ToString()
                                            : "";
                        }
                    }
                }
            }
        }

        private void LoadChiTietSanPham(int id)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string sql = @"
                    SELECT 
                        sp.TenSanPham,
                        sp.GiaBan AS DonGia,
                        ct.SoLuong,
                        sp.HinhAnhSanPham AS HinhAnh
                    FROM ChiTietDonHang ct
                    JOIN SanPham sp ON ct.MaSanPham = sp.MaSanPham
                    WHERE ct.MaDonHang = @id";
                using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
                {
                    da.SelectCommand.Parameters.AddWithValue("@id", id);
                    da.Fill(dt);
                }
            }
            foreach (DataRow row in dt.Rows)
            {
                if (row.IsNull("DonGia")) row["DonGia"] = 0m;
                if (row.IsNull("SoLuong")) row["SoLuong"] = 0;
            }
            rptChiTiet.DataSource = dt;
            rptChiTiet.DataBind();

            decimal tamTinh = 0;
            foreach (DataRow r in dt.Rows)
            {
                decimal dg = r["DonGia"] != DBNull.Value
                             ? Convert.ToDecimal(r["DonGia"])
                             : 0;
                int sl = r["SoLuong"] != DBNull.Value
                         ? Convert.ToInt32(r["SoLuong"])
                         : 0;
                tamTinh += dg * sl;
            }

            decimal phiVC = tamTinh >= 289000 ? 0 : 38000;
            decimal tong = tamTinh + phiVC;

            litTamTinh.Text = tamTinh.ToString("N0") + " VND";
            litPhiVanChuyen.Text = phiVC.ToString("N0") + " VND";
            litTongCong.Text = tong.ToString("N0") + " VND";
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("XuLyDonHang.aspx");
        }
        protected void btnPrint_Click(object sender, EventArgs e)
        {
            LoadThongTin(MaDonHang);

            var rows = new System.Text.StringBuilder();
            foreach (RepeaterItem item in rptChiTiet.Items)
            {
                var ten = ((Literal)item.FindControl("litTenSP")).Text;
                var dg = ((Literal)item.FindControl("litDonGia")).Text;
                var sl = ((Literal)item.FindControl("litSoLuong")).Text;
                var tt = ((Literal)item.FindControl("litThanhTien")).Text;
                rows.Append($@"
            <tr>
              <td>{ten}</td>
              <td style='text-align:right'>{dg}</td>
              <td style='text-align:center'>{sl}</td>
              <td style='text-align:right'>{tt}</td>
            </tr>");
            }

            // Tạo HTML cho PDF
            string html = $@"
<!DOCTYPE html>
<html lang='vi'>
<head>
  <meta charset='utf-8'>
  <link href='https://fonts.googleapis.com/css?family=Open+Sans:400,600&display=swap' rel='stylesheet'>
  <style>
    body {{
      font-family: 'Open Sans', sans-serif;
      margin: 30px 40px;
      color: #333;
      line-height: 1.5;
    }}
    .header {{
      display: flex;
      justify-content: space-between;
      align-items: baseline;
      border-bottom: 1px solid #ccc;
      padding-bottom: 8px;
      margin-bottom: 20px;
    }}
    .header h3 {{ margin:0; font-weight:600;  text-align: center;}}
    .header small {{ color:#666; }}
    .info p {{ margin:4px 0; }}
    table {{
      width:100%;
      border-collapse: collapse;
      margin:20px 0;
    }}
    table thead th {{
      background:#f5f5f5;
      padding:10px;
      border-bottom:2px solid #ddd;
      text-align:left;
      font-weight:600;
    }}
    table tbody td {{
      padding:8px;
      border-bottom:1px solid #eee;
    }}
    table tbody tr:nth-child(even) td {{ background:#fafafa; }}

    .bottom-section {{
  overflow: hidden;       
  margin-top: 30px;
  border-top: 1px solid #ccc;
  padding-top: 10px;
}}
.footer {{
  float: left;
  width: 48%;
}}
.summary {{
  float: right;
  width: 48%;
}}
.footer p, .summary .item {{
  margin: 6px 0;
}}
.summary .item.total {{
  font-weight: 600;
  margin-top: 10px;
}}
  </style>
</head>
<body>
  <div class='header'>
    <h3>THÔNG TIN ĐƠN HÀNG </br> Mã đơn hàng: {litMaDonHang.Text}</h3>
    <small>Ngày tạo: {DateTime.Now:dd/MM/yyyy HH:mm}</small>
  </div>

  <div class='info'>
    <p><strong>Khách hàng:</strong> {litTenKhachHang.Text}</p>
    <p><strong>ĐT:</strong> {litSoDienThoai.Text} &nbsp;</br><strong>Email:</strong> {litEmail.Text}</p>
    <p><strong>Địa chỉ:</strong> {litDiaChi.Text}</p>
  </div>

  <h4>Chi tiết sản phẩm</h4>
  <table>
    <thead>
      <tr>
        <th>Sản phẩm</th>
        <th style='text-align:right'>Đơn giá</th>
        <th style='text-align:center'>Số lượng</th>
        <th style='text-align:right'>Thành tiền</th>
      </tr>
    </thead>
    <tbody>
      {rows}
    </tbody>
  </table>

  <div class=""bottom-section"">
  <div class=""footer"">
    <p><strong>Ghi chú: </strong>{txtGhiChu.Text}</p>
    <p><strong>Phương thức thanh toán: </strong>{litHinhThucThanhToan.Text}</p>
  </div>
  <div class=""summary"">
    <div class=""item""><span>Tạm tính: </span><span style=""float:right"">{litTamTinh.Text}</span></div>
    <div class=""item""><span>Phí vận chuyển: </span><span style=""float:right"">{litPhiVanChuyen.Text}</span></div>
    <div class=""item total""><span>Tổng cộng: </span><span style=""float:right"">{litTongCong.Text}</span></div>
  </div>
</div>

</body>
</html>";

            var doc = new HtmlToPdfDocument
            {
                GlobalSettings =
        {
            PaperSize   = PaperKind.A4,
            Orientation = DinkToPdf.Orientation.Portrait,
            Out         = Server.MapPath($"~/Export/DonHang_{MaDonHang}.pdf")
        },
                Objects =
        {
            new ObjectSettings
            {
                HtmlContent = html,
                WebSettings = new WebSettings
                {
                    DefaultEncoding = "utf-8",
                    LoadImages      = true
                }
            }
        }
            };
            Global.pdfConverter.Convert(doc);

            // Trả file về client
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", $"attachment; filename=DonHang_{MaDonHang}.pdf");
            Response.TransmitFile(Server.MapPath($"~/Export/DonHang_{MaDonHang}.pdf"));
            Response.End();
        }



    }
}