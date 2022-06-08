using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace Visa.Pages.Analise.Impressoes
{
    public partial class ImprimeTodosDocumentosDoProcesso : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ProcessoCDL processo = Session["Processo"] as ProcessoCDL;//Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(Singleton<ClassUCrypt>.Instance.Decrypt(Session["idProcesso"].ToString())));
            IList<VsDocProcessoCDL> listaDocs = Session["ListaDocumentos"] as IList<VsDocProcessoCDL>; //Singleton<VsDocProcessoBLL>.Instance.GetListaTodosDocProcesso(processo.Id);
            List<MemoryStream> lista = new List<MemoryStream>();
            var mem = new MemoryStream();
            foreach (var item in listaDocs)
            {
                byte[] arquivo = null;
                var procFile = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaUltimoDocProcUploadPorIdDocProcesso(item.Id);
                if (procFile == null)
                    continue;
                if (procFile.Arquivo != null)
                    arquivo = procFile.Arquivo.Arquivo;
                if (arquivo == null || arquivo.Length <= 0)
                    continue;
                var memoryCache = new MemoryStream(arquivo);
                lista.Add(memoryCache);
            }

            mem = ImpressoesVISA.MergePdfs(lista);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Response.Clear();
            Response.AddHeader("Content-Disposition", "inline; filename=Documentos.pdf");
            Response.AddHeader("Content-Length", rel.Length + "");
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();
        }
           
    }
}