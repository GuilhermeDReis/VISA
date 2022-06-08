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
using Visa.Pages.Coordenacao;
using FEESC.Componentes;
using FEESC.Model.BLL.Fluxo;
using System.Text;
using FEESC.Componentes.Log.Token;
using FEESC.Model.CDL.Fluxo;

namespace Visa.Pages.Fiscalizacao
{
    public partial class FiscalizacaoFiscal : System.Web.UI.Page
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
        private const string TITULO_GRID_PRINCIPAL = "Fiscalizações";

        #endregion

        #region Página

        protected void Page_Load(object sender, EventArgs e)
        {
            hfId.ClientInstanceName = ID_HIDDEN_FIELD_JS;

            if (IsCallback)
            {
                //Colocar aqui os métodos para atualizar os grids que estão em popups ou em detalhes do grid principal
            }

            OrigemFisc origem = (OrigemFisc)rbpFiltro.Value;
            FSqlDataSource1.SelectCommand = Singleton<VsFiscalizacaoBLL>.Instance.SqlRetornaListaPorFiscal(
                cbxBairros.Value != null ? (int)cbxBairros.Value : 0,
                origem);
            //cbFinalizados.Checked,
            //dtInicio.Date,
            //dtFim.Date);

            gridPrincipal.DataBind();

            if (hfGridList.Contains("list") && hfGridList.Get("list") != null)
                gvAtosAlvara.DataSource = RetornaListAtosPorListaString((string)hfGridList.Get("list"));

            gvAtosAlvara.DataBind();

            if (gridPrincipal.DetailRows.VisibleCount > 0)
                PreencheGridContatos();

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

            var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
            var objeto = fiscSetor.Fiscalizacao;

            if (objeto == null)
                return;

            var label = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "lbSetores") as ASPxLabel;

            var setores = Singleton<VsFiscalizacaoSetorBLL>.Instance.RetornaFiscSetoresAtuaisDaFiscalizacao(objeto.Id);
            if (setores.Count <= 1)
            {
                label.Visible = false;
            }
            else
            {
                StringBuilder builder = new StringBuilder();
                foreach (var setor in setores)
                {
                    if (builder.Length > 0)
                        builder.Append(", ");
                    else
                        builder.Append(label.Text);
                    builder.Append(setor.Setor.Descricao);
                }
                label.Text = builder.ToString();
            }

            if (fiscSetor.AnaliseAnterior != null)
            {
                var lbUser = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "lbUserObs") as ASPxLabel;
                var lbDataDef = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "lbDataDef") as ASPxLabel;
                var memoObsDef = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "memoObsDef") as ASPxMemo;
                var lbObsDef = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "lbObsDef") as ASPxLabel;
                lbUser.ClientVisible = true;
                lbDataDef.ClientVisible = true;
                lbObsDef.ClientVisible = true;
                memoObsDef.ClientVisible = true;
                if (fiscSetor.AnaliseAnterior.UsuarioDeferimento != null)
                    lbUser.Text += fiscSetor.AnaliseAnterior.UsuarioDeferimento.Nome;
                if (fiscSetor.AnaliseAnterior.DataDeferimento != null)
                    lbDataDef.Text += fiscSetor.AnaliseAnterior.DataDeferimento;
                memoObsDef.Text = fiscSetor.Observacao;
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

        protected void odsSubPrincipal_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
            {
                var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
                e.InputParameters["idFisc"] = fiscSetor.Fiscalizacao.Id;
            }
        }

        protected void odsExigencia_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfAutoIntima.Contains("idIntimacao") && hfAutoIntima.Get("idIntimacao") != null)
                e.InputParameters["idIntimacao"] = int.Parse(hfAutoIntima.Get("idIntimacao").ToString());
        }

        protected void gvExigencia_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {
            e.NewValues.Add("Ordem", 0);
            e.NewValues.Add("AutoIntimacao", Singleton<AutoIntimacaoBLL>.Instance.SelectByKey(int.Parse(hfAutoIntima.Get("idIntimacao").ToString())));
        }

        protected void odsIrregularidade_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfAutoIntima.Contains("idIntimacao") && hfAutoIntima.Get("idIntimacao") != null)
                e.InputParameters["idIntimacao"] = int.Parse(hfAutoIntima.Get("idIntimacao").ToString());
        }

        protected void gvIrregularidades_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {
            e.NewValues.Add("AutoIntimacao", Singleton<AutoIntimacaoBLL>.Instance.SelectByKey(int.Parse(hfAutoIntima.Get("idIntimacao").ToString())));
        }

        protected void gvExigencia_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            e.NewValues.Add("Ordem", 0);
            e.NewValues.Add("AutoIntimacao", Singleton<AutoIntimacaoBLL>.Instance.SelectByKey(int.Parse(hfAutoIntima.Get("idIntimacao").ToString())));
        }

        protected void gvIrregularidades_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            e.NewValues.Add("AutoIntimacao", Singleton<AutoIntimacaoBLL>.Instance.SelectByKey(int.Parse(hfAutoIntima.Get("idIntimacao").ToString())));
        }

        protected void gvExigencia_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvExigencia.DataBind();
        }

        protected void gvIrregularidades_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvIrregularidades.DataBind();
        }

        protected void cbpOcorrencia_Callback(object sender, CallbackEventArgsBase e)
        {
            var gvSubPrincipal = gridPrincipal.FindDetailRowTemplateControl(int.Parse(hfId.Get("visibleIndex").ToString()), "gvSubPrincipal") as ASPxGridView;

            var ocorrencia = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.SelectByKey(gvSubPrincipal.GetRowValues(int.Parse(hfId.Get("vbIndex").ToString()), "Id"));

            if (gvSubPrincipal == null || ocorrencia == null)
                return;

            hfOcorren.Set("IdOcorrencia", ocorrencia.Id);
            memoObs.Value = ocorrencia.Observacao;


        }

        protected void cbpAvisoVerbal_Callback(object sender, CallbackEventArgsBase e)
        {
            var avisoVerb = Singleton<AvisoVerbalBLL>.Instance.RetornaPorIdOcorren(int.Parse(hfOcorren.Get("IdOcorrencia").ToString()));
            if (avisoVerb != null)
            {
                hfAvisoVerb.Set("idAvisoVerb", avisoVerb.Id);
                dtRetorno.Value = avisoVerb.DataRetorno;
                memoAvisoVerbal.Value = avisoVerb.Observacao;
            }
        }

        protected void cbpAutoInfra_Callback(object sender, CallbackEventArgsBase e)
        {
            var autoInfra = Singleton<AutoInfracaoBLL>.Instance.RetornaAuntoInfraPorOcorren(int.Parse(hfOcorren.Get("IdOcorrencia").ToString()));

            if (autoInfra != null)
            {
                hfAutoInfra.Set("idInfracao", autoInfra.Id);
                tbNumInfra.Text = (autoInfra.Exercicio == null) ? autoInfra.NumeroInfracao.ToString()
                                                                : autoInfra.Numero + "/" + autoInfra.Exercicio;

                tbNumInfra.Enabled = (autoInfra.Exercicio == null);
                dtInfra.Value = autoInfra.DataInfracao;
                memoObsInfra.Value = autoInfra.Observacao;
                memoEnquadramento.Value = autoInfra.Enquadramento;
            }
        }

        protected void cbpAutoInti_Callback(object sender, CallbackEventArgsBase e)
        {
            var autoIntima = Singleton<AutoIntimacaoBLL>.Instance.RetornaAutoIntimaPorIdOcorren(int.Parse(hfOcorren.Get("IdOcorrencia").ToString()));

            if (autoIntima != null)
            {
                hfAutoIntima.Set("idIntimacao", autoIntima.Id);
                tbNumInt.Text = (autoIntima.Exercicio == null) ? autoIntima.NumeroIntimacao.ToString()
                                                               : autoIntima.Numero + "/" + autoIntima.Exercicio;

                tbNumInt.Enabled = (autoIntima.Exercicio == null);
                dtIntimacao.Value = autoIntima.DataIntimacao;
                dtIntRetorno.Value = autoIntima.DataRetorno;
                memoIntEnquadra.Value = autoIntima.Observacao;
                gvExigencia.ClientVisible = true;
                gvIrregularidades.ClientVisible = true;
                hlAddIrregularidade.ClientVisible = true;
                hlAddExigencia.ClientVisible = true;
                gvExigencia.DataBind();
                gvIrregularidades.DataBind();
            }

        }

        protected void cbGravar_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (memoObs.Text.Length > 1000)
            {
                e.Result = "error 1";
                return;
            }

            ITransaction trans = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                FiscalizacaoOcorrenciaCDL fiscOcorrencia;
                if (hfOcorren.Contains("IdOcorrencia") && hfOcorren.Get("IdOcorrencia") != null)
                {
                    fiscOcorrencia = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.SelectByKey(int.Parse(hfOcorren.Get("IdOcorrencia").ToString()));
                }
                else
                {
                    fiscOcorrencia = new FiscalizacaoOcorrenciaCDL();
                    fiscOcorrencia.DataCriacao = DateTime.Now;
                }

                SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));
                var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
                VsFiscalizacaoCDL fiscalizacao = fiscSetor.Fiscalizacao;

                ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectByKey(fiscalizacao.Processo);
                ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(proc.ChaveErpProtocolo);
                SisUsuarioCDL usuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();

                if (processoERP != null)
                    Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoERP(processoERP.Exercicio.ToString(),
                                     processoERP.Numero,
                                     int.Parse(processoERP.TipoProtocolo),
                                     int.Parse(processoERP.DepartamentoOrigem),
                                     int.Parse(processoERP.DepartamentoDestino),
                                     0, 0, 0, null, "14", 0, DateTime.Today, memoObs.Text, DateTime.Today, int.Parse(usuario.IdUsuarioSiatu));

                fiscOcorrencia.Fiscal = fiscal;
                fiscOcorrencia.Fiscalizacao = fiscalizacao;
                fiscOcorrencia.DataFiscalizacao = fiscalizacao.DataFiscalizacao;
                fiscOcorrencia.Observacao = memoObs.Text;

                Singleton<FiscalizacaoOcorrenciaBLL>.Instance.InsertOrUpdate(fiscOcorrencia);

                trans.Commit();
                //hfOcorren.Set("IdOcorrencia", fiscOcorrencia.Id);
                e.Result = fiscOcorrencia.Id.ToString();
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao gravar a ocorrência. Erro: " + tk.Token + ".", cbGravar);
                e.Result = "error";
            }
        }

        protected void cbAvisoVerb_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (memoAvisoVerbal.Text.Length > 1000)
            {
                e.Result = "error";
                return;
            }

            ITransaction trans = Singleton<AvisoVerbalBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                AvisoVerbalCDL aviso;

                if (hfAvisoVerb.Contains("idAvisoVerb") && hfAvisoVerb.Get("idAvisoVerb") != null)
                {
                    aviso = Singleton<AvisoVerbalBLL>.Instance.SelectByKey(int.Parse(hfAvisoVerb.Get("idAvisoVerb").ToString()));
                }
                else
                    aviso = new AvisoVerbalCDL();

                SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));
                int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
                AlvaraSanitarioCDL alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);

                aviso.DataRetorno = dtRetorno.Date;
                aviso.FiscalizacaoOcorrencia = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.SelectByKey(int.Parse(hfOcorren.Get("IdOcorrencia").ToString()));
                aviso.Observacao = memoAvisoVerbal.Text;
                aviso.Fiscal = fiscal;
                aviso.Pessoa = alv.Pessoa;

                Singleton<AvisoVerbalBLL>.Instance.InsertOrUpdate(aviso);

                trans.Commit();

                //hfAvisoVerb.Set("idAvisoVerb", aviso.Id);
                e.Result = aviso.Id.ToString();
                popupAvisoVerbal.ShowOnPageLoad = false;
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao gravar o aviso verbal. Erro: " + tk.Token + ".", cbAvisoVerb);
            }
        }

        protected void cbAutoInfra_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (memoEnquadramento.Text.Length > 1000)
            {
                e.Result = "error 01";
                return;
            }
            if (memoObsInfra.Text.Length > 1000)
            {
                e.Result = "error 02";
                return;
            }

            ITransaction trans = Singleton<AutoInfracaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                AutoInfracaoCDL infra;
                if (hfAutoInfra.Contains("idInfracao") && hfAutoInfra.Get("idInfracao") != null)
                    infra = Singleton<AutoInfracaoBLL>.Instance.SelectByKey(int.Parse(hfAutoInfra.Get("idInfracao").ToString()));
                else
                    infra = new AutoInfracaoCDL();

                SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));
                int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
                AlvaraSanitarioCDL alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);

                infra.DataInfracao = dtInfra.Date;
                infra.Enquadramento = memoEnquadramento.Text;
                infra.Pessoa = alv.Pessoa;
                infra.FiscalizacaoOcorrencia = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.SelectByKey(int.Parse(hfOcorren.Get("IdOcorrencia").ToString()));
                if (tbNumInfra.Text == null || tbNumInfra.Text == String.Empty)
                {
                    int numero = Singleton<AutoInfracaoBLL>.Instance.RetornaProximoNumero();
                    infra.Numero = numero;
                    infra.NumeroInfracao = numero;
                    infra.Exercicio = DateTime.Now.Year;
                }
                else
                {
                    int numeroInfracao;
                    if (int.TryParse(tbNumInfra.Text, out numeroInfracao))
                    {
                        infra.NumeroInfracao = numeroInfracao;
                    }
                }

                infra.Observacao = memoObsInfra.Text;
                infra.Origem = 0;
                infra.Fiscal = fiscal;

                Singleton<AutoInfracaoBLL>.Instance.InsertOrUpdate(infra);

                ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectByKey(alv.Processo.Id);
                ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(proc.ChaveErpProtocolo);
                SisUsuarioCDL usuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();

                if (processoERP != null)
                    Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoERP(processoERP.Exercicio.ToString(),
                                     processoERP.Numero,
                                     int.Parse(processoERP.TipoProtocolo),
                                     int.Parse(processoERP.DepartamentoOrigem),
                                     int.Parse(processoERP.DepartamentoDestino),
                                     0, 0, 0, null, "14", 0, DateTime.Today, (infra.FiscalizacaoOcorrencia.Observacao + "Numero do auto de infração: " + infra.NumeroInfracao).Substring(0, 4000), DateTime.Today, int.Parse(usuario.IdUsuarioSiatu));

                trans.Commit();

                // hfAutoInfra.Set("idInfracao", infra.Id);
                e.Result = infra.Id.ToString();
                popupAddAutoInfra.ShowOnPageLoad = false;
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao gravar o auto de infração. Erro: " + tk.Token + ".", cbAutoInfra);
            }
        }

        protected void cbAutoIntima_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (memoIntEnquadra.Text.Length > 1000)
            {
                e.Result = "error";
                return;
            }

            ITransaction trans = Singleton<AutoIntimacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                AutoIntimacaoCDL intimacao;

                if (hfAutoIntima.Contains("idIntimacao") && hfAutoIntima.Get("idIntimacao") != null)
                    intimacao = Singleton<AutoIntimacaoBLL>.Instance.SelectByKey(int.Parse(hfAutoIntima.Get("idIntimacao").ToString()));
                else
                    intimacao = new AutoIntimacaoCDL();

                SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));
                int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
                AlvaraSanitarioCDL alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);

                intimacao.DataIntimacao = dtIntimacao.Date;
                intimacao.DataRetorno = dtIntRetorno.Date;
                intimacao.Observacao = memoIntEnquadra.Text;
                intimacao.Origem = 0;
                intimacao.Pessoa = alv.Pessoa;
                int numero = 0;
                if (tbNumInt.Text == null || tbNumInt.Text == String.Empty)
                {
                    numero = Singleton<AutoIntimacaoBLL>.Instance.RetornaProximoNumero();
                    intimacao.NumeroIntimacao = numero;
                    intimacao.Numero = numero;
                    intimacao.Exercicio = DateTime.Now.Year;
                }
                else
                {
                    int numeroIntimacao;
                    if (int.TryParse(tbNumInt.Text, out numeroIntimacao))
                    {
                        intimacao.NumeroIntimacao = numeroIntimacao;
                    }
                }

                intimacao.FiscalizacaoOcorrencia = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.SelectByKey(int.Parse(hfOcorren.Get("IdOcorrencia").ToString()));
                intimacao.Fiscal = fiscal;

                Singleton<AutoIntimacaoBLL>.Instance.InsertOrUpdate(intimacao);

                //hfAutoIntima.Set("idIntimacao", intimacao.Id);
                String numeroIntimacaoStr = intimacao.NumeroIntimacao.ToString();
                if (intimacao.Exercicio != null)
                    numeroIntimacaoStr = intimacao.Numero + "/" + intimacao.Exercicio;

                e.Result = intimacao.Id.ToString() + "," + numeroIntimacaoStr;

                tbNumInfra.Enabled = (intimacao.Exercicio == null);
                gvIrregularidades.ClientVisible = true;
                gvExigencia.ClientVisible = true;
                hlAddExigencia.ClientVisible = true;
                hlAddIrregularidade.ClientVisible = true;

                ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(alv.Processo.ChaveErpProtocolo);
                Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(alv.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), int.Parse(processoERP.DepartamentoDestino), intimacao.FiscalizacaoOcorrencia.Observacao + " Numero do auto de intimação: " + intimacao.NumeroIntimacao + " Prazo: " + intimacao.DataRetorno);

                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao gravar o auto de intimação. Erro: " + tk.Token + ".", cbAutoIntim);
            }
        }

        protected void gvAtosAlvara_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvAtosAlvara.CancelEdit();

            if (hfGridList.Contains("list") && hfGridList.Get("list") != null)
                gvAtosAlvara.DataSource = RetornaListAtosPorListaString((string)hfGridList.Get("list"));
            else
                gvAtosAlvara.DataSource = null;

            gvAtosAlvara.DataBind();
        }

        protected void odsAtosAlvara_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
            {
                int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
                e.InputParameters["idAlvara"] = idAlv;
            }
        }

        protected void gvDadosContato_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            PreencheGridContatos();
        }

        public void PreencheGridContatos()
        {
            var lista = new List<PessoaContato>();

            if (!hfId.Contains("visibleIndex"))
                return;

            int visibleIndex = int.Parse(hfId["visibleIndex"].ToString());

            if (gridPrincipal.GetRowValues(visibleIndex, "ID_ALVARA_SANITARIO") == null)
                return;

            var idAlv = int.Parse(gridPrincipal.GetRowValues(visibleIndex, "ID_ALVARA_SANITARIO").ToString());
            var alvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);

            lista.Add(new PessoaContato { TipoContato = "Requerente", Nome = alvaraSanitario.Pessoa.Nome, Telefones = alvaraSanitario.Pessoa.Telefone, Email = alvaraSanitario.Pessoa.Email });

            var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(alvaraSanitario.Pessoa.Id);

            if (idContador > 0)
            {
                var contador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador);
                lista.Add(new PessoaContato { TipoContato = "Contador", Nome = contador.Nome, Telefones = contador.Telefone, Email = contador.Email });
            }

            gvDadosContato.DataSource = lista;
            gvDadosContato.DataBind();
        }

        protected void gridPrincipal_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.Name == "CpfCnpj")
            {
                var cpfCnpj = gridPrincipal.GetRowValues(e.ListSourceRowIndex, "CPF_CNPJ");

                if (cpfCnpj == null || string.IsNullOrEmpty(cpfCnpj.ToString()))
                {
                    e.Value = "";
                    return;
                }

                if (cpfCnpj.ToString().Length == 11)
                    e.Value = string.Format(@"{0:000\.000\.000\-00}", long.Parse(cpfCnpj.ToString()));
                else
                    e.Value = string.Format(@"{0:00\.000\.000\/0000\-00}", long.Parse(cpfCnpj.ToString()));
            }
        }

        //protected void btPesquisar_Click1(object sender, EventArgs e)
        //{
        //    gridPrincipal.DataBind();
        //}

        protected void cbAtos_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            ITransaction trans = Singleton<AlvaraSanitarioAtoBLL>.Instance.CurrentSession.BeginTransaction();

            var list = RetornaListAtosPorListaString(hfGridList.Get("list").ToString());

            try
            {
                for (int i = 0; i < list.Count; i++)
                {
                    Singleton<AlvaraSanitarioAtoBLL>.Instance.InsertOrUpdate(list[i]);
                }

                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao gravar os atos. Erro: " + tk.Token + ".", cbAtos);
            }
        }

        protected void cbSetVis_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var glAtos = gvAtosAlvara.FindEditFormTemplateControl("glAtos") as ASPxGridLookup;

            var objAto = Singleton<AtoBLL>.Instance.SelectByKey(int.Parse(glAtos.Value.ToString()));

            e.Result = objAto.RequerQtdade ? "true" : "false";
        }

        protected void hfGridList_CustomCallback(object sender, CallbackEventArgsBase e)
        {
            GetListAtos();
        }

        public void GetListAtos()
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null && gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO") != null)
            {
                int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
                var list = Singleton<AlvaraSanitarioAtoBLL>.Instance.RetornaAtosDoAlvara(idAlv);
                hfGridList.Set("list", TransformaListAto(list));
            }
        }

        public string TransformaListAto(IList<AlvaraSanitarioAtoCDL> listaAtos)
        {
            string list = "";

            for (int i = 0; i < listaAtos.Count; i++)
            {
                String strAto = listaAtos[i].AlvaraSanitario.Id + "," +
                                listaAtos[i].Ato.Id + "," +
                                listaAtos[i].Status + "," +
                                listaAtos[i].Qtde;

                if (!String.IsNullOrEmpty(listaAtos[i].Id.ToString()))
                {
                    strAto += "," + listaAtos[i].Id;
                }

                if (i == 0)
                    list = strAto;
                else
                    list += ";" + strAto;
            }

            return list;
        }

        public IList<AlvaraSanitarioAtoCDL> RetornaListAtosPorListaString(string listValores)
        {
            var list = new List<AlvaraSanitarioAtoCDL>();

            string[] obj = listValores.Split(';');

            for (int i = 0; i < obj.Length; i++)
            {
                string[] val = obj[i].Split(',');

                var objAto = new AlvaraSanitarioAtoCDL();
                objAto.AlvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(val[0]));
                objAto.Ato = Singleton<AtoBLL>.Instance.SelectByKey(int.Parse(val[1]));
                objAto.Status = int.Parse(val[2]);
                objAto.Qtde = int.Parse(val[3]);
                if (val.Length > 4 && !String.IsNullOrEmpty(val[4]) && val[4] != null)
                    objAto.Id = int.Parse(val[4]);

                list.Add(objAto);
            }

            return list;

        }

        protected void btnGravarAto_Click(object sender, EventArgs e)
        {
            var list = RetornaListAtosPorListaString((string)hfGridList.Get("list"));
            var glAtos = gvAtosAlvara.FindEditFormTemplateControl("glAtos") as ASPxGridLookup;
            var txQtd = gvAtosAlvara.FindEditFormTemplateControl("txQtde") as ASPxTextBox;
            var objAto = new AlvaraSanitarioAtoCDL();

            objAto.AlvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString()));
            objAto.Ato = Singleton<AtoBLL>.Instance.SelectByKey(glAtos.Value);
            objAto.Status = 2;
            objAto.Qtde = txQtd.Text != null && txQtd.Text != "" ? int.Parse(txQtd.Text) : 0;

            list.Add(objAto);

            hfGridList.Set("list", TransformaListAto(list));
            gvAtosAlvara.DataBind();
        }

        protected void cbGravarAto_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            bool edit = gvAtosAlvara.EditingRowVisibleIndex >= 0;
            var list = (string)hfGridList.Get("list");
            var glAtos = gvAtosAlvara.FindEditFormTemplateControl("glAtos") as ASPxGridLookup;
            var txQtd = gvAtosAlvara.FindEditFormTemplateControl("txQtde") as ASPxTextBox;
            var alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString()));
            var ato = Singleton<AtoBLL>.Instance.SelectByKey(glAtos.Value);
            var pessoaPj = Singleton<AtoBLL>.Instance.retornaAtosPessoaJuridica(alv.Pessoa.Id);
            var pessoaPf = Singleton<AtoBLL>.Instance.SelectAtoByPF();
            var lista = RetornaListAtosPorListaString(hfGridList.Get("list").ToString());
            var pessoa = pessoaPj != null ? pessoaPj : pessoaPf;
            bool possuiAto = pessoa.Contains(ato);

            if (!possuiAto)
            {
                e.Result = "error 1";
                return;
            }

            if (!edit)
            {
                for (int j = 0; j < lista.Count; j++)
                {
                    if (ato.Codigo == lista[j].Ato.Codigo && lista[j].Status <= 2)
                    {
                        e.Result = "error 2";
                        return;
                    }
                    else if (ato.Codigo == lista[j].Ato.Codigo && lista[j].Status == 3)
                    {
                        lista[j].Status = 2;
                        e.Result = TransformaListAto(lista);
                        return;
                    }
                }

                String objAto = "";

                objAto += Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString())).Id;
                objAto += "," + Singleton<AtoBLL>.Instance.SelectByKey(glAtos.Value).Id;
                objAto += "," + 2;
                objAto += txQtd.Text != null && txQtd.Text != "" ? "," + int.Parse(txQtd.Text) : "," + 0;

                list += ";" + objAto;

                e.Result = list;
                return;
            }
            else
            {
                int index = -1;
                for (int i = 0; i < lista.Count; i++)
                {
                    if (ato.Codigo == lista[i].Ato.Codigo)
                        index = i;
                }
                lista[index].Qtde = int.Parse(txQtd.Text);
                e.Result = TransformaListAto(lista);
            }
        }

        protected void cbAcao_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            string[] dados = e.Parameter.Split(',');
            int indexList = -1;

            var ato = Singleton<AtoBLL>.Instance.SelectByKey(int.Parse(gvAtosAlvara.GetRowValues(int.Parse(dados[0]), "Ato.Id").ToString()));
            var list = RetornaListAtosPorListaString(hfGridList.Get("list").ToString());

            for (int i = 0; i < list.Count; i++)
            {
                if (ato.Codigo == list[i].Ato.Codigo)
                    indexList = i;
            }

            if (indexList > -1)
            {
                if (dados[1] == "btnInativar" && list[indexList].Status != 3)
                {
                    list[indexList].Status = 3;
                }
                else if (dados[1] == "btnAtivar" && list[indexList].Status > 2)
                {
                    list[indexList].Status = 2;
                }
                else if (dados[1] == "btnEdit" && list[indexList].Qtde > 0)
                {
                    e.Result = "2/" + dados[0];
                    return;
                }
            }

            e.Result = "1/" + TransformaListAto(list);
            return;
        }

        protected void cbEdit_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (gvAtosAlvara.EditingRowVisibleIndex >= 0)
            {
                var glAtos = gvAtosAlvara.FindEditFormTemplateControl("glAtos") as ASPxGridLookup;
                var txQtd = gvAtosAlvara.FindEditFormTemplateControl("txQtde") as ASPxTextBox;
                var ato = Singleton<AtoBLL>.Instance.SelectByKey(int.Parse(gvAtosAlvara.GetRowValues(gvAtosAlvara.EditingRowVisibleIndex, "Ato.Id").ToString()));
                var list = RetornaListAtosPorListaString(hfGridList.Get("list").ToString());
                int ind = -1;

                for (int i = 0; i < list.Count; i++)
                {
                    if (ato.Codigo == list[i].Ato.Codigo)
                        ind = i;
                }
                e.Result = ato.Id + ";" + list[ind].Qtde;
                return;
            }

            e.Result = "false";
        }

        protected void cbConcluir_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (memoParecer.Text.Length > 4000)
            {
                Master.MostrarAvisoCallback("O campo parecer contém mais de 4000 caracteres.", gridPrincipal);
                return;
            }

            var alv = new AlvaraSanitarioCDL();
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
            {
                int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
                alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);
            }

            var listAtos = Singleton<AlvaraSanitarioAtoBLL>.Instance.RetornaAtosAtivosAlvara(alv.Id);

            if (listAtos == null)
            {
                Master.MostrarAvisoCallback("Não existe nenhum ato ativo no alvará. Adicione ou ative um ato através da opção “Adicionar/Remover atos do alvará”.", cbConcluir);
                return;
            }



            var gvSubPrincipal = gridPrincipal.FindDetailRowTemplateControl(int.Parse(hfId.Get("visibleIndex").ToString()), "gvSubPrincipal") as ASPxGridView;

            if (gvSubPrincipal != null && gvSubPrincipal.VisibleRowCount == 0)
            {
                Master.MostrarAvisoCallback("Para concluir uma fiscalização, é necessário no mínimo uma ocorrência.", gridPrincipal);
                return;
            }

            ITransaction trans = Singleton<FiscalizacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                VsFiscalizacaoSetorCDL fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));

                fiscSetor.DataParecer = DateTime.Now;
                fiscSetor.Deferido = (int)cbEstado.Value == 0 ? DeferidoFisc.Deferido : DeferidoFisc.Indeferido;
                fiscSetor.Parecer = memoParecer.Text;
                fiscSetor.Status = StatusFisc.AguardandoAprovacaoDoCoordenador;
                SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));
                fiscSetor.FiscalParecer = fiscal;
                fiscSetor.DataConclusao = DateTime.Now;

                Singleton<VsFiscalizacaoSetorBLL>.Instance.Update(fiscSetor);

                var listFisc = gvFiscaisSetor.GetSelectedFieldValues("Fiscal.Id");
                foreach(var item in listFisc)
                {
                    var fiscParecer = new VsFiscalizacaoParecerFiscalCDL();
                    fiscParecer.Fiscal = Singleton<FiscalBLL>.Instance.SelectByKey(Convert.ToInt32(item));
                    fiscParecer.FiscalizacaoSetor = fiscSetor;
                    Singleton<VsFiscalizacaoParecerFiscalBLL>.Instance.Insert(fiscParecer);
                }

                ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(alv.Processo.ChaveErpProtocolo);
                Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(alv.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), int.Parse(processoERP.DepartamentoDestino), fiscSetor.Deferido.ToString() + " encaminhado para a coordenação do setor: " + fiscSetor.Setor.Descricao);

                trans.Commit();
                e.Result = "";
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao concluir a fiscalização. Erro: " + tk.Token + ".", cbConcluir);
            }
        }

        protected void gridPrincipal_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gridPrincipal.DataBind();
        }

        protected void odsFiscais_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
            {
                var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
                e.InputParameters["idFiscSetor"] = fiscSetor.Id;
            }
        }

        protected void gvFiscaisSetor_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvFiscaisSetor.DataBind();
        }

        protected void cbpDef_Callback(object sender, CallbackEventArgsBase e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
            {
                var cbpDef = gridPrincipal.FindDetailRowTemplateControl(int.Parse(hfId.Get("visibleIndex").ToString()), "cbpDef") as ASPxCallbackPanel;
                var lbUser = cbpDef.FindControl("lbUserDef") as ASPxLabel;
                var lbDataDef = cbpDef.FindControl("lbDataDef") as ASPxLabel;
                var memoObsDef = cbpDef.FindControl("memoObsDef") as ASPxMemo;

                var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));

                lbUser.Text += fiscSetor.AnaliseAnterior.UsuarioDeferimento.Nome;
                lbDataDef.Text += fiscSetor.AnaliseAnterior.DataDeferimento;
                memoObsDef.Text = fiscSetor.AnaliseAnterior.Observacao;
            }
        }

        protected void cbFiscFiscal_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            int userAdd = int.Parse(cbxFiscalEnc.Value.ToString());
            bool exist = false;

            for (int i = 0; i < gvFiscaisSetor.VisibleRowCount; i++)
            {
                if (userAdd == int.Parse(gvFiscaisSetor.GetRowValues(i, "Fiscal.Id").ToString()))
                {
                    exist = true;
                }
            }

            if (exist)
            {
                e.Result = "error";
                return;
            }

            ITransaction trans = Singleton<VsFiscalizacaoParecerFiscalBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                var fiscParecer = new VsFiscalizacaoParecerFiscalCDL();
                fiscParecer.Fiscal = Singleton<FiscalBLL>.Instance.SelectByKey(int.Parse(cbxFiscalEnc.Value.ToString()));
                var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
                fiscParecer.FiscalizacaoSetor = fiscSetor;
                Singleton<VsFiscalizacaoParecerFiscalBLL>.Instance.Insert(fiscParecer);

                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao gravar o fiscal. Erro: " + tk.Token + ".", cbFiscFiscal);
                e.Result = "fail";
            }
        }

        protected void cbxFiscalEnc_Callback(object sender, CallbackEventArgsBase e)
        {
            cbxFiscalEnc.DataBind();
        }

        //protected void odsFiscalEnc_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        //{
        //    if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
        //    {
        //        var fisc = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
        //        e.InputParameters["idSetor"] = fisc.Setor.Id;
        //    }
        //}

        protected void cbAddFiscLogado_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var userAdd = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu.ToString()));
            var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));

            bool exist = false;

            var list = Singleton<VsFiscalizacaoParecerFiscalBLL>.Instance.RetornaListaPorFiscalizacaoSetor(fiscSetor.Id);

            foreach (var item in list)
            {
                if (item.Fiscal.Id == userAdd.Id)
                    exist = true;
            }

            if (exist)
            {
                return;
            }

            ITransaction trans = Singleton<VsFiscalizacaoParecerFiscalBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                var fiscParecer = new VsFiscalizacaoParecerFiscalCDL();
                fiscParecer.Fiscal = userAdd;
                fiscParecer.FiscalizacaoSetor = fiscSetor;
                Singleton<VsFiscalizacaoParecerFiscalBLL>.Instance.Insert(fiscParecer);

                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao gravar o fiscal. Erro: " + tk.Token + ".", cbFiscFiscal);
                e.Result = "fail";
            }
        }

        protected void gvFiscaisSetor_RowDeleting(object sender, DevExpress.Web.Data.ASPxDataDeletingEventArgs e)
        {
            var user = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu.ToString()));
            if (e.Values[2].ToString() == user.Id.ToString())
            {
                Master.MostrarAvisoCallback("Não é permitido excluir o fiscal que está escrevendo o parecer.", sender as ASPxGridView);
                e.Cancel = true;
            }
        }

        public bool RetornaSePodeEditarOcorrencia(int index)
        {
            var fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu));
            var gvSubPrincipal = gridPrincipal.FindDetailRowTemplateControl(int.Parse(hfId.Get("visibleIndex").ToString()), "gvSubPrincipal") as ASPxGridView;

            if (gvSubPrincipal == null)
                return false;

            var ocorrencia = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.SelectByKey(gvSubPrincipal.GetRowValues(index, "Id"));

            if (ocorrencia == null)
                return false;

            var listOCorrencias = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.RetornaListaOcorrenPorFiscalizacao(ocorrencia.Fiscalizacao.Id);

            var maxId = listOCorrencias.Max(obj => obj.Id);

            if (ocorrencia.Id == maxId && ocorrencia.Fiscal == fiscal)
            {
                return true;
            }
            else
                return false;
        }

        protected void memoObs_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                memoObs.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void btnGravarOcorrencia_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                btnGravarOcorrencia.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void dtRetorno_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                dtRetorno.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void memoAvisoVerbal_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                memoAvisoVerbal.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void gravarAvisoVerbal_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                gravarAvisoVerbal.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void tbNumInfra_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                tbNumInfra.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void dtInfra_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                dtInfra.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void memoObsInfra_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                memoObsInfra.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void memoEnquadramento_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                memoEnquadramento.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void btnGravarInfra_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                btnGravarInfra.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void btnGravarInt_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                btnGravarInt.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void memoIntEnquadra_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                memoIntEnquadra.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void tbNumInt_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                tbNumInt.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void dtIntimacao_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                dtIntimacao.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void dtIntRetorno_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                dtIntRetorno.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void cbImpCapa_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
            {
                var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
                Session["idProcesso"] = fiscSetor.Fiscalizacao.Processo.Id;
                ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/EmissaoAlvara/EmissaoCapaProc.aspx");
            }
        }

        protected void cbDownloadArq_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var doc = Singleton<VsDocProcessoUploadBLL>.Instance.GetUltimoUploadDocumentoProcesso(Convert.ToInt32(gvDocumentos.GetRowValues(Convert.ToInt32(e.Parameter), "Id")));
            if (doc != null)
            {
                byte[] arquivo = null;

                var procFile = Singleton<VsDocProcessoUploadBLL>.Instance.SelectByKey(doc.Id);
                if (procFile.Arquivo != null)
                    arquivo = procFile.Arquivo.Arquivo;

                if (arquivo == null)
                    Master.MostrarAvisoCallback("O arquivo parece estar corrompido. É necessário indeferir a análise de documentos e solicitar o reenvio do arquivo.", cbDownloadArq);
                else
                    ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/Alvara/DocumentosPendentes/BaixarArquivo.aspx?id=" + doc.Id);
            }
        }

        protected void gvDocumentos_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvDocumentos.DataBind();
        }

        protected void gvDocumentos_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "DescDoc")
            {
                var docProc = Singleton<VsDocProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(gvDocumentos.GetRowValues(e.ListSourceRowIndex, "Id")));
                var doc = Singleton<DocumentoBLL>.Instance.SelectByKey(docProc.IdDocumento);
                e.Value = doc.Descricao;
            }
            else if (e.Column.FieldName == "StatusDoc")
            {
                var doc = Singleton<VsDocProcessoUploadBLL>.Instance.GetUltimoUploadDocumentoProcesso(Convert.ToInt32(gvDocumentos.GetRowValues(e.ListSourceRowIndex, "Id")));
                if (doc == null)
                    e.Value = "Arquivo não Enviado";
                else if (!doc.Deferido && String.IsNullOrEmpty(doc.Descricao_deferido))
                    e.Value = "Em Análise";
                else if (!doc.Deferido && !String.IsNullOrEmpty(doc.Descricao_deferido))
                    e.Value = "Indeferido";
                else if (doc.Deferido)
                    e.Value = "Deferido";
            }
            else if (e.Column.FieldName == "DataEnv")
            {
                var doc = Singleton<VsDocProcessoUploadBLL>.Instance.GetUltimoUploadDocumentoProcesso(Convert.ToInt32(gvDocumentos.GetRowValues(e.ListSourceRowIndex, "Id")));
                if (doc != null)
                    e.Value = doc.Data_recebimento;
            }
        }

        protected void gvDocumentos_Load(object sender, EventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null && gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID") != null)
            {
                var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
                gvDocumentos.DataSource = Singleton<VsDocProcessoBLL>.Instance.RetornaListaDocumentosProcesso(fiscSetor.Fiscalizacao.Processo.Id);
            }
        }

        protected void memoParecer_Init(object sender, EventArgs e)
        {
            var memo = sender as ASPxMemo;
            var container = memo.NamingContainer as GridViewDetailRowTemplateContainer;
            memo.Text = gvFiscSetorAnt.GetRowValues(container.VisibleIndex, "Parecer").ToString();
        }

        protected void odsFiscSetorAnt_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
            {
                var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
                e.InputParameters["idFisc"] = fiscSetor.Fiscalizacao.Id;
                e.InputParameters["idSetor"] = fiscSetor.Setor.Id;
            }
        }

        protected void gvFiscSetorAnt_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvFiscSetorAnt.DataBind();
        }

    }
}