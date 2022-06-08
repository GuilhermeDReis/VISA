using System;
using System.Collections.Generic;
using System.Text;
using Aquarium.Data;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using FEESC.Framework;
using FEESC.Framework.BLL;

namespace Visa
{
    public class LICENCA_TRANSPORTE : BusinessRules, IActionHandler
    {
        protected override void AfterSqlAction(ActionArgs args, ActionResult result)
        {
            Singleton<FeescLogSistemasBLL>.Instance.GravaLog(args, result);
        }

        [ControllerAction("LICENCA_TRANSPORTE", "grid", "Custom", ActionPhase.Execute)]//Lista de Licença transportes
        [ControllerAction("LICENCA_TRANSPORTE", "grid1", "Custom", ActionPhase.Execute)]//Lista de Licença transportes Vencidas
        [ControllerAction("LICENCA_TRANSPORTE", "grid2", "Custom", ActionPhase.Execute)]//Lista de Licença transportes Lanc. Pagos/Cancelados
        [ControllerAction("LICENCA_TRANSPORTE", "grid3", "Custom", ActionPhase.Execute)]//Lista de Licença transportes Lanc. Abertos
        [ControllerAction("LICENCA_TRANSPORTE", "grid4", "Custom", ActionPhase.Execute)]//Lista de Licença transportes Vencidas Sem Atos
        protected void EmitirLicenca()
        {
            bool ok = false;
            if (Arguments.CommandArgument.Equals("Emitir"))
            {
                if (Arguments["DATA_EMISSAO"].Value == null)
                    throw new Exception("O campo data emissão não foi preenchido.");
                if (Arguments["DATA_VALIDADE"].Value == null)
                    throw new Exception("O campo data validade não foi preenchido.");
                if (Arguments["ID_TIPO_PROCESSO"].Value.Equals(TipoProcessoCDL.proc_alvara_baixa) || Arguments["ID_TIPO_PROCESSO"].Value.Equals(TipoProcessoCDL.proc_licenca_transporte_baixa))
                    throw new Exception("O tipo de processo deve ser diferente de baixa de licença de transporte.");

                LicencaTransporteCDL licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(Arguments["ID_LICENCA_TRANSPORTE"].Value);
                if ((licenca.EhCovs == "N") || (licenca.EhCovs == null))
                {
                    IList<AlvaraSanitarioLancamentoCDL> listalicenca_lanc = Singleton<AlvaraSanitarioLancamentoBLL>.Instance.GetLancamentosLicenca(licenca);
                    if (listalicenca_lanc.Count == 0)
                        throw new Exception("Não existe lançamentos associados a esse processo.");

                    VsSolicitacaoUsoSaldoCDL solicitacao = Singleton<VsSolicitacaoUsoSaldoBLL>.Instance.retornaSolicitacaoLicencaTransporte(licenca.Id);
                    if (solicitacao != null)
                    {
                        if (solicitacao.Status == EnumStatusSolicitacaoUsoSaldo.Pendente)
                        {
                            //mostar tela para aprovação
                            //Result.NavigateUrl = String.Format("~/Pages/UsoSaldo.aspx?id={0}", solicitacao.Id);
                            Result.NavigateUrl = String.Format("javascript:window.parent.CreateWindow('jjj', 'Solicitação de uso de saldo', '~/Pages/UsoSaldo.aspx?id={0}')", solicitacao.Id);
                            return;
                        }
                        else
                        {
                            LancamentosAbertos();

                            LancamentosPagos(licenca);
                        }
                    }
                    else
                    {
                        LancamentosAbertos();
                        LancamentosPagos(licenca);
                    }

                    //string perro = "";
                    //verifica processo
                    /* if (licenca.Processo != null)
                         if (!Singleton<VsDocProcessoBLL>.Instance.SituacaoDocumento(licenca.Processo.Id, out perro))
                         {
                             throw new Exception(perro);
                         }*/
                }
                var list = Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtosAtivos(licenca.Id);
                if (list.Count == 0)
                    throw new Exception("Esse processo de licença de transporte não possui atos associados.");

                Result.NavigateUrl = string.Format("~/Pages/Relatorio/Licenca/LicencaTransporte.aspx?ID={0}", Arguments["ID_LICENCA_TRANSPORTE"].Value);
                ok = true;
            }
            else
                if (Arguments.CommandArgument.Equals("EmitirBaixa"))
                {
                    if (Arguments["DATA_EMISSAO"].Value == null)
                        throw new Exception("O campo data emissão não foi preenchido.");
                    if (Arguments["DATA_VALIDADE"].Value == null)
                        throw new Exception("O campo data validade não foi preenchido.");
                    if (!Arguments["ID_TIPO_PROCESSO"].Value.Equals(TipoProcessoCDL.proc_licenca_transporte_baixa))
                        throw new Exception("O tipo de processo é diferente de baixa de licença de transporte.");

                    LicencaTransporteCDL licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(Arguments["ID_LICENCA_TRANSPORTE"].Value);
                    if ((licenca.EhCovs == "N") || (licenca.EhCovs == ""))
                    {
                        IList<AlvaraSanitarioLancamentoCDL> listalicenca_lanc = Singleton<AlvaraSanitarioLancamentoBLL>.Instance.GetLancamentosLicenca(licenca);
                        if (listalicenca_lanc.Count > 0)
                        {
                            LancamentosAbertos();
                            LancamentosPagos(licenca);
                        }
                    }
                    Result.NavigateUrl = string.Format("~/Pages/Relatorio/Licenca/BaixaDeLicencaTransporte.aspx?ID={0}", Arguments["ID_LICENCA_TRANSPORTE"].Value);
                    ok = true;
                }
                else
                    if (Arguments.CommandArgument.Equals("GeraLancamento"))
                    {
                        LicencaTransporteCDL licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(Arguments["ID_LICENCA_TRANSPORTE"].Value);

                        var list = Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtosAtivos(licenca.Id);
                        if (list.Count == 0)
                            throw new Exception("Esse processo de licença de transporte não possui atos associados.");


                        if (licenca.TipoProcesso.Id == 127)
                            throw new Exception("Não pode gerar lançamento para processo LEGADO!");

                        LancamentosAbertos();
                        int idlancamento = 0;
                        idlancamento = Singleton<LicencaTransporteBLL>.Instance.GeraLanc(licenca);

                        if (idlancamento > 0)
                        {
                            ok = true;
                            throw new Exception("Lançamento gerado com sucesso!");
                        }
                        else
                            throw new Exception("Ocorreu um erro ao gerar o lançamento.");

                    }
                    else if (Arguments.CommandArgument.Equals("CapaProcesso"))
                    {
                        Result.NavigateUrl = string.Format("~/Pages/Relatorio/Licenca/CapaProcessoLicenca.aspx?ID={0}", int.Parse(Arguments["ID_LICENCA_TRANSPORTE"].Value.ToString()));
                        ok = true;
                        ActionResult result = new ActionResult();
                        Singleton<FeescLogSistemasBLL>.Instance.GravaLog(Arguments, result);
                    }
            if (ok)
            {
                ActionResult result = new ActionResult();
                Singleton<FeescLogSistemasBLL>.Instance.GravaLog(Arguments, result);
            }
        }

        private void LancamentosAbertos()
        {
            LicencaTransporteCDL licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(Arguments["ID_LICENCA_TRANSPORTE"].Value);
            if (Singleton<LicencaTransporteBLL>.Instance.LancamentosLicencaAberto(licenca))
                if (licenca.TipoProcesso.Id != TipoProcessoCDL.proc_licenca_transporte_baixa)
                    throw new Exception("Existem lançamentos em aberto para esse processo.");
        }

        private static void LancamentosPagos(LicencaTransporteCDL licenca)
        {
            if (!Singleton<LicencaTransporteBLL>.Instance.LancamentosAlvaraPago(licenca))
                throw new Exception("Processo sem lançamento pago.");

        }
    }
}
