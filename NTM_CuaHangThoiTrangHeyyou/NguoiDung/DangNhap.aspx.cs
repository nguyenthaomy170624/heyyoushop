using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net.Mail;
using System.Net;
namespace NTM_CuaHangThoiTrangHeyyou.NguoiDung
{
    public partial class DangNhap : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["admin"] != null)
                {
                    Response.Redirect("/Admin/BangDieuKhien.aspx");
                }
                else if (Session["MaNguoiDung"] != null)
                {
                    Response.Redirect("TrangChu.aspx");
                }
            }
        }

        protected void btnLogin_Click1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                ShowSweetAlert("Thông báo", "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "warning");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(KN.GetConnectionString()))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("User_Crud", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Action", "SELECTLOGIN");
                        cmd.Parameters.AddWithValue("@TenDangNhap", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@MatKhau", txtPassword.Text.Trim());

                        using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            sda.Fill(dt);
                            if (dt.Rows.Count == 1)
                            {
                                int userId = Convert.ToInt32(dt.Rows[0]["MaNguoiDung"]);
                                int maVaiTro = Convert.ToInt32(dt.Rows[0]["MaVaiTro"]);

                                if (maVaiTro == 1)
                                {
                                    Session["admin"] = txtUsername.Text.Trim();
                                    ShowSweetAlert("Thành công", "Đăng nhập thành công!", "success");
                                    ScriptManager.RegisterStartupScript(this, GetType(), "RedirectScript",
                                        "setTimeout(function() { window.location.href = '/Admin/BangDieuKhien.aspx'; }, 2000);", true);
                                }
                                else
                                {
                                    Session["MaNguoiDung"] = userId;
                                    Session["TenDangNhap"] = txtUsername.Text.Trim();

                                    ShowSweetAlert("Thành công", "Đăng nhập thành công!", "success");
                                    ScriptManager.RegisterStartupScript(this, GetType(), "RedirectScript",
                                        "setTimeout(function() { window.location.href = 'TrangChu.aspx'; }, 2000);", true);
                                }

                                clear();
                            }
                            else
                            {
                                ShowSweetAlert("Lỗi", "Tài khoản hoặc mật khẩu không chính xác!", "error");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowSweetAlert("Lỗi", ex.Message, "error");
            }
        }

 
        private void ShowSweetAlert(string title, string message, string icon)
        {
            var safeTitle = HttpUtility.JavaScriptStringEncode(title);
            var safeMessage = HttpUtility.JavaScriptStringEncode(message);

            var script = $@"
                Swal.fire({{
                    title: '{safeTitle}',
                    html: '{safeMessage}',
                    icon: '{icon}',
                    customClass: {{
                        popup: 'swal2-modal',
                        title: 'swal2-title',
                        htmlContainer: 'swal2-html-container',
                        confirmButton: 'swal2-confirm',
                        cancelButton: 'swal2-cancel'
                    }}
                }});
            ";
            ScriptManager.RegisterStartupScript(this, GetType(), "SweetAlert", script, true);
        }

        private void clear()
        {
            txtUsername.Text = string.Empty;
            txtPassword.Text = string.Empty;
        }
        protected void btnSendOTP_Click(object sender, EventArgs e)
        {
            string email = txtForgotEmail.Text.Trim();

            Random rnd = new Random();
            string otp = rnd.Next(100000, 999999).ToString();
            Session["ForgotEmail"] = email;
            Session["OTP"] = otp;
            Session["OTPTime"] = DateTime.Now;

            string subject = "Mã OTP đặt lại mật khẩu HeyYou";
            string body = $"Mã OTP của bạn là <b>{otp}</b> (có hiệu lực 5 phút).";

            try
            {
                SendMail(email, subject, body);

                string forgotModalId = forgotModal.ClientID.Replace("_", "\\_");
                string otpModalId = otpModal.ClientID.Replace("_", "\\_");

                string script = $"$('#{forgotModalId}').modal('hide'); setTimeout(function(){{$('#{otpModalId}').modal('show');}},500);";
                ScriptManager.RegisterStartupScript(this, GetType(), "openOtp", script, true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "mailError",
                    $"Swal.fire('Lỗi','Không gửi được email: {ex.Message}','error');", true);
            }
        }

        void SendMail(string to, string subject, string body)
        {
            var msg = new System.Net.Mail.MailMessage();
            msg.From = new System.Net.Mail.MailAddress("thoitrangunisexheyyou@gmail.com", "HeyYou Shop");
            msg.To.Add(to);
            msg.Subject = subject;
            msg.Body = body;
            msg.IsBodyHtml = true;

            var client = new System.Net.Mail.SmtpClient("smtp.gmail.com", 587);
            client.EnableSsl = true;
            client.Credentials = new System.Net.NetworkCredential(
                "thoitrangunisexheyyou@gmail.com", "lter dnty hfab mqwc"
            );
            client.Send(msg);
        }
        protected void btnVerifyOTP_Click(object sender, EventArgs e)
        {
            string email = Session["ForgotEmail"] as string;
            string otp = Session["OTP"] as string;
            DateTime? otpTime = Session["OTPTime"] as DateTime?;
            string userOtp = txtOTP.Text.Trim();
            string pass = txtNewPassword.Text.Trim();
            string pass2 = txtConfirmPassword.Text.Trim();

            if (otp == null || email == null || otpTime == null)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "timeout",
                    "Swal.fire('Lỗi','Mã OTP đã hết hạn','error');", true);
                return;
            }
            if ((DateTime.Now - otpTime.Value).TotalMinutes > 5)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "timeout",
                    "Swal.fire('Lỗi','Mã OTP đã hết hạn','error');", true);
                Session.Remove("OTP"); Session.Remove("OTPTime"); Session.Remove("ForgotEmail");
                return;
            }
            if (userOtp != otp)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "otp",
                    "Swal.fire('Lỗi','Mã OTP không đúng!','error');", true);
                return;
            }
            if (pass.Length < 6)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "len",
                    "Swal.fire('Lỗi','Mật khẩu tối thiểu 6 ký tự!','error');", true);
                return;
            }
            if (pass != pass2)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "notmatch",
                    "Swal.fire('Lỗi','Mật khẩu xác nhận không khớp!','error');", true);
                return;
            }

            using (SqlConnection con = new SqlConnection(KN.GetConnectionString()))
            using (SqlCommand cmd = new SqlCommand("UPDATE NguoiDung SET MatKhau=@mk WHERE Email=@em", con))
            {
                cmd.Parameters.AddWithValue("@mk", pass);
                cmd.Parameters.AddWithValue("@em", email);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            Session.Remove("OTP"); Session.Remove("OTPTime"); Session.Remove("ForgotEmail");

            ScriptManager.RegisterStartupScript(this, GetType(), "success", @"
        $('#otpModal').modal('hide'); 
        Swal.fire('Thành công','Bạn đã đổi mật khẩu thành công!','success')
            .then(function() { window.location.href = 'DangNhap.aspx'; });", true);
        }

    }
}