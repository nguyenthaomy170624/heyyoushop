using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NTM_CuaHangThoiTrangHeyyou.NguoiDung
{
    public partial class ChinhSach : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string type = Request.QueryString["type"] ?? "doitra";
                string controlPath = "~/NguoiDung/" + GetControlFileName(type);

                try
                {
                    Control ctl = LoadControl(controlPath);
                    plhNoiDung.Controls.Add(ctl);
                }
                catch
                {
                    plhNoiDung.Controls.Add(new LiteralControl("<p class='text-danger'>Không tìm thấy nội dung chính sách.</p>"));
                }
            }
        }

        private string GetControlFileName(string type)
        {
            switch (type.ToLower())
            {
                case "baomat": return "BaoMat.ascx";
                case "giaohang": return "GiaoHang.ascx";
                case "baohanh": return "BaoHanh.ascx";
                case "huongdan": return "HuongDan.ascx";
                default: return "DoiTra.ascx"; 
            }
        }
    }
}