<%@ Page Title="" Language="C#" MasterPageFile="~/NguoiDung/NguoiDung.Master" AutoEventWireup="true" CodeBehind="DangNhap.aspx.cs" Inherits="NTM_CuaHangThoiTrangHeyyou.NguoiDung.DangNhap" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <script>
        $(function () {
            var seconds = 5;
            setTimeout(function () {
                var lblMsg = document.getElementById('<%= lblMsg.ClientID %>');
                if (lblMsg) {
                    lblMsg.style.display = "none";
                }
            }, seconds * 1000);

            var toggle = document.getElementById("togglePassword");
            var passwordInput = document.getElementById("<%= txtPassword.ClientID %>");
            if (toggle && passwordInput) {
                toggle.addEventListener("click", function () {
                    const type = passwordInput.type === "password" ? "text" : "password";
                    passwordInput.type = type;
                    this.innerHTML = type === "password"
                        ? '<i class="fa fa-eye-slash" aria-hidden="true"></i>'
                        : '<i class="fa fa-eye" aria-hidden="true"></i>';
                });
            }
        });
    </script>

    <style>
         .swal2-modal {
     background: #fff !important;
     color: #000 !important;
     border: 2px solid #000 !important;
     box-shadow: none !important;
 }

 .swal2-title {
     color: #000 !important;
     font-family: "Segoe UI", sans-serif;
     font-weight: 600;
 }

 .swal2-html-container {
     color: #333 !important;
     font-size: 1rem;
     line-height: 1.4;
 }

 .swal2-confirm {
     background: #000 !important;
     color: #fff !important;
     border: none !important;
     border-radius: 0 !important;
     padding: .5em 1.5em !important;
     font-family: "Segoe UI", sans-serif;
     font-size: 0.95rem;
 }

 .swal2-cancel {
     background: #fff !important;
     color: #000 !important;
     border: 2px solid #000 !important;
     border-radius: 0 !important;
     padding: .5em 1.5em !important;
     margin-left: .5em !important;
     font-family: "Segoe UI", sans-serif;
     font-size: 0.95rem;
 }
        .breadcrumb-custom {
            display: flex;
            justify-content: center;
            align-items: center;
            width: 100%;
            background-color: #f8f9fa;
            padding: 12px 0;
            font-size: 14px;
        }

            .breadcrumb-custom h5 {
                margin: 0;
                font-weight: 400;
                font-size: inherit;
            }

            .breadcrumb-custom a {
                color: #333;
                text-decoration: none;
            }

                .breadcrumb-custom a:hover {
                    color: #000;
                    text-decoration: underline;
                }

            .breadcrumb-custom .separator {
                margin: 0 8px;
                color: #6c757d;
            }

            .breadcrumb-custom .text-muted {
                color: #6c757d !important;
            }

        .account-wrapper {
            width: 100%;
            display: flex;
            justify-content: center;
            align-items: center;
            background: white;
            padding: 50px 15px;
        }

        .account-container {
            display: flex;
            flex-wrap: wrap;
            background: #fff;
            border-radius: 10px;
            box-shadow: 0 5px 15px rgba(0,0,0,0.1);
            max-width: 1000px;
            width: 100%;
            overflow: hidden;
        }

        .login-box, .register-box {
            flex: 1;
            padding: 40px 30px;
        }

        .login-box {
            border-right: 1px solid #eee;
        }

        h3 {
            font-size: 22px;
            font-weight: bold;
            margin-bottom: 25px;
        }

        .form-group {
            margin-bottom: 5px;
        }

        .form-control {
            width: 100%;
            padding: 10px;
            border-radius: 6px;
            border: 1px solid #ccc;
        }

        .btn-login, .btn-register {
            width: 100%;
            padding: 12px;
            font-size: 16px;
            font-weight: bold;
            color: #fff;
            background-color: #000;
            border: none;
            border-radius: 6px;
            text-align: center;
            display: inline-block;
            text-decoration: none;
            margin-top: 15px;
        }

        .btn-register {
            background-color: #ccc;
            color: #000;
        }

        .options {
            display: flex;
            justify-content: space-between;
            align-items: center;
            font-size: 14px;
            margin-top: 15px;
        }

        .text-danger {
            color: red;
            font-size: 13px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="breadcrumb-custom d-flex justify-content-center align-items-center">
        <h5 class="m-0"><a href="TrangChu.aspx">TRANG CHỦ</a></h5>
        <span class="separator">/</span>

        <h5 class="m-0 text-muted">
            <asp:Label ID="lblCurrentCategory" runat="server" Text="ĐĂNG NHẬP"></asp:Label>
        </h5>
    </div>
    <div class="account-wrapper">
        <div class="account-container">
            <!-- ĐĂNG NHẬP -->
            <div class="login-box">
                <h3>ĐĂNG NHẬP</h3>

                <div class="form-group">
                    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Tên tài khoản hoặc địa chỉ email"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ErrorMessage="Vui lòng nhập tên đăng nhập" ControlToValidate="txtUsername" CssClass="text-danger"></asp:RequiredFieldValidator>
                </div>

                <div class="form-group" style="position: relative;">
                    <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Mật khẩu"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ErrorMessage="Vui lòng nhập mật khẩu" ControlToValidate="txtPassword" CssClass="text-danger"></asp:RequiredFieldValidator>

                    <span id="togglePassword" style="position: absolute; right: 10px; top: 30%; transform: translateY(-50%); cursor: pointer; color: #666;">
                        <i class="fa fa-eye-slash" aria-hidden="true"></i>
                    </span>
                </div>

                <asp:Button ID="btnLogin" runat="server" Text="ĐĂNG NHẬP" CssClass="btn-login" OnClick="btnLogin_Click1" />

                <div class="options">
                   
<a href="#" onclick="$('#forgotModal').modal('show'); return false;">Quên mật khẩu</a>
                </div>
<div class="modal fade" id="forgotModal" runat="server" ClientIDMode="Static" >
    <div class="modal-dialog"><div class="modal-content">
        <div class="modal-header"><h5 class="modal-title">Quên mật khẩu</h5></div>
        <div class="modal-body">
            <asp:TextBox ID="txtForgotEmail" runat="server" CssClass="form-control" placeholder="Nhập email đã đăng ký"></asp:TextBox>
        </div>
        <asp:Button ID="btnSendOTP" runat="server" CssClass="btn btn-primary" Text="Gửi mã OTP"
    OnClick="btnSendOTP_Click" UseSubmitBehavior="false" CausesValidation="false" />

    </div></div>
</div>

<div class="modal fade" id="otpModal" runat="server" ClientIDMode="Static" >
    <div class="modal-dialog"><div class="modal-content">
        <div class="modal-header"><h5 class="modal-title">Xác nhận OTP</h5></div>
        <div class="modal-body">
            <asp:TextBox ID="txtOTP" runat="server" CssClass="form-control" placeholder="Nhập mã OTP"></asp:TextBox>
            <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control mt-2" TextMode="Password" placeholder="Mật khẩu mới"></asp:TextBox>
            <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control mt-2" TextMode="Password" placeholder="Xác nhận mật khẩu mới"></asp:TextBox>
        </div>
        <asp:Button ID="btnVerifyOTP" runat="server" CssClass="btn btn-success" 
    Text="Đặt lại mật khẩu" OnClick="btnVerifyOTP_Click" CausesValidation="false" />

    </div></div>
</div>
                <asp:Label ID="lblMsg" runat="server" CssClass="text-danger" Visible="false"></asp:Label>
            </div>

            <!-- ĐĂNG KÝ -->
            <div class="register-box">
                <h3>ĐĂNG KÝ</h3>
                <p>
                    Đăng ký tài khoản thành viên để có thể theo dõi lịch sử đơn hàng của bạn và tích điểm để được giảm giá theo chương trình khách hàng thân thiết của Heyyou. Vui lòng điền thông tin bên dưới. Chúng tôi sẽ chỉ yêu cầu những thông tin cần thiết để xử lý đơn hàng nhanh và dễ dàng hơn.
                </p>
                <a href="DangKy.aspx" class="btn-register">ĐĂNG KÝ</a>
            </div>
        </div>
    </div>
</asp:Content>
