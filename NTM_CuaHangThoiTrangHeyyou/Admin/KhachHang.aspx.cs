using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NTM_CuaHangThoiTrangHeyyou.Admin
{
    public partial class KhachHang : System.Web.UI.Page
    {
        private string connStr = KetNoi.getConnection();
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter sda;
        DataTable dt;
        protected void Page_Load(object sender, EventArgs e)
        {
            Session["breadCrumbTitle"] = "Quản lý danh người dùng";
            Session["breadCrumbPage"] = "Người dùng";
            if (!IsPostBack)
            {
                getUsers();
            }
        }
        void getUsers()
        {
            con = new SqlConnection(KetNoi.getConnection());
            cmd = new SqlCommand("User_Crud", con);
            cmd.Parameters.AddWithValue("@Action", "SELECTADMIN");
            cmd.CommandType = CommandType.StoredProcedure;
            sda = new SqlDataAdapter(cmd);
            dt = new DataTable();
            sda.Fill(dt);
            rUsers.DataSource = dt;
            rUsers.DataBind();
        }
        protected void rUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int userId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "delete")
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("User_Crud", con) { CommandType = CommandType.StoredProcedure })
                {
                    cmd.Parameters.AddWithValue("@Action", "DELETE");
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                lblMsg.CssClass = "alert alert-success";
                lblMsg.Text = "Xóa người dùng thành công!";
                getUsers();
            }
            else if (e.CommandName == "edit")
            {
                hfEditingUserId.Value = userId.ToString();

                int currentRole = 2;
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("SELECT MaVaiTro FROM NguoiDung WHERE MaNguoiDung = @id", con))
                {
                    cmd.Parameters.AddWithValue("@id", userId);
                    con.Open();
                    var obj = cmd.ExecuteScalar();
                    if (obj != null && obj != DBNull.Value)
                        currentRole = Convert.ToInt32(obj);
                }
                ddlRoles.SelectedValue = currentRole.ToString();

                ScriptManager.RegisterStartupScript(
     this, this.GetType(),
     "ShowRoleModal",
     @"$(document).ready(function(){
          $('#roleModal').modal('show');
      });",
     true
 );
            }
        }
        protected void btnSaveRole_Click(object sender, EventArgs e)
        {
            int userId = int.Parse(hfEditingUserId.Value);
            int newRole = int.Parse(ddlRoles.SelectedValue);

            if (newRole == 0)
            {
                lblMsg.CssClass = "alert alert-warning";
                lblMsg.Text = "Vui lòng chọn vai trò!";
                return;
            }

            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("User_Crud", con) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@Action", "UPDATEROLE");
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@MaVaiTro", newRole);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            lblMsg.CssClass = "alert alert-success";
            lblMsg.Text = "Cập nhật vai trò thành công!";

            ScriptManager.RegisterStartupScript(
           this, this.GetType(),
           "ShowRoleModal",
           @"$(document).ready(function(){
          $('#roleModal').modal('show');
      });",
           true
       );
        }

    }
}