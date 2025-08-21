using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NTM_CuaHangThoiTrangHeyyou.Admin
{
    public partial class DanhMuc : System.Web.UI.Page
    {

        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter sda;
        DataTable dt;
        private readonly string _connString = KetNoi.getConnection();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadCategories();

            Session["breadCrumbTitle"] = "Quản lý danh mục";
            Session["breadCrumbPage"] = "Danh Mục";
            lblMsg.Visible = false;
        }

        private void LoadCategories()
        {
            using (var con = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("Category_Crud", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "SELECT");
                con.Open();

                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);

                rCategory.DataSource = dt;
                rCategory.DataBind();
            }
        }

        protected void btnAddOrUpdate_Click(object sender, EventArgs e)
        {
            int categoryId = int.Parse(hfCategoryId.Value);
            string action = categoryId == 0 ? "INSERT" : "UPDATE";

            // Xử lý ảnh (nếu có)
            string imageUrl = null;
            if (fuCategoryImage.HasFile)
            {
                if (!KetNoi.IsValidExtension(fuCategoryImage.FileName))
                {
                    ShowMessage("Vui lòng chọn đúng định dạng .jpg, .jpeg hoặc .png", true);
                    return;
                }
                string newName = KetNoi.getUniqueId() + Path.GetExtension(fuCategoryImage.FileName);
                string virtualPath = "/HinhAnh/" + newName;
                fuCategoryImage.SaveAs(Server.MapPath(virtualPath));
                imageUrl = virtualPath;
            }

            using (var con = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("Category_Crud", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", action);
                cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                cmd.Parameters.AddWithValue("@Name", txtCategoryName.Text.Trim());
                cmd.Parameters.AddWithValue("@IsActive", cbIsActive.Checked);
                cmd.Parameters.AddWithValue("@ImageUrl", (object)imageUrl ?? DBNull.Value);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    ShowMessage($"{(action == "INSERT" ? "Thêm" : "Cập nhật")} danh mục thành công!");
                    LoadCategories();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    ShowMessage("Lỗi: " + ex.Message, true);
                }
            }
        }

        protected void rCategory_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            lblMsg.Visible = false;

            if (e.CommandName == "edit" || e.CommandName == "delete")
            {
                string action = e.CommandName == "edit" ? "GETBYID" : "DELETE";
                int id = Convert.ToInt32(e.CommandArgument);

                using (var con = new SqlConnection(_connString))
                using (var cmd = new SqlCommand("Category_Crud", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", action);
                    cmd.Parameters.AddWithValue("@CategoryId", id);

                    con.Open();

                    if (action == "GETBYID")
                    {
                        var da = new SqlDataAdapter(cmd);
                        var dt = new DataTable();
                        da.Fill(dt);
                        if (dt.Rows.Count == 0) return;

                        var row = dt.Rows[0];
                        txtCategoryName.Text = row["TenDanhMuc"].ToString();
                        cbIsActive.Checked = (bool)row["TrangThai"];
                        hfCategoryId.Value = row["MaDanhMuc"].ToString();

                        string img = row["HinhAnhDanhMuc"].ToString();
                        imagePreview.ImageUrl = string.IsNullOrEmpty(img)
                            ? "../HinhAnh/No_image.png"
                            : "../" + img;
                        imagePreview.Width =
                        imagePreview.Height = 200;

                        btnAddOrUpdate.Text = "Cập Nhật";
                    }
                    else
                    {
                        // DELETE
                        try
                        {
                            cmd.ExecuteNonQuery();
                            ShowMessage("Xóa danh mục thành công!");
                            LoadCategories();
                        }
                        catch (Exception ex)
                        {
                            ShowMessage("Lỗi: " + ex.Message, true);
                        }
                    }
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtCategoryName.Text = "";
            cbIsActive.Checked = false;
            hfCategoryId.Value = "0";
            btnAddOrUpdate.Text = "Thêm";
            imagePreview.ImageUrl = "";
        }

        private void ShowMessage(string text, bool isError = false)
        {
            lblMsg.Visible = true;
            lblMsg.CssClass = isError ? "alert alert-danger" : "alert alert-success";
            lblMsg.Text = text;
        }
    }
}