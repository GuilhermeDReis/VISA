using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using FEESC.Framework;
using FEESC.Model.CDL.Visa;
using Coolite.Ext.Web;
using FEESC.Framework.CooliteTool.MessageFactory;
using FEESC.Model.BLL.Visa;
using FEESC.Model.BLL.Erp;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Erp;
using System.Collections.Generic;
using FEESC.Model.BLL.Visa;
using FEESC.Framework.BLL;

namespace Visa.Pages
{
    public partial class ConfirmaDocumentacao : System.Web.UI.Page
    {


        private IList<ProcessoVigilanciaSanitariaCDL> listaProcessos
        {
            get { return (List<ProcessoVigilanciaSanitariaCDL>)Session["listaProcessos"]; }
            set { Session["listaProcessos"] = value; }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            BuscaDados();
        }

        public void BuscaDados()
        {

            if (listaProcessos == null)
                listaProcessos = Singleton<ProcessoVigilanciaSanitariaBLL>.Instance.GetProcessosConfirmacaoDocumentacao(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id.ToString());
            StoreProcessos.DataSource = listaProcessos;
            StoreProcessos.DataBind();
            GridPanelProcessos.DataBind();
        }

        protected void btConfirmar_Click(object sender, EventArgs e)
        {
            try
            {
                RowSelectionModel smProcessos = this.GridPanelProcessos.SelectionModel.Primary as RowSelectionModel;
                if (smProcessos.SelectedRows.Count == 0)
                    CooliteMsg.ShowMessageAviso("Selecione um Processo");
                else
                {
                    bool retorno = Singleton<ProcessoVigSanitariaBLL>.Instance.ConfirmaDocumentacaoProcesso(int.Parse(smProcessos.SelectedRows[0].RecordID));
                    if (retorno)
                    {
                        CooliteMsg.ShowMessageAviso("Confirmação de documentação efetuada com sucesso");
                        //StoreProcessos.DataBind();
                        listaProcessos = null;
                        BuscaDados();
                    }
                }
            }
            catch (Exception ex)
            {
                CooliteMsg.ShowMessageException(ex);
            }
        }

        protected void brRetornarProcesso_Click(object sender, EventArgs e)
        {
            try
            {
                RowSelectionModel smProcessos = this.GridPanelProcessos.SelectionModel.Primary as RowSelectionModel;
                if (smProcessos.SelectedRows.Count == 0)
                    CooliteMsg.ShowMessageAviso("Selecione um Processo");
                else if (String.IsNullOrEmpty(TextAreaDespacho.Text))
                    CooliteMsg.ShowMessageAviso("Despacho não informado");
                else
                {
                    ProcessoCDL processo = Singleton<ProcessoBLL>.Instance.SelectByKey(int.Parse(smProcessos.SelectedRows[0].RecordID));
                    IList<PercursoErpCDL> lista = Singleton<PercursoErpBLL>.Instance.GetPercursoByChaveUnica(processo.ChaveErpProtocolo);
                    PercursoErpCDL per = lista[lista.Count - 1];
                    Singleton<FEESC.Model.BLL.Fluxo.SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoERP(
                        per.Exercicio.ToString(), per.NumeroProtocolo, per.GrupoProtocolo, per.DepartamentoDestino,
                        per.DepartamentoOrigem, per.DepartamentoDestino, per.PrazoFuturo, per.NumeroFluxo,
                        DateTime.Today, per.CodigoSituacao, per.Prazo, DateTime.Today.AddDays(per.Prazo),
                        TextAreaDespacho.Text, DateTime.Today, per.CodigoUsuario);
                    CooliteMsg.ShowMessageAviso("Processo retornado com sucesso");
                    StoreProcessos.DataBind();
                }
            }
            catch (Exception ex)
            {
                CooliteMsg.ShowMessageException(ex);
            }
        }
    }
}
