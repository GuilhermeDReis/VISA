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
using UCrypt.vb.ClassUCrypt;

namespace Visa.Pages.FiscalizacaoProcesso.UserControls
{
    public partial class UcFiscalizacaoOcorrencias : System.Web.UI.UserControl
    {
        public VsFiscalizacaoCDL fiscalizacao { get; set; }
        public VsFiscalizacaoSetorCDL fiscSetor { get; set; }
        public TipoProcessoCDL tipoProc { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            UcFiscaisFiscalizacao.fiscSetor = fiscSetor;
            UcAlterarSetorFisc1.processo = fiscalizacao.Processo;
            UcAlterarSetorFisc1.fiscSetor = fiscSetor;
            UcImprimirCapaProcesso1.processo = fiscalizacao.Processo;
        }

        public void AtualizarComponentes()
        {
            gvFiscOcorrencias.DataBind();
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

        protected void cbCriarOc_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (memoOc.Text.Length > 1000)
            {
                cbCriarOc.JSProperties["cpMensagemErro"] = "O texto é muito extenso. Por favor rever o mesmo.";
                return;
            }

            ITransaction trans = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                FiscalizacaoOcorrenciaCDL fiscOcorrencia = new FiscalizacaoOcorrenciaCDL();
                fiscOcorrencia.DataCriacao = DateTime.Now;

                SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));

                fiscOcorrencia.Fiscal = fiscal;
                fiscOcorrencia.Fiscalizacao = fiscalizacao;
                fiscOcorrencia.DataFiscalizacao = fiscalizacao.DataFiscalizacao;
                fiscOcorrencia.Observacao = memoOc.Text;
                Singleton<FiscalizacaoOcorrenciaBLL>.Instance.Insert(fiscOcorrencia);

                Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(fiscalizacao.Processo, fiscal.Usuario.Nome + " criou uma ocorrência para a fiscalização.", null);
                trans.Commit();
                cbCriarOc.JSProperties["cpMensagem"] = "Ocorrência gravada com sucesso.";
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                cbCriarOc.JSProperties["cpMensagemErro"] = "Ocorreu um problema ao gravar a ocorrência. Erro: " + tk.Token + ".";
                e.Result = "fail";
            }
        }

        protected void gvFiscOcorrencias_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvFiscOcorrencias.DataBind();
        }

        protected void odsOcorrenciaFisc_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idFisc"] = fiscalizacao.Id;
        }

        protected void cbEnvCoord_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            ITransaction trans = Singleton<FiscalizacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                fiscSetor.DataParecer = DateTime.Now;
                fiscSetor.Parecer = memoDescEnvCoord.Text;
                SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));
                fiscSetor.FiscalParecer = fiscal;

                if ((int)cbSituacaoEnvCoord.Value == 0)
                {
                    fiscSetor.Deferido = DeferidoFisc.Deferido;
                    fiscSetor.Status = StatusFisc.AguardandoAprovacaoDoCoordenador;
                    ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(fiscalizacao.Processo.ChaveErpProtocolo);
                    Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(fiscalizacao.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), int.Parse(processoERP.DepartamentoDestino), fiscSetor.Deferido.ToString() + " encaminhado para a coordenação do setor: " + fiscSetor.Setor.Descricao);
                }
                else
                {
                    fiscSetor.Deferido = DeferidoFisc.Indeferido;
                    fiscSetor.Status = StatusFisc.IndeferidoPeloFiscal;
                    fiscSetor.UsuarioDeferimento = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                    fiscSetor.DataDeferimento = DateTime.Now;
                    fiscalizacao.StatusFiscalizacao = 3;
                    fiscalizacao.DataConclusao = DateTime.Now;
                    fiscalizacao.Deferimento = memoDescEnvCoord.Text;
                    Singleton<VsFiscalizacaoBLL>.Instance.Update(fiscalizacao);

                    CancelarProcesso();
                    Singleton<RotinasEnvioEmailVISA>.Instance.EnviaEmailIndeferimentoFiscalizacao(fiscalizacao);

                    ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(fiscalizacao.Processo.ChaveErpProtocolo);
                    Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(fiscalizacao.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), int.Parse(processoERP.DepartamentoDestino), fiscSetor.Deferido.ToString() + " pelos fiscais.");
                }

                Singleton<VsFiscalizacaoSetorBLL>.Instance.Update(fiscSetor);

                for (var i = 0; i < cblListaFiscEnvCoord.SelectedItems.Count; i++)
                {
                    var fiscParecer = new VsFiscalizacaoParecerFiscalCDL();
                    fiscParecer.Fiscal = Singleton<FiscalBLL>.Instance.SelectByKey(Convert.ToInt32(cblListaFiscEnvCoord.SelectedItems[i].Value));
                    fiscParecer.FiscalizacaoSetor = fiscSetor;
                    Singleton<VsFiscalizacaoParecerFiscalBLL>.Instance.Insert(fiscParecer);
                }

                Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(fiscalizacao.Processo, fiscal.Usuario.Nome +
                    " a fiscalização do setor " + fiscSetor.Setor.Descricao + " do processo " + fiscSetor.Fiscalizacao.Processo.ToString() +
                    " para ser análisada pelo coordenador.", string.IsNullOrWhiteSpace(memoDescEnvCoord.Text) ? null : "Parecer: " + memoDescEnvCoord.Text);
                trans.Commit();
                cbEnvCoord.JSProperties["cpMensagem"] = "Fiscalização enviada para o coordenador com sucesso.";
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                cbEnvCoord.JSProperties["cpMensagemErro"] = "Ocorreu um problema ao concluir a fiscalização. Erro: " + tk.Token + ".";
            }
        }

        protected void cbpCblFiscEnv_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            UsuarioCDL usuarioLogado = Singleton<UsuarioBLL>.Instance.RetornaUsuarioSiatuLogado(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado());
            FiscalCDL fiscalLogado = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(usuarioLogado.Id);

            for (int i = 0; i < cblListaFiscEnvCoord.Items.Count; i++)
                if (Convert.ToInt32(cblListaFiscEnvCoord.Items[i].Value).Equals(fiscalLogado.Id))
                    cblListaFiscEnvCoord.Items[i].Selected = true;
        }

        protected void hlAddOcorrencia_Load(object sender, EventArgs e)
        {
            hlAddOcorrencia.ClientVisible = fiscSetor.Status == StatusFisc.EnviadoParaOFiscal && (EhCoordenador() || EhFiscalDaFiscalizacaoSetor());
        }

        protected void hlEnvCoordenador_Load(object sender, EventArgs e)
        {
            if (tipoProc == null)
                return;
            IList<FiscalizacaoOcorrenciaCDL> listaOcorrencias = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.RetornaListaOcorrenPorFiscalizacao(fiscalizacao.Id);
            bool existeAtosAtivos = false;
            if (tipoProc.Id.Equals(61))
            {
                VsAlvaraInclusaoAtividadeCDL inclusao = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.RetornaInclusaoPorProcesso(fiscalizacao.Processo.Id);
                IList<VsAlvaraInclusaoAtoCDL> atosInc = Singleton<VsAlvaraInclusaoAtoBLL>.Instance.RetornaItensPorInclusaoAtividade(inclusao.Id);
                foreach (var item in atosInc)
                    if (item.Status.Equals(StatusInclusao.Ativo) || item.Status.Equals(StatusInclusao.AtivoAdicionadoPeloFiscal))
                        existeAtosAtivos = true;

            }
            else if (tipoProc.Id.Equals(2) || tipoProc.Id.Equals(3) || tipoProc.Id.Equals(29) || tipoProc.Id.Equals(12))
            {
                List<AtosUniversal> listaAtos = Singleton<AtoBLL>.Instance.RetornaAtorPorProcessoETipoProcesso(tipoProc, fiscalizacao.Processo);
                foreach (var item in listaAtos)
                    if (item.Status.Equals(1) || item.Status.Equals(2))
                        existeAtosAtivos = true;
            }
            else
                existeAtosAtivos = true;

            hlEnvCoordenador.ClientVisible = listaOcorrencias != null
                && listaOcorrencias.Any()
                && fiscSetor.Status == StatusFisc.EnviadoParaOFiscal
                && existeAtosAtivos
                && (EhCoordenador() || EhFiscalDaFiscalizacaoSetor());
        }

        protected void cbpPainelDadosEnvFiscal_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            string statusFiscalizacao = fiscSetor.Deferido.Equals(DeferidoFisc.Deferido) ? "Aprovado" : "Reprovado";
            lbDefFisc.Text = "O(A) fiscal " + fiscSetor.FiscalParecer.Usuario.Nome + ", definiu esta fiscalização como " + statusFiscalizacao;
            lbTextoDefFisc.Text = String.IsNullOrEmpty(fiscSetor.Parecer) ? "" : fiscSetor.Parecer;
        }

        protected void odsFiscalCompareceu_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idFiscSetor"] = fiscSetor.Id;
        }

        protected void hlAnaliseDefFisc_Load(object sender, EventArgs e)
        {
            hlAnaliseDefFisc.ClientVisible = fiscSetor.Status == StatusFisc.AguardandoAprovacaoDoCoordenador && EhCoordenador();
        }

        protected void cbGravarAnalise_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            ITransaction trans = Singleton<VsFiscalizacaoSetorBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                fiscSetor.UsuarioDeferimento = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                fiscSetor.DataDeferimento = DateTime.Now;
                ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(fiscSetor.Fiscalizacao.Processo.ChaveErpProtocolo);

                if (Convert.ToInt32(cbStatusFiscCoord.Value) == 1)
                {
                    fiscSetor.Status = StatusFisc.DeferidoPeloCoordenador;
                    var listFisc = Singleton<VsFiscalizacaoSetorBLL>.Instance.RetornaFiscSetoresAtuaisDaFiscalizacao(fiscSetor.Fiscalizacao.Id);
                    bool podeDeferir = true;

                    foreach (var fisc in listFisc)
                    {
                        if (!fisc.DataDeferimento.HasValue && fisc.AnaliseAtual)
                            podeDeferir = false;
                    }

                    if (podeDeferir)
                    {
                        if (fiscSetor.Status == StatusFisc.DeferidoPeloCoordenador && fiscSetor.Deferido == DeferidoFisc.Indeferido)
                        {
                            fiscalizacao.StatusFiscalizacao = 3;
                            CancelarProcesso();
                            fiscalizacao.DataConclusao = DateTime.Now;
                            fiscalizacao.Deferimento = fiscSetor.Parecer;
                            Singleton<VsFiscalizacaoBLL>.Instance.Update(fiscalizacao);
                        }
                        else
                        {
                            Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(fiscalizacao.Processo, "Processo aprovado na fiscalização e encaminhado para o setor administrativo.", null);
                            fiscalizacao.DataConclusao = DateTime.Now;
                            Singleton<VsFiscalizacaoBLL>.Instance.Update(fiscalizacao);
                            Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(fiscSetor.Fiscalizacao.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), 16587, "Encaminhado para o setor administrativo.");
                        }
                    }
                }
                else
                {
                    Singleton<VsFiscalizacaoSetorBLL>.Instance.IndeferirFiscSetor(
                                    fiscSetor,
                                    StatusFisc.IndeferidoPeloCoordenador,
                                    StatusFisc.EnviadoParaOFiscal,
                                    OrigemFisc.IndeferidoPeloCoordenador,
                                    memoObsAnaliseCoord.Text);
                    Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(fiscalizacao.Processo, "Processo reprovado pela coordenação para revisão do parecer.", null);
                    Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(fiscalizacao.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), int.Parse(processoERP.DepartamentoDestino), "Revisão do parecer do processo.");
                }

                Singleton<VsFiscalizacaoSetorBLL>.Instance.Update(fiscSetor);
                trans.Commit();
                cbGravarAnalise.JSProperties["cpMensagem"] = "Análise concluída com sucesso.";
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                cbGravarAnalise.JSProperties["cpMensagemErro"] = "Ocorreu um problema ao gravar a análise. Erro: " + tk.Token + ".";
            }
        }

        public void CancelarProcesso()
        {
            switch (tipoProc.Id)
            {
                case 7:
                case 3:
                case 2:
                    AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(fiscalizacao.Processo.Id);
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
                case 21: LicencaTransporteCDL licenca = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(fiscalizacao.Processo.Id);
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

            Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(fiscalizacao.Processo, "Processo " + fiscalizacao.Processo.ToString() + " foi dado como indeferido na fiscalização.", null);
        }

        protected void odsFiscaisPorSetorDevolucao_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idSetor"] = fiscSetor.Setor.Id;
        }

        protected void cbDevolver_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            ITransaction trans = Singleton<VsFiscalizacaoSetorBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                fiscSetor.Status = StatusFisc.EnviadoParaOFiscal;
                Singleton<VsFiscalizacaoSetorBLL>.Instance.Update(fiscSetor);

                for (int i = 0; i < cblFiscaisParaDevolucao.SelectedItems.Count; i++)
                {
                    var fisc = new FiscalizacaoFiscalCDL();
                    fisc.FiscalizacaoSetor = fiscSetor;
                    fisc.Fiscalizacao = fiscSetor.Fiscalizacao;
                    fisc.Fiscal = Singleton<FiscalBLL>.Instance.SelectByKey(Convert.ToInt32(cblFiscaisParaDevolucao.SelectedItems[i].Value));
                    Singleton<FiscalizacaoFiscalBLL>.Instance.Insert(fisc);
                }

                Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(fiscalizacao.Processo, "Processo reprovado pelo setor administrativo para revisão do parecer.", null);
                ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(fiscSetor.Fiscalizacao.Processo.ChaveErpProtocolo);
                Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(fiscSetor.Fiscalizacao.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), int.Parse(processoERP.DepartamentoDestino), "Revisão do parecer do processo.");

                cbDevolver.JSProperties["cpMensagem"] = "Análise devolvida com sucesso.";
                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                cbDevolver.JSProperties["cpMensagemErro"] = "Ocorreu um problema ao devolver a fiscalização. Erro: " + tk.Token + ".";
            }
        }

        protected void hlDevolverParaFiscais_Load(object sender, EventArgs e)
        {
            hlDevolverParaFiscais.ClientVisible = fiscSetor.Status == StatusFisc.IndeferidoPeloAdministrativo && EhCoordenador();
        }

        protected void cblFiscaisParaDevolucao_DataBound(object sender, EventArgs e)
        {
            IList<FiscalizacaoFiscalCDL> fiscaisFiscalizacao = Singleton<FiscalizacaoFiscalBLL>.Instance.SelectFiscaisPorFiscSetor(fiscSetor.Id);
            cblFiscaisParaDevolucao.UnselectAll();

            foreach (var fisc in fiscaisFiscalizacao)
                for (int i = 0; i < cblFiscaisParaDevolucao.Items.Count; i++)
                    if (fisc.Fiscal.Id.Equals(Convert.ToInt32(cblFiscaisParaDevolucao.Items[i].Value)))
                        cblFiscaisParaDevolucao.Items[i].Selected = true;
        }

        protected void gvFiscOcorrencias_HtmlRowPrepared(object sender, DevExpress.Web.ASPxGridViewTableRowEventArgs e)
        {
            if (e.KeyValue == null)
                return;

            string idPessoa = Singleton<ClassUCrypt>.Instance.Encrypt(fiscalizacao.Processo.IdPessoa.ToString());
            string idOcorrencia = Singleton<ClassUCrypt>.Instance.Encrypt(e.KeyValue.ToString());

            AutoIntimacaoCDL autoIntima = Singleton<AutoIntimacaoBLL>.Instance.RetornaAutoIntimaPorIdOcorren(Convert.ToInt32(e.KeyValue));
            string idAutoIntimacao = autoIntima != null ? Singleton<ClassUCrypt>.Instance.Encrypt(autoIntima.Id.ToString()) : "";

            AutoInfracaoCDL autoInfra = Singleton<AutoInfracaoBLL>.Instance.RetornaAuntoInfraPorOcorren(Convert.ToInt32(e.KeyValue));
            string idAutoInfracao = autoInfra != null ? Singleton<ClassUCrypt>.Instance.Encrypt(autoInfra.Id.ToString()) : "";

            AvisoVerbalCDL avisoVerbal = Singleton<AvisoVerbalBLL>.Instance.RetornaPorIdOcorren(Convert.ToInt32(e.KeyValue));
            string idAvisoVerbal = avisoVerbal != null ? Singleton<ClassUCrypt>.Instance.Encrypt(avisoVerbal.Id.ToString()) : "";

            var btnAvisoVerbal = gvFiscOcorrencias.FindRowCellTemplateControl(e.VisibleIndex, gvFiscOcorrencias.Columns["Ação"] as GridViewDataColumn, "btnAvisoVerbal") as ASPxButton;
            btnAvisoVerbal.ClientSideEvents.Click = @"function(s, e) {javascript:window.parent.CreateWindow('win_AvisoVerbal','Aviso verbal','Pages/Autos/AvisoVerbal.aspx?idPessoa=" + idPessoa + "&idOcorrencia=" + idOcorrencia + "&idAvisoVerbal=" + idAvisoVerbal + "');}";

            var btnAutoInfracao = gvFiscOcorrencias.FindRowCellTemplateControl(e.VisibleIndex, gvFiscOcorrencias.Columns["Ação"] as GridViewDataColumn, "btnAutoInfracao") as ASPxButton;
            btnAutoInfracao.ClientSideEvents.Click = @"function(s, e) {javascript:window.parent.CreateWindow('win_AutoInfracao','Auto infração','Pages/Fiscalizacao/AutoInfracao.aspx?idPessoa=" + idPessoa + "&idOcorrencia=" + idOcorrencia + "&idAutoInfracao=" + idAutoInfracao + "');}";

            var btnAutoIntimacao = gvFiscOcorrencias.FindRowCellTemplateControl(e.VisibleIndex, gvFiscOcorrencias.Columns["Ação"] as GridViewDataColumn, "btnAutoIntimacao") as ASPxButton;
            btnAutoIntimacao.ClientSideEvents.Click = @"function(s, e) {javascript:window.parent.CreateWindow('win_AutoIntimacao','Auto intimação','Pages/Fiscalizacao/AutoIntimacaoNovo.aspx?idPessoa=" + idPessoa + "&idFiscOcorrencia=" + idOcorrencia + "&idAutoIntimacao=" + idAutoIntimacao + "');}";
        }

        protected void cbDevolverParaAnalise_Callback(object source, CallbackEventArgs e)
        {
            var trans = Singleton<VsFiscalizacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));

                var analise = Singleton<VsAnaliseDocumentacaoBLL>.Instance.RetornaUltimaAnalisePorProcesso(fiscalizacao.Processo.Id);
                var analiseSet = Singleton<VsAnaliseDocSetorBLL>.Instance.RetornaUltimaAnaliseSetorPorAnalise(analise.Id);

                analise.DataConclusao = null;
                analise.Aprovado = false;
                Singleton<VsAnaliseDocumentacaoBLL>.Instance.Update(analise);

                analiseSet.DataConclusao = null;
                analiseSet.Aprovada = false;
                analiseSet.Setor = fiscSetor.Setor;
                Singleton<VsAnaliseDocSetorBLL>.Instance.Update(analiseSet);

                var novoFiscAnalise = new VsAnaliseDocFiscalCDL();
                novoFiscAnalise.AnaliseDocSetor = analiseSet;
                novoFiscAnalise.DataEnvio = DateTime.Now;
                novoFiscAnalise.Fiscal = fiscal;
                Singleton<VsAnaliseDocFiscalBLL>.Instance.Insert(novoFiscAnalise);

                if (fiscalizacao != null)
                {
                    var fiscSet = Singleton<VsFiscalizacaoSetorBLL>.Instance.RetornaFiscSetoresDaFiscalizacao(fiscalizacao.Id);
                    var fiscOcor = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.RetornaListaOcorrenPorFiscalizacao(fiscalizacao.Id);
                    foreach (var ocorrencia in fiscOcor)
                    {
                        var fiscIntima = Singleton<AutoIntimacaoBLL>.Instance.RetornaListaIntimaPorOcorren(ocorrencia.Id);
                        foreach (var item in fiscIntima)
                        {
                            var irregularidades = Singleton<AutoIntimacaoIrregularidadeBLL>.Instance.SelectByIntimacao(item);
                            foreach (var irregularidade in irregularidades)
                                Singleton<AutoIntimacaoIrregularidadeBLL>.Instance.Delete(irregularidade);
                            var exigencias = Singleton<AutoIntimacaoExigenciaBLL>.Instance.SelectByIdIntimacao(item.Id);
                            foreach (var exigencia in exigencias)
                                Singleton<AutoIntimacaoExigenciaBLL>.Instance.Delete(exigencia);
                            Singleton<AutoIntimacaoBLL>.Instance.Delete(item);
                        }
                        var fiscInfra = Singleton<AutoInfracaoBLL>.Instance.RetornaListaInfraPorOcorren(ocorrencia.Id);
                        foreach (var item in fiscInfra)
                        {
                            var penalidades = Singleton<AutoPenalidadeBLL>.Instance.RetornaListaPorInfracao(item.Id);
                            foreach (var penalidade in penalidades)
                                Singleton<AutoPenalidadeBLL>.Instance.Delete(penalidade);
                            Singleton<AutoInfracaoBLL>.Instance.Delete(item);
                        }
                        var fiscAviso = Singleton<AvisoVerbalBLL>.Instance.RetornaListaPorOcorren(ocorrencia.Id);
                        foreach (var item in fiscAviso)
                            Singleton<AvisoVerbalBLL>.Instance.Delete(item);
                        var fiscResp = Singleton<FiscalizacaoRespostaBLL>.Instance.RetornaListaPorOcorren(ocorrencia.Id);
                        foreach (var item in fiscResp)
                            Singleton<FiscalizacaoRespostaBLL>.Instance.Delete(item);
                        Singleton<FiscalizacaoOcorrenciaBLL>.Instance.Delete(ocorrencia);
                    }
                    foreach (var setor in fiscSet)
                    {
                        var parecerFis = Singleton<VsFiscalizacaoParecerFiscalBLL>.Instance.RetornaListaPorFiscalizacaoSetor(setor.Id);
                        foreach (var item in parecerFis)
                            Singleton<VsFiscalizacaoParecerFiscalBLL>.Instance.Delete(item);
                        var fiscFiscal = Singleton<FiscalizacaoFiscalBLL>.Instance.SelectFiscaisPorFiscSetor(setor.Id);
                        foreach (var item in fiscFiscal)
                            Singleton<FiscalizacaoFiscalBLL>.Instance.Delete(item);
                        Singleton<VsFiscalizacaoSetorBLL>.Instance.Delete(setor);
                    }
                    Singleton<VsFiscalizacaoBLL>.Instance.Delete(fiscalizacao);
                }

                Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(fiscalizacao.Processo, "Usuário " + user.Nome + " voltou o processo " + fiscalizacao.Processo.Numero + "/" + fiscalizacao.Processo.Exercicio + " de fiscalização para análise de documentos.", memoMotivoVoltarProc.Text);

                trans.Commit();

                string processoId = Singleton<ClassUCrypt>.Instance.Encrypt(Convert.ToString(analise.Processo.Id));
                string analiseId = Singleton<ClassUCrypt>.Instance.Encrypt(Convert.ToString(analiseSet.Id));

                ASPxWebControl.RedirectOnCallback("~/Pages/Analise/AnaliseDetalhes.aspx?idProcesso=" + processoId + "&idAnaliseSetor=" + analiseId);
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                cbDevolverParaAnalise.JSProperties["cpMensagemErro"] = "Ocorreu um problema ao tentar retornar o processo. Erro: " + tk.Token + ".";
            }
        }
        //-Comentado de acordo com o chamado 819
        //protected void hlVoltarAnalise_Init(object sender, EventArgs e)
        //{
        //    hlVoltarAnalise.ClientVisible = EhCoordenador();// || EhFiscalDaFiscalizacaoSetor();
        //}

        protected void cbProntoParaCampo_Callback(object source, CallbackEventArgs e)
        {
            fiscSetor.ProntoParaCampo = true;
            Singleton<VsFiscalizacaoSetorBLL>.Instance.Update(fiscSetor);
        }

        protected void hlProntoParaCampo_Load(object sender, EventArgs e)
        {
            (sender as ASPxHyperLink).ClientVisible = fiscSetor.ProntoParaCampo == null || !fiscSetor.ProntoParaCampo;
        }
    }
}