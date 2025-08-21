using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Configuration;


namespace NTM_CuaHangThoiTrangHeyyou.NguoiDung
{
    public partial class ThanhToan : System.Web.UI.Page
    {
        private int insertedId;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["MaNguoiDung"] == null)
                {
                    Response.Redirect("DangNhap.aspx");
                    return;
                }

                BindCartSummary();

                decimal tongTienHang = GetCartTotal();
                decimal phiVanChuyen = GetShippingFee(tongTienHang);
                lblPhiVanChuyen.Text = phiVanChuyen.ToString("N0") + " VND";
                lblTongTien.Text = (tongTienHang + phiVanChuyen).ToString("N0") + " VND";
            }
        }

        private decimal GetShippingFee(decimal tongTienHang)
        {
            return tongTienHang >= 280000m ? 0m : 38000m;
        }

        private void BindCartSummary()
        {
            try
            {
                using (var con = new SqlConnection(KN.GetConnectionString()))
                using (var cmd = new SqlCommand("Cart_Crud", con) { CommandType = CommandType.StoredProcedure })
                {
                    cmd.Parameters.AddWithValue("@Action", "SELECT");
                    cmd.Parameters.AddWithValue("@UserId", Session["MaNguoiDung"]);
                    var dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        Response.Redirect("GioHang.aspx");
                        return;
                    }

                    if (!dt.Columns.Contains("TongTien"))
                    {
                        dt.Columns.Add("TongTien", typeof(decimal));
                        foreach (DataRow r in dt.Rows)
                            r["TongTien"] = Convert.ToDecimal(r["GiaBan"]) * Convert.ToDecimal(r["Qty"]);
                    }

                    rptCartSummary.DataSource = dt;
                    rptCartSummary.DataBind();
                }
            }
            catch (Exception ex)
            {
                LogError(ex.Message, "BindCartSummary");
              
            }
        }

        private decimal GetCartTotal()
        {
            try
            {
                using (var con = new SqlConnection(KN.GetConnectionString()))
                using (var cmd = new SqlCommand("Cart_Crud", con) { CommandType = CommandType.StoredProcedure })
                {
                    cmd.Parameters.AddWithValue("@Action", "SELECT");
                    cmd.Parameters.AddWithValue("@UserId", Session["MaNguoiDung"]);
                    var dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    if (dt.Rows.Count == 0) return 0m;
                    if (!dt.Columns.Contains("TongTien"))
                    {
                        dt.Columns.Add("TongTien", typeof(decimal));
                        foreach (DataRow r in dt.Rows)
                            r["TongTien"] = Convert.ToDecimal(r["GiaBan"]) * Convert.ToDecimal(r["Qty"]);
                    }

                    return dt.AsEnumerable().Sum(r => Convert.ToDecimal(r["TongTien"]));
                }
            }
            catch (Exception ex)
            {
                LogError(ex.Message, "GetCartTotal");
                return 0m;
            }
        }
        protected void lbCard_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate("MainForm");
                Page.Validate("CardPayment");
                if (!Page.IsValid)
                    throw new Exception("Vui lòng điền đầy đủ thông tin thẻ.");

                string raw = txtCardNo.Text.Trim();
                if (raw.Length != 16 || !long.TryParse(raw, out _))
                    throw new Exception("Số thẻ phải là 16 chữ số.");

                string maskedCardNo = "************" + raw.Substring(12);

                if (!SavePayment("Thẻ tín dụng / Ghi nợ", maskedCardNo, GetFullAddress(), out int paymentId))
                    throw new Exception("Lỗi khi lưu thanh toán.");

                ScriptManager.RegisterStartupScript(this, GetType(), "redirectToInvoice", $@"
            window.location.href = 'HoaDon.aspx?id={paymentId}&status=success';
        ", true);
            }
            catch (Exception ex)
            {
                LogError(ex.Message, "lbCard_Click");
                var msg = ex.Message.Replace("'", "\\'");
                ScriptManager.RegisterStartupScript(this, GetType(), "cardError",
                    $"window.showErrorAlert('{msg}');", true);
            }
        }


        protected void lbCod_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate("MainForm");
                if (!Page.IsValid)
                    throw new Exception("Vui lòng điền đầy đủ thông tin giao hàng.");

                if (!SavePayment("Thanh toán khi nhận hàng", null, GetFullAddress(), out int paymentId))
                    throw new Exception("Lỗi khi lưu thanh toán.");

                ScriptManager.RegisterStartupScript(this, GetType(), "redirectToInvoice", $@"
            window.location.href = 'HoaDon.aspx?id={paymentId}&status=success';
        ", true);
            }
            catch (Exception ex)
            {
                LogError(ex.Message, "lbCod_Click");
                var msg = ex.Message.Replace("'", "\\'");
                ScriptManager.RegisterStartupScript(this, GetType(), "codError",
                    $"window.showErrorAlert('{msg}');", true);
            }
        }

        protected void lbVnPaySubmit_Click(object sender, EventArgs e)
        {
            Page.Validate("MainForm");
            if (!Page.IsValid) return;

            if (!SavePayment("Thanh toán VNPay", null, GetFullAddress(), out int orderId))
                throw new Exception("Lỗi lưu đơn hàng trước khi thanh toán.");

            string vnpUrl = ConfigurationManager.AppSettings["vnp_Url"];
            string tmnCode = ConfigurationManager.AppSettings["vnp_TmnCode"];
            string hashSecret = ConfigurationManager.AppSettings["vnp_HashSecret"];
            string returnUrl = ConfigurationManager.AppSettings["vnp_ReturnUrl"];

            decimal total = GetCartTotal() + GetShippingFee(GetCartTotal());
            string amount = ((int)total * 100).ToString();

            var pay = new VnPayLibrary();
            pay.AddRequestData("vnp_Version", "2.1.0");
            pay.AddRequestData("vnp_Command", "pay");
            pay.AddRequestData("vnp_TmnCode", tmnCode);
            pay.AddRequestData("vnp_Amount", amount);
            pay.AddRequestData("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
            pay.AddRequestData("vnp_ExpireDate", DateTime.Now.AddMinutes(15).ToString("yyyyMMddHHmmss"));
            pay.AddRequestData("vnp_CurrCode", "VND");
            pay.AddRequestData("vnp_TxnRef", orderId.ToString());
            pay.AddRequestData("vnp_OrderInfo", $"Thanh toán đơn #{orderId}");
            pay.AddRequestData("vnp_OrderType", "other");
            pay.AddRequestData("vnp_Locale", "vn");
            pay.AddRequestData("vnp_ReturnUrl", returnUrl);
            pay.AddRequestData("vnp_SecureHashType", "SHA512");
            pay.AddRequestData("vnp_IpAddr", (Request.UserHostAddress == "::1" ? "127.0.0.1" : Request.UserHostAddress));

            string rawData = pay.BuildRawDataString();
            string myCheck = VnPayLibrary.HmacSHA512(hashSecret, rawData);
            LogError($"Debug_SignData: {rawData}", "Debug_SignData");
            LogError($"Debug_MyCheck:   {myCheck}", "Debug_MyCheck");

            string url = pay.CreateRequestUrl(vnpUrl, hashSecret);
            Response.Redirect(url);
        }

        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            string selected = Request.Form["payment"];
            if (selected == "cod-option")
            {
                lbCod_Click(sender, e);
            }
        }

        private string GetFullAddress()
            => txtAddress1.Text.Trim();
        private bool SavePayment(string method, string cardNo, string address, out int insertedId)
        {
            insertedId = 0;
            using (var con = new SqlConnection(KN.GetConnectionString()))
            {
                con.Open();
                using (var tran = con.BeginTransaction())
                {
                    try
                    {
                        string hoTen = txtFirstName.Text.Trim();
                        string email = txtEmail.Text.Trim();
                        string phone = txtPhone.Text.Trim();

                        if (string.IsNullOrEmpty(hoTen)
                            || string.IsNullOrEmpty(email)
                            || string.IsNullOrEmpty(phone)
                            || string.IsNullOrEmpty(address))
                            throw new Exception("Thiếu thông tin giao hàng.");

                        int userId = Convert.ToInt32(Session["MaNguoiDung"]);

                        using (var cmd = new SqlCommand("Save_Payment", con, tran))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@MaNguoiDung", userId);
                            cmd.Parameters.AddWithValue("@CardNo", (object)cardNo ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@Address", address);
                            cmd.Parameters.AddWithValue("@PaymentMode", method);
                            cmd.Parameters.AddWithValue("@HoTenDayDu", hoTen);
                            cmd.Parameters.AddWithValue("@Email", email);
                            cmd.Parameters.AddWithValue("@SoDienThoai", phone);
                            cmd.Parameters.AddWithValue("@VnpTxnRef", DBNull.Value);

                            var pOut = cmd.Parameters.Add("@InsertedId", SqlDbType.Int);
                            pOut.Direction = ParameterDirection.Output;

                            cmd.ExecuteNonQuery();

                            if (pOut.Value != DBNull.Value)
                                insertedId = (int)pOut.Value;
                            else
                                insertedId = 0;
                        }


                        var dtCart = new DataTable();
                        using (var cartCmd = new SqlCommand("Cart_Crud", con, tran))
                        {
                            cartCmd.CommandType = CommandType.StoredProcedure;
                            cartCmd.Parameters.AddWithValue("@Action", "SELECT");
                            cartCmd.Parameters.AddWithValue("@UserId", Session["MaNguoiDung"]);
                            new SqlDataAdapter(cartCmd).Fill(dtCart);
                        }
                        if (dtCart.Rows.Count == 0)
                            throw new Exception("Giỏ hàng rỗng.");

                        var dtOrders = new DataTable();
                        dtOrders.Columns.Add("MaDonHang", typeof(string));
                        dtOrders.Columns.Add("MaSanPham", typeof(int));
                        dtOrders.Columns.Add("Qty", typeof(int));
                        dtOrders.Columns.Add("MaNguoiDung", typeof(int));
                        dtOrders.Columns.Add("TrangThai", typeof(string));
                        dtOrders.Columns.Add("MaThanhToan", typeof(int));
                        dtOrders.Columns.Add("NgayDatHang", typeof(DateTime));

                        string sharedId = Guid.NewGuid().ToString();
                        foreach (DataRow r in dtCart.Rows)
                        {
                            int pid = r["MaSanPham"] != DBNull.Value ? Convert.ToInt32(r["MaSanPham"]) : 0;
                            int qty = r["Qty"] != DBNull.Value ? Convert.ToInt32(r["Qty"]) : 0;

                            using (var uq = new SqlCommand(
                                "SELECT SoLuong, ISNULL(SoLuongDaBan,0) AS SoLuongDaBan FROM SanPham WHERE MaSanPham=@id",
                                con, tran))
                            {
                                uq.Parameters.AddWithValue("@id", pid);
                                using (var dr = uq.ExecuteReader())
                                {
                                    if (!dr.Read())
                                        throw new Exception($"Sản phẩm {pid} không tồn tại.");
                                    int avail = dr.GetInt32(0) - dr.GetInt32(1);
                                    if (avail < qty)
                                        throw new Exception($"Sản phẩm {pid} không đủ hàng.");
                                }
                            }
                            using (var uq2 = new SqlCommand(
                                "UPDATE SanPham SET SoLuongDaBan = ISNULL(SoLuongDaBan, 0) + @q WHERE MaSanPham=@id",
                                con, tran))
                            {
                                uq2.Parameters.AddWithValue("@q", qty);
                                uq2.Parameters.AddWithValue("@id", pid);
                                uq2.ExecuteNonQuery();
                            }

                            dtOrders.Rows.Add(
                                sharedId, pid, qty, userId, "Đang xử lý", insertedId, DateTime.Now
                            );
                        }

                        using (var cmd = new SqlCommand("Save_Orders", con, tran))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            var p = cmd.Parameters.AddWithValue("@DonHang", dtOrders);
                            p.SqlDbType = SqlDbType.Structured;
                            p.TypeName = "dbo.DonHangType";
                            cmd.ExecuteNonQuery();
                        }

                        using (var delCartCmd = new SqlCommand("DELETE FROM GioHang WHERE MaNguoiDung = @UserId", con, tran))
                        {
                            delCartCmd.Parameters.AddWithValue("@UserId", userId);
                            delCartCmd.ExecuteNonQuery();
                        }

                        tran.Commit();

                        UpdateCartCount(userId);

                        return true;
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        LogError(ex.Message, "SavePayment");
                        return false;
                    }
                }
            }
        }

      
        private void UpdateCartCount(int userId)
        {
            try
            {
                using (var con = new SqlConnection(KN.GetConnectionString()))
                using (var cmd = new SqlCommand("Cart_Crud", con))
                {
                    con.Open();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", "GET_CART_COUNT");
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    Session["cartCount"] = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                LogError(ex.Message, "UpdateCartCount");
            }
        }

        private void LogError(string message, string source)
        {
            try
            {
                using (var con = new SqlConnection(KN.GetConnectionString()))
                using (var cmd = new SqlCommand(
                    "INSERT INTO ErrorLog(ErrorMessage,Source,ErrorDate) VALUES(@m,@s,@d)", con))
                {
                    cmd.Parameters.AddWithValue("@m", message);
                    cmd.Parameters.AddWithValue("@s", source);
                    cmd.Parameters.AddWithValue("@d", DateTime.Now);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }
    }

   
    public class VnPayLibrary
    {
        private readonly SortedList<string, string> _requestData = new SortedList<string, string>();
        private readonly SortedList<string, string> _responseData = new SortedList<string, string>();
        public IReadOnlyDictionary<string, string> RequestData => _requestData;

        public void AddRequestData(string key, string value)
        {
            if (!string.IsNullOrEmpty(value)) _requestData[key] = value;
        }

        public void AddResponseData(string key, string value)
        {
            if (!string.IsNullOrEmpty(key) && key.StartsWith("vnp_"))
                _responseData[key] = value;
        }

        
        public string BuildRawDataString()
        {
            return string.Join("&",
                _requestData.OrderBy(kv => kv.Key)
                            .Select(kv => $"{kv.Key}={kv.Value}")
            );
        }

        public string CreateRequestUrl(string baseUrl, string secret)
        {
            string qs = string.Join("&",
                _requestData.OrderBy(kv => kv.Key)
                            .Select(kv => $"{kv.Key}={Uri.EscapeDataString(kv.Value)}")
            );
            string raw = BuildRawDataString();
            string hash = HmacSHA512(secret, raw);
            return $"{baseUrl}?{qs}&vnp_SecureHash={hash}";
        }

       
        public static string HmacSHA512(string key, string inputData)
        {
            using (var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(key)))
            {
                var bytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(inputData));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }

      
        public bool ValidateSignature(string receivedHash, string secret)
        {
            var filtered = _responseData
                .Where(kv => kv.Key != "vnp_SecureHash" && kv.Key != "vnp_SecureHashType")
                .ToDictionary(kv => kv.Key, kv => kv.Value);

            string raw = string.Join("&",
                filtered.OrderBy(kv => kv.Key)
                        .Select(kv => $"{kv.Key}={HttpUtility.UrlDecode(kv.Value)}")
            );
            string myHash = HmacSHA512(secret, raw);
            return string.Equals(myHash, receivedHash, StringComparison.OrdinalIgnoreCase);
        }

        public string GetResponseData(string key)
            => _responseData.ContainsKey(key) ? _responseData[key] : null;
    }
}
   





