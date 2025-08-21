
<%@ Page Title="" Language="C#" MasterPageFile="~/NguoiDung/NguoiDung.Master"
    AutoEventWireup="true" CodeBehind="ChiTiet.aspx.cs"
    Inherits="NTM_CuaHangThoiTrangHeyyou.NguoiDung.ChiTiet" %>
<%@ Import Namespace="NTM_CuaHangThoiTrangHeyyou" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
<script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

    <style>
        a.text-dark:hover, a.text-dark:focus
 {
    color: #212529 !important;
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
    .h-100 {
      height: 90% !important;
    }
    .w-100 {
      width: 80% !important;
      margin: 0 auto;
      display: block;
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
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="breadcrumb-custom d-flex justify-content-center align-items-center">
        <h5 class="m-0"><a href="TrangChu.aspx">TRANG CHỦ</a></h5>
        <span class="separator">/</span>
        <h5 class="m-0"><a href="CuaHang.aspx">CỬA HÀNG</a></h5>
        <span class="separator">/</span>
        <h5 class="m-0 text-muted">CHI TIẾT</h5>
    </div>
    <br />

    <!-- Shop Detail Start -->
    <div class="container-fluid">

        <div class="row px-xl-5">
            <div class="col-lg-5 pb-5">
                <div id="product-carousel" class="carousel slide" style=" height: 90%; width: 80%"
 data-ride="carousel">
                    <div class="carousel-inner border">
                        <asp:Repeater ID="rImages" runat="server">
                            <ItemTemplate>
                                <div class="carousel-item<%# Container.ItemIndex==0 ? " active" : "" %>">
                                    <img class="w-100 h-100"
                                         src='<%# Eval("DuongDanHinhAnh") %>'
                                         alt="Hình ảnh sản phẩm" />
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                    <a class="carousel-control-prev" href="#product-carousel" data-slide="prev">
                        <i class="fa fa-2x fa-angle-left text-dark"></i>
                    </a>
                    <a class="carousel-control-next" href="#product-carousel" data-slide="next">
                        <i class="fa fa-2x fa-angle-right text-dark"></i>
                    </a>
                </div>
            </div>

            <!-- Thông tin sản phẩm -->
            <div class="col-lg-7 h-auto mb-30">
                <div class="h-100 bg-light p-30">
                    <!-- Tên -->
                    <h3><asp:Label ID="lblTenSP" runat="server" /></h3>
                    <!-- Tình trạng -->
                    <div class="mb-2">
                        <strong>Tình trạng:</strong>
                        <asp:Literal ID="ltTinhTrang" runat="server" />
                    </div>
                    <!-- Đánh giá cố định -->
                    <div class="d-flex mb-3">
                        <div class="text-primary mr-2">
                            <small class="fas fa-star"></small>
                            <small class="fas fa-star"></small>
                            <small class="fas fa-star"></small>
                            <small class="fas fa-star-half-alt"></small>
                            <small class="far fa-star"></small>
                        </div>
                        <small class="pt-1">(99 đánh giá)</small>
                    </div>
                    <!-- Giá bán -->
                    <h3 class="font-weight-semi-bold mb-4">
                        <asp:Label ID="lblGiaBan" runat="server" />
                    </h3>
                    <!-- Mô tả ngắn -->
                    <p class="mb-4">
                        <asp:Literal ID="ltMoTa" runat="server" Mode="PassThrough"  />
                    </p>
                    <!-- Màu sắc -->
<div class="d-flex mb-3">
  <strong class="text-dark mr-3">Màu sắc:</strong>
  <asp:DropDownList ID="ddlColor" runat="server" CssClass="form-control" Width="120px">
    <asp:ListItem Text="Chọn màu" Value="" />
    <asp:ListItem Text="Đen" Value="Đen" />
    <asp:ListItem Text="Trắng" Value="Trắng" />
  </asp:DropDownList>
</div>

<!-- Kích thước -->
<div class="d-flex mb-3">
  <strong class="text-dark mr-3">Kích thước:</strong>
  <asp:DropDownList ID="ddlSize" runat="server" CssClass="form-control" Width="120px">
    <asp:ListItem Text="Chọn size" Value="" />
    <asp:ListItem Text="S" Value="S" />
    <asp:ListItem Text="M" Value="M" />
    <asp:ListItem Text="L" Value="L" />
    <asp:ListItem Text="XL" Value="XL" />
  </asp:DropDownList>
</div>
<div class="d-flex mb-3">
  <a href="#" class="text-dark mr-3" data-toggle="modal" data-target="#sizeModal">
    <strong>Bảng quy đổi kích cỡ:</strong>
  </a>
</div>
                    <div class="modal fade" id="sizeModal" tabindex="-1" role="dialog" aria-labelledby="sizeModalLabel" aria-hidden="true">
  <div class="modal-dialog modal-dialog-centered" role="document">
    <div class="modal-content">
      <div class="modal-body p-0">
        <img src="/HinhAnh/a642b163-43a5-4fd8-a055-4bf2e87469f5.jpg" alt="Bảng quy đổi kích cỡ" class="img-fluid w-100" />
      </div>
    </div>
  </div>
</div>
<!-- Chọn số lượng và thêm vào giỏ -->
<div class="d-flex align-items-center mb-4 pt-2">
  <div class="input-group quantity mr-3" style="width: 130px;">
    <div class="input-group-prepend">
      <asp:Button 
        ID="btnMinus" runat="server" 
        CssClass="btn btn-primary btn-minus" Text="−" 
        OnClick="btnMinus_Click" />
    </div>
    <asp:TextBox 
      ID="txtQuantity" runat="server" 
      Text="1" 
      CssClass="form-control bg-secondary border-0 text-center" />
    <div class="input-group-append">
      <asp:Button 
        ID="btnPlus" runat="server" 
        CssClass="btn btn-primary btn-plus" Text="+" 
        OnClick="btnPlus_Click" />
    </div>
  </div>

  <asp:Button 
    ID="btnAddToCart" runat="server" 
    CssClass="btn btn-primary px-3" 
    Text="Thêm vào giỏ" 
    OnClick="btnAddToCart_Click" />
</div>
                    <!-- Chia sẻ -->
                    <div class="d-flex pt-2">
                        <strong class="text-dark mr-2">Chia sẻ:</strong>
                        <div class="d-inline-flex">
                            <a class="text-dark px-2" href="https://www.facebook.com/heyyoustudioo"><i class="fab fa-facebook-f"></i></a>
                            
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Tabs Mô tả / Thông tin / Đánh giá -->
        <br />
        <div class="row px-xl-5">
            <div class="col">
                <div class="nav nav-tabs justify-content-center border-secondary mb-4 bg-secondary">
                    <a class="nav-item nav-link active" data-toggle="tab" href="#tab-pane-1">Mô tả</a>
                    <a class="nav-item nav-link" data-toggle="tab" href="#tab-pane-2">Thông tin</a>
                    <a class="nav-item nav-link" data-toggle="tab" href="#tab-pane-3">Đánh giá (1)</a>
                </div>
                <div class="tab-content">
                    <!-- Mô tả -->
                    <div class="tab-pane fade show active" id="tab-pane-1">
                        <asp:Literal ID="ltThongTin" runat="server" Mode="PassThrough" />
                    </div>
                    <!-- Thông tin -->
                    <div class="tab-pane fade" id="tab-pane-2">
                        <ul class="list-group list-group-flush">
                            <li class="list-group-item"><strong>Giá gốc:</strong> <asp:Label ID="lblGiaGoc" runat="server" /></li>
                            <li class="list-group-item"><strong>Sale:</strong> <asp:Label ID="lblSale" runat="server" />%</li>
                            <li class="list-group-item"><strong>Danh mục:</strong> <asp:Label ID="lblDanhMuc" runat="server" /></li>
                            <li class="list-group-item"><strong>Ngày tạo:</strong> <asp:Label ID="lblNgayTao" runat="server" /></li>
                        </ul>
                    </div>
                    <!-- Đánh giá -->
                    <div class="tab-pane fade" id="tab-pane-3">
                    <div class="row">
    <div class="col-md-6">
        <h4 class="mb-4">1 Đánh giá về "Chó Corgi trưởng thành vàng mã CG860"</h4>
        <div class="media mb-4">
            <img src="/HinhAnh/anhmacdinh.jpg" alt="Image" class="img-fluid mr-3 mt-1" style="width: 45px;">
            <div class="media-body">
                <h6>Gumayusi<small> - <i>Ngày 13 Tháng 3 2025</i></small></h6>
                <div class="text-primary mb-2">
                    <i class="fas fa-star"></i>
                    <i class="fas fa-star"></i>
                    <i class="fas fa-star"></i>
                    <i class="fas fa-star"></i>
                    <i class="fas fa-star"></i>
                </div>
                <p>Gumayusi rất thích áo này, rất dễ thương<3</p>
            </div>
        </div>
    </div>
    <div class="col-md-6">
        <h4 class="mb-4">Đánh giá sản phẩm</h4>
        <small>Địa chỉ email của bạn sẽ không công khai. Hãy yên tâm đánh giá*</small>
        <div class="d-flex my-3">
            <p class="mb-0 mr-2">Xếp hạng sản phẩm * :</p>
            <div class="text-primary">
                <i class="far fa-star"></i>
                <i class="far fa-star"></i>
                <i class="far fa-star"></i>
                <i class="far fa-star"></i>
                <i class="far fa-star"></i>
            </div>
        </div>
        <form>
            <div class="form-group">
                <label for="message">Đánh giá *</label>
                <textarea id="message" cols="30" rows="5" class="form-control"></textarea>
            </div>
            <div class="form-group">
                <label for="name">Họ và tên*</label>
                <input type="text" class="form-control" id="name">
            </div>
            <div class="form-group">
                <label for="email">Email *</label>
                <input type="email" class="form-control" id="email">
            </div>
            <div class="form-group mb-0">
                <input type="submit" value="Gửi đánh giá" class="btn btn-primary px-3">
            </div>
        </form>
    </div>
</div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- Shop Detail End -->
</asp:Content>
