using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework.BLL;
using DevExpress.Web;
using System.Drawing;
using DevExpress.Utils;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Framework.CDL;

namespace Visa.Pages.Coordenacao
{
    public partial class CriaFiscalizacaoProcessoLegado : System.Web.UI.Page
    {

        /*
         * 1) Alterar as constantes de acordo com a tela a ser desenvolvida;
         * 2) Preencher o DataSource odsPrincipal com a classe e métodos desejados;
         * 3) Alterar o filtro conforme desejado;
         * 4) Implementar o método "odsPrincipal_Selecting" com para preencher os parâmetros;
         * 5) Implementar o método "gridPrincipal_DetailRowExpandedChanged" para exibir os dados desejados;
         * 6) Não esquecer de chamar os métodos de preenchimento de grids secundários na área destinada a isso no método "Page_Load"
         */

        #region Constantes

        private const string ID_HIDDEN_FIELD_JS = "hfId";
        private const string TITULO_GRID_PRINCIPAL = "Processos Legados";

        #endregion

        #region Página

        protected void Page_Load(object sender, EventArgs e)
        {
            hfId.ClientInstanceName = ID_HIDDEN_FIELD_JS;

            if (IsCallback)
            {
                //Colocar aqui os métodos para atualizar os grids que estão em popups ou em detalhes do grid principal
            }

            if(!String.IsNullOrEmpty(tbProcesso.Text))
                FSqlDataSource1.SelectCommand = Singleton<VsAnaliseDocumentacaoBLL>.Instance.SqlRetornaAlvaraPorProcessoLegado(tbProcesso.Text);

            gridPrincipal.DataBind();

        }

        protected void lbTitulo_Init(object sender, EventArgs e)
        {
            (sender as ASPxLabel).Text = TITULO_GRID_PRINCIPAL;
        }

        #endregion

        #region Data Source

        protected void odsPrincipal_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            //Preencher os parâmetros necessários do DataSource conforme mostrado abaixo
            //e.InputParameters["nome do parâmetro"] = valor;
        }

        #endregion

        #region Detalhe do grid principal

        protected void gridPrincipal_DetailRowExpandedChanged(object sender, DevExpress.Web.ASPxGridViewDetailRowEventArgs e)
        {
            if (!e.Expanded)
                return;

            var objeto = gridPrincipal.GetRow(e.VisibleIndex);
            if (objeto == null)
                return;

            var fisc = Singleton<VsFiscalizacaoBLL>.Instance.VerificaSeExisteFiscalizacaoPorProcesso(int.Parse(gridPrincipal.GetRowValues(e.VisibleIndex, "ID_PROCESSO").ToString()));
            var idBaixa = gridPrincipal.GetRowValues(e.VisibleIndex, "ID_BAIXA");
            var idInc = gridPrincipal.GetRowValues(e.VisibleIndex, "ID_INCLUSAO");
            var alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(e.VisibleIndex,"ID_ALVARA_SANITARIO").ToString()));
            string situacao;
            var docs = Singleton<VsDocProcessoBLL>.Instance.SituacaoDocumento(int.Parse(gridPrincipal.GetRowValues(e.VisibleIndex, "ID_PROCESSO").ToString()), out situacao);
            var lbProcFisc = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "lbProcFisc") as ASPxLabel;
            var lbTpProc = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "lbTpProc") as ASPxLabel;
            var lbAlvStatus = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "lbAlvStatus") as ASPxLabel;
            var lbSitDocs = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "lbSitDocs") as ASPxLabel;
            var hlCriaFisc = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "hlCriaFisc") as ASPxHyperLink;

            //textos dos labels
            lbProcFisc.Text = fisc ? "O processo já possui fiscalização" : "O processo não possui fiscalização ­- OK";
            lbTpProc.Text = String.IsNullOrEmpty(idBaixa.ToString()) && String.IsNullOrEmpty(idInc.ToString()) && (alv.TipoProcesso.Id == 2 || alv.TipoProcesso.Id == 12 || alv.TipoProcesso.Id == 3 || alv.TipoProcesso.Id == 29) ? "O processo é do tipo “Inicial” ou “Revalidação” -­ OK" : "O processo não é dos tipos “Inicial” ou “Revalidação”";
            lbAlvStatus.Text = alv.Ativo == "S" ? "O alvará está ativo ­- OK" : "O alvará está inativo";
            lbSitDocs.Text = docs || (!docs && situacao == "Documentos Pendentes") ? "Os documentos foram aprovados - OK" : "Existem documentos enviados pelo requerente que ainda não foram aprovados";

            //Cor dos labels
            lbProcFisc.ForeColor = fisc ? Color.Red : Color.Green;
            lbTpProc.ForeColor = String.IsNullOrEmpty(idBaixa.ToString()) && String.IsNullOrEmpty(idInc.ToString()) && (alv.TipoProcesso.Id == 2 || alv.TipoProcesso.Id == 12 || alv.TipoProcesso.Id == 3 || alv.TipoProcesso.Id == 29) ? Color.Green : Color.Red;
            lbAlvStatus.ForeColor = alv.Ativo == "S" ? Color.Green : Color.Red;
            lbSitDocs.ForeColor = docs || (!docs && situacao == "Documentos Pendentes") ? Color.Green : Color.Red;

            if (hlCriaFisc != null)
                hlCriaFisc.ClientEnabled = !fisc &&
                                        String.IsNullOrEmpty(idBaixa.ToString()) && String.IsNullOrEmpty(idInc.ToString()) &&
                                        (alv.TipoProcesso.Id == 2 || alv.TipoProcesso.Id == 12 || alv.TipoProcesso.Id == 3 || alv.TipoProcesso.Id == 29) &&
                                        alv.Ativo == "S" &&
                                        (docs || (!docs && situacao == "Documentos Pendentes"))  ? true : false;
        }

        #endregion

        #region Filtro

        protected void btPesquisar_Click(object sender, EventArgs e)
        {
            gridPrincipal.DataBind();
        }

        #endregion

        #region Utils

        private int IdLinhaExpandida()
        {
            if (!hfId.Contains("visibleIndex"))
                return -1;

            int visibleIndex = int.Parse(hfId["visibleIndex"].ToString());
            var id = (int)gridPrincipal.GetRowValues(visibleIndex, "Id");
            return id;
        }

        private void ConcluirAnalise()
        {
            if (!hfId.Contains("visibleIndex"))
                return;

            int visibleIndex = int.Parse(hfId["visibleIndex"].ToString());
            var idAlv = int.Parse(gridPrincipal.GetRowValues(visibleIndex, "ID_ALVARA_SANITARIO").ToString());
            var idProcesso = int.Parse(gridPrincipal.GetRowValues(visibleIndex, "ID_PROCESSO").ToString());
            var idSetor = int.Parse(gridPrincipal.GetRowValues(visibleIndex, "ID_SETOR").ToString());

            var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);
            var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);

            var trans = Singleton<VsFiscalizacaoBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                Singleton<VsFiscalizacaoBLL>.Instance.CriaFiscalizacao(processo,alvara.ImovelUnidade,alvara.Pessoa);
                trans.Commit();
                gridPrincipal.DataBind();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                DevExpressMessage.ShowMessage(ex.Message);
            }
        }



        private void MostrarMensagemPopup(string mensagem)
        {
            var popup = gridPrincipal.FindTitleTemplateControl("ASPxPopupControl1") as ASPxPopupControl;
            if (popup != null)
            {
                var labelAviso = popup.FindControl("ASPxLabelAviso") as ASPxLabel;
                labelAviso.Text = mensagem;
                popup.ShowOnPageLoad = true;
            }
        }

        #endregion

        protected void gridPrincipal_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gridPrincipal.DataBind();
        }

        protected void cbCriaFisc_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            ConcluirAnalise();
        }

    }
}