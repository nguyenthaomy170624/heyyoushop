<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="BaoCaoDoanhThu.aspx.cs" Inherits="NTM_CuaHangThoiTrangHeyyou.Admin.BaoCaoDoanhThu" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2 style="margin-bottom:16px;">Báo cáo thống kê doanh thu</h2>
    <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label><br />
    <asp:Label runat="server" Text="Từ ngày:" />
    <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" />
    <asp:Label runat="server" Text="Đến ngày:" style="margin-left:10px;" />
    <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" />
    <asp:Button ID="btnXuatBaoCao" runat="server" Text="Xuất báo cáo PDF" CssClass="btn btn-primary" OnClick="btnXuatBaoCao_Click" Style="margin-left: 15px;" />
</asp:Content>


