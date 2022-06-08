using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Alvara.EmissaoAlvara
{
    public partial class EmissaoBaixaAlvara : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            FEESC.Report.Visa.AlvaraSanitario.BaixaDeAlvara lt = new FEESC.Report.Visa.AlvaraSanitario.BaixaDeAlvara();
            lt.AlvaraSanitarioCDL = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse((string)(Session["idBaixaAlv"])));
            lt.GerarRelatorio();
            MemoryStream mem = new MemoryStream();
            lt.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Alvara_" + lt.AlvaraSanitarioCDL.NumeroAlvara + "_" + lt.AlvaraSanitarioCDL.Exercicio + ".pdf");
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();
        }
    }
}