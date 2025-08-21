using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
namespace NTM_CuaHangThoiTrangHeyyou.NguoiDung
{
    public partial class LienHe : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnGui_Click(object sender, EventArgs e)
        {
            try
            {
                string hoTen = txtHoTen.Text.Trim();
                string email = txtEmail.Text.Trim();
                string tieuDe = txtTieuDe.Text.Trim();
                string noiDung = txtNoiDung.Text.Trim();

                string connStr = KN.GetConnectionString();
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string sql = "INSERT INTO LienHe (HoTen, Email, TieuDe, NoiDung, NgayTao) VALUES (@HoTen, @Email, @TieuDe, @NoiDung, GETDATE())";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@HoTen", hoTen);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@TieuDe", tieuDe);
                        cmd.Parameters.AddWithValue("@NoiDung", noiDung);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                // Reset form
                txtHoTen.Text = txtEmail.Text = txtTieuDe.Text = txtNoiDung.Text = "";

                // Hiện popup SweetAlert
                ScriptManager.RegisterStartupScript(this, this.GetType(), "popup",
                    "Swal.fire('Thành công', 'Gửi liên hệ thành công!', 'success');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "popup",
                    $"Swal.fire('Lỗi', 'Có lỗi xảy ra: {ex.Message}', 'error');", true);
            }
        }
    }
}