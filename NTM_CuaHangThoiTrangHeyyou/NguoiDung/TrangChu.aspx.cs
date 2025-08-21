using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NTM_CuaHangThoiTrangHeyyou.NguoiDung
{
    public partial class TrangChu : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDanhMuc();
                LoadRecentProducts();
            }
        }
        public class CategoryDto
        {
            public int MaDanhMuc { get; set; }
            public string TenDanhMuc { get; set; }
            public string HinhAnhDanhMuc { get; set; }
            public int SoLuongSanPham { get; set; }
        }


        private void LoadDanhMuc()
        {
            List<CategoryDto> dsDanhMuc = new List<CategoryDto>();
            string connStr = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand("Category_Crud", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", "ACTIVECAT");

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        dsDanhMuc.Add(new CategoryDto
                        {
                            MaDanhMuc = Convert.ToInt32(reader["MaDanhMuc"]),
                            TenDanhMuc = reader["TenDanhMuc"].ToString(),
                            HinhAnhDanhMuc = reader["HinhAnhDanhMuc"]?.ToString() ?? "/HinhAnh/anhmacdinh.jpg",
                            SoLuongSanPham = Convert.ToInt32(reader["SoLuongSanPham"])
                        });
                    }
                }
            }

            rptDanhMuc.DataSource = dsDanhMuc;
            rptDanhMuc.DataBind();
        }
        private void LoadRecentProducts()
        {
            DataTable dt = new DataTable();
            string connStr = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT TOP 8 * FROM SanPham ORDER BY NgayTao DESC", con))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            rRecentProducts.DataSource = dt;
            rRecentProducts.DataBind();
        }
    }
}