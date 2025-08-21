using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace NTM_CuaHangThoiTrangHeyyou.NguoiDung
{
    public partial class VNPayReturn : System.Web.UI.Page
    { 
        private static readonly string vnp_HashSecret =
            System.Configuration.ConfigurationManager.AppSettings["vnp_HashSecret"];

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) ProcessVNPayResponse();
        }

        private void ShowSuccess(string msg, string url)
        {
            var script = $"showSuccessAlert('{msg}','{url}');";
            ScriptManager.RegisterStartupScript(this, GetType(), "vnSuccess", script, true);
        }

        private void ShowError(string msg)
        {
            var script = $"showErrorAlert('{msg}');";
            ScriptManager.RegisterStartupScript(this, GetType(), "vnError", script, true);
        }

        private void ProcessVNPayResponse()
        {
            Dictionary<string, string> data = Request.QueryString.AllKeys
                .ToDictionary(k => k, k => Request.QueryString[k]);

            string secureHash = data["vnp_SecureHash"];
            string signData = string.Join("&",
      data.Where(p => p.Key != "vnp_SecureHash"
                   && p.Key != "vnp_SecureHashType")
          .OrderBy(p => p.Key)
          .Select(p => p.Key + "=" + HttpUtility.UrlDecode(p.Value))
  );

            string myHash = HmacSHA512(vnp_HashSecret, signData);
            string responseCode = data.ContainsKey("vnp_ResponseCode") ? data["vnp_ResponseCode"] : "";

            if (myHash.Equals(secureHash, StringComparison.OrdinalIgnoreCase) && responseCode == "00")
            {
                try
                {
                    UpdateOrderStatus(data["vnp_TxnRef"]);
                    ShowSuccess("Thanh toán VNPay thành công!", "HoaDon.aspx?id=" + data["vnp_TxnRef"]);
                }
                catch (Exception ex)
                {
                    LogError(ex.Message, "ProcessVNPayResponse");
                    ShowError("Thanh toán thành công nhưng cập nhật đơn lỗi: " + ex.Message);
                }
            }
            else
            {
                ShowError("Thanh toán VNPay thất bại hoặc chữ ký không hợp lệ.");
            }
        }
        private void UpdateOrderStatus(string txnRef)
        {
            using (SqlConnection con = new SqlConnection(KN.GetConnectionString()))
            {
                con.Open();
                int paymentId;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT MaThanhToan FROM ThanhToan WHERE VnpTxnRef=@ref", con))
                {
                    cmd.Parameters.AddWithValue("@ref", txnRef);
                    object obj = cmd.ExecuteScalar();
                    if (obj == null) throw new Exception("Không tìm Payment");
                    paymentId = Convert.ToInt32(obj);
                }

                int orderId;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT MaDonHang FROM DonHang WHERE MaThanhToan=@p", con))
                {
                    cmd.Parameters.AddWithValue("@p", paymentId);
                    object obj = cmd.ExecuteScalar();
                    if (obj == null) throw new Exception("Không tìm đơn");
                    orderId = Convert.ToInt32(obj);
                }

                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE DonHang SET TrangThai='Đã thanh toán' WHERE MaDonHang=@o", con))
                {
                    cmd.Parameters.AddWithValue("@o", orderId);
                    cmd.ExecuteNonQuery();
                }

                LogError("Cập nhật đơn " + orderId, "UpdateOrderStatus");
            }
        }

        private void LogError(string msg, string src)
        {
            try
            {
                using (SqlConnection c = new SqlConnection(KN.GetConnectionString()))
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO ErrorLog(ErrorMessage,Source,ErrorDate) VALUES(@m,@s,@d)", c))
                {
                    cmd.Parameters.AddWithValue("@m", msg);
                    cmd.Parameters.AddWithValue("@s", src);
                    cmd.Parameters.AddWithValue("@d", DateTime.Now);
                    c.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        private static string HmacSHA512(string key, string data)
        {
            using (HMACSHA512 h = new HMACSHA512(Encoding.UTF8.GetBytes(key)))
            {
                byte[] bs = h.ComputeHash(Encoding.UTF8.GetBytes(data));
                return BitConverter.ToString(bs).Replace("-", "").ToLower();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("ThanhToan.aspx");
        }
    }

}