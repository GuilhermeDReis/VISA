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
using NHibernate;

namespace Visa.Pages.Fiscalizacao
{
    public partial class ConferenciaAutoIntimacao : System.Web.UI.Page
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
        private const string TITULO_GRID_PRINCIPAL = "Conferência de Autos de Intimação";

        #endregion

        #region Página

        protected void Page_Load(object sender, EventArgs e)
        {
            hfId.ClientInstanceName = ID_HIDDEN_FIELD_JS;

            if (IsCallback)
            {
                //Colocar aqui os métodos para atualizar os grids que estão em popups ou em detalhes do grid principal
            }
        }

        protected void lbTitulo_Init(object sender, EventArgs e)
        {
            (sender as ASPxLabel).Text = TITULO_GRID_PRINCIPAL;
        }

        #endregion

        #region Data Source

        protected void odsPrincipal_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {           
            e.InputParameters["somenteAtrasados"] = checkAtrasados.Checked;

            FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(
                Int32.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu));

            e.InputParameters["idFiscal"] = fiscal.Id;
        }

        #endregion

        #region Detalhe do grid principal

        protected void gridPrincipal_DetailRowExpandedChanged(object sender, DevExpress.Web.ASPxGridViewDetailRowEventArgs e)
        {
            if (!e.Expanded)
                return;

            var objeto = gridPrincipal.GetRow(e.VisibleIndex) as GenericCDL; //trocar pela CDL utilizada no grid
            if (objeto == null)
                return;

            //Para recuperar controles que estão dentro do "detail" do grid, utilizar o código abaixo

            var obs = gridPrincipal.GetRowValues(e.VisibleIndex, "Observacao");
            var controle = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "memoObs") as ASPxMemo;
            var idAutoIntimacao = gridPrincipal.GetRowValues(e.VisibleIndex, "Id");
            ASPxLabel lbNomePessoa = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "lbNomePessoa") as ASPxLabel;
            ASPxLabel lbCpfPessoa = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "lbCpf") as ASPxLabel;

            if (obs == null || controle == null)
                return;

            AutoIntimacaoCDL autoIntimacao = Singleton<AutoIntimacaoBLL>.Instance.SelectByKey(idAutoIntimacao);
            if (autoIntimacao.Pessoa == null)
            {
                lbNomePessoa.Text = "não informado";
                lbCpfPessoa.Text = "não informado";
            }
            else
            {
                lbNomePessoa.Text = autoIntimacao.Pessoa.Nome;
                lbCpfPessoa.Text = autoIntimacao.Pessoa.CpfCnpjFormatado;
            }
            
            controle.Text = obs.ToString();
            //Preencher os DataSources de grids (que não estão em popups) ou outros controles
            //gridFilho.DataSource = Singleton<...>.Instance.Retorna...(objeto.Id);
            //gridFilho.DataBind();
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

        protected void odsExigencias_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idIntimacao"] = IdLinhaExpandida();
        }

        protected void odsIrregularidades_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idIntimacao"] = IdLinhaExpandida();
        }

        protected void gridExigencias_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gridExigencias.DataBind();
        }

        protected void gridIrregularidades_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gridIrregularidades.DataBind();
        }

        protected void callback1_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            ITransaction trans = Singleton<AutoIntimacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                AutoIntimacaoCDL intimacao = Singleton<AutoIntimacaoBLL>.Instance.SelectByKey(IdLinhaExpandida());
                intimacao.Concluido = true;
                Singleton<AutoIntimacaoBLL>.Instance.Update(intimacao);
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                DevExpressMessage.ShowMessage("Ocorreu um erro ao concluir");
            }
        }

        protected void gridPrincipal_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gridPrincipal.DataBind();
        }
    }
}