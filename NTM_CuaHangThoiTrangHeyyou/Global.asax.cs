using System;
using System.Web;
using DinkToPdf;
using DinkToPdf.Contracts;
using System.Runtime.InteropServices;

namespace NTM_CuaHangThoiTrangHeyyou
{
    public class Global : System.Web.HttpApplication
    {

        public static SynchronizedConverter pdfConverter;

        [DllImport("kernel32", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern IntPtr LoadLibrary(string lpFileName);

        protected void Application_Start(object sender, EventArgs e)
        {
            string path = Server.MapPath("~/Libraries/libwkhtmltox.dll");
            LoadLibrary(path);

            pdfConverter = new SynchronizedConverter(new PdfTools());
        }

    }
   
}