using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using System.IO;

namespace Visa.Pages.AutorizacaoVacinacao
{
    public partial class ImprimirAutorizacaoVacinacao : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Params["ID"] != null)
            {
                FEESC.Report.Visa.AutorizacaoVacinacao.AutorizacaoVacinacao Relatorio =
                    new FEESC.Report.Visa.AutorizacaoVacinacao.AutorizacaoVacinacao();
                Relatorio.Autorizacao = Singleton<VsAutorizacaoVacinacaoBLL>.Instance.SelectByKey(Convert.ToInt32(Request.Params["ID"]));
                Relatorio.gerarRelatorio();

                MemoryStream mem = new MemoryStream();
                Relatorio.ExportToPdf(mem);
                byte[] rel = mem.ToArray();
                mem.Flush();
                mem.Close();
                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment; filename=AutorizacaoVacinacao.pdf");
                HttpContext.Current.Response.AddHeader("Content-Length", rel.Length.ToString());
                HttpContext.Current.Response.ContentType = "application/octet-stream";
                HttpContext.Current.Response.BinaryWrite(rel);
                HttpContext.Current.Response.End();
            }
        }
    }
}
