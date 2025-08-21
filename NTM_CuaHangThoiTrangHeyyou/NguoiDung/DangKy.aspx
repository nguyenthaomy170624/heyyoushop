<%@ Page Title="" Language="C#" MasterPageFile="~/NguoiDung/NguoiDung.Master" AutoEventWireup="true" CodeBehind="DangKy.aspx.cs" Inherits="NTM_CuaHangThoiTrangHeyyou.NguoiDung.DangKy" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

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

        .login-box, .register-box {
            flex: 1;
            padding: 40px 200px;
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
            margin-bottom: 18px;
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
            background-color: black;
            color: white;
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


        .preview-img {
            display: none;
            width: 80px;
            height: 80px;
            border-radius: 50%;
            border: 2px solid #000;
            object-fit: cover;
            margin-top: 10px;
        }

        .form-row {
            display: flex;
            flex-wrap: wrap;
            gap: 20px;
        }

        .form-group.col {
            flex: 1;
            min-width: calc(50% - 10px);
        }

        .outer-container {
            display: flex;
            justify-content: center;
            align-items: center;
            padding: 50px 15px;
            background: white;
        }

        .form-box {
            background-color: #fff;
            border-radius: 12px;
            box-shadow: 0 10px 20px rgba(0,0,0,0.1);
            padding: 40px 30px;
            max-width: 900px;
            width: 100%;
            border: 1px solid #ddd;
        }

        .register-title {
            font-size: 24px;
            font-weight: bold;
            margin-bottom: 30px;
            text-transform: uppercase;
        }

        .form-row {
            display: flex;
            flex-wrap: wrap;
            gap: 20px;
        }

        .form-group.col {
            flex: 1;
            min-width: calc(50% - 10px);
        }

        .form-control {
            width: 100%;
            padding: 10px 12px;
            border-radius: 6px;
            border: 1px solid #ccc;
            font-size: 15px;
        }

        .btn-register {
            width: 100%;
            padding: 14px;
            font-size: 16px;
            font-weight: bold;
            background-color: #000;
            color: #fff;
            border: none;
            border-radius: 6px;
            margin-top: 20px;
        }

        .preview-img {
            display: none;
            width: 80px;
            height: 80px;
            border-radius: 50%;
            border: 2px solid #000;
            object-fit: cover;
            margin-top: 10px;
        }

        .label-center {
            display: block;
            text-align: center;
            margin-top: 15px;
            font-size: 14px;
        }
    </style>

    <script>
        function jsStringEncode(str) {
            return str
                .replace(/\\/g, '\\\\')
                .replace(/'/g, "\\'")
                .replace(/"/g, '\\"')
                .replace(/\r?\n/g, '\\n')
                .replace(/\u2028/g, '\\u2028')
                .replace(/\u2029/g, '\\u2029');
        }
    </script>

    <script>
        window.onload = function () {
            var seconds = 5;
            setTimeout(function () {
                var lblMsg = document.getElementById('<%= lblMsg.ClientID %>');
                if (lblMsg) {
                    lblMsg.style.display = "none";
                }
            }, seconds * 1000);
            var toggle = document.getElementById("togglePassword");
            var passwordInput = document.getElementById("<%= txtPassword.ClientID %>");
            toggle.addEventListener("click", function () {
                const type = passwordInput.type === "password" ? "text" : "password";
                passwordInput.type = type;
                this.innerHTML = type === "password"
                    ? '<i class="fa fa-eye-slash" aria-hidden="true"></i>'
                    : '<i class="fa fa-eye" aria-hidden="true"></i>';
            });
        };

        function XemTruocAnh(input) {
            if (input.files && input.files[0]) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    var img = document.getElementById('<%= imgUser.ClientID %>');
                    if (img) {
                        img.src = e.target.result;
                        img.style.display = "block";
                    }
                };
                reader.readAsDataURL(input.files[0]);
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="breadcrumb-custom d-flex justify-content-center align-items-center">
        <h5 class="m-0"><a href="TrangChu.aspx">TRANG CHỦ</a></h5>
        <span class="separator">/</span>

        <h5 class="m-0 text-muted">
            <asp:Label ID="lblCurrentCategory" runat="server" Text="ĐĂNG KÝ"></asp:Label>
        </h5>
    </div>
    <div class="outer-container">
        <div class="form-box">
            <div class="register-title">
                <asp:Label ID="lblTitle" runat="server" Text="ĐĂNG KÝ NGƯỜI DÙNG"></asp:Label>
            </div>

            <div class="form-row">
                <div class="form-group col">
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Nhập họ và tên" />
                    <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName" ErrorMessage="Vui lòng nhập họ và tên" CssClass="text-danger" Display="Dynamic" />
                </div>
                <div class="form-group col">
                    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Nhập tên đăng nhập" />
                    <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername" ErrorMessage="Vui lòng nhập tên đăng nhập" CssClass="text-danger" Display="Dynamic" />
                </div>
            </div>

            <div class="form-row">
                <div class="form-group col">
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Nhập email" />
                    <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Vui lòng nhập email" CssClass="text-danger" Display="Dynamic" />
                </div>
                <div class="form-group col">
                    <asp:TextBox ID="txtMobile" runat="server" CssClass="form-control" placeholder="Nhập số điện thoại" />
                    <asp:RequiredFieldValidator ID="rfvMobile" runat="server" ControlToValidate="txtMobile" ErrorMessage="Vui lòng nhập số điện thoại" CssClass="text-danger" Display="Dynamic" />
                </div>
            </div>

            <div class="form-row">
                <div class="form-group col">
                    <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" placeholder="Nhập địa chỉ" />
                    <asp:RequiredFieldValidator ID="rfvAddress" runat="server" ControlToValidate="txtAddress" ErrorMessage="Vui lòng nhập địa chỉ" CssClass="text-danger" Display="Dynamic" />
                </div>
                <div class="form-group col">
                    <asp:TextBox ID="txtPostCode" runat="server" CssClass="form-control" placeholder="Nhập mã bưu điện" />
                    <asp:RequiredFieldValidator ID="rfvPostCode" runat="server" ControlToValidate="txtPostCode" ErrorMessage="Vui lòng nhập mã bưu điện" CssClass="text-danger" Display="Dynamic" />
                </div>
            </div>
            <div class="form-row">
                <asp:Panel ID="pnlPassword" runat="server"
                    CssClass="form-group col"
                    Style="position: relative;">
                    <div class="form-group">
                        <asp:TextBox ID="txtPassword" runat="server"
                            CssClass="form-control"
                            TextMode="Password"
                            placeholder="Nhập mật khẩu" />
                        <asp:RequiredFieldValidator ID="rfvPassword"
                            runat="server"
                            ControlToValidate="txtPassword"
                            ErrorMessage="Vui lòng nhập mật khẩu"
                            CssClass="text-danger"
                            Display="Dynamic" />
                        <span id="togglePassword"
                            style="position: absolute; right: 10px; top: 50%; transform: translateY(-50%); cursor: pointer; color: #666;">
                            <i class="fa fa-eye-slash"></i>
                        </span>
                    </div>
                </asp:Panel>

                <div class="form-group col">
                    <asp:FileUpload ID="fuUserImage" runat="server"
                        CssClass="form-control"
                        onchange="XemTruocAnh(this);" />
                    <asp:Image ID="imgUser" runat="server" CssClass="preview-img" />
                    <asp:Label ID="lblImageNote" runat="server"
                        Text="" Visible="false" />
                </div>
            </div>

            <asp:Button ID="btnRegister" runat="server" Text="ĐĂNG KÝ" CssClass="btn-register" OnClick="btnRegister_Click" OnClientClick="return true;" />
            <asp:Label ID="lblAlreadyUser" CssClass="label-center" runat="server" Text="Đã có tài khoản? <a href='DangNhap.aspx'>Đăng nhập tại đây</a>" />
            <asp:Label ID="lblMsg" runat="server" Style="display: none;" />
        </div>
    </div>
</asp:Content>

