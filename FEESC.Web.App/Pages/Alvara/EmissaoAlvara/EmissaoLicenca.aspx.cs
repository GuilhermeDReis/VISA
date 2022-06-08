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
using FEESC.View.Generico.Display;
using System.IO;
using Visa.Pages.Coordenacao;
using FEESC.Model.BLL;
using NHibernate;
using FEESC.Model.BLL.Fluxo;
using FEESC.Componentes.Log.Token;

namespace Visa.Pages.Alvara.EmissaoMultAlvara
{
    public partial class EmissaoLicenca : System.Web.UI.Page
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

            //DateTime inicio = !(bool)cbEmitidos.Value || ((bool)cbEmitidos.Value && dtInicio.Value == null) ? new DateTime() : (DateTime)dtInicio.Value;
            //DateTime fim = !(bool)cbEmitidos.Value || ((bool)cbEmitidos.Value && dtFim.Value == null) ? new DateTime() : (DateTime)dtFim.Value;

            switch ((int)rbpFiltros.Value)
            {
                case 0:
                    FSqlDataSource1.SelectCommand = Singleton<LicencaTransporteBLL>.Instance.RetornaListaLicencasAguardandoAnalise(cbLicPagos.Checked);
                    cbLicPagos.ClientVisible = true;
                    break;
                case 1:
                    FSqlDataSource1.SelectCommand = Singleton<LicencaTransporteBLL>.Instance.RetornaListaLicencasAguardandoEmissao(cbLicPagos.Checked);
                    cbLicPagos.ClientVisible = true;
                    break;
                case 2:
                    FSqlDataSource1.SelectCommand = Singleton<LicencaTransporteBLL>.Instance.RetornaListaLicencasAguardandoAssinatura();
                    cbLicPagos.ClientVisible = false;
                    break;
                case 3:
                    FSqlDataSource1.SelectCommand = Singleton<LicencaTransporteBLL>.Instance.RetornaListaLicencasAguardandoRetirada();
                    cbLicPagos.ClientVisible = false;
                    break;
            }

            if (gridPrincipal.DetailRows.VisibleCount > 0)
                PreencheGridContatos();

            gridPrincipal.DataBind();
        }

        protected void lbTitulo_Init(object sender, EventArgs e)
        {
            (sender as ASPxLabel).Text = TITULO_GRID_PRINCIPAL;
        }

        #endregion

        #region Data Source

        #endregion

        #region Detalhe do grid principal

        protected void gridPrincipal_DetailRowExpandedChanged(object sender, DevExpress.Web.ASPxGridViewDetailRowEventArgs e)
        {
            if (!e.Expanded)
                return;

            gridPrincipal.DataBind();
            List<VsFiscalizacaoSetorCDL> lista = new List<VsFiscalizacaoSetorCDL>();

            var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_PROCESSO").ToString()));
            var fiscalizacao = Singleton<VsFiscalizacaoBLL>.Instance.SelectByProcesso(processo);
            if (fiscalizacao != null)
                lista = (List<VsFiscalizacaoSetorCDL>)Singleton<VsFiscalizacaoSetorBLL>.Instance.RetornaFiscSetoresAtuaisDaFiscalizacao(fiscalizacao.Id);

            var status = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_TIPO_PROCESSO").ToString());
            if (status == 102 || fiscalizacao.StatusFiscalizacao == 2)
            {
                var hlEmitir = gridPrincipal.FindDetailRowTemplateControl(int.Parse(hfId["visibleIndex"].ToString()), "hlEmitir") as ASPxHyperLink;
                hlEmitir.ClientVisible = true;
            }

            IList<ItemAlerta> alertas = new List<ItemAlerta>();
            List<LancamentoCDL> lancamentos = new List<LancamentoCDL>();
            var alerta = gridPrincipal.FindDetailRowTemplateControl(int.Parse(hfId["visibleIndex"].ToString()), "alerta") as UcAlerta;
            var taxas = Singleton<AlvaraSanitarioLancamentoBLL>.Instance.RetornaLancamentosPorLicenca(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
            foreach (var lanc in taxas)
            {
                lancamentos.Add(lanc.Lancamento);
            }
            if (status == 102)
            {
                lancamentos.Clear();
                var idProc = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_PROCESSO").ToString());
                var list = Singleton<VsProcessoLancamentoBLL>.Instance.RetornaLancsProc(idProc);
                foreach (var lanc in list)
                {
                    lancamentos.Add(lanc.Lancamento);
                }
            }

            foreach (var lancamento in lancamentos)
            {
                if (lancamento.LancSituacao == "ATIVO/EM ABERTO")
                {
                    alertas.Add(new ItemAlerta("Esta petição possui taxas em aberto."));
                    var hlEmitir = gridPrincipal.FindDetailRowTemplateControl(int.Parse(hfId["visibleIndex"].ToString()), "hlEmitir") as ASPxHyperLink;
                    hlEmitir.Visible = false;
                    break;
                }
            }

            if (fiscalizacao != null && fiscalizacao.StatusFiscalizacao < 2)
            {

                var hlAnalise = gridPrincipal.FindDetailRowTemplateControl(int.Parse(hfId["visibleIndex"].ToString()), "hlAnalise") as ASPxHyperLink;
                hlAnalise.ClientVisible = true;
                //var hlAtosLanc = gridPrincipal.FindDetailRowTemplateControl(int.Parse(hfId["visibleIndex"].ToString()), "hlAtosLanc") as ASPxHyperLink;
                //hlAtosLanc.ClientVisible = true;
            }
            var hlAtosLanc = gridPrincipal.FindDetailRowTemplateControl(int.Parse(hfId["visibleIndex"].ToString()), "hlAtosLanc") as ASPxHyperLink;
            var hlDataVal = gridPrincipal.FindDetailRowTemplateControl(int.Parse(hfId["visibleIndex"].ToString()), "hlDataVal") as ASPxHyperLink;
            if (hlAtosLanc != null && hlDataVal != null)
            {
                hlAtosLanc.ClientVisible = fiscalizacao != null && fiscalizacao.StatusFiscalizacao <= 2 && !Singleton<VsControleEntregaAlvaraBLL>.Instance.ExisteControleParaProcesso(processo.Id);
                hlDataVal.ClientVisible = fiscalizacao != null && fiscalizacao.StatusFiscalizacao <= 2 && !Singleton<VsControleEntregaAlvaraBLL>.Instance.ExisteControleParaProcesso(processo.Id);
            }

            if (alerta != null)
            {
                alerta.ListaEntrada = alertas;
                alerta.Processamento();
            }
        }

        #endregion

        #region Filtro

        //protected void btPesquisar_Click(object sender, EventArgs e)
        //{
        //    //gridPrincipal.DataBind();
        //}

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
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null && gridPrincipal.VisibleRowCount > 0 && gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID") != null)
                e.InputParameters["idLicenca"] = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString());
        }

        protected void gvSubPrincipal_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null && gridPrincipal.VisibleRowCount > 0)
            {
                var gvSubPrincipal = sender as ASPxGridView;

                if (e.Column.Name == "ValLanc")
                {
                    var lanc = (LancamentoCDL)gvSubPrincipal.GetRow(e.ListSourceRowIndex);
                    var valLanc = lanc.ValorLancamento;

                    if (string.IsNullOrEmpty(valLanc.ToString()))
                    {
                        e.Value = "";
                        return;
                    }
                    e.Value = String.Format("{0:C2}", valLanc);
                }

                if (e.Column.Name == "ValAtu")
                {
                    var lanc = (LancamentoCDL)gvSubPrincipal.GetRow(e.ListSourceRowIndex);
                    var valAtu = lanc.ValorAtualizado;

                    if (string.IsNullOrEmpty(valAtu.ToString()))
                    {
                        e.Value = "";
                        return;
                    }
                    e.Value = String.Format("{0:C2}", valAtu);
                }
            }
        }

        protected void odsAtos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null && gridPrincipal.VisibleRowCount > 0 && gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID") != null)
                e.InputParameters["idLicencaTransporte"] = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString());
        }

        protected void gvAtos_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvAtos.DataBind();
        }

        protected void gridPrincipal_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gridPrincipal.DataBind();
        }

        protected void gvSubPrincipal_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null && gridPrincipal.VisibleRowCount > 0)
            {
                var gvSubPrincipal = gridPrincipal.FindDetailRowTemplateControl(int.Parse(hfId.Get("visibleIndex").ToString()), "gvSubPrincipal") as ASPxGridView;
                gvSubPrincipal.DataBind();
            }
        }

        protected void cbEmitirAlvara_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var trans = Singleton<LicencaTransporteBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null && gridPrincipal.VisibleRowCount > 0)
                {
                    var alv = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
                    var status = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_TIPO_PROCESSO").ToString());
                    if (status == 102)
                    {
                        var idProcesso = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_PROCESSO").ToString());
                        var solicitacao = Singleton<VsSolicitacaoSegundaViaBLL>.Instance.RetornaItemPorIdProcesso(idProcesso);
                        if (solicitacao.DataEmissao == null)
                        {
                            solicitacao.DataEmissao = DateTime.Now;
                            Singleton<VsSolicitacaoSegundaViaBLL>.Instance.Update(solicitacao);
                            var controle = new VsControleEntregaAlvaraCDL();
                            controle.Processo = solicitacao.Processo;
                            controle.DataRetirada = null;
                            controle.DataAssinatura = null;
                            //controle.Processo = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(solicitacao.ProcessoOriginal.Id);
                            Singleton<VsControleEntregaAlvaraBLL>.Instance.Insert(controle);
                            ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(controle.Processo.ChaveErpProtocolo);
                            Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(controle.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), int.Parse(processoERP.DepartamentoDestino), "Encaminhado aguardando assinatura.");

                        }
                        Session["idLicenca"] = gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString();
                        ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/EmissaoAlvara/EmissaoLicencaPdf.aspx");
                    }
                    else
                    {
                        if (alv.DataEmissao == null && alv.TipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_inicial || alv.DataEmissao == null && alv.TipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_revalidacao)
                        {
                            alv.DataEmissao = DateTime.Now;
                            var atosLicenca = Singleton<LicencaTransporteAtoBLL>.Instance.RetornaAtosAtivosDoLicenca(alv.Id);
                            var validade = DateTime.MinValue;
                            foreach (var ato in atosLicenca.Select(c => c.Ato).Where(c => c.ValidadeAlvaraInicial > DateTime.MinValue))
                            {
                                var dataAux = new DateTime(DateTime.Now.Year, ato.ValidadeAlvaraInicial.Month, ato.ValidadeAlvaraInicial.Day);

                                if (validade == DateTime.MinValue)
                                    validade = dataAux;
                                else if (dataAux < validade)
                                    validade = dataAux;
                            }

                            if (validade > DateTime.MinValue)
                                if (DateTime.Now.AddDays(60) > validade)
                                    alv.DataValidade = validade.AddYears(1);
                                else
                                    alv.DataValidade = validade;
                            else
                            {
                                DateTime dataVal = new DateTime();
                                var dataAux = alv.DataEmissao.Value.AddYears(1);
                                dataVal = dataVal.AddDays(DateTime.DaysInMonth(dataAux.Year, dataAux.Month) - 1);
                                dataVal = dataVal.AddMonths(dataAux.Month - 1);
                                dataVal = dataVal.AddYears(dataAux.Year - 1);
                                alv.DataValidade = dataVal;
                            }

                            Singleton<LicencaTransporteBLL>.Instance.Update(alv);

                            var controle = new VsControleEntregaAlvaraCDL();
                            controle.Processo = alv.Processo;
                            controle.DataRetirada = null;
                            controle.DataAssinatura = null;
                            controle.AlvaraSanitario = null;
                            Singleton<VsControleEntregaAlvaraBLL>.Instance.Insert(controle);
                            ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(controle.Processo.ChaveErpProtocolo);
                            Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(controle.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), int.Parse(processoERP.DepartamentoDestino), "Encaminhado aguardando assinatura.");
                        }
                        else
                        {
                            alv.DataEmissao = DateTime.Now;
                            Singleton<LicencaTransporteBLL>.Instance.Update(alv);
                            var controle = new VsControleEntregaAlvaraCDL();
                            controle.Processo = alv.Processo;
                            controle.DataRetirada = null;
                            controle.DataAssinatura = null;
                            controle.AlvaraSanitario = null;
                            Singleton<VsControleEntregaAlvaraBLL>.Instance.Insert(controle);
                            ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(controle.Processo.ChaveErpProtocolo);
                            Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(controle.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), int.Parse(processoERP.DepartamentoDestino), "Encaminhado aguardando assinatura.");
                        }
                        if (alv.DataValidade < DateTime.Now)
                        {
                            Master.MostrarAvisoCallback("Esta licença não será emitido pois está vencida. Nº " + alv.ToString(), cbEmitirAlvara);
                            trans.Rollback();
                            return;
                        }

                        if (status == 21)
                        {
                            Session["idLicenca"] = gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString();
                            ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/EmissaoAlvara/EmissaoBaixaLicenca.aspx");
                        }
                        else
                        {
                            Session["idLicenca"] = gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString();
                            ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/EmissaoAlvara/EmissaoLicencaPdf.aspx");
                        }
                    }
                }
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                LogToken tk = Global.Log(ex);
                Master.MostrarAvisoCallback("Ocorreu um erro ao imprimir a licença. Erro: " + tk, cbEmitirAlvara);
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

            if (gridPrincipal.GetRowValues(visibleIndex, "ID_LICENCA_TRANSPORTE") == null)
                return;

            var idLT = int.Parse(gridPrincipal.GetRowValues(visibleIndex, "ID_LICENCA_TRANSPORTE").ToString());
            var licencaTrans = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(idLT);

            lista.Add(new PessoaContato { TipoContato = "Requerente", Nome = licencaTrans.Pessoa.Nome, Telefones = licencaTrans.Pessoa.Telefone, Email = licencaTrans.Pessoa.Email });

            var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(licencaTrans.Pessoa.Id);

            if (idContador > 0)
            {
                var contador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador);
                lista.Add(new PessoaContato { TipoContato = "Contador", Nome = contador.Nome, Telefones = contador.Telefone, Email = contador.Email });
            }

            gvDadosContato.DataSource = lista;
            gvDadosContato.DataBind();
        }

        protected void odsFiscSetor_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (!hfId.Contains("visibleIndex") || hfId.Get("visibleIndex") == null || gridPrincipal.VisibleRowCount == 0 || gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID") == null)
                return;
            //int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString());
            var fisc = Singleton<VsFiscalizacaoBLL>.Instance.RetornaFiscalizacoesPorProcesso(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_PROCESSO").ToString()));
            if (fisc != null)
                e.InputParameters["idFisc"] = fisc.Id;
        }

        protected void gvFiscSetor_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvFiscSetor.DataBind();
        }

        protected void cbAprovar_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (hfAnalises.Contains("visibleIndex") && hfAnalises.Get("visibleIndex") != null)
            {
                var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(gvFiscSetor.GetRowValues(int.Parse(hfAnalises.Get("visibleIndex").ToString()), "Id"));
                fiscSetor.Status = StatusFisc.DeferidoPeloSetorAdm;
                fiscSetor.Observacao = null;
                Singleton<VsFiscalizacaoSetorBLL>.Instance.Update(fiscSetor);
            }
        }

        protected void cbGravarObs_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (hfAnalises.Contains("visibleIndex") && hfAnalises.Get("visibleIndex") != null)
            {
                var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(gvFiscSetor.GetRowValues(int.Parse(hfAnalises.Get("visibleIndex").ToString()), "Id"));
                fiscSetor.Status = StatusFisc.IndeferidoPeloAdministrativo;
                fiscSetor.Observacao = memoObsRep.Text;
                Singleton<VsFiscalizacaoSetorBLL>.Instance.Update(fiscSetor);
            }
        }

        protected void cbConcAnalise_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            List<VsFiscalizacaoSetorCDL> list = new List<VsFiscalizacaoSetorCDL>();
            for (int i = 0; i < gvFiscSetor.VisibleRowCount; i++)
            {
                list.Add(gvFiscSetor.GetRow(i) as VsFiscalizacaoSetorCDL);
            }

            var fiscalizacao = list[0].Fiscalizacao;

            if (!hfId.Contains("visibleIndex") || hfId.Get("visibleIndex") == null || gridPrincipal.VisibleRowCount == 0)
                return;

            int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString());

            var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(idAlv);

            int def = 0;

            foreach (var fisc in list)
            {
                if (fisc.Status == StatusFisc.DeferidoPeloSetorAdm && fisc.Deferido == DeferidoFisc.Indeferido)
                {
                    fiscalizacao.StatusFiscalizacao = 3;
                    licenca.Status = EnumStatusAlvara.Indeferido;
                    ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(fisc.Fiscalizacao.Processo.ChaveErpProtocolo);
                    Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(fisc.Fiscalizacao.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), 16587, "Processo indeferido.");
                    break;
                }
                else if (fisc.Status == StatusFisc.DeferidoPeloSetorAdm && fisc.Deferido == DeferidoFisc.Deferido)
                {
                    def++;
                    if (def == gvFiscSetor.VisibleRowCount)
                    {
                        fiscalizacao.StatusFiscalizacao = 2;
                        licenca.Status = EnumStatusAlvara.Deferido;

                        ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(fisc.Fiscalizacao.Processo.ChaveErpProtocolo);
                        Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(fisc.Fiscalizacao.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), 16587, "Aguardando emissão.");
                        break;
                    }
                }
                else
                {
                    fiscalizacao.StatusFiscalizacao = 1;
                    licenca.Status = EnumStatusAlvara.Pendente;
                }

                if (fisc.Status == StatusFisc.IndeferidoPeloAdministrativo)
                {
                    var memoObsRep = cbpMemo.FindControl("memoObsRep") as ASPxMemo;

                    Singleton<VsFiscalizacaoSetorBLL>.Instance.IndeferirFiscSetor(
                        fisc,
                        StatusFisc.IndeferidoPeloAdministrativo,
                        StatusFisc.AguardandoEnvioParaFiscal,
                        OrigemFisc.IndeferidoPeloSetorAdm,
                        memoObsRep.Text);

                    ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(fisc.Fiscalizacao.Processo.ChaveErpProtocolo);
                    Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(fisc.Fiscalizacao.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), int.Parse(processoERP.DepartamentoDestino), "Indeferido pelo administrativo.");
                }
            }

            Singleton<VsFiscalizacaoBLL>.Instance.Update(fiscalizacao);
            Singleton<LicencaTransporteBLL>.Instance.Update(licenca);
        }

        protected void cbpMemo_Callback(object sender, CallbackEventArgsBase e)
        {
            if (hfAnalises.Contains("visibleIndex") && hfAnalises.Get("visibleIndex") != null && gvFiscSetor.DetailRows.VisibleCount >= 1)
            {
                var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(gvFiscSetor.GetRowValues(int.Parse(hfAnalises.Get("visibleIndex").ToString()), "Id"));
                var memo = cbpMemo.FindControl("memoObsRep") as ASPxMemo;
                memo.Text = fiscSetor.Observacao;
            }
        }

        protected void memoParecer_Init(object sender, EventArgs e)
        {
            if (hfAnalises.Contains("visibleIndex") && hfAnalises.Get("visibleIndex") != null && gvFiscSetor.DetailRows.VisibleCount >= 1)
            {
                var index = int.Parse(hfAnalises.Get("visibleIndex").ToString());
                var objeto = gvFiscSetor.GetRow(index) as VsFiscalizacaoSetorCDL;
                var memoParecer = sender as ASPxMemo;
                if (objeto != null && objeto.Parecer != null)
                    memoParecer.Text = objeto.Parecer;
            }
        }

        protected void lbFiscalPar_Init(object sender, EventArgs e)
        {
            if (hfAnalises.Contains("visibleIndex") && hfAnalises.Get("visibleIndex") != null && gvFiscSetor.DetailRows.VisibleCount >= 1)
            {
                var index = int.Parse(hfAnalises.Get("visibleIndex").ToString());
                var objeto = gvFiscSetor.GetRow(index) as VsFiscalizacaoSetorCDL;
                var lbFiscalPar = sender as ASPxLabel;
                if (objeto != null && objeto.FiscalParecer != null)
                    lbFiscalPar.Text = objeto.FiscalParecer.Usuario.Nome;
            }
        }

        protected void lbDefFisc_Init(object sender, EventArgs e)
        {
            if (hfAnalises.Contains("visibleIndex") && hfAnalises.Get("visibleIndex") != null && gvFiscSetor.DetailRows.VisibleCount >= 1)
            {
                var index = int.Parse(hfAnalises.Get("visibleIndex").ToString());
                var objeto = gvFiscSetor.GetRow(index) as VsFiscalizacaoSetorCDL;
                var lbFiscalDef = sender as ASPxLabel;
                if (objeto != null)
                    lbFiscalDef.Text = objeto.Deferido.ToString();
            }
        }

        protected void gridPrincipal_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
        }

        protected void odsTecnicos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfId.Contains("visibleIndex")
                && hfId.Get("visibleIndex") != null
                && gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_LICENCA_TRANSPORTE") != null)
            {
                var alvSan = gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_LICENCA_TRANSPORTE").ToString();
                int id;
                id = int.Parse(alvSan);
                e.InputParameters["tp_analise"] = 0;
                e.InputParameters["id_analise"] = id;

            }
        }

        protected void cbPreencheData_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null && gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_CONTROLE") != null)
            {
                var idContr = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_CONTROLE").ToString());
                var controle = Singleton<VsControleEntregaAlvaraBLL>.Instance.SelectByKey(idContr);

                if (e.Parameter == "retirar")
                    controle.DataRetirada = DateTime.Now;
                else
                {
                    controle.DataAssinatura = DateTime.Now;

                    int visibleIndex = int.Parse(hfId["visibleIndex"].ToString());
                    var idAlv = int.Parse(gridPrincipal.GetRowValues(visibleIndex, "ID_LICENCA_TRANSPORTE").ToString());
                    var idProcesso = int.Parse(gridPrincipal.GetRowValues(visibleIndex, "ID_PROCESSO").ToString());


                    var alvara = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(idAlv);

                    string[] destEmailComCont = new string[2];
                    string[] destEmailSemCont = new string[1];
                    destEmailComCont[0] = alvara.Pessoa.Email;
                    destEmailSemCont[0] = alvara.Pessoa.Email;
                    ViPessoaTodasCDL contador = new ViPessoaTodasCDL();
                    var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(alvara.Pessoa.Id);

                    if (idContador > 0)
                    {
                        contador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador);
                        destEmailComCont[1] = contador.Email;
                    }

                    if (String.IsNullOrEmpty(destEmailComCont[0]) && String.IsNullOrEmpty(destEmailComCont[1]))
                    {
                        string telefone = "";

                        if (!String.IsNullOrEmpty(alvara.Pessoa.Telefone) && !String.IsNullOrEmpty(contador.Telefone))
                            telefone = alvara.Pessoa.Telefone + " ou " + contador.Telefone;
                        else if (!String.IsNullOrEmpty(alvara.Pessoa.Telefone))
                            telefone = alvara.Pessoa.Telefone;
                        else if (!String.IsNullOrEmpty(contador.Telefone))
                            telefone = contador.Telefone;

                        Master.MostrarAvisoCallback("Os contatos deste alvará não possuem email, favor entrar em contato pelo telefone : " + telefone, gridPrincipal);
                    }
                    else
                    {
                        string htmlEmail = @"<html>
                                                <head>
                                                    <title>Minha primeira página CSS</title>
                                                    <style type='text/css'>
                                                        span {
                                                            color: black;
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                        }

                                                        .nomeDocumento {
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                            text-decoration: underline;
                                                        }

                                                        .motivo {
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                        }

                                                        #dadosReq span {
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                            font-weight: bold;
                                                        }

                                                        #dadosReq {
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                        }

                                                        .motivoTitulo {
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                            font-weight: bold;
                                                        }
                                                </style>
                                            </head>
                                            <body>
                                                <span>
                                                    Prezado cidadão,
                                                </span>
                                                <br/>
                                                <br/>
                                                <span>O alvará sanitário peticionado através do protocolo " + alvara.Processo + @" em nome de " + alvara.Pessoa.Nome + @" já está 
                                                      disponível para retirada na Vigilância Sanitária de Blumenau. 
                                                </span>
                                                <br/>
                                                <br/>
                                                <span>Rua Alvin Schrader, 92 - Centro</span>
                                                <br/>
                                                <span>Blumenau - SC</span>
                                                <br/>
                                                <span>Telefone: (47) 3381-6230 </span>
                                             </body>
                                        </html>";

                        var retorno = FEESC.Framework.BLL.EmailService.Enviar(new FEESC.Framework.BLL.WSEmail.ParametroEnvioEmail
                        {
                            Assunto = "Alvará pronto para retirada",
                            Mensagem = htmlEmail,
                            Remetente = "egoverno@blumenau.sc.gov.br",
                            Destinatarios = String.IsNullOrEmpty(destEmailComCont[1]) ? destEmailSemCont : destEmailComCont,
                            Anexos = null
                        });

                        Console.WriteLine(retorno.Token.Token);

                        var retornoConsulta = FEESC.Framework.BLL.EmailService.ConsultarEnvioEmail(retorno.Token.Token);

                        Console.Write(retornoConsulta.Situacao);
                    }
                }

                ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(controle.Processo.ChaveErpProtocolo);
                Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(controle.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), int.Parse(processoERP.DepartamentoDestino), "Documento pronto. Aguardando retirada na vigilância sanitária.");

                Singleton<VsControleEntregaAlvaraBLL>.Instance.Update(controle);
            }
        }

        protected void cbMultPrint_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var trans = Singleton<LicencaTransporteBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                List<object> itensPrint = gridPrincipal.GetSelectedFieldValues("ID_LICENCA_TRANSPORTE", "ID_PROCESSO");

                foreach (object[] item in itensPrint)
                {
                    var taxas = Singleton<LancamentoBLL>.Instance.RetornaLancamentosPorProcesso((int.Parse(item[1].ToString())));
                    foreach (var taxa in taxas)
                        if (taxa.LancSituacao == "ATIVO/EM ABERTO")
                        {
                            Master.MostrarAvisoCallback("Esta petição possui taxas em aberto.", cbMultPrint);
                            trans.Rollback();
                            return;
                        }
                        else
                        {
                            var lic = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(int.Parse(item[0].ToString()));
                            if (lic.DataEmissao == null && lic.TipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_inicial || lic.DataEmissao == null && lic.TipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_revalidacao)
                            {
                                lic.DataEmissao = DateTime.Now;
                                var atosLicenca = Singleton<LicencaTransporteAtoBLL>.Instance.RetornaAtosAtivosDoLicenca(lic.Id);
                                var validade = DateTime.MinValue;
                                foreach (var ato in atosLicenca.Select(c => c.Ato).Where(c => c.ValidadeAlvaraInicial > DateTime.MinValue))
                                {
                                    var dataAux = new DateTime(DateTime.Now.Year, ato.ValidadeAlvaraInicial.Month, ato.ValidadeAlvaraInicial.Day);

                                    if (validade == DateTime.MinValue)
                                        validade = dataAux;
                                    else if (dataAux < validade)
                                        validade = dataAux;
                                }

                                if (validade > DateTime.MinValue)
                                    if (DateTime.Now.AddDays(60) > validade)
                                        lic.DataValidade = validade.AddYears(1);
                                    else
                                        lic.DataValidade = validade;
                                else
                                {
                                    DateTime dataVal = new DateTime();
                                    var dataAux = lic.DataEmissao.Value.AddYears(1);
                                    dataVal = dataVal.AddDays(DateTime.DaysInMonth(dataAux.Year, dataAux.Month) - 1);
                                    dataVal = dataVal.AddMonths(dataAux.Month - 1);
                                    dataVal = dataVal.AddYears(dataAux.Year - 1);
                                    lic.DataValidade = dataVal;
                                }

                                Singleton<LicencaTransporteBLL>.Instance.Update(lic);

                            }
                            else if (lic.DataValidade < DateTime.Now)
                            {
                                Master.MostrarAvisoCallback("Esta licença não será emitido pois está vencida. Nº " + lic.Processo.ToString(), cbMultPrint);
                                trans.Rollback();
                                return;
                            }
                            else if(lic.DataEmissao == null)
                            {
                                lic.DataEmissao = DateTime.Now;
                                Singleton<LicencaTransporteBLL>.Instance.Update(lic);

                                var controle = new VsControleEntregaAlvaraCDL();
                                controle.Processo = lic.Processo;
                                controle.DataRetirada = null;
                                controle.DataAssinatura = null;
                                Singleton<VsControleEntregaAlvaraBLL>.Instance.Insert(controle);
                                ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(controle.Processo.ChaveErpProtocolo);
                                Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(controle.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), int.Parse(processoERP.DepartamentoDestino), "Encaminhado aguardando assinatura.");
                            }
                        }
                }
                string ids = "";

                var itens = gridPrincipal.GetSelectedFieldValues("ID_LICENCA_TRANSPORTE");
                foreach (var item in itens)
                {
                    if (String.IsNullOrEmpty(ids))
                        ids = item.ToString();
                    else
                        ids += ";" + item.ToString();

                }

                Session["idsLicencas"] = ids;
                ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/EmissaoAlvara/EmissaoMultLicen.aspx");
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                LogToken tk = Global.Log(ex);
                Master.MostrarAvisoCallback("Ocorreu um erro ao imprimir multiplas licenças. Erro: " + tk, cbMultPrint);
            }
        }

        protected void cbMultAssinaturas_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var trans = Singleton<LicencaTransporteBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                List<object> itens = gridPrincipal.GetSelectedFieldValues(new string[] { "ID_LICENCA_TRANSPORTE", "ID_CONTROLE", "ID_PROCESSO" });

                foreach (object[] item in itens)
                {
                    var idContr = int.Parse(item[1].ToString());
                    var controle = Singleton<VsControleEntregaAlvaraBLL>.Instance.SelectByKey(idContr);
                    controle.DataAssinatura = DateTime.Now;
                    Singleton<VsControleEntregaAlvaraBLL>.Instance.Update(controle);
                    var idAlv = int.Parse(item[0].ToString());
                    var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(idAlv);
                    var idProcesso = int.Parse(item[2].ToString());

                    string[] destEmailComCont = new string[2];
                    string[] destEmailSemCont = new string[1];
                    destEmailComCont[0] = licenca.Pessoa.Email;
                    destEmailSemCont[0] = licenca.Pessoa.Email;
                    ViPessoaTodasCDL contador = new ViPessoaTodasCDL();
                    var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(licenca.Pessoa.Id);

                    if (idContador > 0)
                    {
                        contador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador);
                        destEmailComCont[1] = contador.Email;
                    }
                    else if (String.IsNullOrEmpty(destEmailComCont[0]) && !String.IsNullOrEmpty(destEmailComCont[1]))
                    {
                        destEmailComCont[0] = destEmailComCont[1];
                    }

                    if (String.IsNullOrEmpty(destEmailComCont[0]) && String.IsNullOrEmpty(destEmailComCont[1]))
                    {
                        string telefone = "";

                        if (!String.IsNullOrEmpty(licenca.Pessoa.Telefone) && !String.IsNullOrEmpty(contador.Telefone))
                            telefone = licenca.Pessoa.Telefone + " ou " + contador.Telefone;
                        else if (!String.IsNullOrEmpty(licenca.Pessoa.Telefone))
                            telefone = licenca.Pessoa.Telefone;
                        else if (!String.IsNullOrEmpty(contador.Telefone))
                            telefone = contador.Telefone;

                        Master.MostrarAvisoCallback("Os contatos deste alvará não possuem email, favor entrar em contato pelo telefone : " + telefone, gridPrincipal);
                    }
                    else
                    {
                        string htmlEmail = @"<html>
                                                <head>
                                                    <title>Minha primeira página CSS</title>
                                                    <style type='text/css'>
                                                        span {
                                                            color: black;
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                        }

                                                        .nomeDocumento {
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                            text-decoration: underline;
                                                        }

                                                        .motivo {
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                        }

                                                        #dadosReq span {
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                            font-weight: bold;
                                                        }

                                                        #dadosReq {
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                        }

                                                        .motivoTitulo {
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                            font-weight: bold;
                                                        }
                                                </style>
                                            </head>
                                            <body>
                                                <span>
                                                    Prezado cidadão,
                                                </span>
                                                <br/>
                                                <br/>
                                                <span>O alvará sanitário peticionado através do protocolo " + licenca.Processo + @" em nome de " + licenca.Pessoa.Nome + @" já está 
                                                      disponível para retirada na Vigilância Sanitária de Blumenau. 
                                                </span>
                                                <br/>
                                                <br/>
                                                <span>Rua Alvin Schrader, 92 - Centro</span>
                                                <br/>
                                                <span>Blumenau - SC</span>
                                                <br/>
                                                <span>Telefone: (47) 3381-6230 </span>
                                             </body>
                                        </html>";

                        var retorno = FEESC.Framework.BLL.EmailService.Enviar(new FEESC.Framework.BLL.WSEmail.ParametroEnvioEmail
                        {
                            Assunto = "Alvará pronto para retirada",
                            Mensagem = htmlEmail,
                            Remetente = "egoverno@blumenau.sc.gov.br",
                            Destinatarios = String.IsNullOrEmpty(destEmailComCont[1]) ? destEmailSemCont : destEmailComCont,
                            Anexos = null
                        });

                        ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(controle.Processo.ChaveErpProtocolo);
                        Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(controle.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), int.Parse(processoERP.DepartamentoDestino), "Documento pronto. Aguardando retirada na vigilância sanitária.");

                        Console.WriteLine(retorno.Token.Token);

                        var retornoConsulta = FEESC.Framework.BLL.EmailService.ConsultarEnvioEmail(retorno.Token.Token);

                        Console.Write(retornoConsulta.Situacao);
                    }
                }

                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken token = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um erro ao marcar como assinado estes itens. Erro: " + token, cbMultAssinaturas);
            }
        }

        protected void lbNomeProp_Init(object sender, EventArgs e)
        {
            ASPxLabel link = (sender as ASPxLabel);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;

            var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(container.VisibleIndex, "ID_LICENCA_TRANSPORTE").ToString())); if (licenca == null) return;

            var lbProprietario = link;

            lbProprietario.Text = "Proprietário: " + licenca.NomeProprietario;
        }

        protected void lbMarca_Init(object sender, EventArgs e)
        {
            ASPxLabel link = (sender as ASPxLabel);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;

            var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(container.VisibleIndex, "ID_LICENCA_TRANSPORTE").ToString())); if (licenca == null) return;

            var lbMarca = link;

            lbMarca.Text = "Modelo/Marca: " + licenca.Modelo;
        }

        protected void lbRenavam_Init(object sender, EventArgs e)
        {
            ASPxLabel link = (sender as ASPxLabel);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;

            var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(container.VisibleIndex, "ID_LICENCA_TRANSPORTE").ToString())); //gvlicencas.GetRow(container.VisibleIndex) as LicencaTransporteCDL;
            if (licenca == null) return;

            var lbRenavam = link;
            lbRenavam.Text = "Renavam: " + licenca.Renavam;
        }

        protected void cbGravarRet_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null && gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_CONTROLE") != null)
            {
                var idContr = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_CONTROLE").ToString());
                var controle = Singleton<VsControleEntregaAlvaraBLL>.Instance.SelectByKey(idContr);

                controle.DataRetirada = (DateTime)dtDataRet.Value;
                controle.NomePessoaRetirada = tbNomeRet.Text;

                Singleton<VsControleEntregaAlvaraBLL>.Instance.Update(controle);

                ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(controle.Processo.ChaveErpProtocolo);
                Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(controle.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), int.Parse(processoERP.DepartamentoDestino), "Documento retirado em " + String.Format("{0:dd/MM/yyyy}", (DateTime)dtDataRet.Value) + " por " + tbNomeRet.Text + ".");

            }
        }

        protected void cbGeraLancamento_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            ITransaction trans = Singleton<AtoBLL>.Instance.CurrentSession.BeginTransaction();
            int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_LICENCA_TRANSPORTE").ToString());
            var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(idAlv);
            var list = Singleton<LicencaTransporteAtoBLL>.Instance.InstanciaListaPorId(gvAtosLanc.GetSelectedFieldValues("Id").Cast<int>().ToList());
            TipoProcessoCDL tipoProcesso = Singleton<TipoProcessoBLL>.Instance.SelectByKey(licenca.TipoProcesso);
            int idLancamento = 0;
            double valorTotal = 0;

            if (list != null)
            {
                foreach (var item in list)
                {
                    valorTotal += item.Ato.Valor;
                    //Evita que o NHibernate tente persistir o ato, o que causa erro devido a problema no mapeamento da classe (Ato.hbm.xml)
                    //CurrentSession.Evict(ato);
                }
            }

            if (valorTotal > 0)
            {
                DateTime dataVenc = new DateTime();
                var dataPet = (DateTime)licenca.DataPeticao;
                dataVenc = dataVenc.AddMonths(dataPet.Month);
                dataVenc = dataVenc.AddDays(dataPet.Day);
                dataVenc = dataVenc.AddYears((int)spExerc.Value);
                if ((int)spExerc.Value == DateTime.Now.Year)
                    dataVenc = dataVenc.AddDays(30);
                string s;
                idLancamento =
                    Singleton<LancamentoVisaBLL>.Instance.GeraLancamentoLicencaTransProcessoVisa(
                        valorTotal,
                        tipoProcesso,
                        licenca.Processo.Id,
                        dataVenc,
                        string.Format("Lançamento referente ao processo {0}/{1} - {2}", licenca.Processo.Numero, DateTime.Now.Year, tipoProcesso.Nome),
                        trans,
                        licenca,
                        out s
                    );

                trans.Commit();
            }
        }

        protected void odsAtosLanc_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null && gridPrincipal.VisibleRowCount > 0 && gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_LICENCA_TRANSPORTE") != null)
                e.InputParameters["idLicen"] = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_LICENCA_TRANSPORTE").ToString());
        }

        protected void gvAtosLanc_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "atoValor")
            {
                var gvSubPrincipal = sender as ASPxGridView;
                var atoAlv = (LicencaTransporteAtoCDL)gvAtosLanc.GetRow(e.ListSourceRowIndex);

                e.Value = String.Format("{0:C2}", Singleton<UfirBLL>.Instance.ConverteUfirParaReal(atoAlv.Ato.Valor, DateTime.Now.Year));
            }
        }

        protected void gvAtosLanc_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvAtosLanc.DataBind();
        }

        protected void gvSubPrincipal_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("visibleIndex") && !String.IsNullOrEmpty(hfId["visibleIndex"].ToString()))
            {
                if (gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_TIPO_PROCESSO") == null)
                    return;
                var status = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_TIPO_PROCESSO").ToString());
                List<LancamentoCDL> lancamentos = new List<LancamentoCDL>();
                var taxas = Singleton<AlvaraSanitarioLancamentoBLL>.Instance.RetornaLancamentosPorLicenca(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
                foreach (var lanc in taxas)
                {
                    lancamentos.Add(lanc.Lancamento);
                }
                if (status == 102)
                {
                    lancamentos.Clear();
                    var idProc = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_PROCESSO").ToString());
                    var list = Singleton<VsProcessoLancamentoBLL>.Instance.RetornaLancsProc(idProc);
                    foreach (var lanc in list)
                    {
                        lancamentos.Add(lanc.Lancamento);
                    }
                }
                var gvSubPrincipal = sender as ASPxGridView;
                gvSubPrincipal.DataSource = lancamentos;
            }
        }

        protected void cbAlteraValidade_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && !String.IsNullOrEmpty(hfId["visibleIndex"].ToString()) && dtDataValidade.Date != null)
            {
                var trans = Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.BeginTransaction();
                try
                {
                    int idLic = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_LICENCA_TRANSPORTE").ToString());
                    var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(idLic);
                    if (dtDataValidade.Date < licenca.DataPeticao)
                    {
                        Master.MostrarAvisoCallback("A data selecionada é menor que a data de petição.", cbAlteraValidade);
                        trans.Rollback();
                        return;
                    }
                    licenca.DataValidade = dtDataValidade.Date;
                    Singleton<LicencaTransporteBLL>.Instance.Update(licenca);
                    trans.Commit();
                    Master.MostrarAvisoCallback("A data de validade foi alterada com sucesso.", cbAlteraValidade);
                }
                catch (Exception ex)
                {
                    LogToken token = Global.Log(ex);
                    trans.Rollback();
                    Master.MostrarAvisoCallback("Ocorreu um erro ao alterar a data de validade. Erro: " + token, cbAlteraValidade);
                }
            }
        }

        protected void popupAlteraValidade_WindowCallback(object source, PopupWindowCallbackArgs e)
        {
            if (hfId.Contains("visibleIndex") && !String.IsNullOrEmpty(hfId["visibleIndex"].ToString()))
            {
                int idLic = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_LICENCA_TRANSPORTE").ToString());
                var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(idLic);
                dtDataValidade.Date = licenca.DataValidade != null ? (DateTime)licenca.DataValidade : DateTime.Now;
            }
        }

        protected void cbObsAlv_Callback(object source, CallbackEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && !String.IsNullOrEmpty(hfId["visibleIndex"].ToString()))
            {
                var trans = Singleton<LicencaTransporteAtoBLL>.Instance.CurrentSession.BeginTransaction();
                try
                {
                    var idLic = Convert.ToInt32(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO"));
                    var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(idLic);
                    if (licenca.Observacao != memoObsLic.Text)
                    {
                        licenca.Observacao = memoObsLic.Text;
                        Singleton<LicencaTransporteBLL>.Instance.Update(licenca);
                        Master.MostrarAvisoCallback("Alterado com sucesso.", cbObsLic);
                        trans.Commit();
                    }
                    else
                        trans.Rollback();

                }
                catch (Exception ex)
                {
                    var token = Global.Log(ex);
                    Master.MostrarAvisoCallback("Ocorreu um problema ao alterar a observação. Token: " + token, cbObsLic);
                    trans.Rollback();
                }
            }
        }

        protected void cbPanelObsLic_Callback(object sender, CallbackEventArgsBase e)
        {
            if (hfId.Contains("visibleIndex") && !String.IsNullOrEmpty(hfId["visibleIndex"].ToString()))
            {
                var idLic = Convert.ToInt32(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO"));
                var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(idLic);
                if (licenca != null)
                    memoObsLic.Text = licenca.Observacao;
                else
                    memoObsLic.Text = "";
            }
        }
    }
}

class PessoaContatoEmissao
{
    public string TipoContato { get; set; }
    public string Nome { get; set; }
    public string Telefones { get; set; }
    public string Email { get; set; }
}
