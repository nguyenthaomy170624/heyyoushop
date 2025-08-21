<%@ Page Title="" Language="C#" MasterPageFile="~/NguoiDung/NguoiDung.Master" AutoEventWireup="true" CodeBehind="LienHe.aspx.cs" Inherits="NTM_CuaHangThoiTrangHeyyou.NguoiDung.LienHe" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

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
    </style>
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/sweetalert2@11/dist/sweetalert2.min.css" />
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="breadcrumb-custom d-flex justify-content-center align-items-center">
        <h5 class="m-0"><a href="TrangChu.aspx">TRANG CHỦ</a></h5>
        <span class="separator">/</span>
        <h5 class="m-0 text-muted">
            <asp:Label ID="Label1" runat="server" Text="LIÊN HỆ"></asp:Label>
        </h5>
    </div>
    <div class="container-fluid pt-5">
        <div class="row px-xl-5">
            <div class="col-lg-6 mb-5">
                <div class="contact-form">
                    <asp:Label ID="lblThongBao" runat="server" ForeColor="Red" />
                    <asp:Panel ID="pnlForm" runat="server">
                        <div class="control-group">
                            <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control" placeholder="Họ và tên" />
                            <asp:RequiredFieldValidator ID="rfvHoTen" runat="server"
                                ControlToValidate="txtHoTen" ErrorMessage="* Nhập họ tên" ForeColor="Red" Display="Dynamic" />
                                                    <p class="help-block text-danger"></p>

                        </div>
                        <div class="control-group">
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Email" />
                            <asp:RequiredFieldValidator ID="rfvEmail" runat="server"
                                ControlToValidate="txtEmail" ErrorMessage="* Nhập email" ForeColor="Red" Display="Dynamic" />
                                                                                <p class="help-block text-danger"></p>

                        </div>
                        <div class="control-group">
                            <asp:TextBox ID="txtTieuDe" runat="server" CssClass="form-control" placeholder="Tiêu đề" />
                            <asp:RequiredFieldValidator ID="rfvTieuDe" runat="server"
                                ControlToValidate="txtTieuDe" ErrorMessage="* Nhập tiêu đề" ForeColor="Red" Display="Dynamic" />
                                                                                <p class="help-block text-danger"></p>

                        </div>
                        <div class="control-group">
                            <asp:TextBox ID="txtNoiDung" runat="server" CssClass="form-control"
                                TextMode="MultiLine" Rows="5" placeholder="Nội dung tin nhắn" />
                            <asp:RequiredFieldValidator ID="rfvNoiDung" runat="server"
                                ControlToValidate="txtNoiDung" ErrorMessage="* Nhập nội dung" ForeColor="Red" Display="Dynamic" />
                                                                                <p class="help-block text-danger"></p>

                        </div>
                        <div>
                            <asp:Button ID="btnGui" runat="server" Text="Gửi tin nhắn"
                                CssClass="btn btn-primary py-2 px-4"
                                OnClick="btnGui_Click" />
                                                                                <p class="help-block text-danger"></p>

                        </div>
                    </asp:Panel>
                </div>
            </div>
            <div class="col-lg-5 mb-5">
                <!-- Phần thông tin liên hệ như bạn đã làm -->
                <div class="d-flex flex-column mb-3">
                    <h4 class="font-weight-semi-bold mb-3">HEYYOU! - Thương Hiệu Quốc Dân.</h4>
                    <h5 class="font-weight-semi-bold mb-3">Local Brand thời trang hàng đầu Việt Nam.</h5>
                    <p class="mb-2"><i class="fa fa-map-marker-alt text-primary mr-3"></i>5B Đường số 2, Khu phố 1, Phường Tam Bình, Thủ Đức, TP. Hồ Chí Minh</p>
                    <div class="mt-3">
                        <iframe
                            src="https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3918.189040242017!2d106.7521580757636!3d10.87333135734292!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x317527bb20e682d5%3A0x9c3cb2f0b5468cfb!2zNSBCxINuZyBz4buRIDIsIFTDom0gQsOsbmgsIFTDom0gQsOsbmgsIFTDuW5nIEjhu41jLCBIw7JhIENow60gTWluaCwgVmnhu4d0IE5hbQ!5e0!3m2!1svi!2s!4v1751788765432!5m2!1svi!2s"
                            width="100%" height="200" style="border: 0; border-radius: 8px;"
                            allowfullscreen="" loading="lazy" referrerpolicy="no-referrer-when-downgrade"></iframe>
                    </div>
                </div>
                <a href="tel:0379889868" target="_blank"
                    style="width: 300px; background-color: red; color: white; text-decoration: none; padding: 10px 15px; display: inline-block; border-radius: 5px; font-weight: bold; text-align: center;">
                    <i class="fa fa-phone-alt" style="margin-right: 5px;"></i>1900866632
                </a>
            </div>
        </div>
    </div>
</asp:Content>