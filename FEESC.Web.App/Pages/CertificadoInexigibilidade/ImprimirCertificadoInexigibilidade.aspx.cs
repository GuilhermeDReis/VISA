using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using System.IO;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using FEESC.Report.Visa.CertificadoInexigibilidade;

namespace Visa.Pages.CertificadoInexigibilidade
{
    public partial class ImprimirCertificadoInexigibilidade : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Params["ID"] != null)
            {
                VsCertificadoInexigibilidadeCDL certificado =
                    Singleton<VsCertificadoInexigibilidadeBLL>.Instance.SelectByKey(Convert.ToInt32(Request.Params["ID"]));

                XtraReport Relatorio;
                CertificadoInexigibilidade_LocalJaLicenciado r1;
                CertificadoInexigibilidade_SemCNAE r2;

                if (certificado.TipoCertificado == EnumTipoCertificadoInexigibilidade.NaoPossuiCNAERelacionadoVisa)
                {
                    r2 = new CertificadoInexigibilidade_SemCNAE();
                    r2.Certificado = certificado;
                    r2.GerarRelatorio();
                    Relatorio = (XtraReport)r2;
                }
                else
                {
                    r1 = new CertificadoInexigibilidade_LocalJaLicenciado();
                    r1.Certificado = certificado;
                    r1.GerarRelatorio();
                    Relatorio = (XtraReport)r1;
                }

                MemoryStream mem = new MemoryStream();
                Relatorio.ExportToPdf(mem);
                byte[] rel = mem.ToArray();
                mem.Flush();
                mem.Close();
                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment; filename=CertificadoDeInexigibilidade.pdf");
                HttpContext.Current.Response.AddHeader("Content-Length", rel.Length.ToString());
                HttpContext.Current.Response.ContentType = "application/octet-stream";
                HttpContext.Current.Response.BinaryWrite(rel);
                HttpContext.Current.Response.End();
            }
        }
    }
}
