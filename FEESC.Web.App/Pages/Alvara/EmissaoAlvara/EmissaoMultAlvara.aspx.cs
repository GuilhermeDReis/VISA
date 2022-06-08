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
    public partial class EmissaoMultAlvara : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            FEESC.Report.Visa.AlvaraSanitario.MultAlvaras Relatorio =
            new FEESC.Report.Visa.AlvaraSanitario.MultAlvaras();
            string parametro = (string)(Session["idsAlvaras"]);
            List<AlvaraSanitarioCDL> ids = new List<AlvaraSanitarioCDL>();

            string[] listIdEnc = parametro.Split(';');

            foreach (var item in listIdEnc)
            {
                ids.Add(Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(item)));
            }
            Relatorio.ListaAlvara = ids;
            Relatorio.CarregarDados();

            MemoryStream mem = new MemoryStream();
            Relatorio.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment; filename=Alvarás.pdf");
            HttpContext.Current.Response.AddHeader("Content-Length", rel.Length.ToString());
            HttpContext.Current.Response.ContentType = "application/octet-stream";
            HttpContext.Current.Response.BinaryWrite(rel);
            HttpContext.Current.Response.End();
        }
    }
}