using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Text.RegularExpressions;

namespace NTM_CuaHangThoiTrangHeyyou.NguoiDung
{
    public partial class ChiTiet : System.Web.UI.Page
    {
        private readonly string connStr = KN.GetConnectionString();

        private int ProductId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!int.TryParse(Request.QueryString["MaSanPham"], out ProductId))
            {
                Response.Redirect("CuaHang.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadProduct(ProductId);
            }
        }
        private void LoadProduct(int productId)
        {
            using (var con = new SqlConnection(connStr))
            {
                con.Open();
                using (var cmd = new SqlCommand(@"
    SELECT 
        sp.TenSanPham,
        sp.MoTa,
        sp.ThongTin,
        sp.MauSac,
        sp.GiaBan,
        sp.SoLuong,
        ISNULL((
            SELECT SUM(ct.SoLuong)
            FROM ChiTietDonHang ct
            WHERE ct.MaSanPham = sp.MaSanPham
        ), 0) AS SoLuongDaBan,
        sp.KichThuoc,
        sp.GiaGoc,
        sp.Sale,
        sp.NgayTao,
        dm.TenDanhMuc
    FROM SanPham sp
    LEFT JOIN DanhMuc dm ON sp.MaDanhMuc = dm.MaDanhMuc
    WHERE sp.MaSanPham = @id", con))
                {
                    cmd.Parameters.AddWithValue("@id", ProductId);
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read()) return;

                        lblTenSP.Text = dr["TenSanPham"].ToString();

                        string motaRaw = dr["MoTa"].ToString();
                        string thongtinRaw = dr["ThongTin"].ToString();

                        string pattern = @"([\.\!\?])\s+";
                        string replacement = "$1<br/>";

                        ltMoTa.Text = Regex.Replace(motaRaw, pattern, replacement);
                        ltThongTin.Text = Regex.Replace(thongtinRaw, pattern, replacement);

                        int soLuong = Convert.ToInt32(dr["SoLuong"]);
                        int soDaBan = Convert.ToInt32(dr["SoLuongDaBan"]);
                        int conLai = soLuong - soDaBan;

                        ltTinhTrang.Text = conLai > 0
                            ? "<span style='color:green'>Còn hàng</span>"
                            : "<span style='color:red'>Hết hàng</span>";

                        lblGiaBan.Text = string.Format("{0:N0} đ", dr.GetDecimal(dr.GetOrdinal("GiaBan")));
                        lblGiaGoc.Text = string.Format("{0:N0} đ", dr.GetDecimal(dr.GetOrdinal("GiaGoc")));
                        lblSale.Text = dr["Sale"].ToString();
                        lblDanhMuc.Text = dr["TenDanhMuc"].ToString();
                        lblNgayTao.Text = Convert.ToDateTime(dr["NgayTao"])
                                               .ToString("dd/MM/yyyy");
                    }
                }

                var dt = new DataTable();
                using (var cmd2 = new SqlCommand(@"
                    SELECT DuongDanHinhAnh
                    FROM HinhAnhSanPham
                    WHERE MaSanPham = @id
                    ORDER BY HinhMacDinh DESC, MaHinhAnh", con))
                {
                    cmd2.Parameters.AddWithValue("@id", ProductId);
                    new SqlDataAdapter(cmd2).Fill(dt);
                }
                if (dt.Rows.Count == 0)
                    dt.Rows.Add("/HinhAnh/anhmacdinh.jpg");

                rImages.DataSource = dt;
                rImages.DataBind();
            }
        }

        protected void btnPlus_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtQuantity.Text, out int q))
                txtQuantity.Text = (q + 1).ToString();
        }

        protected void btnMinus_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtQuantity.Text, out int q) && q > 1)
                txtQuantity.Text = (q - 1).ToString();
        }

        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (Session["MaNguoiDung"] == null)
            { Response.Redirect("DangNhap.aspx"); return; }
            int userId = (int)Session["MaNguoiDung"];
            int id = ProductId;
            int qty = 1;
            if (!int.TryParse(txtQuantity.Text, out qty) || qty < 1) qty = 1;

            int existing = 0;
            using (var check = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("Cart_Crud", check) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@Action", "GETBYID");
                cmd.Parameters.AddWithValue("@ProductId", id);
                cmd.Parameters.AddWithValue("@UserId", userId);
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                    existing = Convert.ToInt32(dt.Rows[0]["SoLuong"]);
            }

            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("Cart_Crud", con) { CommandType = CommandType.StoredProcedure })
            {
                if (existing > 0)
                {
                    cmd.Parameters.AddWithValue("@Action", "UPDATE");
                    cmd.Parameters.AddWithValue("@Quantity", existing + qty);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Action", "INSERT");
                    cmd.Parameters.AddWithValue("@Quantity", qty);
                }
                cmd.Parameters.AddWithValue("@ProductId", id);
                cmd.Parameters.AddWithValue("@UserId", userId);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            var script = @"
        Swal.fire({
            title: 'Thành công!',
            text: 'Sản phẩm đã được thêm vào giỏ hàng.',
            icon: 'success'
        }).then(() => { window.location = 'GioHang.aspx'; });
    ";
            ScriptManager.RegisterStartupScript(this, GetType(), "added", script, true);
        }

    }
}