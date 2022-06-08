using DevExpress.Web;
using FEESC.Framework;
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

namespace Visa.Pages.FiscalizacaoProcesso.UserControls
{
    public partial class UcFiscDocs : System.Web.UI.UserControl
    {
        public ProcessoCDL processo { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void cbDownloadTodos_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            //Session["idProcesso"] = Singleton<ClassUCrypt>.Instance.Encrypt(processo.Id.ToString());
            Session["Processo"] = processo;
            Session["ListaDocumentos"] = Singleton<VsDocProcessoBLL>.Instance.GetListaTodosDocProcesso(processo.Id);
            //ASPxWebControl.RedirectOnCallback("~/Pages/Analise/Impressoes/ImprimeTodosDocumentosDoProcesso.aspx");
        }

        protected void gvFiscDocs_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if(e.Column.FieldName.Equals("Enviado"))
            {
                var doc = Singleton<VsDocProcessoBLL>.Instance.SelectByKey(e.GetListSourceFieldValue(e.ListSourceRowIndex, "Id"));
                if (doc == null)
                    return;

                e.Value = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaDocProcUploadPorIdDocProcesso(doc.Id) != null;
            }
        }

        protected void cbAcaoGrid_Callback(object source, CallbackEventArgs e)
        {
            //try
            //{
            //    if (e.Parameter.Contains(';'))
            //    {
            //        string[] parametros = e.Parameter.Split(';');
            //        if (!String.IsNullOrEmpty(parametros[0]) && parametros[0].Equals("Download"))
            //        {
            //            VsDocProcessoCDL doc = Singleton<VsDocProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(parametros[1]));
            //            var procFile = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaUltimoDocProcUploadPorIdDocProcesso(doc.Id);

            //            if (doc != null && procFile != null && procFile.Arquivo != null && procFile.Arquivo.Arquivo.Length > 0)
            //            {
            //                byte[] arquivo = null;

            //                if (procFile.Arquivo != null)
            //                    arquivo = procFile.Arquivo.Arquivo;

            //                if (arquivo == null)
            //                    cbAcaoGrid.JSProperties["cpMensagemErro"] = "O arquivo parece estar corrompido. É necessário indeferir a análise de documentos e solicitar o reenvio do arquivo.";
            //                else
            //                    ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/Alvara/DocumentosPendentes/BaixarArquivo.aspx?id=" + procFile.Id);
            //            }
            //            else
            //            {
            //                cbAcaoGrid.JSProperties["cpMensagemErro"] = "O arquivo não foi enviado.";
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    var token = Global.Log(ex);
            //    cbAcaoGrid.JSProperties["cpMensagemErro"] = "Ocorreu um erro ao salvar as alterações. Erro: " + token;
            //}
        }

        protected void odsProcessoDocumentos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idProcesso"] = processo.Id;
        }

        protected void gvFiscDocs_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvFiscDocs.DataBind();
        }

        protected void btnDownloadArq_Init(object sender, EventArgs e)
        {
            var button = sender as ASPxButton;
            var container = button.NamingContainer as GridViewDataItemTemplateContainer;
            VsDocProcessoCDL docProcesso = Singleton<VsDocProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(container.Grid.GetRowValues(container.VisibleIndex, "Id")));
            var doc = Singleton<VsDocProcessoUploadBLL>.Instance.GetUltimoUploadDocumentoProcesso(docProcesso.Id);
            if (doc != null)
            {
                byte[] arquivo = null;

                var procFile = Singleton<VsDocProcessoUploadBLL>.Instance.SelectByKey(doc.Id);
                if (procFile.Arquivo != null)
                    arquivo = procFile.Arquivo.Arquivo;

                if (arquivo == null || arquivo.Length <= 0)
                    cbAcaoGrid.JSProperties["cpMensagemErro"] = "O arquivo parece estar corrompido. É necessário indeferir a análise de documentos e solicitar o reenvio do arquivo.";
                else
                    button.ClientSideEvents.Click = "function(s, e){ window.open('../../Pages/Generico/VisualizarArquivo.aspx?idArq=" + Singleton<ClassUCrypt>.Instance.Encrypt(Convert.ToString(doc.Arquivo.Id)) + "');}";
            }
        }
    }
}