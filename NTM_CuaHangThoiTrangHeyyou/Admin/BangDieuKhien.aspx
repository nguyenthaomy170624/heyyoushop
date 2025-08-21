<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="BangDieuKhien.aspx.cs" Inherits="NTM_CuaHangThoiTrangHeyyou.Admin.BangDieuKhien" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        body, .chart-card, .card-dashboard { font-family: 'Segoe UI', 'Roboto', Arial, sans-serif; }
        .chart-row { display: flex; flex-wrap: wrap; gap:24px; }
        .chart-col { flex: 1 1 340px; min-width: 340px; max-width: 100%; }
        .chart-card {
            border-radius: 9px;
            box-shadow: 0 2px 16px 0 rgba(60,72,100,.08);
            background: #fff;
            overflow: hidden;
            margin-bottom: 24px;
            border: 1px solid #ececec;
            transition: box-shadow .15s;
            display: flex; flex-direction: column;
        }
        .chart-card:hover { box-shadow: 0 7px 24px 0 rgba(44,72,160,.10); }
        .chart-card-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            padding: 11px 18px 8px 18px;
            font-weight: 500;
            font-size: 1.09rem;
            color: #fff;
        }
        .chart-red    { background: #cf444a; }
        .chart-green  { background: #53a253; }
        .chart-blue   { background: #5ea8c2; }
        .chart-purple { background: #8469c1; }
        .chart-card-tools {
            display: flex; gap: 6px; align-items: center;
        }
        .chart-card-tools span {
            font-size: 18px;
            cursor: pointer;
            opacity: 0.7;
            padding: 1px 6px;
            border-radius: 5px;
            transition: background .15s;
        }
        .chart-card-tools span:hover {
            background: rgba(255,255,255,.16);
            opacity: 1;
        }
        .chart-card-body {
            padding: 18px 16px 10px 16px;
            background: #fff;
            min-height: 200px;
        }
        .chart-card-body canvas {
            width: 100% !important;
            height: 220px !important;
        }
        .stats-row { display: flex; flex-wrap: wrap; gap:18px; margin-bottom: 25px;}
        .stats-col { flex: 1 1 180px; min-width:180px; max-width:99%; }
        .stats-card {
            background: linear-gradient(to right, #8971ea, #7574ea, #5f76e8);
            border-radius: 0 48px 48px 0;
            color: #fff !important;
            padding: 18px 14px;
            font-size: 1rem;
            min-height: 75px;
            box-shadow: 0 4px 12px rgba(95,118,232,.13);
            display: flex;
            flex-direction: column;
            justify-content: center;
        }
        .stats-card h3 { margin: 2px 0 0 0; font-size:1.35rem; font-weight:700; }
        .stats-card h4 { margin:0; font-size:.97rem; color: #edeefd; font-weight:400; letter-spacing:0.5px;}
        @media (max-width:900px){
            .chart-row, .stats-row { flex-direction: column; gap:10px; }
            .chart-col, .stats-col { min-width: 0; }
        }
        .export-row {
            margin-bottom: 22px;
            display: flex;
            flex-wrap: wrap;
            gap: 12px;
            align-items: center;
        }
    </style>
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="row mb-3">
    <div class="col-md-12">
        <label>Từ ngày:</label>
        <asp:TextBox ID="txtTuNgay" runat="server" CssClass="form-control d-inline w-auto" TextMode="Date"></asp:TextBox>
        <label>Đến ngày:</label>
        <asp:TextBox ID="txtDenNgay" runat="server" CssClass="form-control d-inline w-auto" TextMode="Date"></asp:TextBox> 
       
        
        <asp:Button ID="btnXuatBaoCao" runat="server" Text="Xuất báo cáo PDF"
            CssClass="btn btn-dark me-3" OnClick="btnXuatBaoCao_Click" />
    </div>
</div>

    <!-- Thống kê số liệu -->
    <div class="stats-row">
        <div class="stats-col"><div class="stats-card">
            <h4><strong>Danh mục</strong></h4>
            <h3><asp:Label ID="lblTongDanhMuc" runat="server" Text="0" /></h3>
        </div></div>
        <div class="stats-col"><div class="stats-card">
            <h4><strong>Sản phẩm</strong></h4>
            <h3><asp:Label ID="lblTongSanPham" runat="server" Text="0" /></h3>
        </div></div>
        <div class="stats-col"><div class="stats-card">
            <h4><strong>Người dùng</strong></h4>
            <h3><asp:Label ID="lblTongNguoiDung" runat="server" Text="0" /></h3>
        </div></div>
        <div class="stats-col"><div class="stats-card">
            <h4><strong>Đơn hàng</strong></h4>
            <h3><asp:Label ID="lblTongDonHang" runat="server" Text="0" /></h3>
        </div></div>
    </div>
    <!-- Charts -->
    <div class="chart-row">
        <div class="chart-col">
            <div class="chart-card">
                <div class="chart-card-header chart-red">
                    <span>Biểu đồ sản phẩm theo danh mục</span>
                    <div class="chart-card-tools">
                        <span class="minimize">–</span>
                        <span class="close">×</span>
                    </div>
                </div>
                <div class="chart-card-body">
                    <canvas id="pieChart"></canvas>
                </div>
            </div>
        </div>
        <div class="chart-col">
            <div class="chart-card">
                <div class="chart-card-header chart-green">
                    <span>Doanh thu theo tháng</span>
                    <div class="chart-card-tools">
                        <span class="minimize">–</span>
                        <span class="close">×</span>
                    </div>
                </div>
                <div class="chart-card-body">
                    <canvas id="barChart"></canvas>
                </div>
            </div>
        </div>
    </div>
    <div class="chart-row">
        <div class="chart-col">
            <div class="chart-card">
                <div class="chart-card-header chart-blue">
                    <span>Đơn hàng theo tháng</span>
                    <div class="chart-card-tools">
                        <span class="minimize">–</span>
                        <span class="close">×</span>
                    </div>
                </div>
                <div class="chart-card-body">
                    <canvas id="lineChart"></canvas>
                </div>
            </div>
        </div>
        <div class="chart-col">
            <div class="chart-card">
                <div class="chart-card-header chart-purple">
                    <span>Top sản phẩm bán chạy</span>
                    <div class="chart-card-tools">
                        <span class="minimize">–</span>
                        <span class="close">×</span>
                    </div>
                </div>
                <div class="chart-card-body">
                    <canvas id="barChart2"></canvas>
                </div>
            </div>
        </div>
    </div>

    <!-- HiddenFields truyền dữ liệu -->
    <asp:HiddenField ID="hdnCatLabels" runat="server" />
    <asp:HiddenField ID="hdnCatValues" runat="server" />
    <asp:HiddenField ID="hdnLabels" runat="server" />
    <asp:HiddenField ID="hdnValues" runat="server" />
    <asp:HiddenField ID="hdnOrderLabels" runat="server" />
    <asp:HiddenField ID="hdnOrderValues" runat="server" />
    <asp:HiddenField ID="hdnProductLabels" runat="server" />
    <asp:HiddenField ID="hdnProductValues" runat="server" />

    <script>
        // Chart 1: Pie sản phẩm theo danh mục (data động)
        var catLabels = document.getElementById('<%= hdnCatLabels.ClientID %>').value.split(',');
        var catValues = document.getElementById('<%= hdnCatValues.ClientID %>').value.split(',').map(Number);
        new Chart(document.getElementById('pieChart').getContext('2d'), {
            type: 'pie',
            data: {
                labels: catLabels,
                datasets: [{
                    data: catValues,
                    backgroundColor: [
                        '#e67c73', '#5cb860', '#f7c46c', '#55b6e2', '#455a64', '#cf444a', '#53a253', '#5ea8c2'
                    ]
                }]
            },
            options: {
                responsive: true,
                plugins: {
                    legend: { position: 'top' }
                }
            }
        });

        // Chart 2: Bar Doanh thu theo tháng (data động)
        var monthLabels = document.getElementById('<%= hdnLabels.ClientID %>').value.split(',');
        var monthValues = document.getElementById('<%= hdnValues.ClientID %>').value.split(',').map(Number);
        new Chart(document.getElementById('barChart').getContext('2d'), {
            type: 'bar',
            data: {
                labels: monthLabels,
                datasets: [{
                    label: 'Doanh thu (triệu VND)',
                    data: monthValues,
                    backgroundColor: '#5ea8c2'
                }]
            },
            options: {
                responsive: true,
                plugins: {
                    legend: { position: 'top' }
                },
                scales: {
                    x: { grid: { display: false } },
                    y: { beginAtZero: true }
                }
            }
        });

        // Chart 3: Line Đơn hàng theo tháng (data động)
        var orderLabels = document.getElementById('<%= hdnOrderLabels.ClientID %>').value.split(',');
        var orderValues = document.getElementById('<%= hdnOrderValues.ClientID %>').value.split(',').map(Number);
        new Chart(document.getElementById('lineChart').getContext('2d'), {
            type: 'line',
            data: {
                labels: orderLabels,
                datasets: [{
                    label: 'Đơn hàng',
                    data: orderValues,
                    fill: false,
                    borderColor: '#5ea8c2',
                    backgroundColor: '#5ea8c2',
                    tension: 0.28,
                    pointRadius: 0
                }]
            },
            options: {
                responsive: true,
                plugins: {
                    legend: { position: 'top' }
                }
            }
        });

        // Chart 4: Bar Top sản phẩm bán chạy (data động)
        var prodLabels = document.getElementById('<%= hdnProductLabels.ClientID %>').value.split(',');
        var prodValues = document.getElementById('<%= hdnProductValues.ClientID %>').value.split(',').map(Number);
        new Chart(document.getElementById('barChart2').getContext('2d'), {
            type: 'bar',
            data: {
                labels: prodLabels,
                datasets: [{
                    label: 'Đã bán',
                    data: prodValues,
                    backgroundColor: [
                        '#53a253', '#cf444a', '#5ea8c2', '#f7c46c', '#8971ea'
                    ]
                }]
            },
            options: {
                responsive: true,
                plugins: {
                    legend: { position: 'top' }
                },
                indexAxis: 'y'
            }
        });
    </script>
</asp:Content>
