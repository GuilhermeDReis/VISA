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

namespace Visa.Pages.Administrativo
{
    public partial class EmitirAutoPenalidade : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var auto = Singleton<VsAutoImposicaoPenalidadeBLL>.Instance.SelectByKey(Convert.ToInt32(Session["IdAutoPenalidade"]));
            FEESC.Report.Visa.Auto_de_penalidade.AutoPenalidade pdf = new FEESC.Report.Visa.Auto_de_penalidade.AutoPenalidade();
            pdf.autoImp = auto;
            pdf.CarregaDados();
            var mem = new MemoryStream();
            pdf.ExportToPdf(mem);

            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=AutoPenalidade.pdf");
            Response.AddHeader("Content-Length", rel.Length + "");
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();
        }
    }
}