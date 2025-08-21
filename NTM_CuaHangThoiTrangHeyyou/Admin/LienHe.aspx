<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="LienHe.aspx.cs" Inherits="NTM_CuaHangThoiTrangHeyyou.Admin.LienHe" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>
        .detail-row {
            margin-bottom: 10px;
        }

       
    </style>
    <script>
        window.onload = function () {
            setTimeout(function () {
                var lbl = document.getElementById('<%= lblMsg.ClientID %>');
                if (lbl) lbl.style.display = 'none';
            }, 5000);
        };
    </script>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="mb-4">
        <asp:Label ID="lblMsg" runat="server"></asp:Label>
    </div>
    <div class="col-12 mobile-inputs">
        <div class="card">
            <div class="card-body">
                <h4 class="card-title">Phản hồi khách hàng</h4>
                <hr />
                <div class="table-responsive">
                    <asp:Repeater ID="rptMessages" runat="server" OnItemCommand="rptMessages_ItemCommand">
                        <HeaderTemplate>
                            <table class="table data-table-export table-hover nowrap">
                                <thead>
                                    <tr>
                                        <th class="table-plus">Họ tên</th>
                                        <th>Email</th>
                                        <th>Tiêu đề</th>
                                        <th>Ngày tạo</th>
                                        <th>Hành động</th>
                                    </tr>
                                </thead>
                                <tbody>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr>

                                <td><%# Eval("HoTen") %></td>
                                <td><%# Eval("Email") %></td>
                                <td><%# Eval("TieuDe") %></td>
                                <td><%# Eval("NgayTao", "{0:dd/MM/yyyy HH:mm}") %></td>
                                <td>
                                    <asp:LinkButton ID="btnView" runat="server"
                                        CommandName="view" CommandArgument='<%# Eval("MaLienHe") %>'
                                        CssClass="btn btn-sm btn-primary">Xem</asp:LinkButton>
                                    <asp:LinkButton ID="btnDelete" runat="server"
                                        CommandName="delete" CommandArgument='<%# Eval("MaLienHe") %>'
                                        CssClass="btn btn-sm btn-danger"
                                        OnClientClick="return confirm('Xác nhận xóa?');">Xóa</asp:LinkButton>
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


    <!-- Modal hiển thị chi tiết -->
    <div class="modal fade" id="popupDetail" tabindex="-1" role="dialog" aria-labelledby="popupDetailLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h3 class="modal-title">Nội dung phản hồi</h3>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Đóng">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div>
                        <strong>Họ tên:</strong>
                        <asp:Label ID="lblHoTen" runat="server" />
                    </div>
                    <div>
                        <strong>Email:</strong>
                        <asp:Label ID="lblEmail" runat="server" />
                    </div>
                    <div>
                        <strong>Tiêu đề:</strong>
                        <asp:Label ID="lblTieuDe" runat="server" />
                    </div>
                    <div>
                        <strong>Nội dung:</strong>
                        <asp:Literal ID="lblNoiDung" runat="server" />
                    </div>
                    <div>
                        <strong>Ngày tạo:</strong>
                        <asp:Label ID="lblNgayTao" runat="server" />
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Đóng</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
