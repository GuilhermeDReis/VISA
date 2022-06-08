using DevExpress.Web;
using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.FiscalizacaoProcesso.UserControls
{
    public partial class UcAtosFiscalizacao : System.Web.UI.UserControl
    {
        public TipoProcessoCDL tipoProcesso { get; set; }
        public ProcessoCDL processo { get; set; }
        public VsFiscalizacaoSetorCDL fiscSetor { get; set; }

        public void AtualizaComponentes()
        {
            gvAtos.DataBind();
            gvAtosInseridos.DataBind();
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void gvAtos_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvAtos.DataBind();
        }

        protected void pAtosInseridos_Init(object sender, EventArgs e)
        {
            pAtosInseridos.ClientVisible = tipoProcesso != null && tipoProcesso.Id == 61;
        }

        protected void odsAtosUniversal_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["alvaraSanitario"] = null;
            e.InputParameters["licencaTransporte"] = null;
            e.InputParameters["tipoProcesso"] = tipoProcesso;
            e.InputParameters["processo"] = processo;
        }

        protected void odsAtosInseridos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            var inclusao = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.RetornaInclusaoPorProcesso(processo.Id);
            if (inclusao == null)
            {
                e.Cancel = true;
                return;
            }
            e.InputParameters["idInclusao"] = inclusao.Id;
        }

        protected void gvAtosInseridos_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvAtosInseridos.DataBind();
        }

        protected void cbAdicionarNovoAto_Callback(object source, CallbackEventArgs e)
        {
            AtoCDL ato = Singleton<AtoBLL>.Instance.SelectByKey(glAtos.Value);
            if (Convert.ToInt32(spQtdAto.Value) < 1 && ato.RequerQtdade)
            {
                cbAdicionarNovoAto.JSProperties["cpMensagemErro"] = "O ato escolhido requer quantidade e não foi informada quantidade do mesmo. Favor informar a quantidade.";
                return;
            }

            ITransaction trans = Singleton<AtoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                List<AtoCDL> listAto = new List<AtoCDL>();
                listAto.Add(ato);
                string msg = "";

                bool ehmei = false;
                var pfcont = Singleton<PessoaPfContribuinteBLL>.Instance.SelectByKey(processo.IdPessoa);
                if (pfcont != null)
                    ehmei = !String.IsNullOrEmpty(pfcont.EhMei) && pfcont.EhMei.ToUpper().Contains("S");
                else
                {
                    var pjcont = Singleton<PessoaPjContribuinteBLL>.Instance.SelectByKey(processo.IdPessoa);
                    if (pjcont != null)
                        ehmei = !String.IsNullOrEmpty(pjcont.EhMei) && pjcont.EhMei.ToUpper().Contains("S");
                }

                switch (tipoProcesso.Id)
                {
                    //alvarás
                    case 2:
                    case 3:
                    case 7:
                    case 10:
                    case 42: AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(processo.Id);
                        var alvAto = new AlvaraSanitarioAtoCDL();
                        alvAto.AlvaraSanitario = alvara;
                        alvAto.Ato = ato;
                        alvAto.Qtde = Convert.ToInt32(spQtdAto.Value);
                        alvAto.Status = 2;
                        Singleton<AlvaraSanitarioAtoBLL>.Instance.Insert(alvAto);

                        if (ehmei)
                            break;

                        var lancamentos = Singleton<LancamentoBLL>.Instance.RetornaLancamentosPagosIsentosAtos(alvara.Processo.Id);
                        var somaLancamentos = lancamentos.Sum(x => x.ValorLancamentoUfir);
                        var somaAtos = Singleton<AlvaraSanitarioAtoBLL>.Instance.RetornaAtosDoAlvara(alvara.Id)
                            .Where(x => x.Status == 1 || x.Status == 2).Sum(x => x.Ato.Valor);

                        if (somaAtos > somaLancamentos)
                        {
                            Singleton<LancamentoVisaBLL>.Instance.GeraLancamentoVisaPortal(
                            tipoProcesso,
                            processo.Id,
                            listAto,
                            alvara.Pessoa.Id,
                            alvara,
                            alvara.AlvaraSanitarioAnterior,
                            trans,
                            out msg,
                            1,
                            true,
                            false);

                            Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, "Gerado lancamento", "Lançamento referente ao ato adicionado " + ato.Codigo);
                            var mei = Singleton<LancamentoBLL>.Instance.IsentarLancamentos(Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(alvara.Pessoa.Id), alvara.Processo, Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado(), trans);
                            if (!mei)
                                Singleton<RotinasEnvioEmailVISA>.Instance.EnviaEmailLancamentosPendentesProcesso(processo, trans);
                        }
                        break;
                    //licenças
                    case 29:
                    case 12:
                    case 21: LicencaTransporteCDL licenca = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(processo.Id);
                        var licAto = new LicencaTransporteAtoCDL();
                        licAto.Status = 2;
                        licAto.LicencaTransporte = licenca;
                        licAto.Ato = ato;
                        Singleton<LicencaTransporteAtoBLL>.Instance.Insert(licAto);

                        if (ehmei)
                            break;

                        lancamentos = Singleton<LancamentoBLL>.Instance.RetornaLancamentosPagosIsentosAtos(licenca.Processo.Id);
                        somaLancamentos = lancamentos.Sum(x => x.ValorLancamentoUfir);
                        somaAtos = Singleton<LicencaTransporteAtoBLL>.Instance.SelectLicencaTransporteAtos(licenca.Id)
                            .Where(x => x.Status == 1 || x.Status == 2).Sum(x => x.Ato.Valor);

                        if (somaAtos > somaLancamentos)
                        {
                            Singleton<LancamentoVisaBLL>.Instance.GeraLancamentoLicencaTranspPortal(
                                tipoProcesso,
                                processo.Id,
                                listAto,
                                processo.IdPessoa,
                                licenca,
                                licenca.LicencaAnterior,
                                trans,
                                out msg,
                                true,
                                false);
                            Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, "Gerado lancamento", "Lançamento referente ao ato adicionado " + ato.Codigo);
                            var mei = Singleton<LancamentoBLL>.Instance.IsentarLancamentos(Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(licenca.Pessoa.Id), licenca.Processo, Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado(), trans);
                            if (!mei)
                                Singleton<RotinasEnvioEmailVISA>.Instance.EnviaEmailLancamentosPendentesProcesso(processo, trans);
                        }
                        break;
                    //Inclusão ativ
                    case 61: VsAlvaraInclusaoAtividadeCDL incAtiv = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.RetornaInclusaoPorProcesso(processo.Id);
                        var incAto = new VsAlvaraInclusaoAtoCDL();
                        incAto.AlvaraInclusaoAtividade = incAtiv;
                        incAto.Status = StatusInclusao.AtivoAdicionadoPeloFiscal;
                        incAto.Quantidade = Convert.ToInt32(spQtdAto.Value);
                        incAto.Ato = ato;
                        Singleton<VsAlvaraInclusaoAtoBLL>.Instance.Insert(incAto);

                        if (ehmei)
                            break;

                        var alvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(incAtiv.ProcessoOriginal.Id);
                        lancamentos = Singleton<LancamentoBLL>.Instance.RetornaLancamentosPagosIsentosAtos(incAtiv.Processo.Id);
                        somaLancamentos = lancamentos.Sum(x => x.ValorLancamentoUfir);
                        somaAtos = Singleton<VsAlvaraInclusaoAtoBLL>.Instance.RetornaItensPorInclusaoAtividade(incAtiv.Id)
                            .Where(x => x.Status == StatusInclusao.Ativo || x.Status == StatusInclusao.AtivoAdicionadoPeloFiscal).Sum(x => x.Ato.Valor);

                        if (somaAtos > somaLancamentos)
                        {
                            Singleton<LancamentoVisaBLL>.Instance.GeraLancamentoVisaPortal(
                                Singleton<TipoProcessoBLL>.Instance.SelectByKey(TipoProcessoCDL.proc_Inclusao_ato),
                                processo.Id,
                                listAto,
                                alvaraSanitario.Pessoa.Id,
                                alvaraSanitario,
                                null,
                                trans,
                                out msg,
                                0,
                                true,
                                false);

                            Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, "Gerado lancamento", "Lançamento referente ao ato adicionado " + ato.Codigo);
                            var mei = Singleton<LancamentoBLL>.Instance.IsentarLancamentos(Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(alvaraSanitario.Pessoa.Id), incAtiv.Processo, Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado(), trans);
                            //Singleton<RotinasEnvioEmailVISA>.Instance.EnviaEmailLancamentosPendentesProcesso(processo, trans);
                        }
                        break;
                }
                trans.Commit();
                cbAdicionarNovoAto.JSProperties["cpMensagem"] = "Ato adicionado com sucesso.";
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                cbAdicionarNovoAto.JSProperties["cpMensagemErro"] = "Ocorreu um problema ao adicionar o ato. Erro: " + tk.Token + ".";
            }

        }

        protected void glAtos_Load(object sender, EventArgs e)
        {
            (sender as ASPxGridLookup).GridView.Width = 500;
        }

        protected void cbpAddAtos_Callback(object sender, CallbackEventArgsBase e)
        {
            if (glAtos.Value == null)
            {
                spQtdAto.Value = 0;
                spQtdAto.ClientEnabled = false;
            }
            else
            {
                AtoCDL ato = Singleton<AtoBLL>.Instance.SelectByKey(glAtos.Value);
                if (ato.RequerQtdade)
                {
                    spQtdAto.Value = null;
                    spQtdAto.ClientEnabled = true;
                }
                else
                {
                    spQtdAto.Value = 1;
                    spQtdAto.ClientEnabled = false;
                }
            }
        }

        protected void cbFuncaoAtos_Callback(object source, CallbackEventArgs e)
        {
            ITransaction trans = Singleton<AtoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                string[] parametros = e.Parameter.Split(';');
                if (parametros[1].Equals("btnInativar"))
                {
                    switch (tipoProcesso.Id)
                    {
                        case 2:
                        case 3:
                        case 7:
                        case 10:
                        case 42: AlvaraSanitarioAtoCDL atoAlv = Singleton<AlvaraSanitarioAtoBLL>.Instance.SelectByKey(Convert.ToInt32(parametros[0]));
                            atoAlv.Status = 3;
                            Singleton<AlvaraSanitarioAtoBLL>.Instance.Update(atoAlv);
                            break;

                        case 29:
                        case 12:
                        case 21: LicencaTransporteAtoCDL atoLic = Singleton<LicencaTransporteAtoBLL>.Instance.SelectByKey(Convert.ToInt32(parametros[0]));
                            atoLic.Status = 3;
                            Singleton<LicencaTransporteAtoBLL>.Instance.Update(atoLic);
                            break;
                    }
                }
                else
                {
                    switch (tipoProcesso.Id)
                    {
                        case 2:
                        case 3:
                        case 7:
                        case 10:
                        case 42: AlvaraSanitarioAtoCDL atoAlv = Singleton<AlvaraSanitarioAtoBLL>.Instance.SelectByKey(Convert.ToInt32(parametros[0]));
                            atoAlv.Status = 2;
                            Singleton<AlvaraSanitarioAtoBLL>.Instance.Update(atoAlv);
                            break;

                        case 29:
                        case 12:
                        case 21: LicencaTransporteAtoCDL atoLic = Singleton<LicencaTransporteAtoBLL>.Instance.SelectByKey(Convert.ToInt32(parametros[0]));
                            atoLic.Status = 2;
                            Singleton<LicencaTransporteAtoBLL>.Instance.Update(atoLic);
                            break;
                    }
                }

                trans.Commit();
                cbFuncaoAtos.JSProperties["cpMensagem"] = "Alterado o status do ato com sucesso.";
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                cbFuncaoAtos.JSProperties["cpMensagemErro"] = "Ocorreu um problema ao alterar o status do ato. Erro: " + tk.Token + ".";
            }
        }

        protected void cbFuncaoAtosInc_Callback(object source, CallbackEventArgs e)
        {
            ITransaction trans = Singleton<AtoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                string[] parametros = e.Parameter.Split(';');
                if (parametros[1].Equals("btnInativarInc"))
                {
                    VsAlvaraInclusaoAtoCDL atoAlv = Singleton<VsAlvaraInclusaoAtoBLL>.Instance.SelectByKey(Convert.ToInt32(parametros[0]));
                    atoAlv.Status = StatusInclusao.Inativo;
                    Singleton<VsAlvaraInclusaoAtoBLL>.Instance.Update(atoAlv);
                }
                else
                {
                    VsAlvaraInclusaoAtoCDL atoAlv = Singleton<VsAlvaraInclusaoAtoBLL>.Instance.SelectByKey(Convert.ToInt32(parametros[0]));
                    atoAlv.Status = StatusInclusao.AtivoAdicionadoPeloFiscal;
                    Singleton<VsAlvaraInclusaoAtoBLL>.Instance.Update(atoAlv);
                }

                trans.Commit();
                cbFuncaoAtosInc.JSProperties["cpMensagem"] = "Alterado o status do ato com sucesso.";
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                cbFuncaoAtosInc.JSProperties["cpMensagemErro"] = "Ocorreu um problema ao alterar o status do ato. Erro: " + tk.Token + ".";
            }
        }

        bool EhCoordenador()
        {
            var setor = Singleton<SwFiscSetorBLL>.Instance.RetornaSetoresVisa();
            SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            foreach (var item in setor)
            {
                var resps = Singleton<VsResponsavelSetorBLL>.Instance.RetornaResponsaveisPorSetor(item.Id);
                if (item.Responsavel == user)
                {
                    return true;
                }
                foreach (var resp in resps)
                    if (resp.Responsavel.IdUsuarioSiatu == user.IdUsuarioSiatu)
                    {
                        return true;
                    }
            }
            return false;
        }

        bool EhFiscalDaFiscalizacaoSetor()
        {
            SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));
            var fiscFiscaisSetor = Singleton<FiscalizacaoFiscalBLL>.Instance.SelectFiscaisPorFiscSetor(fiscSetor.Id);
            foreach (var item in fiscFiscaisSetor)
            {
                if (item.Fiscal == fiscal)
                    return true;
            }

            return false;
        }

        protected void hlAddAtoProcesso_Load(object sender, EventArgs e)
        {

        }
    }
}