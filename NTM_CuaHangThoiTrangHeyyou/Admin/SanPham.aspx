<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="SanPham.aspx.cs" Inherits="NTM_CuaHangThoiTrangHeyyou.Admin.SanPham" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script>
        window.onload = function () {
            setTimeout(function () {
                var lbl = document.getElementById('<%= lblMsg.ClientID %>');
                if (lbl) lbl.style.display = 'none';
            }, 5000);
        };

        function ImagePreview(input, imgId) {
            const imgElement = document.getElementById(imgId);
            if (!imgElement) {
                console.error("Không tìm thấy thẻ ảnh với ID: " + imgId);
                return;
            }

            imgElement.src = "/HinhAnh/placeholder.jpg";

            if (input.files && input.files[0]) {
                const file = input.files[0];
                if (!file.type.startsWith('image/')) {
                    console.error("Tệp không phải ảnh: " + file.type);
                    alert("Vui lòng chọn tệp ảnh (jpg, jpeg, png, gif).");
                    input.value = '';
                    return;
                }

                const reader = new FileReader();
                reader.onload = function (e) {
                    console.log("FileReader tải thành công: " + e.target.result.substring(0, 50) + "...");
                    imgElement.src = e.target.result;
                };
                reader.onerror = function (e) {
                    console.error("Lỗi FileReader: ", e);
                    alert("Không thể tải ảnh xem trước.");
                };
                reader.readAsDataURL(file);
            } else {
                console.warn("Không có tệp được chọn hoặc trình duyệt không hỗ trợ input.files");
            }
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="mb-4">
        <asp:Label ID="lblMsg" runat="server"></asp:Label>
    </div>

    <div class="d-flex justify-content-end mb-3">
        <asp:Button ID="btnAddNew" runat="server"
            CssClass="btn btn-primary"
            Text="Thêm mới"
            OnClick="btnAddNew_Click" />
    </div>

    <!-- Panel: Form thêm / sửa sản phẩm -->
    <asp:Panel ID="pnlProductForm" runat="server"
        CssClass="justify-content-center col-10 mobile-inputs"
        Visible="false">
        <div class="card">
            <div class="card-body">
                <h4 class="card-title">Sản Phẩm</h4>
                <hr />
                <asp:HiddenField ID="hfProductId" runat="server" Value="0" />
                <!-- Tên sản phẩm -->
                <div class="form-group">
                    <label>Tên Sản Phẩm</label>
                    <asp:TextBox ID="txtProductName" runat="server"
                        CssClass="form-control"
                        placeholder="Nhập tên sản phẩm" />
                    <asp:RequiredFieldValidator ID="rfvProductName"
                        runat="server"
                        ControlToValidate="txtProductName"
                        ErrorMessage="Vui lòng nhập tên sản phẩm!"
                        CssClass="text-danger" Display="Dynamic" />
                </div>
                <!-- Mô tả-->
                <div class="form-group">
                    <label>Mô tả</label>
                    <asp:TextBox ID="txtShortDescription" runat="server"
                        TextMode="MultiLine" Rows="3"
                        CssClass="form-control"
                        placeholder="Nhập mô tả" />
                </div>
                <!-- Thông tin -->
                <div class="form-group">
                    <label>Thông tin</label>
                    <asp:TextBox ID="txtDetailDescription" runat="server"
                        TextMode="MultiLine" Rows="4"
                        CssClass="form-control"
                        placeholder="Nhập thông tin" />
                </div>
                <!-- Màu sắc -->
                <div class="form-group">
                    <label>Màu sắc</label>
                    <asp:TextBox ID="txtAdditionalDescription" runat="server"
                        TextMode="MultiLine" Rows="3"
                        CssClass="form-control"
                        placeholder="Nhập Màu sắc" />
                </div>
                <!-- Kích thước -->
                <div class="form-group">
                    <label>Kích Thước</label>
                    <asp:TextBox ID="txtSize" runat="server"
                        CssClass="form-control"
                        placeholder="Nhập kích thước (S, M, L, XL...)" />
                </div>
                <!-- Giá gốc -->
                <div class="form-group">
                    <label>Giá Gốc</label>
                    <asp:TextBox ID="txtOriginalPrice" runat="server" CssClass="form-control" TextMode="Number" />
                </div>

                <!-- Giảm giá (%) -->
                <div class="form-group">
                    <label>Sale (%)</label>
                    <asp:TextBox ID="txtSale" runat="server" CssClass="form-control" TextMode="Number" />
                </div>
                <!-- Giá bán (readonly) -->
                <div class="form-group">
                    <label>Giá Bán</label>
                    <asp:TextBox ID="txtFinalPrice" runat="server" CssClass="form-control" ReadOnly="true" />
                </div>
                <!-- Số lượng -->
                <div class="form-group">
                    <label>Số Lượng</label>
                    <asp:TextBox ID="txtQuantity" runat="server"
                        CssClass="form-control"
                        TextMode="Number"
                        placeholder="Nhập số lượng" />
                    <asp:RequiredFieldValidator ID="rfvQuantity"
                        runat="server"
                        ControlToValidate="txtQuantity"
                        ErrorMessage="Vui lòng nhập số lượng!"
                        CssClass="text-danger" Display="Dynamic" />
                    <asp:RangeValidator ID="rvQuantity" runat="server"
                        ControlToValidate="txtQuantity"
                        MinimumValue="0" MaximumValue="1000000"
                        Type="Integer"
                        ErrorMessage="Số lượng phải ≥ 0!"
                        CssClass="text-danger" Display="Dynamic" />
                </div>

                <!-- Danh mục -->
                <div class="form-group">
                    <label>Danh Mục</label>
                    <asp:DropDownList ID="ddlCategory" runat="server"
                        CssClass="form-control" />
                    <asp:RequiredFieldValidator ID="rfvCategory"
                        runat="server"
                        ControlToValidate="ddlCategory"
                        InitialValue="0"
                        ErrorMessage="Vui lòng chọn danh mục!"
                        CssClass="text-danger" Display="Dynamic" />
                </div>
                <!-- Ảnh sản phẩm -->
                <div class="form-row">
                    <div class="form-group col-md-3">
                        <label>Ảnh Đại Diện</label>
                        <label for="fuImage1" class="btn btn-outline-primary btn-block">Chọn ảnh</label>
                        <asp:FileUpload ID="fuImage1" runat="server" CssClass="form-control d-none" ClientIDMode="Static" onchange="ImagePreview(this, 'imgPreview1');" />
                        <asp:Image ID="imgPreview1" runat="server" ClientIDMode="Static" CssClass="img-thumbnail mt-2" Width="100" Height="100" ImageUrl="/HinhAnh/placeholder.jpg" />
                    </div>
                    <div class="form-group col-md-3">
                        <label>Ảnh Phụ 1</label>
                        <label for="fuImage2" class="btn btn-outline-primary btn-block">Chọn ảnh</label>
                        <asp:FileUpload ID="fuImage2" runat="server" CssClass="form-control d-none" ClientIDMode="Static" onchange="ImagePreview(this, 'imgPreview2');" />
                        <asp:Image ID="imgPreview2" runat="server" ClientIDMode="Static" CssClass="img-thumbnail mt-2" Width="100" Height="100" ImageUrl="/HinhAnh/placeholder.jpg" />
                    </div>
                    <div class="form-group col-md-3">
                        <label>Ảnh Phụ 2</label>
                        <label for="fuImage3" class="btn btn-outline-primary btn-block">Chọn ảnh</label>
                        <asp:FileUpload ID="fuImage3" runat="server" CssClass="form-control d-none" ClientIDMode="Static" onchange="ImagePreview(this, 'imgPreview3');" />
                        <asp:Image ID="imgPreview3" runat="server" ClientIDMode="Static" CssClass="img-thumbnail mt-2" Width="100" Height="100" ImageUrl="/HinhAnh/placeholder.jpg" />
                    </div>
                    <div class="form-group col-md-3">
                        <label>Ảnh Phụ 3</label>
                        <label for="fuImage4" class="btn btn-outline-primary btn-block">Chọn ảnh</label>
                        <asp:FileUpload ID="fuImage4" runat="server" CssClass="form-control d-none" ClientIDMode="Static" onchange="ImagePreview(this, 'imgPreview4');" />
                        <asp:Image ID="imgPreview4" runat="server" ClientIDMode="Static" CssClass="img-thumbnail mt-2" Width="100" Height="100" ImageUrl="/HinhAnh/placeholder.jpg" />
                    </div>
                </div>
                <!-- Trạng thái -->
                <div class="form-group">
                    <asp:CheckBox ID="cbIsActive" runat="server"
                        Text=" Kích hoạt sản phẩm" />
                </div>
                <!-- Nút Lưu / Làm mới / Quay lại -->
                <div class="form-actions pb-4">
                    <asp:Button ID="btnAddOrUpdate" runat="server"
                        CssClass="btn btn-success"
                        Text="Thêm"
                        OnClick="btnAddOrUpdate_Click" />

                    <asp:Button ID="btnClear" runat="server"
                        CssClass="btn btn-secondary ml-2"
                        Text="Làm mới"
                        OnClick="btnClear_Click" />

                    <asp:Button ID="btnBackToList" runat="server"
                        CssClass="btn btn-light ml-2"
                        Text="Quay lại"
                        CausesValidation="false"
                        OnClick="btnBackToList_Click" />
                </div>
            </div>
        </div>
    </asp:Panel>

    <!-- Panel: Danh sách sản phẩm với search & export -->
    <asp:Panel ID="pnlProductList" runat="server"
        CssClass="col-12 mobile-inputs">
        <div class="card">
            <div class="card-body">
                <h4 class="card-title">Danh Sách Sản Phẩm</h4>
                <hr />
                <div class="table-responsive">
                    <asp:Repeater ID="rProduct" runat="server"
                        OnItemCommand="rProduct_ItemCommand">
                        <HeaderTemplate>
                            <table id="productTable"
                                class="table data-table-export table-hover nowrap">
                                <thead>
                                    <tr>
                                        <th>STT</th>
                                        <th>Tên</th>
                                        <th>Hình Ảnh</th>
                                        <th>Giá Bán</th>
                                        <th>Số Lượng</th>
                                        <th>Tình Trạng</th>
                                        <th>Kích Thước</th>
                                        <th>Danh Mục</th>
                                        <th>Trạng Thái</th>
                                        <th>Ngày Tạo</th>
                                        <th class="datatable-nosort">Hành Động</th>
                                    </tr>
                                </thead>
                                <tbody>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td><%# Container.ItemIndex + 1 %></td>
                                <td><%# Eval("TenSanPham") %></td>
                                <td>
                                    <img width="60"
                                        src='<%# NTM_CuaHangThoiTrangHeyyou.KetNoi.getImageUrl(Eval("HinhAnhSanPham")) %>' />
                                </td>
                                <td><%# Eval("GiaBan", "{0:N0}") %> đ</td>
                                <td><%# Eval("SoLuong") %></td>
                                <td>
                                    <asp:Label runat="server" Text='<%# Eval("TinhTrang") %>'
                                        CssClass='<%# Eval("TinhTrang").ToString() == "Còn hàng" ?  "badge badge-success": "badge badge-danger" %>'>
                                    </asp:Label>
                                </td>
                                <td><%# Eval("KichThuoc") %></td>
                                <td><%# Eval("TenDanhMuc") %></td>
                                <td>
                                    <asp:Label ID="lblTrangThai" runat="server"
                                        Text='<%# (bool)Eval("TrangThai") ? "Kích hoạt" : "Ẩn" %>'
                                        CssClass='<%# (bool)Eval("TrangThai") ? "badge badge-success" : "badge badge-secondary" %>'>
                                    </asp:Label>
                                </td>
                                <td><%# Eval("NgayTao", "{0:dd/MM/yyyy}") %></td>
                                <td>
                                    <asp:LinkButton ID="lbEdit" runat="server"
                                        CommandName="edit"
                                        CommandArgument='<%# Eval("MaSanPham") %>'
                                        CssClass="btn btn-sm btn-primary">
                                            <i class="fas fa-edit"></i>
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="lbDelete" runat="server"
                                        CommandName="delete"
                                        CommandArgument='<%# Eval("MaSanPham") %>'
                                        CssClass="btn btn-sm btn-danger"
                                        OnClientClick="return confirm('Bạn có chắc muốn xóa sản phẩm này?');">
                                            <i class="fas fa-trash"></i>
                                    </asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </tbody>
                            </table>
                        </FooterTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
