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
using NHibernate;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Fluxo;
using FEESC.Report.Visa;
using FEESC.Componentes.Log.Token;

namespace Visa.Pages.Alvara.EmissaoMultAlvara
{
    public partial class EmissaoAlvara : System.Web.UI.Page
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
                    FSqlDataSource1.SelectCommand = Singleton<AlvaraSanitarioBLL>.Instance.RetornaListaAguardandoAnalise(cbAlvPagos.Checked);
                    cbAlvPagos.ClientVisible = true;
                    break;
                case 1:
                    FSqlDataSource1.SelectCommand = Singleton<AlvaraSanitarioBLL>.Instance.RetornaListaAguardandoEmissao(cbAlvPagos.Checked);
                    cbAlvPagos.ClientVisible = true;
                    break;
                case 2:
                    FSqlDataSource1.SelectCommand = Singleton<AlvaraSanitarioBLL>.Instance.RetornaListaAguardandoAssinatura();
                    cbAlvPagos.ClientVisible = false;
                    break;
                case 3:
                    FSqlDataSource1.SelectCommand = Singleton<AlvaraSanitarioBLL>.Instance.RetornaListaAguardandoRetirada();
                    cbAlvPagos.ClientVisible = false;
                    break;
            }

            gridPrincipal.DataBind();

            if (gridPrincipal.DetailRows.VisibleCount > 0)
                PreencheGridContatos();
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
            if (status == 123 || fiscalizacao.StatusFiscalizacao == 2)
            {
                var hlEmitir = gridPrincipal.FindDetailRowTemplateControl(int.Parse(hfId["visibleIndex"].ToString()), "hlEmitir") as ASPxHyperLink;
                hlEmitir.ClientVisible = true;
            }

            IList<ItemAlerta> alertas = new List<ItemAlerta>();
            List<LancamentoCDL> lancamentos = new List<LancamentoCDL>();
            var alerta = gridPrincipal.FindDetailRowTemplateControl(int.Parse(hfId["visibleIndex"].ToString()), "alerta") as UcAlerta;
            var taxas = Singleton<AlvaraSanitarioLancamentoBLL>.Instance.RetornaLancamentosPorAlvara(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString()));
            foreach (var lanc in taxas)
            {
                lancamentos.Add(lanc.Lancamento);
            }
            if (status == 123 || status == 42 || status == 10)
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
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null && gridPrincipal.VisibleRowCount > 0 && gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_PROCESSO") != null)
                e.InputParameters["idProcesso"] = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_PROCESSO").ToString());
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
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null && gridPrincipal.VisibleRowCount > 0 && gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO") != null)
                e.InputParameters["idAlvaraSanitario"] = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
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

        protected void gvTecnicos_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvTecnicos.DataBind();
        }

        protected void cbEmitirAlvara_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var trans = Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null && gridPrincipal.VisibleRowCount > 0)
                {
                    var idBaixa = gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_BAIXA").ToString();
                    var idInclusao = gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_INCLUSAO").ToString();
                    var status = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_TIPO_PROCESSO").ToString());
                    var idInclusaoAtiv = gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_INCLUSAO_ATIV").ToString();
                    var idProcesso = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_PROCESSO").ToString());
                    if (status == 123)
                    {
                        var solicitacao = Singleton<VsSolicitacaoSegundaViaBLL>.Instance.RetornaItemPorIdProcesso(idProcesso);
                        solicitacao.DataEmissao = DateTime.Now;
                        Singleton<VsSolicitacaoSegundaViaBLL>.Instance.Update(solicitacao);

                        CriaControle(solicitacao.Processo, null);
                    }
                    else if (status == (int)enumTipoProcessoVisa.AlvaraSanitarioInicial || status == (int)enumTipoProcessoVisa.AlvaraSanitarioRevalidacao || status == (int)enumTipoProcessoVisa.AlvaraSanitarioBaixa)//String.IsNullOrEmpty(idBaixa) && String.IsNullOrEmpty(idInclusao))
                    {
                        var alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString()));
                        if (alv.DataEmissao == null && alv.TipoProcesso.Id == TipoProcessoCDL.proc_alvara_inicial)
                        {
                            alv.DataEmissao = DateTime.Now;
                            var atosAlvara = Singleton<AlvaraSanitarioAtoBLL>.Instance.SelectAlvarasSanitariosAtos(alv.Id);
                            var validade = DateTime.MinValue;
                            foreach (var ato in atosAlvara.Select(c => c.Ato).Where(c => c.ValidadeAlvaraInicial > DateTime.MinValue))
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

                            Singleton<AlvaraSanitarioBLL>.Instance.Update(alv);
                        }
                        else
                        {
                            alv.DataEmissao = DateTime.Now;
                            Singleton<AlvaraSanitarioBLL>.Instance.Update(alv);
                        }

                        if (alv.DataValidade < DateTime.Now)
                        {
                            Master.MostrarAvisoCallback("Este alvará não será emitido pois está vencidos.", cbEmitirAlvara);
                            trans.Rollback();
                            return;
                        }
                        CriaControle(alv.Processo, alv);
                    }
                    else if (status == (int)enumTipoProcessoVisa.AlvaraSanitarioInclusaoResponsavel)
                    {
                        if (!String.IsNullOrEmpty(idInclusao))
                        {
                            var inclusao = Singleton<VsAlvaraSanitIncRtBLL>.Instance.SelectByKey(int.Parse(idInclusao));
                            if (inclusao.DataEmissao == null)
                            {
                                inclusao.DataEmissao = DateTime.Now;
                                inclusao.Situacao = EnumSituacaoInclusaoRT.Aprovado;
                                Singleton<VsAlvaraSanitIncRtBLL>.Instance.Update(inclusao);
                                var listIncTec = Singleton<VsAlvsanRespTecIncBLL>.Instance.RetornaTecnicosResponsaveis(inclusao.Id);
                                foreach (var tec in listIncTec)
                                {
                                    AlvaraSanitarioTecnicoCDL alv = new AlvaraSanitarioTecnicoCDL();
                                    alv.Alvara = inclusao.AlvaraSanitario;
                                    alv.ResponsavelTecnico = tec.ResponsavelTecnico;
                                    Singleton<AlvaraSanitarioTecnicoBLL>.Instance.Insert(alv);
                                }
                            }
                            //if (inclusao.AlvaraSanitario.DataValidade < DateTime.Now)
                            //{
                            //    Master.MostrarAvisoCallback("Este alvará não será emitido pois está vencidos.", cbEmitirAlvara);
                            //    trans.Rollback();
                            //    return;
                            //}
                            CriaControle(inclusao.Processo, inclusao.AlvaraSanitario);
                        }
                        else
                        {
                            var alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString()));
                            if (alv.DataEmissao == null)
                            {
                                alv.DataEmissao = DateTime.Now;
                                Singleton<AlvaraSanitarioBLL>.Instance.Update(alv);
                                CriaControle(alv.Processo, alv);
                            }
                            //if (alv.DataValidade < DateTime.Now)
                            //{
                            //    Master.MostrarAvisoCallback("Este alvará não será emitido pois está vencidos.", cbEmitirAlvara);
                            //    trans.Rollback();
                            //    return;
                            //}
                        }
                    }
                    else if (status == (int)enumTipoProcessoVisa.AlvaraSanitarioBaixaResponsavelTecnico)
                    {
                        if (!String.IsNullOrEmpty(idBaixa))
                        {
                            var baixa = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.SelectByKey(int.Parse(idBaixa));
                            if (baixa.DataEmissao == null)
                            {
                                baixa.DataEmissao = DateTime.Now;
                                baixa.Situacao = EnumSituacaoBaixaRT.Aprovado;
                                Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.Update(baixa);
                                var listBaixaTec = Singleton<VsAlvsanRespTecBaixaBLL>.Instance.RetornaTecnicosResponsaveis(baixa.Id);
                                foreach (var tec in listBaixaTec)
                                {
                                    Singleton<AlvaraSanitarioTecnicoBLL>.Instance.RemoverTecnicoAlvara(baixa.AlvaraSanitario.Id, tec.ResponsavelTecnico.Id);
                                }

                                CriaControle(baixa.Processo, baixa.AlvaraSanitario);
                            }
                        }
                        else
                        {
                            var alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString()));
                            if (alv.DataEmissao == null)
                            {
                                alv.DataEmissao = DateTime.Now;
                                Singleton<AlvaraSanitarioBLL>.Instance.Update(alv);
                                CriaControle(alv.Processo, alv);
                            }
                        }
                    }
                    else if (status == (int)enumTipoProcessoVisa.AlvaraSanitarioInclusaoAtividade)
                    {
                        if (!String.IsNullOrEmpty(idInclusaoAtiv))
                        {
                            var inclusaoAtiv = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.SelectByKey(Convert.ToInt32(idInclusaoAtiv));
                            if (inclusaoAtiv != null && inclusaoAtiv.DataEmissao == null)
                            {
                                inclusaoAtiv.DataEmissao = DateTime.Now;
                                Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.Update(inclusaoAtiv);
                                var alv = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(inclusaoAtiv.ProcessoOriginal.Id);
                                var novosAtos = Singleton<VsAlvaraInclusaoAtoBLL>.Instance.RetornaItensPorInclusaoAtividade(inclusaoAtiv.Id);
                                foreach (var ato in novosAtos)
                                {
                                    var novoAlvAto = new AlvaraSanitarioAtoCDL();
                                    novoAlvAto.AlvaraSanitario = alv;
                                    novoAlvAto.Ato = ato.Ato;
                                    novoAlvAto.Qtde = ato.Quantidade;
                                    novoAlvAto.Status = 1;//ATIVO
                                    Singleton<AlvaraSanitarioAtoBLL>.Instance.Insert(novoAlvAto);
                                    CriaControle(inclusaoAtiv.Processo, alv);
                                }
                            }
                        }
                        else
                        {
                            var alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString()));
                            if (alv.DataEmissao == null)
                            {
                                alv.DataEmissao = DateTime.Now;
                                CriaControle(alv.Processo, alv);
                            }
                        }
                    }

                    PreencherNumeroExercicioPessoaPj(idProcesso);

                    if (status == (int)enumTipoProcessoVisa.AlvaraSanitarioInclusaoAtividade)
                    {
                        if (!String.IsNullOrEmpty(idInclusaoAtiv))
                        {
                            var inclusaoAtiv = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.SelectByKey(Convert.ToInt32(idInclusaoAtiv));
                            var alv = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(inclusaoAtiv.ProcessoOriginal.Id);
                            Session["idAlvara"] = alv.Id.ToString();
                        }
                        else
                        {
                            Session["idAlvara"] = gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString();
                        }

                        ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/EmissaoAlvara/EmissaoAlvaraPdf.aspx");
                    }
                    else if (status == (int)enumTipoProcessoVisa.AlvaraSanitarioBaixaResponsavelTecnico)
                    {
                        if (!String.IsNullOrEmpty(idBaixa))
                        {
                            var baixa = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.SelectByKey(int.Parse(idBaixa));
                            Session["idBaixa"] = Singleton<VsAlvsanRespTecBaixaBLL>.Instance.RetornaTecnicosBaixa(Convert.ToInt32(idBaixa))[0].Id.ToString();
                            ASPxWebControl.RedirectOnCallback("../../../Pages/Alvara/EmissaoAlvara/BaixaRtPdf.aspx");
                        }
                        else
                        {
                            var alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString()));
                            Session["idBaixa"] = alv.Id.ToString();
                            ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/EmissaoAlvara/EmitirBaixaRtAntiga.aspx");
                        }
                    }
                    else if (status == (int)enumTipoProcessoVisa.AlvaraSanitarioInclusaoResponsavel)
                    {
                        var alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString()));
                        if (alv.DataEmissao == null)
                        {
                            var inclusao = Singleton<VsAlvaraSanitIncRtBLL>.Instance.SelectByKey(int.Parse(idInclusao));
                            var listIncTec = Singleton<VsAlvsanRespTecIncBLL>.Instance.RetornaTecnicosResponsaveis(inclusao.Id);
                            if(alv.AlvaraSanitarioAnterior == null || alv.AlvaraSanitarioAnterior.DataEmissao == null)
                            {
                                trans.Rollback();
                                Master.MostrarAvisoCallback("Esta inclusão de responsável técnico não pode ser impressa, pois não existe o alvará correspondente a mesma, ainda não foi emitido.", cbEmitirAlvara);
                                return;
                            }
                            foreach (var tec in listIncTec)
                            {
                                AlvaraSanitarioTecnicoCDL alvTec = new AlvaraSanitarioTecnicoCDL();
                                alvTec.Alvara = alv.AlvaraSanitarioAnterior;
                                alvTec.ResponsavelTecnico = tec.ResponsavelTecnico;
                                Singleton<AlvaraSanitarioTecnicoBLL>.Instance.Insert(alvTec);
                            }
                            Session["idAlvara"] = alv.AlvaraSanitarioAnterior.Id.ToString();
                            ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/EmissaoAlvara/EmissaoAlvaraPdf.aspx");
                        }
                        else
                        {
                            Session["idAlvara"] = gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString();
                            ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/EmissaoAlvara/EmissaoAlvaraPdf.aspx");
                        }
                    }
                    else if (status == (int)enumTipoProcessoVisa.AlvaraSanitarioBaixa)
                    {
                        Session["idBaixaAlv"] = gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString();
                        ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/EmissaoAlvara/EmissaoBaixaAlvara.aspx");
                    }
                    else
                    {
                        Session["idAlvara"] = gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString();
                        ASPxWebControl.RedirectOnCallback("../../../Pages/Alvara/EmissaoAlvara/EmissaoAlvaraPdf.aspx");
                    }
                }

                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken token = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um erro ao emitir o item. Erro: " + token, cbEmitirAlvara);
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
        protected void odsFiscSetor_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (!hfId.Contains("visibleIndex") || hfId.Get("visibleIndex") == null || gridPrincipal.VisibleRowCount == 0 || gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO") == null)
                return;
            //int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString());
            var fisc = Singleton<VsFiscalizacaoBLL>.Instance.RetornaFiscalizacoesPorProcesso(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_PROCESSO").ToString()));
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
            var trans = Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                List<VsFiscalizacaoSetorCDL> list = new List<VsFiscalizacaoSetorCDL>();
                for (int i = 0; i < gvFiscSetor.VisibleRowCount; i++)
                {
                    list.Add(gvFiscSetor.GetRow(i) as VsFiscalizacaoSetorCDL);
                }

                var fiscalizacao = list[0].Fiscalizacao;

                if (!hfId.Contains("visibleIndex") || hfId.Get("visibleIndex") == null || gridPrincipal.VisibleRowCount == 0)
                    return;

                int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
                var idBaixa = gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_BAIXA").ToString();
                var idInclusao = gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_INCLUSAO").ToString();

                var alvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);

                int def = 0;

                foreach (var fisc in list)
                {
                    if (fisc.Status == StatusFisc.DeferidoPeloSetorAdm && fisc.Deferido == DeferidoFisc.Indeferido)
                    {
                        fiscalizacao.StatusFiscalizacao = 3;
                        alvaraSanitario.Status = EnumStatusAlvara.Indeferido;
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
                            alvaraSanitario.Status = EnumStatusAlvara.Deferido;
                            ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(fisc.Fiscalizacao.Processo.ChaveErpProtocolo);
                            Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(fisc.Fiscalizacao.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), 16587, "Aguardando emissão.");
                            break;
                        }
                    }
                    else
                    {
                        fiscalizacao.StatusFiscalizacao = 1;
                        alvaraSanitario.Status = EnumStatusAlvara.Pendente;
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
                        Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(fisc.Fiscalizacao.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), int.Parse(processoERP.DepartamentoDestino), "Encaminhado para o setor administrativo.");
                    }
                }

                Singleton<VsFiscalizacaoBLL>.Instance.Update(fiscalizacao);
                Singleton<AlvaraSanitarioBLL>.Instance.Update(alvaraSanitario);

                trans.Commit();
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex);
                Master.MostrarAvisoCallback("Ocorreu um problema ao concluir a análise. Código do erro: " + token, cbConcAnalise);
                trans.Rollback();
            }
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
            if (e.Column.Name == "CpfCnpj")
            {
                var cpfCnpj = gridPrincipal.GetRowValues(e.ListSourceRowIndex, "CPF_CNPJ");

                if (cpfCnpj == null || string.IsNullOrEmpty(cpfCnpj.ToString()))
                {
                    e.Value = "";
                    return;
                }

                //if (cpfCnpj.ToString().Length == 11)
                //    e.Value = string.Format(@"{0:000\.000\.000\-00}", long.Parse(cpfCnpj.ToString()));
                //else
                //    e.Value = string.Format(@"{0:00\.000\.000\/0000\-00}", long.Parse(cpfCnpj.ToString()));
                e.Value = cpfCnpj.ToString();
            }
        }

        protected void odsTecnicos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfId.Contains("visibleIndex")
                && hfId.Get("visibleIndex") != null
                && gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO") != null
                && gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_INCLUSAO") != null
                && gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_BAIXA") != null)
            {
                var alvSan = gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString();
                var alvSanInc = gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_INCLUSAO").ToString();
                var alvSanBaixa = gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_BAIXA").ToString();
                int tpProc = Convert.ToInt32(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_TIPO_PROCESSO").ToString());

                switch (tpProc)
                {
                    case 42: e.InputParameters["tp_analise"] = 2;
                        e.InputParameters["id_analise"] = String.IsNullOrEmpty(alvSanBaixa) ? Convert.ToInt32(alvSan) : Convert.ToInt32(alvSanBaixa);
                        break;
                    case 10: e.InputParameters["tp_analise"] = 1;
                        e.InputParameters["id_analise"] = String.IsNullOrEmpty(alvSanInc) ? Convert.ToInt32(alvSan) : Convert.ToInt32(alvSanInc);
                        break;
                    default: e.InputParameters["tp_analise"] = 0;
                        e.InputParameters["id_analise"] = Convert.ToInt32(alvSan);
                        break;
                }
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
                    var idAlv = int.Parse(gridPrincipal.GetRowValues(visibleIndex, "ID_ALVARA_SANITARIO").ToString());
                    var idProcesso = int.Parse(gridPrincipal.GetRowValues(visibleIndex, "ID_PROCESSO").ToString());

                    var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);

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
                                                    <title>Email</title>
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
                Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(controle.Processo.Id, 16587, 16587, "Documento pronto. Aguardando retirada na vigilância sanitária.");

                Singleton<VsControleEntregaAlvaraBLL>.Instance.Update(controle);
            }
        }

        public void CriaControle(ProcessoCDL processo, AlvaraSanitarioCDL alvara)
        {
            if (Singleton<VsControleEntregaAlvaraBLL>.Instance.ExisteControleParaProcesso(processo.Id))
                return;

            var controle = new VsControleEntregaAlvaraCDL();
            controle.Processo = processo;
            controle.DataRetirada = null;
            controle.DataAssinatura = null;
            controle.AlvaraSanitario = alvara;
            Singleton<VsControleEntregaAlvaraBLL>.Instance.Insert(controle);
            ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(controle.Processo.ChaveErpProtocolo);
            Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(controle.Processo.Id, 16587, 16587, "Encaminhado aguardando assinatura.");
        }

        protected void cbMultPrint_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            ITransaction trans = Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                List<object> itensPrint = gridPrincipal.GetSelectedFieldValues("ID_BAIXA", "ID_INCLUSAO", "ID_ALVARA_SANITARIO", "ID_TIPO_PROCESSO", "ID_PROCESSO","ID_INCLUSAO_ATIV");
                foreach (object[] item in itensPrint)
                {
                    var taxas = Singleton<LancamentoSiatuBLL>.Instance.RetornaLancamentosPorProcesso(Convert.ToInt32(item[4]));
                    foreach (var taxa in taxas)
                    {
                        if (taxa.LancamentoSituacao.Id == 1)
                        {
                            Master.MostrarAvisoCallback("Uma destas petições possui taxas em aberto.", cbMultPrint);
                            trans.Rollback();
                            return;
                        }
                    }

                    var idBaixa = item[0].ToString();
                    var idInclusao = item[1].ToString();
                    var idInclusaoAtiv = item[5].ToString();
                    int tipo = Convert.ToInt32(item[3]);
                    if (tipo == 123)//Segunda Via
                    {
                        var idProcesso = Convert.ToInt32(item[4]);
                        var solicitacao = Singleton<VsSolicitacaoSegundaViaBLL>.Instance.RetornaItemPorIdProcesso(idProcesso);
                        solicitacao.DataEmissao = DateTime.Now;
                        Singleton<VsSolicitacaoSegundaViaBLL>.Instance.Update(solicitacao);

                        CriaControle(solicitacao.Processo, null);
                    }

                    PreencherNumeroExercicioPessoaPj(Convert.ToInt32(item[4]));

                    if (tipo == (int)enumTipoProcessoVisa.AlvaraSanitarioInicial || tipo == (int)enumTipoProcessoVisa.AlvaraSanitarioRevalidacao || tipo == (int)enumTipoProcessoVisa.AlvaraSanitarioBaixa)
                    {
                        var alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(item[2].ToString()));
                        if (alv.DataEmissao == null && alv.TipoProcesso.Id == TipoProcessoCDL.proc_alvara_inicial)
                        {
                            alv.DataEmissao = DateTime.Now;
                            var atosAlvara = Singleton<AlvaraSanitarioAtoBLL>.Instance.SelectAlvarasSanitariosAtos(alv.Id);
                            var validade = DateTime.MinValue;
                            foreach (var ato in atosAlvara.Select(c => c.Ato).Where(c => c.ValidadeAlvaraInicial > DateTime.MinValue))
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
                        }
                        else if(alv.DataEmissao == null)
                        {
                            alv.DataEmissao = DateTime.Now;
                        }
                        Singleton<AlvaraSanitarioBLL>.Instance.Update(alv);
                        if (alv.DataValidade < DateTime.Now)
                        {
                            Master.MostrarAvisoCallback("Este alvará não será emitido pois está vencidos.", cbMultPrint);
                            trans.Rollback();
                            return;
                        }
                        CriaControle(alv.Processo, alv);
                    }
                    else if (tipo == (int)enumTipoProcessoVisa.AlvaraSanitarioInclusaoResponsavel)
                    {
                        if (!String.IsNullOrEmpty(idInclusao))
                        {
                            var inclusao = Singleton<VsAlvaraSanitIncRtBLL>.Instance.SelectByKey(int.Parse(idInclusao));
                            //if (inclusao.AlvaraSanitario.DataValidade < DateTime.Now)
                            //{
                            //    Master.MostrarAvisoCallback("Este alvará não será emitido pois está vencidos.", cbMultPrint);
                            //    trans.Rollback();
                            //    return;
                            //}
                            if (inclusao.DataEmissao == null)
                            {
                                inclusao.DataEmissao = DateTime.Now;
                                inclusao.Situacao = EnumSituacaoInclusaoRT.Aprovado;
                                Singleton<VsAlvaraSanitIncRtBLL>.Instance.Update(inclusao);
                                var listIncTec = Singleton<VsAlvsanRespTecIncBLL>.Instance.RetornaTecnicosResponsaveis(inclusao.Id);
                                foreach (var tec in listIncTec)
                                {
                                    AlvaraSanitarioTecnicoCDL alv = new AlvaraSanitarioTecnicoCDL();
                                    alv.Alvara = inclusao.AlvaraSanitario;
                                    alv.ResponsavelTecnico = tec.ResponsavelTecnico;
                                    Singleton<AlvaraSanitarioTecnicoBLL>.Instance.Insert(alv);
                                }
                            }

                            CriaControle(inclusao.Processo, inclusao.AlvaraSanitario);
                        }
                        else
                        {
                            var alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(item[2].ToString()));
                            //if (alv.DataValidade < DateTime.Now)
                            //{
                            //    Master.MostrarAvisoCallback("Este alvará não será emitido pois está vencidos.", cbMultPrint);
                            //    trans.Rollback();
                            //    return;
                            //}
                            if (alv.DataEmissao == null)
                            {
                                alv.DataEmissao = DateTime.Now;
                                Singleton<AlvaraSanitarioBLL>.Instance.Update(alv);
                                CriaControle(alv.Processo, alv);
                            }
                        }
                    }
                    else if (tipo == (int)enumTipoProcessoVisa.AlvaraSanitarioBaixaResponsavelTecnico)
                    {
                        if (!String.IsNullOrEmpty(idBaixa))
                        {
                            var baixa = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.SelectByKey(int.Parse(idBaixa));
                            if (baixa.DataEmissao == null)
                            {
                                baixa.DataEmissao = DateTime.Now;
                                baixa.Situacao = EnumSituacaoBaixaRT.Aprovado;
                                Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.Update(baixa);
                                var listBaixaTec = Singleton<VsAlvsanRespTecBaixaBLL>.Instance.RetornaTecnicosResponsaveis(baixa.Id);
                                foreach (var tec in listBaixaTec)
                                {
                                    Singleton<AlvaraSanitarioTecnicoBLL>.Instance.RemoverTecnicoAlvara(baixa.AlvaraSanitario.Id, tec.ResponsavelTecnico.Id);
                                }

                                CriaControle(baixa.Processo, baixa.AlvaraSanitario);
                            }
                        }
                        else
                        {
                            var alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(item[2].ToString()));
                            if (alv.DataEmissao == null)
                            {
                                alv.DataEmissao = DateTime.Now;
                                Singleton<AlvaraSanitarioBLL>.Instance.Update(alv);
                                CriaControle(alv.Processo, alv);
                            }
                        }
                    }
                    else if (tipo == (int)enumTipoProcessoVisa.AlvaraSanitarioInclusaoAtividade)
                    {
                        if (!String.IsNullOrEmpty(idInclusaoAtiv))
                        {
                            var inclusaoAtiv = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.SelectByKey(Convert.ToInt32(idInclusaoAtiv));
                            if (inclusaoAtiv.DataEmissao == null)
                            {
                                inclusaoAtiv.DataEmissao = DateTime.Now;
                                Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.Update(inclusaoAtiv);
                                var alv = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(inclusaoAtiv.ProcessoOriginal.Id);
                                //if (alv.DataValidade < DateTime.Now)
                                //{
                                //    Master.MostrarAvisoCallback("Este alvará não será emitido pois está vencidos.", cbMultPrint);
                                //    trans.Rollback();
                                //    return;
                                //}
                                var novosAtos = Singleton<VsAlvaraInclusaoAtoBLL>.Instance.RetornaItensPorInclusaoAtividade(inclusaoAtiv.Id);
                                foreach (var ato in novosAtos)
                                {
                                    var novoAlvAto = new AlvaraSanitarioAtoCDL();
                                    novoAlvAto.AlvaraSanitario = alv;
                                    novoAlvAto.Ato = ato.Ato;
                                    novoAlvAto.Qtde = ato.Quantidade;
                                    novoAlvAto.Status = 1;//ATIVO
                                    Singleton<AlvaraSanitarioAtoBLL>.Instance.Insert(novoAlvAto);
                                    CriaControle(inclusaoAtiv.Processo, alv);
                                }
                            }
                        }
                        else
                        {
                            var alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(item[2].ToString()));
                            //if (alv.DataValidade < DateTime.Now)
                            //{
                            //    Master.MostrarAvisoCallback("Este alvará não será emitido pois está vencidos.", cbMultPrint);
                            //    trans.Rollback();
                            //    return;
                            //}
                            if (alv.DataEmissao == null)
                            {
                                alv.DataEmissao = DateTime.Now;
                                CriaControle(alv.Processo, alv);
                            }
                        }
                    }
                }
                var itens = gridPrincipal.GetSelectedFieldValues("ID_ALVARA_SANITARIO", "ID_BAIXA", "ID_TIPO_PROCESSO", "ID_INCLUSAO");
                MultItensImpressao listItens = new MultItensImpressao();
                listItens.ListaBaixaRt = new List<int>();
                listItens.ListaAlvaraIncRt = new List<int>();
                listItens.ListaAlvaraBaixa = new List<int>();
                listItens.ListaAlvara = new List<int>();
                listItens.ListaLicen = new List<int>();
                listItens.ListaAlvaraBaixaRtAntiga = new List<int>();
                foreach (object[] item in itens)
                {
                    if (item[2].ToString().Equals("42"))
                    {
                        if (item[1] != null)
                            listItens.ListaBaixaRt.Add(Convert.ToInt32(item[1]));
                        else
                            listItens.ListaAlvaraBaixaRtAntiga.Add(Convert.ToInt32(item[0]));
                    }
                    else if (item[2].ToString().Equals("61"))
                    {
                        listItens.ListaAlvara.Add(Convert.ToInt32(item[0]));
                    }
                    else if (item[2].ToString().Equals("7"))
                    {
                        listItens.ListaAlvaraBaixa.Add(Convert.ToInt32(item[0]));
                    }
                    else if (item[2].ToString().Equals("10"))
                    {
                        if (String.IsNullOrEmpty(item[3].ToString()))
                        {
                            listItens.ListaAlvara.Add(Convert.ToInt32(item[0]));
                        }
                        else
                        {
                            var alv = Singleton<VsAlvaraSanitIncRtBLL>.Instance.SelectByKey(int.Parse(item[3].ToString())).AlvaraSanitario;
                            if (alv.DataEmissao == null)
                            {
                                var inclusao = Singleton<VsAlvaraSanitIncRtBLL>.Instance.SelectByKey(int.Parse(item[3].ToString()));
                                var listIncTec = Singleton<VsAlvsanRespTecIncBLL>.Instance.RetornaTecnicosResponsaveis(inclusao.Id);
                                if (alv.AlvaraSanitarioAnterior == null || alv.AlvaraSanitarioAnterior.DataEmissao == null)
                                {
                                    trans.Rollback();
                                    Master.MostrarAvisoCallback("A inclusão de responsável técnico "+ inclusao.Processo.Numero +"/"+ inclusao.Processo.Exercicio +" não pode ser impressa, pois não existe o alvará correspondente a mesma, ainda não foi emitido.", cbEmitirAlvara);
                                    return;
                                }
                                foreach (var tec in listIncTec)
                                {
                                    AlvaraSanitarioTecnicoCDL alvTec = new AlvaraSanitarioTecnicoCDL();
                                    alvTec.Alvara = alv.AlvaraSanitarioAnterior;
                                    alvTec.ResponsavelTecnico = tec.ResponsavelTecnico;
                                    Singleton<AlvaraSanitarioTecnicoBLL>.Instance.Insert(alvTec);
                                }
                                listItens.ListaAlvaraIncRt.Add(alv.AlvaraSanitarioAnterior.Id);
                            }
                            else
                                listItens.ListaAlvaraIncRt.Add(alv.Id);
                        }
                    }
                    else
                    {
                        listItens.ListaAlvara.Add(Convert.ToInt32(item[0]));
                        listItens.ListaLicen = new List<int>();
                    }
                }
                Session["listaMult"] = listItens;
                ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/EmissaoAlvara/MultImpressaoItens.aspx");
                trans.Commit();
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex);
                Master.MostrarAvisoCallback("Ocorreu um problema ao emitir os alvarás. Código do erro: " + token, cbMultPrint);
                trans.Rollback();
            }
        }

        protected void cbMultAssinaturas_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var trans = Singleton<VsControleEntregaAlvaraBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                List<object> itens = gridPrincipal.GetSelectedFieldValues(new string[] { "ID_ALVARA_SANITARIO", "ID_CONTROLE", "ID_PROCESSO" });

                foreach (object[] item in itens)
                {
                    var idContr = int.Parse(item[1].ToString());
                    var controle = Singleton<VsControleEntregaAlvaraBLL>.Instance.SelectByKey(idContr);
                    controle.DataAssinatura = DateTime.Now;
                    Singleton<VsControleEntregaAlvaraBLL>.Instance.Update(controle);
                    var idAlv = int.Parse(item[0].ToString());
                    var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);
                    var idProcesso = int.Parse(item[2].ToString());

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

                    ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(controle.Processo.ChaveErpProtocolo);
                    Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(controle.Processo.Id, 16587, 16587, "Documento pronto. Aguardando retirada na vigilância sanitária.");

                }

                trans.Commit();
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex);
                Master.MostrarAvisoCallback("Ocorreu um problema ao inserir a data de assinatura. Código do erro: " + token, cbMultAssinaturas);
                trans.Rollback();
            }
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
                Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(controle.Processo.Id, 16587, 16587, "Documento retirado em " + String.Format("{0:dd/MM/yyyy}", (DateTime)dtDataRet.Value) + " por " + tbNomeRet.Text + ".");

            }
        }

        protected void cbGeraLancamento_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            ITransaction trans = Singleton<AtoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
                int idTipo = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_TIPO_PROCESSO").ToString());
                int idProc = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_PROCESSO").ToString());
                var alvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);
                var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(idProc));
                var listInt = new List<int>();
                foreach(var id in gvAtosLanc.GetSelectedFieldValues("Id"))
                {
                    if (!String.IsNullOrEmpty(id.ToString()))
                        listInt.Add(Convert.ToInt32(id));
                }
                var list = Singleton<AlvaraSanitarioAtoBLL>.Instance.InstanciaListaPorId(listInt);
                TipoProcessoCDL tipoProcesso = Singleton<TipoProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(idTipo));
                int idLancamento = 0;
                double valorTotal = 0;

                if (list != null)
                {
                    foreach (var item in list)
                    {
                        if (item.Ato.RequerQtdade)
                            valorTotal += item.Ato.Valor * item.Qtde;
                        else
                            valorTotal += item.Ato.Valor;
                        //Evita que o NHibernate tente persistir o ato, o que causa erro devido a problema no mapeamento da classe (Ato.hbm.xml)
                        //CurrentSession.Evict(ato);
                    }
                }

                if (valorTotal > 0)
                {
                    DateTime dataVenc = new DateTime();
                    var dataPet = Convert.ToDateTime(processo.DataAbertura);
                    dataVenc = dataVenc.AddMonths(dataPet.Month);
                    dataVenc = dataVenc.AddDays(dataPet.Day);
                    dataVenc = dataVenc.AddYears(Convert.ToInt32(spExerc.Value));
                    if (Convert.ToInt32(spExerc.Value) == DateTime.Now.Year)
                        dataVenc = dataVenc.AddDays(30);
                    string s;
                    idLancamento =
                        Singleton<LancamentoVisaBLL>.Instance.GeraLancamentoAlvaraProcessoVisa(
                            valorTotal,
                            tipoProcesso,
                            processo.Id,
                            dataVenc,
                            string.Format("Lançamento referente ao processo {0}/{1} - {2}", processo.Numero, DateTime.Now.Year, tipoProcesso.Nome),
                            trans,
                            alvaraSanitario,
                            Convert.ToInt32(spExerc.Value),
                            out s
                        );

                    trans.Commit();
                }
            }
            catch (Exception ex)
            {
                LogToken token = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um erro ao gerar o lançamento. Erro: " + token, cbGeraLancamento);
            }
        }

        protected void odsAtosLanc_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null && gridPrincipal.VisibleRowCount > 0 && gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO") != null)
                e.InputParameters["idAlv"] = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
        }

        protected void gvAtosLanc_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "atoValor")
            {
                var gvSubPrincipal = sender as ASPxGridView;
                var atoAlv = (AlvaraSanitarioAtoCDL)gvAtosLanc.GetRow(e.ListSourceRowIndex);

                e.Value = String.Format("{0:C2}", Singleton<UfirBLL>.Instance.ConverteUfirParaReal(atoAlv.Ato.Valor, DateTime.Now.Year));
            }
        }

        protected void gvAtosLanc_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvAtosLanc.DataBind();
        }

        protected void gvSubPrincipal_Load(object sender, EventArgs e)
        {
            if (hfId.Contains("visibleIndex") && !String.IsNullOrEmpty(hfId["visibleIndex"].ToString()))
            {
                if (gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_TIPO_PROCESSO") == null)
                    return;
                var status = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_TIPO_PROCESSO").ToString());
                List<LancamentoCDL> lancamentos = new List<LancamentoCDL>();
                var taxas = Singleton<AlvaraSanitarioLancamentoBLL>.Instance.RetornaLancamentosPorAlvara(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString()));
                foreach (var lanc in taxas)
                {
                    lancamentos.Add(lanc.Lancamento);
                }
                if (status == 123 || status == 42 || status == 10 || status == 61)
                {
                    lancamentos.Clear();
                    var idProc = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_PROCESSO").ToString());
                    var list = Singleton<VsProcessoLancamentoBLL>.Instance.RetornaLancsProc(idProc);
                    if (!list.Any())
                        lancamentos = (List<LancamentoCDL>)Singleton<LancamentoBLL>.Instance.RetornaLancamentosPorProcesso(idProc);
                    else
                        foreach (var lanc in list)
                        {
                            lancamentos.Add(lanc.Lancamento);
                        }
                }
                var gvSubPrincipal = sender as ASPxGridView;
                gvSubPrincipal.DataSource = lancamentos;
            }
        }

        protected void hlEmitir_Load(object sender, EventArgs e)
        {
            ASPxHyperLink link = sender as ASPxHyperLink;
            var container = link.NamingContainer as GridViewDetailRowTemplateContainer;

            var idBaixa = gridPrincipal.GetRowValues(container.VisibleIndex, "ID_TIPO_PROCESSO").ToString();
            link.Text = !idBaixa.Equals("42") ? "Emitir Alvará" : "Emitir certidão de baixa";
            
            string idInclusao = gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_INCLUSAO").ToString();
            if (!String.IsNullOrEmpty(idInclusao))
            {
                var inclusao = Singleton<VsAlvaraSanitIncRtBLL>.Instance.SelectByKey(Convert.ToInt32(idInclusao));
                if (inclusao.AlvaraSanitario.DataEmissao == null && inclusao.AlvaraSanitario.AlvaraSanitarioAnterior == null)
                    link.ClientSideEvents.Click = "function(s, e){ popupAlvAnt.Show(); gvAlvAnt.PerformCallback(); }";
            }
        }

        protected void cbObsAlv_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && !String.IsNullOrEmpty(hfId["visibleIndex"].ToString()))
            {
                var trans = Singleton<AlvaraSanitarioAtoBLL>.Instance.CurrentSession.BeginTransaction();
                try
                {
                    var idAlv = Convert.ToInt32(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO"));
                    var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);
                    if (alvara.Obs != memoObsAlv.Text)
                    {
                        alvara.Obs = memoObsAlv.Text;
                        Singleton<AlvaraSanitarioBLL>.Instance.Update(alvara);
                        Master.MostrarAvisoCallback("Alterado com sucesso.", cbObsAlv);
                        trans.Commit();
                    }
                    else
                        trans.Rollback();

                }
                catch (Exception ex)
                {
                    var token = Global.Log(ex);
                    Master.MostrarAvisoCallback("Ocorreu um problema ao alterar a observação. Token: " + token, cbObsAlv);
                    trans.Rollback();
                }
            }
        }

        protected void cbPanelObsAlv_Callback(object sender, CallbackEventArgsBase e)
        {
            if (hfId.Contains("visibleIndex") && !String.IsNullOrEmpty(hfId["visibleIndex"].ToString()))
            {
                var idAlv = Convert.ToInt32(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO"));
                var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);
                if (alvara != null)
                    memoObsAlv.Text = alvara.Obs;
                else
                    memoObsAlv.Text = "";
            }
        }

        protected void cbAlteraValidade_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && !String.IsNullOrEmpty(hfId["visibleIndex"].ToString()) && dtDataValidade.Date != null)
            {
                var trans = Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.BeginTransaction();
                try
                {
                    int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
                    var alvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);
                    if (dtDataValidade.Date < alvaraSanitario.DataPeticao)
                    {
                        Master.MostrarAvisoCallback("A data selecionada é menor que a data de petição.", cbAlteraValidade);
                        trans.Rollback();
                        return;
                    }
                    alvaraSanitario.DataValidade = dtDataValidade.Date;
                    Singleton<AlvaraSanitarioBLL>.Instance.Update(alvaraSanitario);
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
        
        protected void gvAlvAnt_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            string idInclusao = gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_INCLUSAO").ToString();
            int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
            AlvaraSanitarioCDL alvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);
            if (!String.IsNullOrEmpty(idInclusao))
            {
                string sql = @"select *
                              from vs_alvara_sanitario alv
                             where alv.id_pessoa = " + alvaraSanitario.Pessoa.Id + @"
                               and alv.ativo = 'S'
                               and alv.id <> " + alvaraSanitario.Id + @"
                               and alv.id_tipo_processo in (2,3)
                             order by alv.data_peticao desc";
                fsqlAlvaraAnt.SelectCommand = sql;
                gvAlvAnt.DataBind();
            }
        }

        protected void gvAlvAnt_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Convert.ToInt32(e.GetListSourceFieldValue("ID")));
            switch (e.Column.FieldName)
            {
                case "PROCESSO": e.Value = alvara.Processo.Numero + "/" + alvara.Processo.Exercicio;
                    break;
                case "CpfCnpj": e.Value = alvara.Pessoa.CpfCnpjFormatado;
                    break;
                case "Status": alvara.Status.ToString();
                    break;
                case "TipoProcesso": e.Value = Singleton<TipoProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(e.GetListSourceFieldValue("ID_TIPO_PROCESSO"))).Nome;
                    break;
            }
        }

        protected void cbGravarAlvaraAnt_Callback(object source, CallbackEventArgs e)
        {
            if (gvAlvAnt.Selection.Count == 0)
            {
                Master.MostrarAvisoCallback("Selecione um alvará.", cbGravarAlvaraAnt);
                return;
            }

            string idInclusao = gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_INCLUSAO").ToString();
            int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
            AlvaraSanitarioCDL alvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);

            var trans = Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Convert.ToInt32(gvAlvAnt.GetSelectedFieldValues("ID")[0]));
                var alvInc = Singleton<VsAlvaraSanitIncRtBLL>.Instance.SelectByKey(Convert.ToInt32(idInclusao)).AlvaraSanitario;
                alvInc.AlvaraSanitarioAnterior = alvara;
                Singleton<AlvaraSanitarioBLL>.Instance.Update(alvInc);

                if (alvInc.DataEmissao == null)
                {
                    var inclusao = Singleton<VsAlvaraSanitIncRtBLL>.Instance.SelectByKey(Convert.ToInt32(idInclusao));
                    var listIncTec = Singleton<VsAlvsanRespTecIncBLL>.Instance.RetornaTecnicosResponsaveis(inclusao.Id);
                    foreach (var tec in listIncTec)
                    {
                        AlvaraSanitarioTecnicoCDL alvTec = new AlvaraSanitarioTecnicoCDL();
                        alvTec.Alvara = alvInc.AlvaraSanitarioAnterior;
                        alvTec.ResponsavelTecnico = tec.ResponsavelTecnico;
                        Singleton<AlvaraSanitarioTecnicoBLL>.Instance.Insert(alvTec);
                    }
                    Session["idAlvara"] = alvInc.AlvaraSanitarioAnterior.Id.ToString();
                    ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/EmissaoAlvara/EmissaoAlvaraPdf.aspx");
                }
                else
                {
                    Session["idAlvara"] = alvaraSanitario.Id.ToString();
                    ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/EmissaoAlvara/EmissaoAlvaraPdf.aspx");
                }

                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var token = Global.Log(ex);
                Master.MostrarAvisoCallback("Ocorreu um erro ao tentar alterar o alvará. Erro: " + token, cbGravarAlvaraAnt);
            }
        }

        protected void popupAlteraValidade_WindowCallback(object source, PopupWindowCallbackArgs e)
        {
            if (hfId.Contains("visibleIndex") && !String.IsNullOrEmpty(hfId["visibleIndex"].ToString()))
            {
                int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
                var alvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);
                dtDataValidade.Date = alvaraSanitario.DataValidade != null ? (DateTime)alvaraSanitario.DataValidade : DateTime.Now;
            }
        }

        private static void PreencherNumeroExercicioPessoaPj(int idProcesso)
        {
            AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(idProcesso);
            if (alvara != null)
            {
                PessoaPjContribuinteCDL pessoaPjCont = Singleton<PessoaPjContribuinteBLL>.Instance.SelectByKey(alvara.Pessoa.Id);
                if (pessoaPjCont != null)
                {
                    pessoaPjCont.NroAlvaraVigSanitaria = alvara.Processo.Numero + "/" + alvara.Processo.Exercicio;
                    Singleton<PessoaPjContribuinteBLL>.Instance.Update(pessoaPjCont);
                }
            }
        }
    }
}