using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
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
    public partial class EmissaoCapaProc : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            FEESC.Report.Visa.AlvaraSanitario.CapaProcesso capa = new FEESC.Report.Visa.AlvaraSanitario.CapaProcesso();
            capa.Processo = Singleton<ProcessoBLL>.Instance.SelectByKey(Session["idProcesso"]);
            capa.GerarRelatorio();
            MemoryStream mem = new MemoryStream();
            capa.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Processo_" + capa.Processo.Numero + "/" + capa.Processo.Exercicio + ".pdf");
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();
        }
    }
}