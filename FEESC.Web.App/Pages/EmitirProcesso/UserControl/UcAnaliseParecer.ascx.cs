using FEESC.Framework;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.EmitirProcesso.UserControl
{
    public partial class UcAnaliseParecer : System.Web.UI.UserControl
    {
        public VsFiscalizacaoCDL fiscalizacao { get; set; }
        public TipoProcessoCDL tipoProcesso { get; set; }
        public AlvaraSanitarioCDL AlvaraSanitario { get; set; }
        public LicencaTransporteCDL LicencaTransporte { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void odsFiscSetores_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (fiscalizacao == null) return;
            e.InputParameters["idFisc"] = fiscalizacao.Id;
        }

        public void AtualizarComponentes()
        {
            gvAnaliseParecer.DataBind();
        }

        protected void cbAcaoAnaliseParecer_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (fiscalizacao == null) return;

            string[] parametros = e.Parameter.Split(';');
            VsFiscalizacaoSetorCDL fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(Convert.ToInt32(parametros[1]));
            ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(fiscSetor.Fiscalizacao.Processo.ChaveErpProtocolo);
            ProcessoCDL processo = fiscalizacao.Processo;
            //TipoProcessoCDL tipoProc = Singleton<TipoProcessoBLL>.Instance.RetornaTipoProcessoPorNumeroEExercicioDoProcesso(processo.Numero, processo.Exercicio);
            switch (parametros[0])
            {
                case "aprovar":
                    fiscSetor.Status = StatusFisc.DeferidoPeloSetorAdm;
                    fiscSetor.Observacao = null;
                    Singleton<VsFiscalizacaoSetorBLL>.Instance.Update(fiscSetor);

                    if (fiscSetor.Status == StatusFisc.DeferidoPeloSetorAdm && fiscSetor.Deferido == DeferidoFisc.Indeferido)
                    {
                        fiscalizacao.StatusFiscalizacao = 3;

                        //alvaraSanitario.Status = EnumStatusAlvara.Indeferido;
                        switch (tipoProcesso.Id)
                        {
                            case 7:
                            case 3:
                            case 2:
                                AlvaraSanitarioCDL alvara = AlvaraSanitario == null ? Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(fiscalizacao.Processo.Id) : AlvaraSanitario;
                                alvara.Status = EnumStatusAlvara.Indeferido;
                                if (alvara.AlvaraSanitarioAnterior != null)
                                {
                                    AlvaraSanitarioCDL alvAnt = alvara.AlvaraSanitarioAnterior;
                                    alvAnt.AlvaraSanitarioAtual = true;
                                    alvAnt.Ativo = "S";
                                    Singleton<AlvaraSanitarioBLL>.Instance.Update(alvAnt);
                                }
                                Singleton<AlvaraSanitarioBLL>.Instance.Update(alvara);
                                break;
                            case 10:
                                VsAlvaraSanitIncRtCDL alvIncRt = Singleton<VsAlvaraSanitIncRtBLL>.Instance.RetornaAlvaraInclusaoRT(fiscalizacao.Processo.Id);
                                alvIncRt.Situacao = EnumSituacaoInclusaoRT.Reprovado;
                                Singleton<VsAlvaraSanitIncRtBLL>.Instance.Update(alvIncRt);
                                break;
                            case 29:
                            case 12:
                            case 21: LicencaTransporteCDL licenca = LicencaTransporte == null ? Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(fiscalizacao.Processo.Id) : LicencaTransporte;
                                licenca.Status = EnumStatusAlvara.Indeferido;
                                if (licenca.LicencaAnterior != null)
                                {
                                    LicencaTransporteCDL licencaAnt = licenca.LicencaAnterior;
                                    licencaAnt.LicencaAtual = true;
                                    licencaAnt.Ativo = "S";
                                    Singleton<LicencaTransporteBLL>.Instance.Update(licencaAnt);
                                }
                                Singleton<LicencaTransporteBLL>.Instance.Update(licenca);
                                break;
                            case 42: VsAlvaraSanitBaixaRtCDL alvBaixaRt = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.RetornaAlvaraBaixaRT(fiscalizacao.Processo.Id);
                                alvBaixaRt.Situacao = EnumSituacaoBaixaRT.Reprovado;
                                Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.Update(alvBaixaRt);
                                break;
                            case 61: VsAlvaraInclusaoAtividadeCDL alvIncAtiv = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.RetornaInclusaoPorProcesso(fiscalizacao.Processo.Id);
                                alvIncAtiv.Situacao = SituacaoInclusaoAtividade.Indeferido;
                                Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.Update(alvIncAtiv);
                                break;
                        }
                        Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(fiscSetor.Fiscalizacao.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), 16587, "Processo indeferido.");
                        break;
                    }
                    else if (fiscSetor.Status == StatusFisc.DeferidoPeloSetorAdm && fiscSetor.Deferido == DeferidoFisc.Deferido)
                    {
                        IList<VsFiscalizacaoSetorCDL> listaFiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.RetornaFiscSetoresAtuaisDaFiscalizacao(fiscalizacao.Id);
                        bool podeDeferir = true;
                        foreach (var item in listaFiscSetor)
                        {
                            if (item.Status != StatusFisc.DeferidoPeloSetorAdm)
                                podeDeferir = false;
                        }
                        if (podeDeferir)
                        {
                            fiscalizacao.StatusFiscalizacao = 2;
                            switch (tipoProcesso.Id)
                            {
                                case 7:
                                case 3:
                                case 2:
                                    //AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(fiscalizacao.Processo.Id);
                                    AlvaraSanitarioCDL alvara = AlvaraSanitario == null ? Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(fiscalizacao.Processo.Id) : AlvaraSanitario;

                                    alvara.Status = EnumStatusAlvara.Deferido;
                                    Singleton<AlvaraSanitarioBLL>.Instance.Update(alvara);
                                    break;
                                case 10:
                                    VsAlvaraSanitIncRtCDL alvIncRt = Singleton<VsAlvaraSanitIncRtBLL>.Instance.RetornaAlvaraInclusaoRT(fiscalizacao.Processo.Id);
                                    if (alvIncRt != null)
                                    {
                                        alvIncRt.Situacao = EnumSituacaoInclusaoRT.Aprovado;
                                        Singleton<VsAlvaraSanitIncRtBLL>.Instance.Update(alvIncRt);
                                    }
                                    else
                                    {
                                        //var alvInc = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(fiscalizacao.Processo.Id);
                                        var alvInc = AlvaraSanitario == null ? Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(fiscalizacao.Processo.Id) : AlvaraSanitario;

                                        alvInc.Status = EnumStatusAlvara.Deferido;
                                        Singleton<AlvaraSanitarioBLL>.Instance.Update(alvInc);
                                    }
                                    break;
                                case 29:
                                case 12:
                                case 21: LicencaTransporteCDL licenca = LicencaTransporte == null ? Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(fiscalizacao.Processo.Id) : LicencaTransporte;
                                    licenca.Status = EnumStatusAlvara.Deferido;
                                    Singleton<LicencaTransporteBLL>.Instance.Update(licenca);
                                    break;
                                case 42: VsAlvaraSanitBaixaRtCDL alvBaixaRt = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.RetornaAlvaraBaixaRT(fiscalizacao.Processo.Id);
                                    if (alvBaixaRt != null)
                                    {
                                        alvBaixaRt.Situacao = EnumSituacaoBaixaRT.Aprovado;
                                        Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.Update(alvBaixaRt);
                                    }
                                    else
                                    {
                                        var alvBaixa = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(fiscalizacao.Processo.Id);
                                        alvBaixa.Status = EnumStatusAlvara.Deferido;
                                        Singleton<AlvaraSanitarioBLL>.Instance.Update(alvBaixa);
                                    }
                                    break;
                                case 61: VsAlvaraInclusaoAtividadeCDL alvIncAtiv = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.RetornaInclusaoPorProcesso(fiscalizacao.Processo.Id);
                                    if (alvIncAtiv != null)
                                    {
                                        alvIncAtiv.Situacao = SituacaoInclusaoAtividade.Deferido;
                                        Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.Update(alvIncAtiv);
                                    }
                                    else
                                    {
                                        var alvAtiv = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(fiscalizacao.Processo.Id);
                                        alvAtiv.Status = EnumStatusAlvara.Deferido;
                                        Singleton<AlvaraSanitarioBLL>.Instance.Update(alvAtiv);
                                    }
                                    break;
                            }
                            Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, "O processo " + processo.ToString() + " agora aguarda emissão.", null);
                            Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(processo.Id, int.Parse(processoERP.DepartamentoOrigem), 16587, "Aguardando emissão.");
                            break;
                        }
                    }
                    break;
                case "reprovar":
                    fiscalizacao.StatusFiscalizacao = 1;
                    Singleton<VsFiscalizacaoSetorBLL>.Instance.IndeferirFiscSetor(
                        fiscSetor,
                        StatusFisc.IndeferidoPeloAdministrativo,
                        StatusFisc.EnviadoParaOFiscal,
                        OrigemFisc.IndeferidoPeloSetorAdm,
                        memoObsIndef.Text);
                    Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, "O processo " + processo.ToString() + " foi indeferido pelo setor administrarivo e voltará para a fiscalização para efetuar as devidas alterações solicitadas.", null);
                    Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(fiscSetor.Fiscalizacao.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), int.Parse(processoERP.DepartamentoDestino), "Indeferido para o setor administrativo.");
                    break;
            }
        }

        protected void cbpAnaliseParecer_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            if (fiscalizacao == null) return;
            gvAnaliseParecer.DataBind();
            IList<VsFiscalizacaoSetorCDL> listaFiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.RetornaFiscSetoresAtuaisDaFiscalizacao(fiscalizacao.Id);
            rbAnaliseParecer.ClientVisible = listaFiscSetor.Any();
            foreach (var item in listaFiscSetor)
            {
                if (fiscalizacao.StatusFiscalizacao != 1)
                    rbAnaliseParecer.ClientVisible = false;
            }
        }

        protected void rbAnaliseParecer_Init(object sender, EventArgs e)
        {
            if (fiscalizacao == null) return;
            IList<VsFiscalizacaoSetorCDL> listaFiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.RetornaFiscSetoresAtuaisDaFiscalizacao(fiscalizacao.Id);
            rbAnaliseParecer.ClientVisible = listaFiscSetor.Any();
            foreach (var item in listaFiscSetor)
            {
                if (fiscalizacao.StatusFiscalizacao != 1)
                    rbAnaliseParecer.ClientVisible = false;
            }
        }

        protected void cbMudaComent_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (hfComent.Contains("fiscSetor") && hfComent.Get("fiscSetor") != null)
            {
                var trans = Singleton<VsFiscalizacaoSetorBLL>.Instance.CurrentSession.BeginTransaction();
                try
                {
                    var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(Convert.ToInt32(hfComent.Get("fiscSetor")));
                    fiscSetor.Parecer = memoComent.Text;
                    Singleton<VsFiscalizacaoSetorBLL>.Instance.Update(fiscSetor);
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                }
            }
        }

        protected void cbpComent_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            memoComent.Text = "";

            if (!String.IsNullOrEmpty(e.Parameter))
            {
                var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(Convert.ToInt32(e.Parameter));
                memoComent.Text = fiscSetor.Parecer;
                hfComent.Set("fiscSetor", fiscSetor.Id);
            }
        }
    }
}