using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace Visa.Pages.Generico
{
    public partial class VisualizarArquivoProcesso : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int idArqProc = Convert.ToInt32(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idArqProc"]));
            if (idArqProc == null || idArqProc < 1)
                return;
            var arqProc = Singleton<VsArquivoProcessoBLL>.Instance.SelectByKey(idArqProc);
            var arquivo = Singleton<ArquivoBLL>.Instance.SelectByKey(arqProc.Arquivo);
            Response.Clear();
            Response.AddHeader("Content-Disposition", "inline; filename="+ arquivo.Descricao);
            Response.AddHeader("Content-Length", arquivo.Arquivo.Length + "");
            Response.ContentType = "application/"+ arquivo.Descricao.Split('.')[1];
            Response.BinaryWrite(arquivo.Arquivo);
            Response.End();
        }
    }
}