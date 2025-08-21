<%@ Page Title="" Language="C#" MasterPageFile="~/NguoiDung/NguoiDung.Master" AutoEventWireup="true" CodeBehind="GioiThieu.aspx.cs" Inherits="NTM_CuaHangThoiTrangHeyyou.NguoiDung.GioiThieu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>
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

        .intro-wrapper {
            padding: 40px 100px;
        }

        .intro-left {
            line-height: 1.8;
            font-size: 16px;
        }

            .intro-left h5 {
                font-size: 20px;
                font-weight: bold;
                display: flex;
                align-items: center;
            }

                .intro-left h5 i {
                    margin-right: 10px;
                    color: #FF4081;
                }

        h6 {
            text-align: left;
        }

        .feature-icons {
            margin-top: 5px;
        }

            .feature-icons .icon-box {
                text-align: left;
                padding: 15px;
            }

            .feature-icons i {
                font-size: 32px;
                color: #FF4081;
                margin-bottom: 10px;
            }

        .intro-image img {
            max-width: 90%;
            height: auto;
            border-radius: 12px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.1);
        }

        @media (max-width: 768px) {
            .intro-wrapper {
                padding: 10px;
            }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="breadcrumb-custom d-flex justify-content-center align-items-center">
        <h5 class="m-0"><a href="TrangChu.aspx">TRANG CHỦ</a></h5>
        <span class="separator">/</span>

        <h5 class="m-0 text-muted">
            <asp:Label ID="lblCurrentCategory" runat="server" Text="VỀ CHÚNG TÔI"></asp:Label>
        </h5>
    </div>


    <div class="intro-wrapper">
        <div class="row align-items-start">
            <div class="col-md-6 intro-left" data-aos="fade-right">
                <div style="margin-bottom: 5px;">
                    <h5 style="font-weight: bold; margin-bottom: 10px;"><i class="fas fa-info-circle" style="color: #FF4081; margin-right: 8px;"></i>Giới thiệu thương hiệu</h5>
                    <p>
                        Heyyou! là một thương hiệu thời trang nội địa Việt Nam, được thành lập từ ngày 07/06/2019, đến nay đã có 6 năm hoạt động trong lĩnh vực kinh doanh thời trang dành cho giới trẻ.
            Tên gọi "Heyyou!" thể hiện sự trẻ trung, năng động và gần gũi – đúng với đối tượng khách hàng mà thương hiệu hướng tới.
                    </p>
                </div>

                <div style="margin-bottom: 5px;">
                    <h5 style="font-weight: bold; margin-bottom: 10px;"><i class="fas fa-bullseye" style="color: #FF4081; margin-right: 8px;"></i>Mục tiêu và phân khúc</h5>
                    <p>
                        Mục tiêu của Heyyou! là trở thành một thương hiệu thời trang đa dạng, phục vụ mọi đối tượng khách hàng từ học sinh, sinh viên cho đến người đi làm, không phân biệt giới tính hay độ tuổi.
            Các sản phẩm của thương hiệu được chia thành nhiều phân khúc giá, từ dưới 100 nghìn, dưới 200 nghìn đến trên 200 nghìn đồng, nhằm tiếp cận được nhiều nhóm người tiêu dùng khác nhau, từ bình dân đến trung cấp.
                    </p>
                </div>


                <div>
                    <h5 style="font-weight: bold; margin-bottom: 10px;"><i class="fas fa-tshirt" style="color: #FF4081; margin-right: 8px;"></i>Sản phẩm và kế hoạch mở rộng</h5>
                    <p>
                        Hiện tại, dòng sản phẩm chủ lực của Heyyou! là áo thun unisex, phù hợp mặc quanh năm.
            Trong thời gian tới, thương hiệu có kế hoạch mở rộng danh mục sản phẩm sang quần short, áo hoodie và jacket,
            nhằm đa dạng hóa lựa chọn cho khách hàng và đáp ứng nhu cầu theo mùa.
                    </p>
                </div>
                <div class="row feature-icons text-center" style="margin-top: 5px">
                    <div class="col-4 icon-box">
                        <i class="fas fa-venus-mars"></i>
                        <p style="font-size: 13px;">Unisex dễ phối</p>
                    </div>
                    <div class="col-4 icon-box">
                        <i class="fas fa-tags"></i>
                        <p style="font-size: 13px;">Giá hợp lý</p>
                    </div>
                    <div class="col-4 icon-box">
                        <i class="fas fa-lightbulb"></i>
                        <p style="font-size: 13px;">Ý tưởng trẻ trung</p>
                    </div>
                </div>
            </div>

            <div class="col-md-6 intro-image" data-aos="zoom-in">
                <img src="/HinhAnh/hello.jpg" alt="Ảnh giới thiệu Heyyou" />
            </div>
        </div>
    </div>
</asp:Content>
