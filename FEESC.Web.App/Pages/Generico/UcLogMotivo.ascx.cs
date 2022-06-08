using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Generico
{
    public partial class UcLogMotivo : System.Web.UI.UserControl
    {
        //Propriedades no HiddenField
        //idProcesso (Obrigatório)
        //idAnaliseSetor
        //idFiscalEnvio
        //*evento - o evento que será realizado
        //callback - oque vai ser feito depois do evento. (Opcional)

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void cbEvento_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (String.IsNullOrEmpty(hfDadosMot.Get("evento").ToString()))
                return;

            ITransaction trans = Singleton<ProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                ProcessoCDL processo = Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(hfDadosMot.Get("idProcesso")));
                TipoProcessoCDL tipoProcesso = Singleton<TipoProcessoBLL>.Instance.RetornaTipoProcessoPorNumeroEExercicioDoProcesso(processo.Numero, processo.Exercicio);
                FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(Convert.ToInt32(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu));

                //Use sempre prefixo nas variaveis. Por exemplo, no evento RetomarAnaliseDoc, a Analise de documentacao de setor se chama RetAnaliseDocSetor.
                switch (hfDadosMot.Get("evento").ToString())
                {
                    #region AssumirAnalise
                    case "AssumirAnalise":
                        IList<SwFiscFiscalSetorCDL> setoresUsuario = Singleton<SwFiscFiscalSetorBLL>.Instance.RetornaSetoresDoFiscal(fiscal.Id);
                        VsAnaliseDocSetorCDL analiseSetor = Singleton<VsAnaliseDocSetorBLL>.Instance.SelectByKey(Convert.ToInt32(hfDadosMot.Get("idAnaliseSetor")));
                        SwFiscFiscalSetorCDL fiscalSetor = null;
                        foreach (var item in setoresUsuario)
                            if (item.Setor == analiseSetor.Setor)
                                fiscalSetor = item;
                        if (fiscalSetor == null)
                        {
                            trans.Rollback();
                            cbEvento.JSProperties["cpMensagem"] = "Você não tem acesso aos setores desta análise.";
                            return;
                        }
                        Singleton<VsAnaliseDocFiscalBLL>.Instance.GravarAnaliseDocFiscal(processo.Id, analiseSetor.Setor.Id, fiscalSetor.Id);
                        string operacao = fiscal.Usuario.Nome + " assumiu a análise de documentação do processo " + processo.ToString() + " no setor " + analiseSetor.Setor.Descricao;
                        Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, operacao, memoMotivo.Text);
                        cbEvento.JSProperties["cpMensagem"] = "Assumida análise de documentação com sucesso.";
                        break;
                    #endregion
                    #region EnviarParaOutroFiscal
                    case "EnviarParaOutroFiscal": IList<VsAnaliseDocFiscalCDL> listaFiscais = Singleton<VsAnaliseDocFiscalBLL>.Instance.RetornaListaPorAnaliseSetor(Convert.ToInt32(hfDadosMot.Get("idAnaliseSetor")));
                        foreach (var fisc in listaFiscais)
                        {
                            if (fisc.Fiscal.Id == Convert.ToInt32(hfDadosMot.Get("idFiscalEnvio")))
                            {
                                trans.Rollback();
                                cbEvento.JSProperties["cpMensagem"] = "O fiscal em questão, já se encontra na análise.";
                                return;
                            }
                            else if (fisc.Fiscal.Id == fiscal.Id)
                            {
                                Singleton<VsAnaliseDocFiscalBLL>.Instance.Delete(fisc);
                            }
                        }
                        VsAnaliseDocFiscalCDL novoFiscal = new VsAnaliseDocFiscalCDL();
                        novoFiscal.Fiscal = Singleton<FiscalBLL>.Instance.SelectByKey(Convert.ToInt32(hfDadosMot.Get("idFiscalEnvio")));
                        novoFiscal.DataEnvio = DateTime.Now;
                        novoFiscal.AnaliseDocSetor = Singleton<VsAnaliseDocSetorBLL>.Instance.SelectByKey(Convert.ToInt32(hfDadosMot.Get("idAnaliseSetor")));
                        Singleton<VsAnaliseDocFiscalBLL>.Instance.Insert(novoFiscal);
                        string operacaoLog = fiscal.Usuario.Nome + " envio a análise de documentação do processo " + processo.ToString() + ", do setor " + novoFiscal.AnaliseDocSetor.Setor.Descricao + " para o fiscal " + novoFiscal.Fiscal.Usuario.Nome + ".";
                        Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, operacaoLog, memoMotivo.Text);
                        cbEvento.JSProperties["cpMensagem"] = "Análise enviada com sucesso.";
                        break;
                    #endregion
                    #region RetormarAnaliseDoc
                    case "RetomarAnaliseDoc": VsAnaliseDocSetorCDL retAnaliseDocSetor = Singleton<VsAnaliseDocSetorBLL>.Instance.SelectByKey(Convert.ToInt32(hfDadosMot.Get("idAnaliseSetor")));
                        VsAnaliseDocumentacaoCDL retAnaliseDoc = retAnaliseDocSetor.AnaliseDocumentacao;
                        retAnaliseDoc.DataConclusao = null;
                        retAnaliseDoc.Aprovado = false;
                        Singleton<VsAnaliseDocumentacaoBLL>.Instance.Update(retAnaliseDoc);
                        retAnaliseDocSetor.DataConclusao = null;
                        Singleton<VsAnaliseDocSetorBLL>.Instance.Update(retAnaliseDocSetor);
                        string RetOperacaoLog = fiscal.Usuario.Nome + " reabriu a análise de documentação do processo " + processo.ToString();
                        Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, RetOperacaoLog, memoMotivo.Text);
                        cbEvento.JSProperties["cpMensagem"] = "Análise reaberta com sucesso.";
                        break;
                    #endregion
                    #region AlterarObsAlvaraSanitario
                    case "AlterarObsAlvaraSanitario": AlvaraSanitarioCDL alvaraAlteraObs = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(processo.Id);
                        string novoTextoAlvObs = Convert.ToString(hfDadosMot.Get("novoTextoAlvObs"));
                        if (alvaraAlteraObs.Obs != novoTextoAlvObs)
                        {
                            alvaraAlteraObs.Obs = novoTextoAlvObs;
                            Singleton<AlvaraSanitarioBLL>.Instance.Update(alvaraAlteraObs);
                            cbEvento.JSProperties["cpMensagem"] = "Alterado a observação do alvará com sucesso.";
                        }
                        string AltObsAlvOperacao = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Nome + " alterou a observação do alvará sanitário com processo " + processo.ToString();
                        Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, AltObsAlvOperacao, memoMotivo.Text);
                        break;
                    #endregion
                    #region AlterarDataValidade
                    case "AlterarDataValidade":
                        DateTime altDtValNovaData = Convert.ToDateTime(hfDadosMot.Get("altDtValNovaData"));
                        DateTime dataVelha = new DateTime();
                        if (tipoProcesso.Id.Equals(2) || tipoProcesso.Id.Equals(3))
                        {
                            AlvaraSanitarioCDL altDtValAlv = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(processo.Id);
                            if (altDtValNovaData < altDtValAlv.DataPeticao)
                            {
                                cbEvento.JSProperties["cpMensagem"] = "A data selecionada é menor que a data de petição.";
                                trans.Rollback();
                                return;
                            }
                            dataVelha = altDtValAlv.DataValidade.Value;
                            altDtValAlv.DataValidade = altDtValNovaData;
                            Singleton<AlvaraSanitarioBLL>.Instance.Update(altDtValAlv);
                            cbEvento.JSProperties["cpMensagem"] = "A data de validade foi alterada com sucesso.";
                        }
                        else if (tipoProcesso.Id.Equals(12) || tipoProcesso.Id.Equals(29))
                        {
                            var altDtValLicenca = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(processo.Id);
                            if (altDtValNovaData < altDtValLicenca.DataPeticao)
                            {
                                cbEvento.JSProperties["cpMensagem"] = "A data selecionada é menor que a data de petição.";
                                trans.Rollback();
                                return;
                            }
                            dataVelha = altDtValLicenca.DataValidade.Value;
                            altDtValLicenca.DataValidade = altDtValNovaData;
                            Singleton<LicencaTransporteBLL>.Instance.Update(altDtValLicenca);
                            cbEvento.JSProperties["cpMensagem"] = "A data de validade foi alterada com sucesso.";
                        }
                        string altDtOperacao = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Nome + " alterou a data de validade de " + dataVelha.ToString() + ", para " + altDtValNovaData.ToString() + " do processo " + processo.ToString();
                        Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, altDtOperacao, memoMotivo.Text);
                        break;
                    #endregion
                    #region VoltarAnaliseParaCoordenador
                    case "VoltarAnaliseParaCoordenador":
                        VsAnaliseDocSetorCDL voltAnalise = Singleton<VsAnaliseDocSetorBLL>.Instance.SelectByKey(Convert.ToInt32(hfDadosMot.Get("idAnaliseSetor")));
                        IList<VsAnaliseDocFiscalCDL> voltFiscaisAnalise = Singleton<VsAnaliseDocFiscalBLL>.Instance.RetornaListaPorAnaliseSetor(voltAnalise.Id);
                        foreach (var item in voltFiscaisAnalise)
                            Singleton<VsAnaliseDocFiscalBLL>.Instance.Delete(item);
                        string voltObsOperacao = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Nome + " voltou a análise de documentação do processo " + processo.ToString() + " para a coordenação.";
                        Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, voltObsOperacao, memoMotivo.Text);
                        cbEvento.JSProperties["cpMensagem"] = "Análise devolvida com sucesso.";
                        break;
                    #endregion
                    #region ConcederSituacaoLancamento
                    case "ConcederSituacaoLancamento":
                        var cslIdLancamento = Convert.ToInt32(hfDadosMot.Get("idLancamento"));
                        var cslSituacao = Convert.ToInt32(hfDadosMot.Get("situacao"));

                        if (cslIdLancamento == 0)
                            throw new ArgumentNullException("Não possui id do lançamento!");

                        var cslLancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(cslIdLancamento);
                        var cslUsuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                        var cslMsgOperacao = "";
                        //1 - Cancelamento / 2 - Isenção
                        if (cslSituacao == 1)
                        {
                            Singleton<LancamentoBLL>.Instance.CancelaLancamentoSIATU(DateTime.Now, null, null,
                                string.Format(@"Lançamento cancelado pelo usuário {0}", cslUsuario.Nome),
                                cslLancamento.Id, 2, 4, cslLancamento.Processo.Id, Convert.ToInt32(cslUsuario.IdUsuarioSiatu), trans);
                            cslMsgOperacao = "Cancelamento de lançamento feito pelo usuário " + cslUsuario.Nome;
                        }
                        else if (cslSituacao == 2)
                        {
                            Singleton<LancamentoBLL>.Instance.CancelaLancamentoSIATU(DateTime.Now, null, null,
                                string.Format(@"Lançamento cancelado pelo usuário {0}", cslUsuario.Nome),
                                cslLancamento.Id, 2, 161, cslLancamento.Processo.Id, Convert.ToInt32(cslUsuario.IdUsuarioSiatu), trans);
                            cslMsgOperacao = "Isenção de lançamento feito pelo usuário " + cslUsuario.Nome;
                        }

                        Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, cslMsgOperacao, memoMotivo.Text, EnumCodigoTipoLog.CancelamentoDeTaxa);
                        cbEvento.JSProperties["cpMensagem"] = "Operação realizada com sucesso!";
                        break;
                    #endregion
                    #region ReabrirProcessoVisa
                    case "ReabrirProcessoVisa":
                        {
                            var rpvAnalise = Singleton<VsAnaliseDocumentacaoBLL>.Instance.RetornaUltimaAnalisePorProcesso(processo.Id);

                            bool existeFiscalizacao = Singleton<VsFiscalizacaoBLL>.Instance.VerificaSeExisteFiscalizacaoPorProcesso(processo.Id);
                            if (existeFiscalizacao || rpvAnalise != null)
                            {
                                VsFiscalizacaoCDL novaFiscalizacao = Singleton<VsFiscalizacaoBLL>.Instance.CriaFiscalizacao(processo, Singleton<PessoaBLL>.Instance.SelectByKey(processo.IdPessoa));

                                var rpvAnalisesDocSetor = Singleton<VsAnaliseDocSetorBLL>.Instance.RetornaUltimasAnalisesSetorPorAnalise(rpvAnalise.Id);
                                foreach (var rpvAnaliseDocSetor in rpvAnalisesDocSetor)
                                {
                                    Singleton<VsFiscalizacaoSetorBLL>.Instance.CriaFiscalizacaoSetor(novaFiscalizacao, rpvAnaliseDocSetor);
                                }
                            }

                            switch (tipoProcesso.Id)
                            {
                                case 2:
                                case 3:
                                case 7:
                                    {
                                        var rpvAlvara = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(processo.Id);
                                        rpvAlvara.Ativo = "S";
                                        rpvAlvara.AlvaraSanitarioAtual = true;
                                        Singleton<AlvaraSanitarioBLL>.Instance.Update(rpvAlvara);
                                        break;
                                    }
                                case 10:
                                    {
                                        var rpvInclusaoRt = Singleton<VsAlvaraSanitIncRtBLL>.Instance.RetornaAlvaraInclusaoRT(processo.Id);
                                        rpvInclusaoRt.Ativo = true;
                                        rpvInclusaoRt.Situacao = EnumSituacaoInclusaoRT.Pendente;
                                        Singleton<VsAlvaraSanitIncRtBLL>.Instance.Update(rpvInclusaoRt);
                                        break;
                                    }
                                case 12:
                                case 21:
                                case 29:
                                    {
                                        var rpvLicenca = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(processo.Id);
                                        rpvLicenca.Ativo = "S";
                                        rpvLicenca.LicencaAtual = true;
                                        Singleton<LicencaTransporteBLL>.Instance.Update(rpvLicenca);
                                        break;
                                    }
                                case 42:
                                    {
                                        var rpvBaixaRt = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.RetornaAlvaraBaixaRT(processo.Id);
                                        rpvBaixaRt.Ativo = true;
                                        rpvBaixaRt.Situacao = EnumSituacaoBaixaRT.Pendente;
                                        Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.Update(rpvBaixaRt);
                                        break;
                                    }
                                case 61:
                                    {
                                        var rpvInclusaoAtiv = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.RetornaInclusaoPorProcesso(processo.Id);
                                        rpvInclusaoAtiv.Ativo = false;
                                        rpvInclusaoAtiv.Situacao = SituacaoInclusaoAtividade.Pendente;
                                        Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.Update(rpvInclusaoAtiv);
                                        break;
                                    }
                                case 123:
                                    {
                                        var rpvSolicitacaoSegundaVia = Singleton<VsSolicitacaoSegundaViaBLL>.Instance.RetornaItemPorIdProcesso(processo.Id);
                                        rpvSolicitacaoSegundaVia.Ativo = true;
                                        Singleton<VsSolicitacaoSegundaViaBLL>.Instance.Update(rpvSolicitacaoSegundaVia);
                                        break;
                                    }
                            }

                            var rpvNomeUsuarioLogado = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Nome;
                            var nomeUsuarioLogado = "O usuário " + rpvNomeUsuarioLogado + " reabriu o processo " + processo.ToString();
                            Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, nomeUsuarioLogado, memoMotivo.Text);

                            cbEvento.JSProperties["cpMensagem"] = "Processo reaberto com sucesso!";
                            break;
                        }
                    #endregion
                }
                hfDadosMot.Clear();
                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken token = Global.Log(ex);
                trans.Rollback();
                cbEvento.JSProperties["cpMensagem"] = "Ocorreu um erro ao realizar a ação. Erro: " + token;
            }
        }

        /*protected void cbpMotivo_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            memoMotivo.Text = "";
            cbEvento.ClientSideEvents.CallbackComplete = @"function(s, e) {
                        popupMotivo.Hide();
                        ApresentarMensagemPopup(s.cpMensagem,'Motivo',250,'info');";
            cbEvento.ClientSideEvents.CallbackComplete +=
                String.IsNullOrEmpty(hfDadosMot.Get("callback").ToString()) ?
                "}" : hfDadosMot.Get("callback") + "}";
        }*/
    }
}