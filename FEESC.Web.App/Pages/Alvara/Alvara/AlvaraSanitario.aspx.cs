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
using FEESC.Model.BLL;
using FEESC.Componentes;
using FEESC.Componentes.Log.Token;

namespace Visa.Pages.Alvara.Alvara
{
    public partial class AlvaraSanitario : System.Web.UI.Page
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
        private const string TITULO_GRID_PRINCIPAL = "Alvará Sanitário";

        #endregion

        #region Página

        protected void Page_Load(object sender, EventArgs e)
        {
            hfId.ClientInstanceName = ID_HIDDEN_FIELD_JS;

            if (IsCallback)
            {
                //Colocar aqui os métodos para atualizar os grids que estão em popups ou em detalhes do grid principal
            }

            IList<AlvaraSanitarioCDL> lista = null;
            if (radButCpfCnpj.Checked == true)
            {
                IList<ViPessoaPfPjSiatuCDL> pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.RetornaPessoaCpfCnpj(tbxCpfCnpj.Text);
                if (pessoa != null)
                    lista = Singleton<AlvaraSanitarioBLL>.Instance.RetornaListaAlvarasPessoaVigente(pessoa[0].Id, checkBoxAlvarasVigentes.Checked);
            }
            else
            {
                lista = Singleton<AlvaraSanitarioBLL>.Instance.RetornaListaAlvarasPessoaPorProcesso(tbxProcesso.Text);
            }

            gridPrincipal.DataSource = lista;
            //gridPrincipal.DataBind();

        }

        protected void lbTitulo_Init(object sender, EventArgs e)
        {
            (sender as ASPxLabel).Text = TITULO_GRID_PRINCIPAL;
        }

        #endregion

        #region Detalhe do grid principal

        protected void gridPrincipal_DetailRowExpandedChanged(object sender, DevExpress.Web.ASPxGridViewDetailRowEventArgs e)
        {
            if (!e.Expanded)
                return;

            var objeto = gridPrincipal.GetRow(e.VisibleIndex) as AlvaraSanitarioCDL; //trocar pela CDL utilizada no grid
            if (objeto == null)
                return;

            Control grid = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "gridAto");
            ASPxGridView gridAto = (ASPxGridView)grid;
            gridAto.DataBind();

            IList<BaixaResponsavelTecnicoCDL> responsavelTecnicoLegado = Singleton<AlvaraBaixaRespTecnicoBLL>.Instance.retornaResponTecnicoPorAlvara(IdLinhaExpandida());
            if (responsavelTecnicoLegado.Count == 0)
            {
                Control gridHL = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "hlBaixaRespTecnLegado");
                FHyperLink hlBaixaRespTecnLegado = (FHyperLink)gridHL;
                hlBaixaRespTecnLegado.ClientVisible = false;
            }

            //Para recuperar controles que estão dentro do "detail" do grid, utilizar o código abaixo
            //var controle = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "ID do controle") as ASPxPageControl (Trocar pela classe do controle desejado);
            //if (controle == null)
            //    return;

            //Preencher os DataSources de grids (que não estão em popups) ou outros controles
            //gridFilho.DataSource = Singleton<...>.Instance.Retorna...(objeto.Id);
            //gridFilho.DataBind();
        }

        #endregion

        #region Filtro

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

        protected void gridPrincipal_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName.Equals("NroAlvaraExercicio"))
            {
                AlvaraSanitarioCDL alvara = (AlvaraSanitarioCDL)gridPrincipal.GetRow(e.ListSourceRowIndex);
                string alvaraExercicio = alvara.NumeroAlvara.ToString() + "/" + alvara.Exercicio.ToString();
                e.Value = alvaraExercicio;
            }

            if (e.Column.FieldName.Equals("ProcessoExe"))
            {
                AlvaraSanitarioCDL alvara = (AlvaraSanitarioCDL)gridPrincipal.GetRow(e.ListSourceRowIndex);
                string alvaraExercicio;
                if (alvara.Processo == null)
                {
                    alvaraExercicio = "/" + alvara.Exercicio.ToString();
                }
                else
                {
                    alvaraExercicio = alvara.Processo.Numero.ToString() + "/" + alvara.Exercicio.ToString();
                }
                e.Value = alvaraExercicio;
            }
        }

        protected void odsResponsTecnicos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idAlvara"] = IdLinhaExpandida();
        }

        protected void odsAlvaraSanitarioLancam_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idAlvara"] = IdLinhaExpandida();
        }

        protected void odsAlvaraSanitarioAto_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idAlvara"] = IdLinhaExpandida();
        }

        protected void odsBaixaResponTecnLegado_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idAlvara"] = IdLinhaExpandida();
        }

        protected void callbackImprimir_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            Session["idAlvara"] = IdLinhaExpandida().ToString();
            ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/EmissaoAlvara/EmissaoAlvaraPdf.aspx");
        }

        protected void gridIncBaixaRespTecnico_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            string sql = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.RetornaSqlConsultaBaixaIncRespTecnicos(IdLinhaExpandida());
            fsdsIncBaixaRespTecnicos.SelectCommand = sql;
            gridIncBaixaRespTecnico.DataBind();
        }

        protected void gridIncBaixaRespTecnico_DetailRowExpandedChanged(object sender, ASPxGridViewDetailRowEventArgs e)
        {
            if (e.Expanded)
            {
                object tipoRespTecnicoObj = gridIncBaixaRespTecnico.GetRowValues(e.VisibleIndex, "TIPO");
                string tipoRespTecnico = tipoRespTecnicoObj.ToString();
                string sql = "";
                int idAlvBaixaInc = Convert.ToInt32(gridIncBaixaRespTecnico.GetRowValues(e.VisibleIndex, "ID"));
                if (tipoRespTecnico.Equals("Baixa"))
                {
                    sql = Singleton<VsAlvsanRespTecBaixaBLL>.Instance.RetornaSqlTecnicosBaixa(idAlvBaixaInc);
                }
                else if (tipoRespTecnico.Equals("Inclusão"))
                {
                    sql = Singleton<VsAlvsanRespTecIncBLL>.Instance.RetornaSqlResponsaveisTecnicosInclusao(idAlvBaixaInc);
                }
                fsdsRespTecnicos.SelectCommand = sql;
                Control grid = gridIncBaixaRespTecnico.FindDetailRowTemplateControl(e.VisibleIndex, "gridRespTecnico");
                ASPxGridView gridRespTecnico = (ASPxGridView)grid;
                gridRespTecnico.DataBind();
            }
        }

        protected void gridPrincipal_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            //IList<AlvaraSanitarioCDL> lista = null;
            //if (radButCpfCnpj.Checked == true)
            //{
            //    IList<ViPessoaPfPjSiatuCDL> pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.RetornaPessoaCpfCnpj(tbxCpfCnpj.Text);
            //    if(pessoa != null)
            //        lista = Singleton<AlvaraSanitarioBLL>.Instance.RetornaListaAlvarasPessoaVigente(pessoa[0].Id, checkBoxAlvarasVigentes.Checked);
            //}
            //else {
            //    lista = Singleton<AlvaraSanitarioBLL>.Instance.RetornaListaAlvarasPessoaPorProcesso(tbxProcesso.Text);
            //}
            //if(lista != null)
            //    gridPrincipal.DataSource = lista;
            //gridPrincipal.DataBind();

            gridPrincipal.DataBind();
        }

        protected void odsImoveis_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(IdLinhaExpandida());
            if (alvara == null)
                return;
            e.InputParameters["idPessoa"] = alvara.Pessoa.Id;
        }

        protected void gvImoveis_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvImoveis.DataBind();

            if (IdLinhaExpandida() != null && IdLinhaExpandida() != 0)
            {
                var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(IdLinhaExpandida());
                if (alvara.ImovelUnidade != null)
                    for (int i = 0; i < gvImoveis.VisibleRowCount; i++)
                    {
                        var idImovel = Convert.ToInt32(gvImoveis.GetRowValues(i, "Id"));
                        if (idImovel == alvara.ImovelUnidade.Id)
                            gvImoveis.Selection.SelectRow(i);
                    }

            }
        }

        protected void cbGravaImovel_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var trans = Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                if (IdLinhaExpandida() != null && IdLinhaExpandida() != 0)
                {
                    int id = Convert.ToInt32(gvImoveis.GetSelectedFieldValues("Id")[0]);
                    var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(IdLinhaExpandida());
                    var imovel = Singleton<ViImovelUnidadeBLL>.Instance.SelectByKey(id);
                    alvara.ImovelUnidade = imovel;
                    Singleton<AlvaraSanitarioBLL>.Instance.Update(alvara);
                }

                trans.Commit();


            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                Master.MostrarAvisoCallback("Ocorreu um erro ao gravar o imovel. Token: " + tk, cbGravaImovel);
                trans.Rollback();
            }
        }

        protected void cbCancelarProc_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {

            if (IdLinhaExpandida() == null || IdLinhaExpandida() == 0)
                return;

            var trans = Singleton<ProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(IdLinhaExpandida());
                var processo = alvara.Processo;
                var analise = Singleton<VsAnaliseDocumentacaoBLL>.Instance.RetornaAnalisePorProcesso(processo.Id);
                var fiscalizacao = Singleton<VsFiscalizacaoBLL>.Instance.RetornaFiscalizacoesPorProcesso(processo.Id);
                var lancamentos = Singleton<LancamentoSiatuBLL>.Instance.RetornaLancamentosPorProcesso(processo.Id);
                if (analise != null)
                {
                    analise.Aprovado = false;
                    analise.DataConclusao = DateTime.Now;
                    Singleton<VsAnaliseDocumentacaoBLL>.Instance.Update(analise);
                }

                if (fiscalizacao != null)
                {
                    fiscalizacao.DataConclusao = DateTime.Now;
                    fiscalizacao.StatusFiscalizacao = 3;
                    Singleton<VsFiscalizacaoBLL>.Instance.Update(fiscalizacao);
                }

                if (lancamentos != null)
                {
                    foreach (var item in lancamentos)
                    {
                        item.LancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(2);
                        item.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(4);
                        Singleton<LancamentoSiatuBLL>.Instance.Update(item);
                    }
                }

                if (alvara != null)
                {
                    alvara.Ativo = "N";
                    alvara.AlvaraSanitarioAtual = false;
                    Singleton<AlvaraSanitarioBLL>.Instance.Update(alvara);
                }
                else
                {
                    trans.Rollback();
                    return;
                }

                trans.Commit();
                Master.MostrarAvisoCallback("Processo cancelado com sucesso.", cbCancelarProc);

            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                Master.MostrarAvisoCallback("Ocorreu um erro ao cancelar o processo. Token: " + tk, cbCancelarProc);
                trans.Rollback();
            }


        }
    }
}