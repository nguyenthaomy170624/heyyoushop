using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NTM_CuaHangThoiTrangHeyyou.Admin
{
    public partial class LienHe : System.Web.UI.Page
    {

        private readonly string connStr = KetNoi.getConnection();

        protected void Page_Load(object sender, EventArgs e)
        {
            Session["breadCrumbTitle"] = "Quản lý phản hồi";
            Session["breadCrumbPage"] = "Phản hồi";
            if (!IsPostBack)
            {
                LoadMessages();
            }
        }

        // GETALL
        private void LoadMessages()
        {
            var dt = new DataTable();
            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("dbo.LienHe_CRUD", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", "GETALL");
                    con.Open();
                    using (var da = new SqlDataAdapter(cmd))
                        da.Fill(dt);
                }
                rptMessages.DataSource = dt;
                rptMessages.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading messages: " + ex.Message);
            }
        }

        // VIEW / DELETE
        protected void rptMessages_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "view")
            {
                ShowDetail(id);
            }
            else if (e.CommandName == "delete")
            {
                DeleteMessage(id);
                LoadMessages();
            }
        }

        // GETBYID
        private void ShowDetail(int id)
        {
            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("dbo.LienHe_CRUD", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "GETBYID");
                cmd.Parameters.AddWithValue("@MaLienHe", id);
                con.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    if (rd.Read())
                    {
                        lblHoTen.Text = rd["HoTen"].ToString();
                        lblEmail.Text = rd["Email"].ToString();
                        lblTieuDe.Text = rd["TieuDe"].ToString();
                        lblNoiDung.Text = rd["NoiDung"].ToString().Replace("\r\n", "<br/>");
                        lblNgayTao.Text = ((DateTime)rd["NgayTao"]).ToString("dd/MM/yyyy HH:mm");

                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", @"
    console.log('Gọi mở modal...');
    setTimeout(function() {
        $('#popupDetail').modal('show');
    }, 200);
", true);

                    }
                }
            }
        }

        // DELETE
        private void DeleteMessage(int id)
        {
            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("dbo.LienHe_CRUD", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "DELETE");
                cmd.Parameters.AddWithValue("@MaLienHe", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}