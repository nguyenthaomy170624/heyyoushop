using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NTM_CuaHangThoiTrangHeyyou.Admin;
namespace NTM_CuaHangThoiTrangHeyyou
{
    public partial class XuLyDonHang : System.Web.UI.Page
    {
        private string connStr = KetNoi.getConnection();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["breadCrumbTitle"] = "Quản lý đơn hàng";
                Session["breadCrumbPage"] = "Đơn hàng";
                LoadOrders();
                pUpdateOrderStatus.Visible = false;

            }
           
        }

        private void LoadOrders()
        {
            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("Invoice", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "GETSTATUS");
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                rOrderStatus.DataSource = dt;
                rOrderStatus.DataBind();
            }
        }

      
        protected void rOrderStatus_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            lblMsg.Style["display"] = "none";

            if (e.CommandName == "edit")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("Invoice", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", "STATUSBYID");
                    cmd.Parameters.AddWithValue("@OrderId", id);
                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            ddlOrderStatus.SelectedValue = reader.GetString(1);
                            hdnOrderId.Value = reader.GetInt32(0).ToString();
                            pUpdateOrderStatus.Visible = true;
                        }
                    }
                }
            }
            else if (e.CommandName == "view")
            {
                int maDonHang = Convert.ToInt32(e.CommandArgument);
                LoadChiTietDonHang(maDonHang);
            }
        }

        private void LoadChiTietDonHang(int maDonHang)
        {
            pMainContent.Visible = false;
            phChiTietDonHang.Controls.Clear();

            var chiTiet = (ChiTietDonHang)LoadControl("~/Admin/ChiTietDonHang.ascx");
            chiTiet.ID = "ucChiTietDonHang";
            chiTiet.LoadThongTin(maDonHang);
        

            phChiTietDonHang.Controls.Add(chiTiet);
            phChiTietDonHang.Visible = true;
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlOrderStatus.SelectedValue) || ddlOrderStatus.SelectedValue == "0")
            {
                ShowMessage("Vui lòng chọn trạng thái.", false);
                return;
            }

            int id = Convert.ToInt32(hdnOrderId.Value);
            string status = ddlOrderStatus.SelectedValue;

            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("Invoice", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "UPDTSTATUS");
                cmd.Parameters.AddWithValue("@OrderId", id);
                cmd.Parameters.AddWithValue("@Status", status);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            ShowMessage("Cập nhật trạng thái thành công.", true);
            pUpdateOrderStatus.Visible = false;
            LoadOrders();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            pUpdateOrderStatus.Visible = false;
        }

        private void ShowMessage(string msg, bool isSuccess)
        {
            lblMsg.Text = msg;
            lblMsg.CssClass = isSuccess ? "message-label text-success" : "message-label text-danger";
            lblMsg.Style["display"] = "block";
        }
        public override void VerifyRenderingInServerForm(Control control)
        {
        }

    }
}