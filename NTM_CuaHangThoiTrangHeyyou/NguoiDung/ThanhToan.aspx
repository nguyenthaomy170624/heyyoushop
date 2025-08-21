<%@ Page Title="" Language="C#" MasterPageFile="~/NguoiDung/NguoiDung.Master" AutoEventWireup="true" CodeBehind="ThanhToan.aspx.cs" Inherits="NTM_CuaHangThoiTrangHeyyou.NguoiDung.ThanhToan" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@4.5.2/dist/js/bootstrap.bundle.min.js"></script>
<script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <style>

       h4{
    margin-bottom: 0.5rem;
    font-weight: 500;
    line-height: 1.2;
    color: white;
    font-weight: bold;
}
        .bg-secondary {
            background-color: #212529 !important;
        }

        .text-danger {
            color: black !important;
        }

        .card-footer {
            background-color: #000 !important;
        }

        .card-footer {
            background-color: #fff !important;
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
    </style>
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.5.2/dist/js/bootstrap.bundle.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

 <script>
     function showErrorAlert(message) {
         Swal.fire({ title: 'Lỗi!', text: message, icon: 'error' });
     }
     function showSuccessAlert(message, redirectUrl) {
         Swal.fire({ title: 'Thành công!', text: message, icon: 'success' })
             .then(() => { window.location = redirectUrl; });
     }

     function openPaymentModal() {
         var sel = document.querySelector("input[name='payment']:checked");
         if (!sel) {
             showErrorAlert("Vui lòng chọn phương thức thanh toán.");
             return false;   
         }
         if (sel.id === "credit-card-option") {
             $("#creditCardModal").modal("show");
             return false;
         }
         if (sel.id === "vnpay-option") {
             $("#vnpayModal").modal("show");
             return false;
         }
         return true;
     }
 </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Tiêu đề trang -->
    <div class="breadcrumb-custom d-flex justify-content-center align-items-center">
        <h5 class="m-0"><a href="GioHang.aspx">GIỎ HÀNG</a></h5>
        <span class="separator">/</span>
        <h5 class="m-0"><a href="ThanhToan.aspx">THANH TOÁN</a></h5>
        <span class="separator">/</span>
        <h5 class="m-0 text-muted">
            <asp:Label ID="lblCurrentCategory" runat="server" Text="THÔNG TIN GIAO HÀNG"></asp:Label>
        </h5>
    </div>

    <!-- Nội dung thanh toán -->
    <div class="container-fluid pt-5">
        <div class="row px-xl-5">
            <div class="col-lg-8">
                <div class="mb-4">
                    <h4 class="font-weight-semi-bold mb-4">THÔNG TIN GIAO HÀNG</h4>
                    <div class="row">
                        <div class="col-md-6 form-group">
                            <label>Họ và tên</label>
                            <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" placeholder="Nguyễn Văn Nam"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvFirstName" runat="server" ControlToValidate="txtFirstName" ErrorMessage="Vui lòng nhập họ" ForeColor="Red" Display="Dynamic" ValidationGroup="MainForm" />
                        </div>
                        <div class="col-md-6 form-group">
                            <label>Số Điện Thoại</label>
                            <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="+84 123 456 789"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvPhone" runat="server" ControlToValidate="txtPhone" ErrorMessage="Vui lòng nhập số điện thoại" ForeColor="Red" Display="Dynamic" ValidationGroup="MainForm" />
                        </div>
                        <div class="col-md-6 form-group">
                            <label>Email</label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="abc@email.com"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Vui lòng nhập email" ForeColor="Red" Display="Dynamic" ValidationGroup="MainForm" />
                            <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Email không hợp lệ" ForeColor="Red" Display="Dynamic" ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$" ValidationGroup="MainForm" />
                        </div>
                        <div class="col-md-6 form-group">
                            <label>Tỉnh/Thành Phố</label>
                            <asp:TextBox ID="txtState" runat="server" CssClass="form-control" placeholder="Cà Mau"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvState" runat="server" ControlToValidate="txtState" ErrorMessage="Vui lòng nhập tỉnh/thành" ForeColor="Red" Display="Dynamic" ValidationGroup="MainForm" />
                        </div>
                        <div class="col-md-6 form-group">
                            <label>Phường/Xã</label>
                            <asp:TextBox ID="txtCity" runat="server" CssClass="form-control" placeholder="Đầm Dơi"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvCity" runat="server" ControlToValidate="txtCity" ErrorMessage="Vui lòng nhập thành phố" ForeColor="Red" Display="Dynamic" ValidationGroup="MainForm" />
                        </div>
                        <div class="col-md-6 form-group">
                            <label>Mã Bưu Điện</label>
                            <asp:TextBox ID="txtZipCode" runat="server" CssClass="form-control" placeholder="100000"></asp:TextBox>
                        </div>
                        <div class="col-md-12 form-group">
                            <label>Địa Chỉ</label>
                            <asp:TextBox ID="txtAddress1" runat="server" CssClass="form-control"
                                TextMode="MultiLine" placeholder="Địa chỉ"></asp:TextBox>
                            <asp:RequiredFieldValidator
                                ID="rfvAddress1"
                                runat="server"
                                ControlToValidate="txtAddress1"
                                ErrorMessage="Vui lòng nhập địa chỉ"
                                ForeColor="Red"
                                Display="Dynamic"
                                ValidationGroup="MainForm" />
                        </div>


                    </div>
                </div>
            </div>
            <div class="col-lg-4">
                <div class="card border-secondary mb-5">
                    <div class="card-header bg-secondary border-0">
                        <h4 class="font-weight-semi-bold m-0">TỔNG ĐƠN HÀNG</h4>
                    </div>
                    <asp:Repeater ID="rptCartSummary" runat="server">
                        <ItemTemplate>
                            <div class="card-body">
                                <div class="d-flex justify-content-between mb-3 pt-1">
                                    <h6 class="font-weight-medium">Tạm tính</h6>
                                    <h6 class="font-weight-medium"><%# Eval("TongTien", "{0:N0}") %>đ</h6>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
    <div class="card-body">
        <div class="d-flex justify-content-between">
            <h6 class="font-weight-medium">Phí vận chuyển</h6>
            <h6 class="font-weight-medium">
                <asp:Label ID="lblPhiVanChuyen" runat="server" />
            </h6>
        </div>
    </div>
    <div class="card-footer border-secondary bg-transparent">
        <div class="d-flex justify-content-between mt-2">
            <h5 class="font-weight-bold">Tổng cộng</h5>
            <h5 class="font-weight-bold text-danger">
                <asp:Label ID="lblTongTien" runat="server"></asp:Label>
            </h5>
        </div>
    </div>
</div>
                 <div class="card border-secondary mb-5">
    <div class="card-header bg-secondary border-0">
      <h4 class="m-0 text-white">PHƯƠNG THỨC THANH TOÁN</h4>
    </div>
    <div class="card-body">
      <div class="custom-control custom-radio mb-2">
        <input type="radio" id="credit-card-option" name="payment" value="credit-card-option"
               class="custom-control-input">
        <label class="custom-control-label" for="credit-card-option">
          Thẻ tín dụng / Ghi nợ
        </label>
      </div>
      <div class="custom-control custom-radio mb-2">
        <input type="radio" id="vnpay-option" name="payment" value="vnpay-option"
               class="custom-control-input">
        <label class="custom-control-label" for="vnpay-option">
          Thanh toán VNPay
        </label>
      </div>
      <div class="custom-control custom-radio">
        <input type="radio" id="cod-option" name="payment" value="cod-option"
               class="custom-control-input">
        <label class="custom-control-label" for="cod-option">
          Thanh toán khi nhận hàng (COD)
        </label>
      </div>
    </div>
    <div class="card-footer bg-transparent border-secondary">
      <asp:Button ID="btnPlaceOrder" runat="server" CssClass="btn btn-primary btn-block"
                  Text="ĐẶT HÀNG"
                  OnClientClick="return openPaymentModal();"
                  OnClick="btnPlaceOrder_Click" />
    </div>
  </div>
            </div>
        </div>
    </div>
        </div>
    <!-- Modal Thanh toán bằng thẻ tín dụng -->
    <div class="modal fade" id="creditCardModal" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Thanh toán bằng Thẻ tín dụng</h5>
                    <button type="button" class="close" data-dismiss="modal">×</button>
                </div>
                <div class="modal-body">
                    <label>Họ và tên</label>
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Nhập tên chủ thẻ"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName" ErrorMessage="Vui lòng nhập tên chủ thẻ" ForeColor="Red" Display="Dynamic" ValidationGroup="CardPayment" />

                    <label>Số thẻ</label>
                    <asp:TextBox ID="txtCardNo" runat="server" CssClass="form-control" placeholder="Nhập số thẻ 16 số"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvCardNo" runat="server" ControlToValidate="txtCardNo" ErrorMessage="Vui lòng nhập số thẻ" ForeColor="Red" Display="Dynamic" ValidationGroup="CardPayment" />
                    <asp:RegularExpressionValidator ID="revCardNo" runat="server" ControlToValidate="txtCardNo" ErrorMessage="Số thẻ phải là 16 chữ số" ForeColor="Red" Display="Dynamic" ValidationExpression="^\d{16}$" ValidationGroup="CardPayment" />

                    <label>Ngày hết hạn</label>
                    <div class="row">
                        <div class="col">
                            <asp:TextBox ID="txtExpMonth" runat="server" CssClass="form-control" placeholder="MM"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvExpMonth" runat="server" ControlToValidate="txtExpMonth" ErrorMessage="Vui lòng nhập tháng" ForeColor="Red" Display="Dynamic" ValidationGroup="CardPayment" />
                            <asp:RegularExpressionValidator ID="revExpMonth" runat="server" ControlToValidate="txtExpMonth" ErrorMessage="Tháng phải từ 01-12" ForeColor="Red" Display="Dynamic" ValidationExpression="^(0[1-9]|1[0-2])$" ValidationGroup="CardPayment" />
                        </div>
                        <div class="col">
                            <asp:TextBox ID="txtExpYear" runat="server" CssClass="form-control" placeholder="YYYY"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvExpYear" runat="server" ControlToValidate="txtExpYear" ErrorMessage="Vui lòng nhập năm" ForeColor="Red" Display="Dynamic" ValidationGroup="CardPayment" />
                            <asp:RegularExpressionValidator ID="revExpYear" runat="server" ControlToValidate="txtExpYear" ErrorMessage="Năm phải là 4 chữ số" ForeColor="Red" Display="Dynamic" ValidationExpression="^\d{4}$" ValidationGroup="CardPayment" />
                        </div>
                    </div>

                    <label>CVV</label>
                    <asp:TextBox ID="txtCvv" runat="server" CssClass="form-control" placeholder="Nhập mã CVV"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvCvv" runat="server" ControlToValidate="txtCvv" ErrorMessage="Vui lòng nhập CVV" ForeColor="Red" Display="Dynamic" ValidationGroup="CardPayment" />
                    <asp:RegularExpressionValidator ID="revCvv" runat="server" ControlToValidate="txtCvv" ErrorMessage="CVV phải là 3 chữ số" ForeColor="Red" Display="Dynamic" ValidationExpression="^\d{3}$" ValidationGroup="CardPayment" />
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Hủy</button>
                    <asp:LinkButton ID="lbCard" runat="server" CssClass="btn btn-primary" OnClick="lbCard_Click" CausesValidation="true" ValidationGroup="CardPayment">Xác nhận thanh toán</asp:LinkButton>
                </div>
            </div>
        </div>
    </div>

    <!-- Modal Thanh toán VNPay -->
    <div class="modal fade" id="vnpayModal" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Thanh toán VNPay</h5>
                    <button type="button" class="close" data-dismiss="modal">×</button>
                </div>
                <div class="modal-body text-center">
                    <p>Bạn sẽ được chuyển đến VNPay để hoàn tất thanh toán.</p>
                    <asp:LinkButton ID="lbVnPaySubmit" runat="server" CssClass="btn btn-success" OnClick="lbVnPaySubmit_Click" CausesValidation="true" ValidationGroup="VNPayPayment">
                        <i class="fa fa-credit-card mr-2"></i> Thanh toán qua VNPay
                    </asp:LinkButton>
                </div>
            </div>
        </div>
    </div>


</asp:Content>

