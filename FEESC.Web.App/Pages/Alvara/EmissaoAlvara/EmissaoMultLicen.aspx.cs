using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Alvara.EmissaoAlvara
{
    public partial class EmissaoMultLicen : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            FEESC.Report.Visa.AlvaraSanitario.MultLicencas Relatorio =
            new FEESC.Report.Visa.AlvaraSanitario.MultLicencas();
            string parametro = (string)(Session["idsLicencas"]);
            List<LicencaTransporteCDL> ids = new List<LicencaTransporteCDL>();

            string[] listIdEnc = parametro.Split(';');

            foreach (var item in listIdEnc)
            {
                ids.Add(Singleton<LicencaTransporteBLL>.Instance.SelectByKey(int.Parse(item)));
            }
            Relatorio.ListaLicen = ids;
            Relatorio.CarregarDados();

            MemoryStream mem = new MemoryStream();
            Relatorio.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment; filename=Licenças.pdf");
            HttpContext.Current.Response.AddHeader("Content-Length", rel.Length.ToString());
            HttpContext.Current.Response.ContentType = "application/octet-stream";
            HttpContext.Current.Response.BinaryWrite(rel);
            HttpContext.Current.Response.End();
        }
    }
}