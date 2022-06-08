using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Report.Visa.LicencaTransporte;
using System;
using System.IO;

namespace Visa.Pages.Alvara.EmissaoAlvara
{
    public partial class EmissaoBaixaLicenca : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var lt = new BaixaLicencaTransporte();
            lt.LicencaTransporteCDL = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(int.Parse((string)(Session["idLicenca"])));
            lt.GerarRelatorio();
            MemoryStream mem = new MemoryStream();
            lt.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Alvara_" + lt.LicencaTransporteCDL.NumeroLicenca + "_" + lt.LicencaTransporteCDL.Exercicio + ".pdf");
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();
        }
    }
}