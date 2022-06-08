using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;

namespace Visa.Pages.Alvara.EmissaoMultAlvara
{
    public partial class EmissaoLicencaPdf : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            FEESC.Report.Visa.LicencaTransporte.LicencaTransporte lt = new FEESC.Report.Visa.LicencaTransporte.LicencaTransporte();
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
