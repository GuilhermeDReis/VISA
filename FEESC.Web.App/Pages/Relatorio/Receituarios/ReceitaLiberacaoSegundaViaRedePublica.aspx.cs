using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using FEESC.Report.Visa.Receituario;

namespace Visa.Pages.Relatorio.Receituarios
{
    public partial class ReceitaLiberacaoSegundaViaRedePublica : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            LiberacaoReceituarioRedePublica Relatorio = new LiberacaoReceituarioRedePublica();
            Relatorio.IdReceitaLiberacao = int.Parse(Request.Params["id"].ToString());
            Relatorio.GerarRelatorio();

            MemoryStream mem = new MemoryStream();
            Relatorio.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Session.Remove("feesc_session_report");
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=" + "Receituário" + ".pdf");
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();
        }
    }
}
