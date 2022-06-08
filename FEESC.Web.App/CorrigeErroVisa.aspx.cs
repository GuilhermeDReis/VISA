using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.ERP;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Visa
{
    public partial class CorrigeErroVisa : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //GerarLancamentoLicenca(7021);
            //ModificarProcessoGeradoAleatorio(new int[] { 1541715 });
        }

        private void ModificarProcessoGeradoAleatorio(int[] idsProcessos)
        {
            var processos = new List<ProcessoCDL>();
            foreach (var item in idsProcessos)
                processos.Add(Singleton<ProcessoBLL>.Instance.SelectByKey(item));

            ModificarProcessoGeradoAleatorio(processos);
        }

        private void ModificarProcessoGeradoAleatorio(IList<ProcessoCDL> processos)
        {
            using (var trans = Singleton<ProcessoBLL>.Instance.CurrentSession.BeginTransaction())
            {
                try
                {
                    foreach (var processo in processos)
                    {
                        var tipo = Singleton<TipoProcessoBLL>.Instance.RetornaTipoProcessoPorNumeroEExercicioDoProcesso(processo.Numero, processo.Exercicio);
                        var pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(processo.IdPessoa);
                        int idProcessoNovo = Singleton<ProcessoErpBLL>.Instance.CriaProcessoVisa(
                              tipo.IdAssuntoErp,
                              tipo.IdGrupoErp,
                              pessoa.ChaveErp, "Processo aberto para reparo de processo antigo.", "1103", "1103", trans);
                        var processoNovo = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcessoNovo);

                        var analises = Singleton<VsAnaliseDocumentacaoBLL>.Instance.RetornaAnalisePorProcessos(processo.Id);
                        if (analises.Any())
                        {
                            foreach (var item in analises)
                            {
                                item.Processo = processoNovo;
                                Singleton<VsAnaliseDocumentacaoBLL>.Instance.Update(item);
                            }
                        }

                        var fiscalizacoes = Singleton<VsFiscalizacaoBLL>.Instance.RetornaFiscPorProc(processo.Id);
                        if (fiscalizacoes.Any())
                        {
                            foreach (var item in fiscalizacoes)
                            {
                                item.Processo = processoNovo;
                                Singleton<VsFiscalizacaoBLL>.Instance.Update(item);
                            }
                        }

                        var lancamentos = Singleton<LancamentoSiatuBLL>.Instance.RetornaLancamentosPorProcesso(processo.Id);
                        if (lancamentos != null)
                        {
                            foreach (var item in lancamentos)
                            {
                                item.IdProcesso = idProcessoNovo;
                                Singleton<LancamentoSiatuBLL>.Instance.Update(item);
                            }
                        }

                        var controles = Singleton<VsControleEntregaAlvaraBLL>.Instance.RetornaControlePorProcesso(processo.Id);
                        if (controles.Any())
                        {
                            foreach (var item in controles)
                            {
                                item.Processo = processoNovo;
                                Singleton<VsControleEntregaAlvaraBLL>.Instance.Update(item);
                            }
                        }

                        var logs = Singleton<VsVisaLogBLL>.Instance.RetornaLogsDoProcesso(processo.Id);
                        if (logs.Any())
                        {
                            foreach (var item in logs)
                            {
                                item.Processo = processoNovo;
                                Singleton<VsVisaLogBLL>.Instance.Update(item);
                            }
                        }

                        var aquivos = Singleton<VsArquivoProcessoBLL>.Instance.RetornaArquivoDoProcesso(processo.Id);
                        if (aquivos.Any())
                        {
                            foreach (var item in aquivos)
                            {
                                item.Processo = processoNovo;
                                Singleton<VsArquivoProcessoBLL>.Instance.Update(item);
                            }
                        }

                        var docs = Singleton<VsDocProcessoBLL>.Instance.RetornaListaDocumentosProcesso(processo.Id);
                        if (docs != null && docs.Any())
                        {
                            foreach (var item in docs)
                            {
                                item.IdProcesso = idProcessoNovo;
                                Singleton<VsDocProcessoBLL>.Instance.Update(item);
                            }
                        }

                        switch (tipo.Id)
                        {
                            case 2:
                            case 3:
                            case 7:
                                var alv = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(processo.Id);
                                alv.Processo = processoNovo;
                                Singleton<AlvaraSanitarioBLL>.Instance.Update(alv);
                                break;
                            case 10:
                                var inclusao = Singleton<VsAlvaraSanitIncRtBLL>.Instance.RetornaAlvaraInclusaoRT(processo.Id);
                                inclusao.Processo = processoNovo;
                                Singleton<VsAlvaraSanitIncRtBLL>.Instance.Update(inclusao);
                                break;
                            case 12:
                            case 21:
                            case 29:
                                var lic = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(processo.Id);
                                lic.Processo = processoNovo;
                                break;
                            case 42:
                                var baixa = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.RetornaAlvaraBaixaRT(processo.Id);
                                baixa.Processo = processoNovo;
                                Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.Update(baixa);
                                break;
                            case 61:
                                var inclusaoAtiv = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.RetornaInclusaoPorProcesso(processo.Id);
                                inclusaoAtiv.Processo = processoNovo;
                                Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.Update(inclusaoAtiv);
                                break;
                            case 123:
                                var solicitacao = Singleton<VsSolicitacaoSegundaViaBLL>.Instance.RetornaItemPorIdProcesso(processo.Id);
                                solicitacao.Processo = processoNovo;
                                Singleton<VsSolicitacaoSegundaViaBLL>.Instance.Update(solicitacao);
                                break;

                        }

                        Singleton<VsVisaLogBLL>.Instance.Insert(new VsVisaLogCDL
                        {
                            DataLog = DateTime.Now,
                            Observacao = string.Format(@"Processo alterado de {0} para {1}.", processo.ToString(), processoNovo.ToString()),
                            Operacao = "Alteração do processo.",
                            Processo = processoNovo,
                            Usuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado()
                        });
                    }

                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    throw ex;
                }
            }
        }

        private void GerarLancamentoLicenca(int idLicenca)
        {
            using (var trans = Singleton<LicencaTransporteBLL>.Instance.CurrentSession.BeginTransaction())
            {
                string msg = "";
                var lic = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(idLicenca);
                var atos = Singleton<LicencaTransporteAtoBLL>.Instance.RetornaAtosAtivosDoLicenca(lic.Id).Select(x => x.Ato).ToList();
                Singleton<LancamentoVisaBLL>.Instance.GeraLancamentoLicencaTranspPortal(
                            lic.TipoProcesso,
                            lic.Processo.Id,
                            atos,
                            lic.Processo.IdPessoa,
                            lic,
                            lic.LicencaAnterior,
                            trans,
                            out msg,
                            true,
                            false);

                trans.Commit();
            }
        }
    }
}