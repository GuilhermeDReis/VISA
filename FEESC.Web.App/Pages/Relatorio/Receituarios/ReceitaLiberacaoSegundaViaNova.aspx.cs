using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Relatorio.Receituarios
{
    public partial class ReceitaLiberacaoSegundaViaNova : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ReceitaLiberacaoCDL receituario = Singleton<ReceitaLiberacaoBLL>.Instance.SelectByKey(Convert.ToInt32(Request.Params["idReceituario"]));
            ReceitaLiberacaoTipoCDL receituarioTipo = Singleton<ReceitaLiberacaoTipoBLL>.Instance.SelectByKey(Convert.ToInt32(Request.Params["idReceituarioTipo"]));
            FEESC.Report.Visa.Receituario.ReceitaLiberacaoSegundaVia receita = new FEESC.Report.Visa.Receituario.ReceitaLiberacaoSegundaVia(receituario, receituarioTipo);
            MemoryStream mem = new MemoryStream();
            receita.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=" + receituario.Id + ".pdf");
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();
        }
    }
}