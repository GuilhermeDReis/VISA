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
    public partial class EmissaoAlvaraPdf : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            FEESC.Report.Visa.AlvaraSanitario.AlvaraSanitario alv = new FEESC.Report.Visa.AlvaraSanitario.AlvaraSanitario();
            alv.AlvaraSanitarioCDL = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse((string)(Session["idAlvara"])));
            alv.GerarRelatorio();
            MemoryStream mem = new MemoryStream();
            alv.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Alvara_" + alv.AlvaraSanitarioCDL.NumeroAlvara + "_" + alv.AlvaraSanitarioCDL.Exercicio + ".pdf");
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();
        }
    }
}
