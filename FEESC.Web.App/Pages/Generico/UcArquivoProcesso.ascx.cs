using DevExpress.Web;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace Visa.Pages.Generico
{
    public partial class UcArquivoProcesso : System.Web.UI.UserControl
    {
        public ProcessoCDL Processo { get; set; }
        public SisUsuarioCDL UsuarioLogado { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {}

        protected void cbEnviaArq_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (Session["vis_proc_arquivos"] == null)
                return;

            var arquivos = Session["vis_proc_arquivos"] as List<Arquivo>;
            foreach (var arquivo in arquivos)
            {
                GravarArquivoProc(arquivo);
            }

            Session["vis_proc_arquivos"] = null;
        }

        public void GravarArquivoProc(Arquivo arquivo)
        {
            var novoArq = new ArquivoCDL();
            novoArq.Arquivo = arquivo.Bytes;
            novoArq.DataInclusao = DateTime.Now;
            novoArq.Descricao = arquivo.FileName;
            Singleton<ArquivoBLL>.Instance.Insert(novoArq);

            var arqProc = new VsArquivoProcessoCDL();
            arqProc.Arquivo = novoArq.Id;
            arqProc.DataEnvio = DateTime.Now;
            arqProc.Processo = Processo;
            arqProc.Usuario = UsuarioLogado == null ? Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado() : UsuarioLogado;
            Singleton<VsArquivoProcessoBLL>.Instance.Insert(arqProc);
        }

        public class Arquivo
        { 
            public string FileName { get; set; }
            public byte[] Bytes { get; set; }
        }

        protected void ucUploadArq_FileUploadComplete(object sender, DevExpress.Web.FileUploadCompleteEventArgs e)
        {
            if (Session["vis_proc_arquivos"] == null)
                Session["vis_proc_arquivos"] = new List<Arquivo>();
            (Session["vis_proc_arquivos"] as List<Arquivo>).Add(new Arquivo
            {
                FileName = e.UploadedFile.FileName,
                Bytes = e.UploadedFile.FileBytes
            });
        }

        protected void gvArquivosProc_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName.Equals("ProcessoStr"))
            {
                //var proc = Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(e.GetListSourceFieldValue("Processo")));
                //e.Value = proc.ToString();
                e.Value = Processo.ToString();
            }
            else if (e.Column.FieldName.Equals("UsuarioNome"))
            {
                var idUser = Convert.ToInt32(e.GetListSourceFieldValue("Usuario"));
                if (idUser > 0)
                    e.Value = Singleton<SisUsuarioBLL>.Instance.SelectByKey(idUser).Nome;
            }
            else if (e.Column.FieldName.Equals("ArquivoNome"))
            {
                var idArq = Convert.ToInt32(e.GetListSourceFieldValue("Arquivo"));
                if (idArq > 0)
                    e.Value = Singleton<ArquivoBLL>.Instance.RetornaNomeArquivo(idArq);
            }
        }

        protected void gvArquivosProc_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvArquivosProc.DataSource = Singleton<VsArquivoProcessoBLL>.Instance.RetornaArquivoDoProcessoView(Processo.Id);
        }

        protected void gvArquivosProc_Init(object sender, EventArgs e)
        {
            gvArquivosProc.DataSource = Singleton<VsArquivoProcessoBLL>.Instance.RetornaArquivoDoProcessoView(Processo.Id);
            gvArquivosProc.DataBind();
        }

        protected void btnDownloadArqProc_Init(object sender, EventArgs e)
        {
            var button = sender as ASPxButton;
            var container = button.NamingContainer as GridViewDataItemTemplateContainer;
            var idArqProc = Singleton<ClassUCrypt>.Instance.Encrypt(Convert.ToString(container.Grid.GetRowValues(container.VisibleIndex, "Id")));
            button.ClientSideEvents.Click = "function(s, e){ window.open('../../Pages/Generico/VisualizarArquivoProcesso.aspx?idArqProc=" + idArqProc + "');}";
        }
    }
}