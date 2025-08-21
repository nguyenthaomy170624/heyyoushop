using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NTM_CuaHangThoiTrangHeyyou.NguoiDung
{
    public partial class GioHang : System.Web.UI.Page
    {
        protected SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter sda;
        DataTable dt;
        private decimal grandTotal;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["MaNguoiDung"] == null)
                {
                    Response.Redirect("DangNhap.aspx");
                    return;
                }

                UpdateCartCount(Convert.ToInt32(Session["MaNguoiDung"]));
                getCartItems();
            }
        }

        void getCartItems()
        {
            grandTotal = 0;
            con = new SqlConnection(KN.GetConnectionString());
            cmd = new SqlCommand("Cart_Crud", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Action", "SELECT");
            cmd.Parameters.AddWithValue("@UserId", Session["MaNguoiDung"]);
            sda = new SqlDataAdapter(cmd);
            dt = new DataTable();
            sda.Fill(dt);

            rCartItem.DataSource = dt;
            if (dt.Rows.Count == 0)
            {
                rCartItem.FooterTemplate = new CustomTemplate(ListItemType.Footer);
            }

            rCartItem.DataBind();
        }

        private sealed class CustomTemplate : ITemplate
        {
            private ListItemType ListItemType { get; set; }

            public CustomTemplate(ListItemType type)
            {
                ListItemType = type;
            }

            public void InstantiateIn(Control container)
            {
                if (ListItemType == ListItemType.Footer)
                {
                    string html = @"
                </tbody>
                </table>
                <div class='empty-cart-container'>
                    <div class='empty-cart-message'>
                        <img src='/HinhAnh/nocart.png' alt='Giỏ hàng trống' class='empty-cart-icon' />
                        <h4>Chưa có sản phẩm trong giỏ hàng</h4>
                        <p>Hãy khám phá các sản phẩm tuyệt vời của chúng tôi</p>
                   
                    </div>
                </div>";

                    container.Controls.Add(new LiteralControl(html));
                }
            }
        }

        protected void rCartItem_ItemCommand1(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "remove")
            {
                try
                {
                    con = new SqlConnection(KN.GetConnectionString());
                    cmd = new SqlCommand("Cart_Crud", con);
                    cmd.Parameters.AddWithValue("@Action", "DELETE");
                    cmd.Parameters.AddWithValue("@ProductId", e.CommandArgument);
                    cmd.Parameters.AddWithValue("@UserId", Session["MaNguoiDung"]);
                    cmd.CommandType = CommandType.StoredProcedure;

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                    int userId = Convert.ToInt32(Session["MaNguoiDung"]);
                    UpdateCartCount(userId); 
                    getCartItems();
                    ScriptManager.RegisterStartupScript(this, GetType(), "Success", "showSuccessAlert('Đã xóa khỏi giỏ hàng!');", true);
                }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Error", $"showErrorAlert('Lỗi khi xóa sản phẩm: {ex.Message}');", true);
                }
            }
        }

        protected void lbUpdateCart_Click(object sender, EventArgs e)
        {
            try
            {
                bool isCartUpdated = false;

                using (con = new SqlConnection(KN.GetConnectionString()))
                {
                    con.Open();
                    foreach (RepeaterItem item in rCartItem.Items)
                    {
                        if (item.ItemType == ListItemType.Item ||
                            item.ItemType == ListItemType.AlternatingItem)
                        {
                            var txtQty = (TextBox)item.FindControl("txtQuantity");
                            var hdnPrdId = (HiddenField)item.FindControl("hdnProductId");
                            var hdnPrdQty = (HiddenField)item.FindControl("hdnPrdQuantity");

                            int qty = int.Parse(txtQty.Text);
                            int prdId = int.Parse(hdnPrdId.Value);
                            int maxQty = int.Parse(hdnPrdQty.Value);

                            if (qty < 1 || qty > maxQty)
                                throw new Exception(
                                  $"Sản phẩm không còn đủ số lượng như bạn yêu cầu. Vui lòng điều chỉnh lại.");

                            var upd = new SqlCommand("Cart_Crud", con)
                            {
                                CommandType = CommandType.StoredProcedure
                            };
                            upd.Parameters.AddWithValue("@Action", "UPDATE");
                            upd.Parameters.AddWithValue("@ProductId", prdId);
                            upd.Parameters.AddWithValue("@Quantity", qty);
                            upd.Parameters.AddWithValue("@UserId",
                                                      Session["MaNguoiDung"]);
                            upd.ExecuteNonQuery();
                            isCartUpdated = true;
                        }
                    }
                    con.Close();
                }

                UpdateCartCount(Convert.ToInt32(Session["MaNguoiDung"]));
                getCartItems();
                if (isCartUpdated)
                    ScriptManager.RegisterStartupScript(this, GetType(),
                      "Success", "showSuccessAlert('Cập nhật giỏ hàng thành công!');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(),
                  "Error", $"showErrorAlert('Lỗi khi cập nhật giỏ hàng: {ex.Message}');", true);
            }
        }

        protected void lbCheckout_Click(object sender, EventArgs e)
        {
            try
            {
                bool isInStock = true;
                string outOfStockProduct = string.Empty;

                foreach (RepeaterItem item in rCartItem.Items)
                {
                    if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                    {
                        TextBox quantity = item.FindControl("txtQuantity") as TextBox;
                        HiddenField hdnPrdQuantity = item.FindControl("hdnPrdQuantity") as HiddenField;
                        Label productName = item.FindControl("lblName") as Label;

                        if (quantity != null && hdnPrdQuantity != null && productName != null)
                        {
                            int cartQuantity = Convert.ToInt32(quantity.Text);
                            int productQuantity = Convert.ToInt32(hdnPrdQuantity.Value);

                            if (cartQuantity <= 0)
                            {
                                throw new Exception($"Số lượng của sản phẩm '{productName.Text}' không hợp lệ (phải lớn hơn 0).");
                            }

                            if (productQuantity < cartQuantity || productQuantity == 0)
                            {
                                isInStock = false;
                                outOfStockProduct = productName.Text;
                                break;
                            }
                        }
                    }
                }

                if (isInStock)
                {
                    Response.Redirect("ThanhToan.aspx");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Error", $"showErrorAlert('Sản phẩm \\'{outOfStockProduct}\\' đã hết hàng!');", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Error", $"showErrorAlert('Lỗi khi thanh toán: {ex.Message}');", true);
            }
        }

        protected void rCartItem_ItemDataBound1(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
         e.Item.ItemType == ListItemType.AlternatingItem)
            {
                var lblPrice = (Label)e.Item.FindControl("lblPrice");
                var txtQty = (TextBox)e.Item.FindControl("txtQuantity");
                var lblTotal = (Label)e.Item.FindControl("lblTotalPrice");

                decimal price = decimal.Parse(lblPrice.Text);
                int qty = int.Parse(txtQty.Text);
                decimal lineTotal = price * qty;

                lblTotal.Text = lineTotal.ToString("N0") + " VNĐ";
                grandTotal += lineTotal;
            }
            else if (e.Item.ItemType == ListItemType.Footer)
            {
                var lblFooter = e.Item.FindControl("lblFooterTotal") as Label;
                if (lblFooter != null)
                {
                    lblFooter.Text = grandTotal.ToString("N0") + " VNĐ";
                }
            }

        }

        void UpdateCartCount(int userId)
        {
            try
            {
                con = new SqlConnection(KN.GetConnectionString());
                cmd = new SqlCommand("Cart_Crud", con);
                cmd.Parameters.AddWithValue("@Action", "GET_CART_COUNT");
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                int cartCount = Convert.ToInt32(cmd.ExecuteScalar());
                con.Close();

                Session["cartCount"] = cartCount;
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Error", $"showErrorAlert('Lỗi khi cập nhật số lượng giỏ hàng: {ex.Message}');", true);
            }
        }
    }
}