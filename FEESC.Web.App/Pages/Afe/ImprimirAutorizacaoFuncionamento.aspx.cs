using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using System.IO;
using FEESC.Report.Visa.Afe;

namespace Visa.Pages.Afe
{
    public partial class ImprimirAutorizacaoFuncionamento : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Params["ID"] != null)
            {
                VsAutorizacaoFuncionamentoCDL autorizacao =
                    Singleton<VsAutorizacaoFuncionamentoBLL>.Instance.SelectByKey(Convert.ToInt32(Request.Params["ID"]));

                var relatorio = new AutorizacaoFuncionamento();
                relatorio.AutFuncionamento = autorizacao;
                relatorio.GeraRelatorio();

                MemoryStream mem = new MemoryStream();
                relatorio.ExportToPdf(mem);
                byte[] rel = mem.ToArray();
                mem.Flush();
                mem.Close();
                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment; filename=AutorizacaoFuncionamento.pdf");
                HttpContext.Current.Response.AddHeader("Content-Length", rel.Length.ToString());
                HttpContext.Current.Response.ContentType = "application/octet-stream";
                HttpContext.Current.Response.BinaryWrite(rel);
                HttpContext.Current.Response.End();
            }
        }
    }
}
