<%@ Page Title="" Language="C#" MasterPageFile="~/NguoiDung/NguoiDung.Master" AutoEventWireup="true" CodeBehind="GioHang.aspx.cs" Inherits="NTM_CuaHangThoiTrangHeyyou.NguoiDung.GioHang" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
  <script src="https://cdn.jsdelivr.net/particles.js/2.0.0/particles.min.js"></script>
  
  <script src="https://code.jquery.com/jquery-3.6.0.min.js"
          integrity="sha256-/xUj+3OJ+Y4D4U+vE5GShypQ0TVy18X6XbQq6KYF0+8="
          crossorigin="anonymous"></script>
  <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
  <script src="https://cdn.jsdelivr.net/npm/canvas-confetti@1.5.1/dist/confetti.browser.min.js"></script>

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
    .container {
        width: 90%;
        max-width: 1300px;
        margin: 0 auto;
        padding: 20px;
        background-color: #fff;
        border: 1px solid #000;
        border-radius: 10px;
    }


    .cart-table {
        width: 100%;
        border-collapse: collapse;
        margin-top: 20px;
    }

    .cart-table th,
    .cart-table td {
        text-align: left;
        padding: 12px;
        border-bottom: 1px solid #ccc;
        font-size: 14px;
    }

    .cart-table th {
        background-color: #f1f1f1;
        color: #000;
    }

    .cart-table img {
        width: 60px;
        border-radius: 4px;
        border: 1px solid #ddd;
    }

    .form-control {
        padding: 5px 10px;
        font-size: 14px;
        width: 60px;
        border: 1px solid #000;
        border-radius: 4px;
        text-align: center;
    }

    .cart-actions {
        display: flex;
        justify-content: flex-end;
        gap: 10px;
        margin-top: 30px;
                text-decoration: none;

    }

    .btn-primary {
        background-color: #000;
        color: #fff;
        border: 1px solid #000;
        padding: 10px 15px;
        font-weight: 600;
        text-transform: uppercase;
        text-decoration: none;
        border-radius: 5px;
        transition: 0.3s;
    }

    .btn-primary:hover {
        background-color: #fff;
        color: #000;
                text-decoration: none;

    }

    .btn-danger {
        background-color: transparent;
        color: #000;
        border: 1px solid #000;
        padding: 7px 12px;
        font-size: 14px;
        border-radius: 4px;
        transition: 0.3s;
    }

    .btn-danger:hover {
        background-color: #000;
        color: #fff;
        text-decoration: none;
    }

    .fa-trash, .fa-sync, .fa-credit-card, .fa-arrow-left {
        margin-right: 5px;
    }
    .empty-cart-container {
    display: flex;
    justify-content: center;
    align-items: center;
    min-height: 400px;
    width: 100%;
    background-color: #f8f9fa;
    border-radius: 10px;
    margin: 20px 0;
}

.empty-cart-message {
    text-align: center;
    padding: 50px 20px;
    color: #333;
}

.empty-cart-icon {
    width: 350px;
    height: 200px;
    opacity: 0.5;
    filter: grayscale(100%);
    margin-bottom: 20px;
}

.empty-cart-message h4 {
    margin: 20px 0 10px 0;
    font-weight: 600;
    font-size: 24px;
    color: #333;
}

.empty-cart-message p {
    margin: 10px 0 30px 0;
    color: #666;
    font-size: 16px;
}

.empty-cart-message .btn {
    display: inline-block;
    padding: 12px 25px;
    background-color: #000;
    color: #fff;
    text-decoration: none;
    border-radius: 5px;
    transition: all 0.3s ease;
    font-weight: 600;
    text-transform: uppercase;
}

.empty-cart-message .btn:hover {
    background-color: #333;
    transform: translateY(-2px);
    box-shadow: 0 4px 8px rgba(0,0,0,0.2);
}

.empty-cart-message .btn i {
    margin-right: 8px;
}

</style>

    <script>
        window.onload = function () {
            particlesJS("particles-js", {
                particles: {
                    number: { value: 50 },
                    size: { value: 3 }
                }
            });
        };

        function showSuccessAlert(message) {
            Swal.fire({
                title: 'Thành công!',
                text: message,
                icon: 'success',
                customClass: {
                    popup: 'custom-swal-popup',
                    title: 'custom-swal-title',
                    htmlContainer: 'custom-swal-text',
                    confirmButton: 'custom-swal-button'
                }
            }).then(() => {
                confetti({
                    particleCount: 100,
                    spread: 70,
                    origin: { y: 0.6 }
                });
                document.getElementById('successSound').play();
            });
        }

        function showErrorAlert(message) {
            Swal.fire({
                title: 'Lỗi!',
                text: message,
                icon: 'error',
                customClass: {
                    popup: 'custom-swal-popup',
                    title: 'custom-swal-title',
                    htmlContainer: 'custom-swal-text',
                    confirmButton: 'custom-swal-button'
                }
            });
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
       
<div class="breadcrumb-custom d-flex justify-content-center align-items-center">
  <h5 class="m-0"><a href="TrangChu.aspx">TRANG CHỦ</a></h5>
  <span class="separator">/</span>
  <h5 class="m-0 text-muted">
    <asp:Label ID="lblCurrentCategory" runat="server" Text="GIỎ HÀNG"></asp:Label>
  </h5>
</div>
    <asp:Repeater ID="rCartItem" runat="server" OnItemCommand="rCartItem_ItemCommand1" OnItemDataBound="rCartItem_ItemDataBound1">
        <HeaderTemplate>
            <table class="cart-table">
                <thead>
                    <tr><th>Hình Ảnh</th>
                        <th>Sản Phẩm</th>
                        
                        <th>Giá</th>
                        <th>Số Lượng</th>
                        <th>Thành tiền</th>
                        <th>Thao Tác</th>
                    </tr>
                </thead>
                <tbody>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>                <td><img src='<%# NTM_CuaHangThoiTrangHeyyou.KetNoi.getImageUrl(Eval("HinhAnhSanPham")) %>' alt="Ảnh sản phẩm" /></td>

                <td><asp:Label ID="lblName" runat="server" Text='<%# Eval("TenSanPham") %>'></asp:Label></td>
                <td><asp:Label ID="lblPrice" runat="server" Text='<%# Eval("GiaBan") %>'></asp:Label> VND </td>
                <td>
                    <asp:TextBox ID="txtQuantity" runat="server" TextMode="Number" CssClass="form-control" Text='<%# Eval("Qty") %>'></asp:TextBox>
                    <asp:HiddenField ID="hdnProductId" runat="server" Value='<%# Eval("MaSanPham") %>' />
                    <asp:HiddenField ID="hdnPrdQuantity" runat="server" Value='<%# Eval("PrdQty") %>' />
                </td>
                <td><asp:Label ID="lblTotalPrice" runat="server"></asp:Label></td>
                <td>
                    <asp:LinkButton ID="lbDelete" runat="server" CommandName="remove" CommandArgument='<%# Eval("MaSanPham") %>' CssClass="btn-danger">
                        <i class="fa fa-trash"></i> Xóa
                    </asp:LinkButton>
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            <tr>
                <td colspan="4"></td>
                <td><b>Tổng Tiền:</b>         <asp:Label ID="lblFooterTotal" runat="server" Text="0 VNĐ" />
</td>
                <td></td>
            </tr>
            </tbody>
            </table>
        </FooterTemplate>
    </asp:Repeater>

    <div class="cart-actions">
        <a href="CuaHang.aspx" class="btn-primary">
            <i class="fa fa-arrow-left"></i> Tiếp Tục Mua Hàng
        </a>
        <asp:LinkButton ID="lbUpdateCart" runat="server" OnClick="lbUpdateCart_Click" CssClass="btn-primary">
            <i class="fa fa-sync"></i> Cập Nhật Giỏ Hàng
        </asp:LinkButton>
        <asp:LinkButton ID="lbCheckout" runat="server" OnClick="lbCheckout_Click" CssClass="btn-primary">
            <i class="fa fa-credit-card"></i> Thanh Toán
        </asp:LinkButton>
    </div>
</asp:Content>