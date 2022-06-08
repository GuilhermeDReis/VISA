using DevExpress.XtraReports.UI;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace Visa.Pages.Generico
{
    public partial class VisualizarArquivo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int idArq = Convert.ToInt32(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idArq"]));
            if (idArq == null || idArq < 1)
                return;

            var arquivo = Singleton<ArquivoBLL>.Instance.SelectByKey(idArq);
            Response.Clear();
            Response.AddHeader("Content-Disposition", "inline; filename=Documentos.pdf");
            Response.AddHeader("Content-Length", arquivo.Arquivo.Length + "");
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(arquivo.Arquivo);
            Response.End();
        }
    }
}