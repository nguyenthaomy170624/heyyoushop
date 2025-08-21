<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ChiTietDonHang.ascx.cs" Inherits="NTM_CuaHangThoiTrangHeyyou.Admin.ChiTietDonHang" %>

<link href="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/css/bootstrap.min.css" rel="stylesheet" />
<style>
    body {
        background-color: #fff;
        color: #212529;
        font-family: "Segoe UI", Tahoma, Geneva, Verdana, sans-serif;
    }

    .order-header {
        display: flex;
        justify-content: space-between;
        align-items: center;
        margin-bottom: 1rem;
        border-bottom: 1px solid #dee2e6;
        padding-bottom: 0.75rem;
    }

    .order-status .badge {
        background-color: #343a40;
        color: #fff;
        font-size: 0.85rem;
        padding: 0.5em 0.75em;
    }

    .order-table img {
        width: 60px;
        height: 60px;
        object-fit: cover;
        border-radius: 4px;
    }

    .order-summary .list-group-item {
        border: none;
        padding: 0.4rem 0;
    }

        .order-summary .list-group-item strong {
            width: 200px;
            display: inline-block;
        }

    .order-sidebar .card {
        border: 1px solid #dee2e6;
        box-shadow: 0 2px 6px rgba(0, 0, 0, 0.03);
        margin-bottom: 1rem;
    }

    .order-sidebar .card-title {
        font-size: 1rem;
        margin-bottom: .5rem;
    }

    .btn-outline-secondary, .btn-confirm {
        font-size: 0.875rem;
        padding: 0.4rem 0.75rem;
        border-radius: 5px;
    }

    .btn-outline-secondary {
        color: #212529;
        border-color: #212529;
    }

        .btn-outline-secondary:hover {
            background-color: #212529;
            color: #fff;
        }

    .btn-confirm {
        background-color: #212529;
        color: #fff;
        border: none;
    }

    textarea.form-control {
        resize: vertical;
        min-height: 80px;
    }

    .table th, .table td {
        vertical-align: middle;
    }

    .thead-light th {
        background-color: #f8f9fa;
        color: #495057;
    }

    hr {
        border-top: 1px solid #dee2e6;
    }

    .text-muted {
        color: #6c757d !important;
    }


</style>
<asp:HiddenField ID="hfMaDonHang" runat="server" />

<asp:Panel ID="phChiTietDonHang" runat="server">
  <div id="divChiTietDonHang" class="container-fluid py-4">
    <div class="order-header">
      <h2>
        Đơn hàng<br />
        <small class="text-muted">#<asp:Literal ID="litMaDonHang" runat="server" /></small>
      </h2>
      <div class="print-hide">
        <asp:LinkButton ID="btnPrint" runat="server"
            CssClass="btn btn-sm btn-outline-secondary mr-2"
            OnClick="btnPrint_Click"
            Text="In đơn hàng" />
        <asp:Button ID="btnBack" runat="server"
            CssClass="btn btn-sm btn-outline-secondary"
            Text="Quay lại"
            OnClick="btnBack_Click" />
      </div>
    </div>

    <div class="row">
      <div class="col-lg-8 mb-4">
        <div class="card mb-3 border-0 shadow-sm">
          <div class="card-body d-flex justify-content-between align-items-center">
            <h5 class="card-title mb-0">Chi tiết đơn hàng</h5>
            <span class="badge order-status">
              <asp:Literal ID="litTrangThai" runat="server" />
            </span>
          </div>
        </div>

        <div class="card mb-3 order-table border-0 shadow-sm">
          <div class="card-body">
            <asp:Repeater ID="rptChiTiet" runat="server">
              <HeaderTemplate>
                <table class="table table-bordered">
                  <thead class="thead-light">
                    <tr>
                      <th>Sản phẩm</th>
                      <th>Hình ảnh</th>
                      <th>Đơn giá</th>
                      <th>Số lượng</th>
                      <th>Thành tiền</th>
                    </tr>
                  </thead>
                  <tbody>
              </HeaderTemplate>
              <ItemTemplate>
                <tr>
                  <td>
                    <asp:Literal ID="litTenSP" runat="server" Text='<%# Eval("TenSanPham") %>' />
                  </td>
                  <td>
                    <img src='<%# Eval("HinhAnh") %>' width="60" />
                  </td>
                  <td>
                    <asp:Literal ID="litDonGia" runat="server"
                      Text='<%# String.Format("{0:N0} VND", Eval("DonGia")) %>' />
                  </td>
                  <td>
                    <asp:Literal ID="litSoLuong" runat="server"
                      Text='<%# Eval("SoLuong") %>' />
                  </td>
                  <td>
                    <asp:Literal ID="litThanhTien" runat="server"
                      Text='<%# 
                        (Eval("DonGia")!=null && Eval("SoLuong")!=null) 
                          ? String.Format("{0:N0} VND", Convert.ToDecimal(Eval("DonGia"))*Convert.ToInt32(Eval("SoLuong"))) 
                          : "0 VND" 
                      %>' />
                  </td>
                </tr>
              </ItemTemplate>
              <FooterTemplate>
                  </tbody>
                </table>
              </FooterTemplate>
            </asp:Repeater>

            <div class="form-group">
              <label>Ghi chú</label>
              <asp:TextBox ID="txtGhiChu" runat="server"
                CssClass="form-control"
                TextMode="MultiLine" Rows="3" />
            </div>
              
            <ul class="list-group order-summary mb-3">
                <li class="list-group-item d-flex justify-content-between">
  <strong>Phương thức thanh toán: </strong>
<asp:Literal ID="litHinhThucThanhToan" runat="server" />
</li>
              <li class="list-group-item d-flex justify-content-between">
                <strong>Tạm tính:</strong>
                <asp:Literal ID="litTamTinh" runat="server" />
              </li>
              <li class="list-group-item d-flex justify-content-between">
                <strong>Phí vận chuyển:</strong>
                <asp:Literal ID="litPhiVanChuyen" runat="server" />
              </li>
              <li class="list-group-item d-flex justify-content-between font-weight-bold border-top">
                <strong>Tổng cộng:</strong>
                <asp:Literal ID="litTongCong" runat="server" />
              </li>
            </ul>

            
          </div>
        </div>
      </div>

      <div class="col-lg-4 order-sidebar">
        <div class="card border-0 shadow-sm">
          <div class="card-body">
            <h5 class="card-title">Khách hàng</h5>
            <p class="mb-1 font-weight-bold">
              <asp:Literal ID="litTenKhachHang" runat="server" />
            </p>
            <small class="text-muted">1 đơn hàng</small>
            <hr />
            <p class="mb-1"><strong>Liên hệ:</strong></p>
            <p class="mb-1">SĐT: <asp:Literal ID="litSoDienThoai" runat="server" /></p>
            <p class="mb-1">Email: <asp:Literal ID="litEmail" runat="server" /></p>
            <hr />
            <h6 class="card-title">Địa chỉ giao hàng</h6>
            <p class="mb-1">Người nhận: <asp:Literal ID="litNguoiNhan" runat="server" /></p>
            <p class="mb-1">SĐT: <asp:Literal ID="litSDTNhan" runat="server" /></p>
            <p class="mb-1"><asp:Literal ID="litDiaChi" runat="server" /></p>
          </div>
        </div>
      </div>
    </div>
  </div>
</asp:Panel>


