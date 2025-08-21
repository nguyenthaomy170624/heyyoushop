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
    public partial class SanPham : System.Web.UI.Page
    {
        private string connString = KetNoi.getConnection();

        protected void Page_Load(object sender, EventArgs e)
        {
            Session["breadCrumbTitle"] = "Quản lý sản phẩm";
            Session["breadCrumbPage"] = "Sản phẩm";
            lblMsg.Visible = false;

            if (!IsPostBack)
            {
                LoadCategories();
                GetProducts();

                pnlProductList.Visible = true;
                pnlProductForm.Visible = false;
                btnAddNew.Visible = true;
            }
        }

        private void LoadCategories()
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("SELECT MaDanhMuc, TenDanhMuc FROM DanhMuc WHERE TrangThai = 1", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                da.Fill(dt);
                ddlCategory.DataSource = dt;
                ddlCategory.DataTextField = "TenDanhMuc";
                ddlCategory.DataValueField = "MaDanhMuc";
                ddlCategory.DataBind();
                ddlCategory.Items.Insert(0, new ListItem("Chọn danh mục", "0"));
            }
        }

        private void GetProducts()
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("SanPham_Crud", con) { CommandType = CommandType.StoredProcedure })
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@HanhDong", "GETALL");
                var dt = new DataTable();
                da.Fill(dt);
                rProduct.DataSource = dt;
                rProduct.DataBind();
            }
        }

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            Clear();
            hfProductId.Value = "0";
            btnAddOrUpdate.Text = "Thêm";
            pnlProductForm.Visible = true;
            pnlProductList.Visible = false;
            btnAddNew.Visible = false;
        }

        protected void btnAddOrUpdate_Click(object sender, EventArgs e)
        {
            int productId = Convert.ToInt32(hfProductId.Value);
            bool isInsert = (productId == 0);

            using (var con = new SqlConnection(connString))
            {
                con.Open();

                using (var cmd = new SqlCommand("SanPham_Crud", con) { CommandType = CommandType.StoredProcedure })
                {
                    cmd.Parameters.AddWithValue("@HanhDong", isInsert ? "INSERT" : "UPDATE");
                    cmd.Parameters.AddWithValue("@MaSanPham", productId);
                    cmd.Parameters.AddWithValue("@TenSanPham", txtProductName.Text.Trim());
                    cmd.Parameters.AddWithValue("@MoTa", txtShortDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@ThongTin", txtDetailDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@MauSac", txtAdditionalDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@GiaGoc", Convert.ToDecimal(txtOriginalPrice.Text));
                    cmd.Parameters.AddWithValue("@Sale", Convert.ToDecimal(txtSale.Text));
                    cmd.Parameters.AddWithValue("@SoLuong", Convert.ToInt32(txtQuantity.Text));
                    cmd.Parameters.AddWithValue("@KichThuoc", txtSize.Text.Trim());
                    cmd.Parameters.AddWithValue("@MaDanhMuc", Convert.ToInt32(ddlCategory.SelectedValue));
                    cmd.Parameters.AddWithValue("@TrangThai", cbIsActive.Checked);
                    cmd.Parameters.AddWithValue("@HinhAnhSanPham", DBNull.Value);

                    if (isInsert)
                    {
                        var result = cmd.ExecuteScalar();
                        if (!int.TryParse(result?.ToString(), out productId))
                        {
                            ShowMessage("Không lấy được ID sản phẩm mới.", true);
                            return;
                        }
                    }
                    else
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                if (!isInsert && (fuImage1.HasFile || fuImage2.HasFile || fuImage3.HasFile || fuImage4.HasFile))
                {
                    using (var del = new SqlCommand(
                        "DELETE FROM HinhAnhSanPham WHERE MaSanPham = @pid", con))
                    {
                        del.Parameters.AddWithValue("@pid", productId);
                        del.ExecuteNonQuery();
                    }
                }

                var uploads = new[] { fuImage1, fuImage2, fuImage3, fuImage4 };
                string defaultImagePath = null;

                for (int i = 0; i < uploads.Length; i++)
                {
                    var fu = uploads[i];
                    if (!fu.HasFile) continue;
                    if (!KetNoi.IsValidExtension(fu.FileName)) continue;

                    var ext = Path.GetExtension(fu.FileName).ToLower();
                    var newName = KetNoi.getUniqueId() + ext;
                    var physPath = Server.MapPath("/HinhAnh/") + newName;
                    Directory.CreateDirectory(Path.GetDirectoryName(physPath));
                    fu.SaveAs(physPath);

                    var webPath = "/HinhAnh/" + newName;
                    if (i == 0)
                        defaultImagePath = webPath;

                    using (var ins = new SqlCommand(
                        "INSERT INTO HinhAnhSanPham(DuongDanHinhAnh, MaSanPham, HinhMacDinh) " +
                        "VALUES(@path, @pid, @isDef)", con))
                    {
                        ins.Parameters.AddWithValue("@path", webPath);
                        ins.Parameters.AddWithValue("@pid", productId);
                        ins.Parameters.AddWithValue("@isDef", i == 0 ? 1 : 0);
                        ins.ExecuteNonQuery();
                    }
                }

                if (!string.IsNullOrEmpty(defaultImagePath))
                {
                    using (var upd = new SqlCommand(
                        "UPDATE SanPham SET HinhAnhSanPham = @path WHERE MaSanPham = @pid", con))
                    {
                        upd.Parameters.AddWithValue("@path", defaultImagePath);
                        upd.Parameters.AddWithValue("@pid", productId);
                        upd.ExecuteNonQuery();
                    }
                }
            }

            ShowMessage((isInsert ? "Thêm" : "Cập nhật") + " thành công!", false);
            GetProducts();
            Clear();
            pnlProductForm.Visible = false;
            pnlProductList.Visible = true;
            btnAddNew.Visible = true;
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
            pnlProductForm.Visible = false;
            pnlProductList.Visible = true;
            btnAddNew.Visible = true;
        }

        protected void rProduct_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            lblMsg.Visible = false;

            if (e.CommandName == "edit")
            {
                int pid = Convert.ToInt32(e.CommandArgument);
                hfProductId.Value = pid.ToString();

                using (var con = new SqlConnection(connString))
                {
                    con.Open();
                    // Load chính
                    using (var cmd = new SqlCommand("SanPham_Crud", con) { CommandType = CommandType.StoredProcedure })
                    {
                        cmd.Parameters.AddWithValue("@HanhDong", "GETBYID");
                        cmd.Parameters.AddWithValue("@MaSanPham", pid);
                        using (var da = new SqlDataAdapter(cmd))
                        {
                            var dt = new DataTable();
                            da.Fill(dt);
                            if (dt.Rows.Count > 0)
                            {
                                var r = dt.Rows[0];
                                txtProductName.Text = r["TenSanPham"].ToString();
                                txtShortDescription.Text = r["MoTa"].ToString();
                                txtDetailDescription.Text = r["ThongTin"].ToString();
                                txtAdditionalDescription.Text = r["MauSac"].ToString();
                                txtOriginalPrice.Text = r["GiaGoc"].ToString();
                                txtSale.Text = r["Sale"].ToString();
                                txtFinalPrice.Text = r["GiaBan"].ToString();
                                txtQuantity.Text = r["SoLuong"].ToString();
                                txtSize.Text = r["KichThuoc"].ToString();
                                ddlCategory.SelectedValue = r["MaDanhMuc"].ToString();
                                cbIsActive.Checked = Convert.ToBoolean(r["TrangThai"]);
                            }
                        }
                    }
                    // Load ảnh
                    var imgs = new List<string>();
                    using (var cmd2 = new SqlCommand(
                        "SELECT DuongDanHinhAnh FROM HinhAnhSanPham WHERE MaSanPham=@pid ORDER BY HinhMacDinh DESC", con))
                    {
                        cmd2.Parameters.AddWithValue("@pid", pid);
                        using (var dr = cmd2.ExecuteReader())
                        {
                            while (dr.Read())
                                imgs.Add(dr.GetString(0));
                        }
                    }
                    if (imgs.Count > 0) imgPreview1.ImageUrl = imgs[0];
                    if (imgs.Count > 1) imgPreview2.ImageUrl = imgs[1];
                    if (imgs.Count > 2) imgPreview3.ImageUrl = imgs[2];
                    if (imgs.Count > 3) imgPreview4.ImageUrl = imgs[3];
                }

                btnAddOrUpdate.Text = "Cập nhật";
                pnlProductForm.Visible = true;
                pnlProductList.Visible = false;
                btnAddNew.Visible = false;
            }
            else if (e.CommandName == "delete")
            {
                int pid = Convert.ToInt32(e.CommandArgument);
                using (var con = new SqlConnection(connString))
                using (var cmd = new SqlCommand("SanPham_Crud", con) { CommandType = CommandType.StoredProcedure })
                {
                    cmd.Parameters.AddWithValue("@HanhDong", "DELETE");
                    cmd.Parameters.AddWithValue("@MaSanPham", pid);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                ShowMessage("Xóa thành công!", false);
                GetProducts();
            }
        }

        private void Clear()
        {
            txtProductName.Text = string.Empty;
            txtShortDescription.Text = string.Empty;
            txtDetailDescription.Text = string.Empty;
            txtAdditionalDescription.Text = string.Empty;
            txtOriginalPrice.Text = string.Empty;
            txtSale.Text = string.Empty;
            txtFinalPrice.Text = string.Empty;
            txtQuantity.Text = string.Empty;
            txtSize.Text = string.Empty;
            ddlCategory.SelectedIndex = 0;
            cbIsActive.Checked = false;
            hfProductId.Value = "0";
            btnAddOrUpdate.Text = "Thêm";
            imgPreview1.ImageUrl = string.Empty;
            imgPreview2.ImageUrl = string.Empty;
            imgPreview3.ImageUrl = string.Empty;
            imgPreview4.ImageUrl = string.Empty;
        }

        private void ShowMessage(string msg, bool isError)
        {
            lblMsg.Text = msg;
            lblMsg.CssClass = isError ? "alert alert-danger" : "alert alert-success";
            lblMsg.Visible = true;
        }

        protected void btnBackToList_Click(object sender, EventArgs e)
        {
            Clear();
            pnlProductForm.Visible = false;
            pnlProductList.Visible = true;
            btnAddNew.Visible = true;
        }
    }
}