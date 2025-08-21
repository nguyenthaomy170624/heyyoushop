<%@ Page Title="" Language="C#" MasterPageFile="~/NguoiDung/NguoiDung.Master" AutoEventWireup="true" CodeBehind="ChinhSach.aspx.cs" Inherits="NTM_CuaHangThoiTrangHeyyou.NguoiDung.ChinhSach" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .policy-section {
            background-color: #fff;
            color: #000;
            padding: 2rem;
            border: 1px solid #ddd;
            border-radius: 6px;
            margin: auto;
            font-family: 'Segoe UI', sans-serif;
        }
        .policy-section h2 {
            font-size: 24px;
            font-weight: bold;
            margin-bottom: 2rem;
            border-bottom: 2px solid #000;
            padding-bottom: 0.5rem;
            text-align: center;
        }
        .policy-section h5 {
            font-size: 18px;
            margin-top: 2rem;
            margin-bottom: 0.5rem;
            font-weight: 600;
            border-bottom: 1px solid #ccc;
            padding-bottom: 5px;
        }
        .policy-section p, .policy-section li {
            font-size: 15px;
            line-height: 1.6;
            margin-bottom: 1rem;
        }
        .policy-section ul {
            padding-left: 1.5rem;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="">
        <div class="policy-section">
            <asp:PlaceHolder ID="plhNoiDung" runat="server" />
        </div>
    </div>
</asp:Content>