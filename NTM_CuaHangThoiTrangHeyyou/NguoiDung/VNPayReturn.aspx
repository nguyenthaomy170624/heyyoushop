<%@ Page Title="" Language="C#" MasterPageFile="~/NguoiDung/NguoiDung.Master" AutoEventWireup="true" CodeBehind="VNPayReturn.aspx.cs" Inherits="NTM_CuaHangThoiTrangHeyyou.NguoiDung.VNPayReturn" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Kết Quả Thanh Toán VNPay</title>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <script>
        function showSuccessAlert(msg, url) {
            Swal.fire({ title: 'Thành công', text: msg, icon: 'success' })
                .then(r => location.href = url);
        }
        function showErrorAlert(msg) {
            Swal.fire({ title: 'Lỗi', text: msg, icon: 'error' })
                .then(r => location.href = 'ThanhToan.aspx');
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Button ID="btnBack" runat="server" Text="Thử lại thanh toán" OnClick="btnBack_Click" CssClass="btn btn-primary" />
<asp:Label ID="displayMsg" runat="server" ForeColor="Red"></asp:Label>
<br />
<asp:Label ID="displayTmnCode" runat="server"></asp:Label><br />
<asp:Label ID="displayTxnRef" runat="server"></asp:Label><br />
<asp:Label ID="displayVnpayTranNo" runat="server"></asp:Label><br />
<asp:Label ID="displayAmount" runat="server"></asp:Label><br />
<asp:Label ID="displayBankCode" runat="server"></asp:Label>
        </div>
    </form>
</body>
</html>