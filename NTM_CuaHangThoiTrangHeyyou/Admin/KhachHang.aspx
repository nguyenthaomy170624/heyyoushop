<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master"
    AutoEventWireup="true" CodeBehind="KhachHang.aspx.cs"
    Inherits="NTM_CuaHangThoiTrangHeyyou.Admin.KhachHang" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script>
        window.onload = function () {
            setTimeout(function () {
                var msg = document.getElementById('<%= lblMsg.ClientID %>');
                if (msg) msg.style.display = "none";
            }, 5000);
        };
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="mb-4">
        <asp:Label ID="lblMsg" runat="server"></asp:Label>
    </div>

    <div class="col-12 mobile-inputs">
        <div class="card">
            <div class="card-body">
                <h4 class="card-title">Danh sách người dùng</h4>
                <hr />
                <div class="table-responsive">
                    <asp:Repeater ID="rUsers" runat="server" OnItemCommand="rUsers_ItemCommand">
                        <HeaderTemplate>
                            <table class="table data-table-export table-hover nowrap">
                                <thead>
                                    <tr>
                                        <th class="table-plus">STT</th>
                                        <th>Họ và tên</th>
                                        <th>Tên đăng nhập</th>
                                        <th>Email</th>
                                        <th>Ngày tạo</th>
                                        <th class="datatable-nosort">Hành động</th>
                                    </tr>
                                </thead>
                                <tbody>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td class="table-plus"><%# Eval("STT") %></td>
                                <td>
                                    <%# Eval("HoTen") %>
                                </td>
                                <td>
                                    <%# Eval("TenDangNhap") %>
                                </td>
                                <td>
                                    <%# Eval("Email") %>
                                </td>
                                <td><%# Eval("NgayTao") %></td>
                                <td>

                                    <asp:LinkButton ID="lbDelete" Text="Delete" runat="server" CssClass="badge badge-danger"
                                        CommandArgument='<%# Eval("MaNguoiDung") %>' CommandName="delete" CausesValidation="false"
                                        OnClientClick="return confirm('Bạn có muốn xóa người dùng này không?');">
                                <i class="far fa-trash-alt"></i>
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="lbEdit" runat="server"
                                        CssClass="badge badge-primary"
                                        CommandName="edit"
                                        CommandArgument='<%# Eval("MaNguoiDung") %>'>
                                        <i class="fas fa-user-lock"></i> Phân quyền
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
    </div>

    <asp:HiddenField ID="hfEditingUserId" runat="server" />

    <div class="modal fade" id="roleModal" tabindex="-1" role="dialog" aria-labelledby="roleModalLabel" aria-hidden="true">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="roleModalLabel">Phân quyền người dùng</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Đóng">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <asp:DropDownList ID="ddlRoles" runat="server" CssClass="form-control">
                        <asp:ListItem Text="-- Chọn vai trò --" Value="0" />
                        <asp:ListItem Text="Admin" Value="1" />
                        <asp:ListItem Text="Người dùng" Value="2" />
                    </asp:DropDownList>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnSaveRole" runat="server" CssClass="btn btn-success"
                        Text="Cập nhật" OnClick="btnSaveRole_Click" />
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Quay lại</button>
                </div>
            </div>
        </div>
    </div>


</asp:Content>
