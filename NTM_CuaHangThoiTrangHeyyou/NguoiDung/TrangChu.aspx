<%@ Page Title="" Language="C#" MasterPageFile="~/NguoiDung/NguoiDung.Master" AutoEventWireup="true" CodeBehind="TrangChu.aspx.cs" Inherits="NTM_CuaHangThoiTrangHeyyou.NguoiDung.TrangChu" %>
<%@ Import Namespace="NTM_CuaHangThoiTrangHeyyou" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <!-- Featured Start -->
  <div class="container-fluid pt-5">
    <div class="row px-xl-5 pb-3 justify-content-center">
        <div class="col-lg-3 col-md-6 col-sm-12 pb-1 d-flex justify-content-center">
            <div class="d-flex align-items-center border mb-4 text-center" style="padding: 30px;">
                <h1 class="fa fa-check text-primary m-0 mr-3"></h1>
                <h5 class="font-weight-semi-bold m-0" style="font-family: 'Times New Roman', Times, serif">Sản phẩm chất lượng</h5>
            </div>
        </div>
        <div class="col-lg-3 col-md-6 col-sm-12 pb-1 d-flex justify-content-center">
            <div class="d-flex align-items-center border mb-4 text-center" style="padding: 30px;">
                <h1 class="fa fa-shipping-fast text-primary m-0 mr-2"></h1>
                <h5 class="font-weight-semi-bold m-0" style="font-family: 'Times New Roman', Times, serif">Miễn phí giao hàng</h5>
            </div>
        </div>
        <div class="col-lg-3 col-md-6 col-sm-12 pb-1 d-flex justify-content-center">
            <div class="d-flex align-items-center border mb-4 text-center" style="padding: 30px;">
                <h1 class="fas fa-exchange-alt text-primary m-0 mr-3"></h1>
                <h5 class="font-weight-semi-bold m-0" style="font-family: 'Times New Roman', Times, serif">14 ngày hoàn trả</h5>
            </div>
        </div>
        <div class="col-lg-3 col-md-6 col-sm-12 pb-1 d-flex justify-content-center">
            <div class="d-flex align-items-center border mb-4 text-center" style="padding: 30px;">
                <h1 class="fa fa-phone-volume text-primary m-0 mr-3"></h1>
                <h5 class="font-weight-semi-bold m-0" style="font-family: 'Times New Roman', Times, serif">Hỗ trợ 24/7</h5>
            </div>
        </div>
    </div>
</div>

    <!-- Featured End -->


<!-- Categories Start -->
<div class="container-fluid pt-1">
    <div class="row px-xl-4 pb-4">
        <asp:Repeater ID="rptDanhMuc" runat="server">
            <ItemTemplate>
                <div class="col-lg-3 col-md-4 pb-1" >
                    <div class="cat-item d-flex flex-column border mb-4 shadow-sm" style="padding: 30px; border-radius: 12px;">
                        <p class="text-left"><%# Eval("SoLuongSanPham") %> Sản phẩm</p>
                        <a href='<%# "/NguoiDung/CuaHang.aspx?id=" + Eval("MaDanhMuc") %>' class="cat-img position-relative overflow-hidden mb-3">
                            <img class="img-fluid" 
                                 src='<%# Eval("HinhAnhDanhMuc") %>' 
                                 alt='<%# Eval("TenDanhMuc") %>' 
                                 width="300" height="300" 
                                 style="object-fit: cover; border-radius: 10px;" />
                        </a>
                        <h5 class="font-weight-semi-bold m-0 text-center"><%# Eval("TenDanhMuc") %></h5>
                    </div>
                </div>
             </ItemTemplate>
        </asp:Repeater>
    </div>
</div>
<!-- Categories End -->


    <!-- Products Start -->
   <div class="container-fluid pt-1">
    <div class="text-center mb-4">
        <h2 class="section-title px-5">
            <span class="px-2" style="font-family: 'Times New Roman', Times, serif">Sản phẩm gần đây</span>
        </h2>
    </div>
    <div class="row grid">
        <asp:Repeater ID="rRecentProducts" runat="server">
            <ItemTemplate>
                <div class="col-lg-3 col-md-4 col-sm-6 pb-0">
                    <div class="card product-item border-0 mb-4">
                        <div class="card-header product-img position-relative overflow-hidden bg-transparent border p-0">
                            <img class="img-fluid w-100" src="<%# KetNoi.getImageUrl(Eval("HinhAnhSanPham")) %>" alt="<%# Eval("TenSanPham") %>" />
                        </div>
                        <div class="card-body border-left border-right text-center p-0 pt-0 pb-3">
                            <h6 class="text-truncate mb-2"><%# Eval("TenSanPham") %></h6>
                            <div class="price d-flex justify-content-center">
                                <h6><%# Eval("GiaBan", "{0:N0}  VND") %></h6>
                                <h6 class="text-muted ml-2">
                                    <del><%# Eval("GiaGoc", "{0:N0}  VND") %></del>
                                </h6>
                            </div>
                        </div>
                        <div class="card-footer d-flex justify-content-between bg-light border">
                            <a href="ChiTiet.aspx?MaSanPham=<%# Eval("MaSanPham") %>" class="btn btn-sm text-white p-0">
                                <i class="fas fa-eye text-primary mr-1"></i>Xem chi tiết
                            </a>
                            <asp:LinkButton ID="lbAddToCartRecent" runat="server" CommandName="addToCart" CommandArgument='<%# Eval("MaSanPham") %>' CssClass="btn btn-sm text-white p-0 d-flex justify-content-center align-items-center">
                                <i class="fas fa-shopping-cart text-primary mr-1"></i>Thêm vào giỏ
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</div>
    <!-- Products End -->
   
</asp:Content>

