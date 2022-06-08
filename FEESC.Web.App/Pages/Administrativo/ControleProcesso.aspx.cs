using CodigoDeBarras;
using DevExpress.Web;
using FEESC.Componentes;
using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Model;
using FEESC.Model.BLL;
using FEESC.Model.BLL.ERP;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Report.Visa.GuiaRecolhimento;
using FEESC.View.Generico.Display;
using Visa.AnaliseDocumentosVisa;
using NHibernate;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace Visa.Pages.Administrativo
{
    public partial class ControleProcesso : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ProcessoCDL processo = null;

            if (!IsPostBack)
                if (Request.QueryString["idProcesso"] != null)
                {
                    var idProcesso = int.Parse(Singleton<ClassUCrypt>.Instance.Decrypt(Request.QueryString["idProcesso"]));
                    processo = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);
                    tbProc.Value = string.Format("{0}/{1}", processo.Numero, processo.Exercicio);
                }

            sqlControle.SelectCommand = FiltroSql();

            if (VerificaSessionPreenchida("ConIdProc"))
            {
                processo = Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdProc"]));
                IList<AlvaraSanitarioCDL> listaAtivaNaoAtual = Singleton<AlvaraSanitarioBLL>.Instance.RetornaListaAlvarasNaoAtuaisPorPessoa(Convert.ToInt32(processo.IdPessoa));

                gridSelecaoAlvara.DataSource = listaAtivaNaoAtual;
                gridSelecaoAlvara.DataBind();

                IList<LicencaTransporteCDL> listaLicencas = Singleton<LicencaTransporteBLL>.Instance.GetListaLicencaNaoAtuaisPorIdPessoa(Convert.ToInt32(processo.IdPessoa));

                gridSelecaoLicencaTransporte.DataSource = listaLicencas;
                gridSelecaoLicencaTransporte.DataBind();

                AnaliseDocumentosSoapClient servico = new AnaliseDocumentosSoapClient();
                gvDocumentos.DataSource = servico.RetornaDocumentosProcessoPorIdProc(Convert.ToInt32(Session["ConIdProc"]));
                gvDocumentos.DataBind();
            }

        }


        bool EhCoordenador()
        {
            //bool EhCoord = false;
            //List<SwFiscSetorCDL> setor = new List<SwFiscSetorCDL>();
            //var alv = Session["ConIdAlvSan"];
            //var lic = Session["ConIdLicen"];
            //if(VerificaSessionPreenchida("ConIdAlvSan"))
            //{
            //    setor = (List<SwFiscSetorCDL>)Singleton<SwFiscSetorBLL>.Instance.RetornaSetoresAlvara(Convert.ToInt32(alv));
            //}
            //else if(VerificaSessionPreenchida("ConIdLicen"))
            //{
            //    setor = (List<SwFiscSetorCDL>)Singleton<SwFiscSetorBLL>.Instance.RetornaSetoresLicenca(Convert.ToInt32(lic));
            //}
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

        bool TemAcesso()
        {
            SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();

            if (Singleton<SisGrupoUsuarioBLL>.Instance.VerificaUsuarioNoGrupo(user, 14))
                return true;


            //var setor = Singleton<SwFiscSetorBLL>.Instance.RetornaSetoresVisa();
            //foreach (var item in setor)
            //{
            //    var resps = Singleton<VsResponsavelSetorBLL>.Instance.RetornaResponsaveisPorSetor(item.Id);
            //    if (item.Responsavel == user)
            //    {
            //        return true;
            //    }
            //    foreach (var resp in resps)
            //        if (resp.Responsavel.IdUsuarioSiatu == user.IdUsuarioSiatu)
            //        {
            //            return true;
            //        }
            //}
            return false;
        }


        bool VerificaGrupoImpressao()
        {
            SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            var grupoVerificacao = Singleton<SisUsuarioGrupoUsuarioBLL>.Instance.RetornaDesenvolvedores(82);//82 é o ID do grupo que tem permissão para esta função
            foreach (var item in grupoVerificacao)
                if (item.Usuario == user)
                    return true;
            return false;
        }

        bool VerificaGrupoFiscais(SisUsuarioCDL user)
        {
            var grupoVerificacao = Singleton<SisUsuarioGrupoUsuarioBLL>.Instance.RetornaDesenvolvedores(17);//17 é o ID do grupo de fiscais
            foreach (var item in grupoVerificacao)
                if (item.Usuario == user)
                    return true;
            return false;
        }

        private bool VerificaSessionPreenchida(string nomeSession)
        {
            //Essas são as sessions usadas nesta página
            //Session["ConIdProc"] - id processo
            //Session["ConIdBaixa"] - id baixa resp
            //Session["ConIdInc"] - id inc resp
            //Session["ConIdAlvSan"] - id alvara
            //Session["ConIdLicen"] - id licença
            //Session["ConIdSeg"] - id segunda via
            //Session["ConIdPes"] - id pessoa
            //Session["ConIdIncAtiv"] - inclusao de atividade
            return Session[nomeSession] != null && !String.IsNullOrEmpty(Session[nomeSession].ToString());
        }

        public string FiltroSql()
        {
            if (string.IsNullOrEmpty(tbCpf.Text)
                && string.IsNullOrEmpty(tbCMC.Text)
                && string.IsNullOrEmpty(tbProc.Text)
                && !cbPagos.Checked
                && string.IsNullOrWhiteSpace(tbPlaca.Text)
                && string.IsNullOrWhiteSpace(tbRenavam.Text)
                && string.IsNullOrEmpty(tbNome.Text))
                return "";

            if (!string.IsNullOrWhiteSpace(tbCpf.Text))
                tbCpf.Text = tbCpf.Text.Replace(".", "").Replace("-", "").Replace("/", "");

            string sql = cbPagos.Checked ?
                Singleton<ProcessoBLL>.Instance.RetornaProcessoParaControleVISAJaPagos(tbCpf.Text, tbCMC.Text, tbProc.Text, tbPlaca.Text, tbRenavam.Text, tbNome.Text, false)
                : Singleton<ProcessoBLL>.Instance.RetornaProcessoParaControleVISA(tbCpf.Text, tbCMC.Text, tbProc.Text, tbPlaca.Text, tbRenavam.Text, tbNome.Text, false);

            return sql;
        }

        protected void sqlControle_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
        {
            //sqlControle.SelectCommand = Singleton<ProcessoBLL>.Instance.RetornaProcessoParaControleVISA(tbCpf.Value.ToString(), tbProc.Value.ToString(), tbPlaca.Value.ToString(), tbRenavam.Value.ToString());

        }

        protected void gridPrincipal_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gridPrincipal.DataBind();
        }

        protected void gridPrincipal_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(gridPrincipal.GetRowValues(e.ListSourceRowIndex, "ID_PROCESSO")));
            var pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(Convert.ToInt32(gridPrincipal.GetRowValues(e.ListSourceRowIndex, "ID_PESSOA")));

            switch (e.Column.FieldName)
            {
                case "CpfCnpj": e.Value = pessoa.CpfCnpjFormatado;
                    break;
                case "RazaoSoc": e.Value = pessoa.Nome;
                    break;
                case "Status":
                    string msg = "";
                    var baixa = gridPrincipal.GetRowValues(e.ListSourceRowIndex, "ID_BAIXA_RT");
                    var inc = gridPrincipal.GetRowValues(e.ListSourceRowIndex, "ID_INC_RT");
                    var alv = gridPrincipal.GetRowValues(e.ListSourceRowIndex, "ID_ALVARA_SANITARIO");
                    var lic = gridPrincipal.GetRowValues(e.ListSourceRowIndex, "ID_LICENCA_TRANSPORTE");
                    var inclusaoAtiv = gridPrincipal.GetRowValues(e.ListSourceRowIndex, "ID_INCATIV");
                    var segundaVia = gridPrincipal.GetRowValues(e.ListSourceRowIndex, "ID_SEG_VIA");
                    if (segundaVia != null && !String.IsNullOrEmpty(segundaVia.ToString()))
                    {
                        var seg = Singleton<VsSolicitacaoSegundaViaBLL>.Instance.SelectByKey(Convert.ToInt32(segundaVia));

                        if (!seg.Ativo)
                            msg = "Inativo";
                        else
                            msg = seg.DataEmissao != null ? "Emitido" : "Pendente";
                    }
                    else if (alv != null && String.IsNullOrEmpty(inclusaoAtiv.ToString()) && String.IsNullOrEmpty(baixa.ToString()) && String.IsNullOrEmpty(inc.ToString()) && !String.IsNullOrEmpty(alv.ToString()))
                    {
                        var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Convert.ToInt32(alv.ToString()));
                        if (alvara.Ativo == "N" && alvara.AlvaraSanitarioAtual == false)
                        {
                            msg = "Inativo/Cancelado";
                        }
                        else if (alvara.DataEmissao != null)
                        {
                            msg = "Emitido";
                        }
                    }
                    else if (lic != null && !String.IsNullOrEmpty(lic.ToString()))
                    {
                        var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(Convert.ToInt32(lic.ToString()));
                        if (licenca.Ativo == "N" && licenca.LicencaAtual == false)
                        {
                            msg = "Inativo/Cancelado";
                        }
                        else if (licenca.DataEmissao != null)
                        {
                            msg = "Emitido";
                        }
                    }
                    else if (inclusaoAtiv != null && !String.IsNullOrEmpty(inclusaoAtiv.ToString()))
                    {
                        var inclusao = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.SelectByKey(Convert.ToInt32(inclusaoAtiv));
                        if (inclusao.Ativo == false)
                        {
                            msg = "Inativo/Cancelado";
                        }
                        else if (inclusao.Situacao == SituacaoInclusaoAtividade.Indeferido)
                        {
                            msg = "Reprovado";
                        }
                        else if (inclusao.DataEmissao != null)
                        {
                            msg = "Emitido";
                        }
                        else
                            msg = "Em andamento";
                    }
                    else if (baixa != null && !String.IsNullOrEmpty(baixa.ToString()))
                    {
                        var baixaRt = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.SelectByKey(Convert.ToInt32(baixa.ToString()));
                        if (baixaRt.Ativo == false)
                        {
                            msg = "Inativo/Cancelado";
                        }
                        else if (baixaRt.Situacao == EnumSituacaoBaixaRT.Reprovado)
                        {
                            msg = "Reprovado";
                        }
                        else if (baixaRt.DataEmissao != null)
                        {
                            msg = "Emitido";
                        }
                        else
                            msg = "Em andamento";
                    }
                    else if (inc != null && !String.IsNullOrEmpty(inc.ToString()))
                    {
                        var incRt = Singleton<VsAlvaraSanitIncRtBLL>.Instance.SelectByKey(Convert.ToInt32(inc.ToString()));
                        if (incRt.Ativo == false)
                        {
                            msg = "Inativo/Cancelado";
                        }
                        else if (incRt.Situacao == EnumSituacaoInclusaoRT.Reprovado)
                        {
                            msg = "Reprovado";
                        }
                        else if (incRt.DataEmissao != null)
                        {
                            msg = "Emitido";
                        }
                        else
                            msg = "Em andamento";
                    }
                    else if (msg == "")
                    {
                        var situacao = Singleton<VsDocProcessoBLL>.Instance.SituacaoDocumento(processo.Id, out msg);
                        if (!String.IsNullOrEmpty(gridPrincipal.GetRowValues(e.ListSourceRowIndex, "DATA_EMISSAO").ToString()))
                            msg = "Emitido";
                        else if (!String.IsNullOrEmpty(gridPrincipal.GetRowValues(e.ListSourceRowIndex, "DATA_VALIDADE").ToString()) &&
                                    DateTime.Now > Convert.ToDateTime(gridPrincipal.GetRowValues(e.ListSourceRowIndex, "DATA_VALIDADE").ToString()))
                            msg = "Vencido";
                    }
                    e.Value = msg;
                    break;
            }
        }

        protected void gvTec_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            ASPxGridView grid = (sender as ASPxGridView);
            GridViewDetailRowTemplateContainer container = grid.NamingContainer as GridViewDetailRowTemplateContainer;
            var responsavel = Singleton<ResponsavelTecnicoBLL>.Instance.SelectByKey(grid.GetRowValues(e.ListSourceRowIndex, "ResponsavelTecnico.Id"));
            if (responsavel.ConselhoTecnico == null)
                return;
            if (e.Column.FieldName == "Conselho")
            {
                e.Value = responsavel.ConselhoTecnico.Sigla + " " + responsavel.NroConselho;
            }
        }

        protected void hlImprimeLicenca_Load(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;
            link.ClientVisible = VerificaSessionPreenchida("ConIdLicen") && VerificaGrupoImpressao() && Singleton<LicencaTransporteBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdLicen"])).DataEmissao != null;
        }

        protected void hlVisResps_Load(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;
            var baixa = gridPrincipal.GetRowValues(container.VisibleIndex, "ID_BAIXA_RT");
            var inc = gridPrincipal.GetRowValues(container.VisibleIndex, "ID_INC_RT");
            link.ClientVisible = !VerificaSessionPreenchida("ConIdIncAtiv") && !VerificaSessionPreenchida("ConIdBaixa") && !VerificaSessionPreenchida("ConIdInc") && VerificaSessionPreenchida("ConIdAlvSan");
        }

        protected void hlBaixaRespTecnLegado_Load(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;
            link.ClientVisible = !VerificaSessionPreenchida("ConIdBaixa") && !VerificaSessionPreenchida("ConIdInc") && VerificaSessionPreenchida("ConIdAlvSan");

        }

        protected void hlImpAlv_Load(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;
            link.ClientVisible = VerificaSessionPreenchida("ConIdAlvSan") && VerificaGrupoImpressao() && Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdAlvSan"])).DataEmissao != null;
            if (VerificaSessionPreenchida("ConIdInc"))
            {
                var inclusao = Singleton<VsAlvaraSanitIncRtBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdInc"]));
                if (inclusao.AlvaraSanitario.DataEmissao == null && inclusao.AlvaraSanitario.AlvaraSanitarioAnterior == null)
                    link.ClientSideEvents.Click = "function(s, e){ popupAlvAnt.Show(); gvAlvAnt.PerformCallback(); }";
            }
        }

        protected void hlCorrigirImv_Load(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;
            link.ClientVisible = !VerificaSessionPreenchida("ConIdIncAtiv") && !VerificaSessionPreenchida("ConIdBaixa") && !VerificaSessionPreenchida("ConIdInc") && VerificaSessionPreenchida("ConIdAlvSan") && EhCoordenador();
        }

        protected void hlProcIncBaixa_Load(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;
            link.ClientVisible = !VerificaSessionPreenchida("ConIdIncAtiv") && !VerificaSessionPreenchida("ConIdBaixa") && !VerificaSessionPreenchida("ConIdInc") && VerificaSessionPreenchida("ConIdAlvSan");
        }

        protected void cbGravaImovel_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var trans = Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                if (VerificaSessionPreenchida("ConIdAlvSan"))
                {
                    int id = Convert.ToInt32(gvImoveis.GetSelectedFieldValues("Id")[0]);
                    var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdAlvSan"]));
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

        protected void gvImoveis_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvImoveis.DataBind();

            if (VerificaSessionPreenchida("ConIdAlvSan"))
            {
                var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdAlvSan"]));
                if (alvara.ImovelUnidade != null)
                    for (int i = 0; i < gvImoveis.VisibleRowCount; i++)
                    {
                        var idImovel = Convert.ToInt32(gvImoveis.GetRowValues(i, "Id"));
                        if (idImovel == alvara.ImovelUnidade.Id)
                            gvImoveis.Selection.SelectRow(i);
                    }
            }
        }

        protected void gvImoveis_Load(object sender, EventArgs e)
        {
            if (VerificaSessionPreenchida("ConIdPes"))
                gvImoveis.DataSource = Singleton<ViImovelUnidadeBLL>.Instance.RetornaImoveisPessoaJ(Convert.ToInt32(Session["ConIdPes"]));
        }

        protected void gridResponsTecnicos_Load(object sender, EventArgs e)
        {
            if (VerificaSessionPreenchida("ConIdAlvSan"))
                gridResponsTecnicos.DataSource = Singleton<AlvaraSanitarioTecnicoBLL>.Instance.RetornaTecnicosPorAlvara(Convert.ToInt32(Session["ConIdAlvSan"]));
        }

        protected void gridResponsTecnicos_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gridResponsTecnicos.DataBind();
        }

        protected void gridLancamentoTaxas_Load(object sender, EventArgs e)
        {
            if (VerificaSessionPreenchida("ConIdProc"))
                gridLancamentoTaxas.DataSource = Singleton<LancamentoBLL>.Instance.RetornaLancamentosPorProcesso(Convert.ToInt32(Session["ConIdProc"]));
        }

        protected void gridLancamentoTaxas_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gridLancamentoTaxas.DataBind();
        }

        protected void cbCancelarProc_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (VerificaSessionPreenchida("ConIdProc"))
            {
                var trans = Singleton<ProcessoBLL>.Instance.CurrentSession.BeginTransaction();
                try
                {
                    var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdProc"]));
                    var analise = Singleton<VsAnaliseDocumentacaoBLL>.Instance.RetornaAnalisePorProcesso(processo.Id);
                    var fiscalizacao = Singleton<VsFiscalizacaoBLL>.Instance.RetornaFiscalizacoesPorProcesso(processo.Id);
                    var lancamentos = Singleton<LancamentoSiatuBLL>.Instance.RetornaLancamentosPorProcesso(processo.Id);
                    var baixa = Session["ConIdBaixa"];
                    var inc = Session["ConIdInc"];
                    var alv = Session["ConIdAlvSan"];
                    var lic = Session["ConIdLicen"];
                    var seg = Session["ConIdSeg"];
                    var incAtiv = Session["ConIdIncAtiv"];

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
                            if (item.LancamentoSituacao.Id == 1 && item.LancamentoSituacaoMotivo.Id == 1)
                            {
                                item.LancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(2);
                                item.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(4);
                                Singleton<LancamentoSiatuBLL>.Instance.Update(item);
                            }
                        }
                    }

                    if (!String.IsNullOrEmpty(seg.ToString()))
                    {
                        var usuarioLogado = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();

                        var segunda = Singleton<VsSolicitacaoSegundaViaBLL>.Instance.SelectByKey(Convert.ToInt32(seg.ToString()));
                        segunda.Ativo = false;
                        Singleton<VsSolicitacaoSegundaViaBLL>.Instance.Update(segunda);

                        var lancs = Singleton<VsProcessoLancamentoBLL>.Instance.RetornaLancsProc(processo.Id);
                        foreach (var item in lancs)
                            if (item.Lancamento.LancamentoSituacao.Id == 1 && item.Lancamento.LancamentoSituacaoMotivo.Id == 1)
                                Singleton<LancamentoBLL>.Instance.CancelaLancamentoSIATU(
                                    DateTime.Now,
                                    null,
                                    null,
                                    string.Format(@"Lançamento cancelado pelo usuário {0}", usuarioLogado.Nome),
                                    item.Lancamento.Id,
                                    2,
                                    4,
                                    segunda.Processo.Id,
                                    Convert.ToInt32(usuarioLogado.IdUsuarioSiatu),
                                    trans);

                        //var lancs = Singleton<VsProcessoLancamentoBLL>.Instance.RetornaLancsProc(processo.Id);
                        //foreach (var item in lancs)
                        //    Singleton<VsProcessoLancamentoBLL>.Instance.Delete(item.Id);
                        //Singleton<VsSolicitacaoSegundaViaBLL>.Instance.Delete(segunda);
                    }
                    else if (!String.IsNullOrEmpty(baixa.ToString()))
                    {
                        var baixaRt = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.SelectByKey(Convert.ToInt32(baixa.ToString()));
                        baixaRt.Ativo = false;
                        baixaRt.Situacao = EnumSituacaoBaixaRT.Reprovado;
                        Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.Update(baixaRt);
                    }
                    else if (!String.IsNullOrEmpty(inc.ToString()))
                    {
                        var incRt = Singleton<VsAlvaraSanitIncRtBLL>.Instance.SelectByKey(Convert.ToInt32(inc.ToString()));
                        incRt.Ativo = false;
                        incRt.Situacao = EnumSituacaoInclusaoRT.Reprovado;
                        Singleton<VsAlvaraSanitIncRtBLL>.Instance.Update(incRt);
                    }
                    else if (!String.IsNullOrEmpty(incAtiv.ToString()))
                    {
                        var incAtividade = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.SelectByKey(Convert.ToInt32(incAtiv.ToString()));
                        incAtividade.Ativo = false;
                        incAtividade.Situacao = SituacaoInclusaoAtividade.Indeferido;
                        Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.Update(incAtividade);
                    }
                    else if (String.IsNullOrEmpty(baixa.ToString()) && String.IsNullOrEmpty(inc.ToString()) && !String.IsNullOrEmpty(alv.ToString()))
                    {
                        var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Convert.ToInt32(alv.ToString()));
                        alvara.Ativo = "N";
                        alvara.AlvaraSanitarioAtual = false;
                        Singleton<AlvaraSanitarioBLL>.Instance.Update(alvara);

                        if (alvara.AlvaraSanitarioAnterior != null)
                        {
                            var alvaraAnterior = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(alvara.AlvaraSanitarioAnterior.Id);
                            alvaraAnterior.AlvaraSanitarioAtual = true;
                            Singleton<AlvaraSanitarioBLL>.Instance.Update(alvaraAnterior);
                        }
                    }
                    else if (!String.IsNullOrEmpty(lic.ToString()))
                    {
                        var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(Convert.ToInt32(lic.ToString()));
                        licenca.Ativo = "N";
                        licenca.LicencaAtual = false;
                        Singleton<LicencaTransporteBLL>.Instance.Update(licenca);

                        if (licenca.LicencaAnterior != null)
                        {
                            var licencaAnterior = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(licenca.LicencaAnterior.Id);
                            licencaAnterior.LicencaAtual = true;
                            Singleton<LicencaTransporteBLL>.Instance.Update(licencaAnterior);
                        }
                    }
                    else
                    {
                        trans.Rollback();
                        return;
                    }

                    Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, "Cancelado o processo", memoCancProc.Text, EnumCodigoTipoLog.CancelamentoDeProcesso);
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

        protected void gridIncBaixaRespTecnico_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            if (VerificaSessionPreenchida("ConIdAlvSan"))
            {
                string sql = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.RetornaSqlConsultaBaixaIncRespTecnicos(Convert.ToInt32(Session["ConIdAlvSan"]));
                fsdsIncBaixaRespTecnicos.SelectCommand = sql;
                gridIncBaixaRespTecnico.DataBind();
            }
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

        protected void cbImpLic_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (VerificaSessionPreenchida("ConIdLicen"))
            {
                Session["idLicenca"] = Session["ConIdLicen"].ToString();
                ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/EmissaoAlvara/EmissaoLicencaPdf.aspx");
            }
        }

        protected void cbImpAlv_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (VerificaSessionPreenchida("ConIdAlvSan"))
            {
                if (VerificaSessionPreenchida("ConIdInc"))
                {
                    var alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdAlvSan"]));
                    if (alv.DataEmissao == null)
                    {
                        var inclusao = Singleton<VsAlvaraSanitIncRtBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdInc"]));
                        var listIncTec = Singleton<VsAlvsanRespTecIncBLL>.Instance.RetornaTecnicosResponsaveis(inclusao.Id);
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
                        Session["idAlvara"] = Session["ConIdAlvSan"].ToString();
                        ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/EmissaoAlvara/EmissaoAlvaraPdf.aspx");
                    }
                }
                else if (VerificaSessionPreenchida("ConIdBaixa"))
                {
                    Session["idBaixa"] = Singleton<VsAlvsanRespTecBaixaBLL>.Instance.RetornaTecnicosBaixa(Convert.ToInt32(Session["ConIdBaixa"]))[0].Id.ToString();
                    ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/EmissaoAlvara/BaixaRtPdf.aspx");
                }
                else
                {
                    Session["idAlvara"] = Session["ConIdAlvSan"].ToString();
                    ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/EmissaoAlvara/EmissaoAlvaraPdf.aspx");
                }
            }
        }

        protected void gridFiscalizacao_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            var fieldName = e.Column.FieldName;

            switch (fieldName)
            {
                //case "PROCESSO":
                //    {
                //        var exercicio = gridFiscalizacao.GetRowValues(e.ListSourceRowIndex, "Fiscalizacao.Processo.Exercicio").ToString();
                //        var numero = gridFiscalizacao.GetRowValues(e.ListSourceRowIndex, "Fiscalizacao.Processo.Numero").ToString();
                //        e.Value = numero + "/" + exercicio;
                //        break;
                //    }
                case "Fiscais":
                    {
                        var idFiscalizacaoSetor = gridFiscalizacao.GetRowValues(e.ListSourceRowIndex, "Id").ToString();
                        //e.Value = //Singleton<FiscalizacaoFiscalBLL>.Instance.RetornaNomesFiscaisPorIdFiscalizacaoSetor(Convert.ToInt32(idFiscalizacaoSetor));
                        Table listaFiscalData = gridFiscalizacao.FindRowCellTemplateControl(e.ListSourceRowIndex, gridFiscalizacao.Columns["FISCAIS"] as GridViewDataColumn, "tbFiscalData") as Table;
                        if (listaFiscalData != null)
                        {
                            //var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(e.ListSourceRowIndex, "ID").ToString()));
                            var lista = Singleton<FiscalizacaoFiscalBLL>.Instance.SelectFiscaisPorFiscSetor(Convert.ToInt32(idFiscalizacaoSetor));

                            foreach (var item in lista)
                            {
                                TableRow rowFiscal = new TableRow();
                                TableCell cellFiscal = new TableCell();
                                TableCell cellData = new TableCell();
                                cellFiscal.Text = item.Fiscal.Usuario.Nome + ":";
                                var data = item.DataEnvioFiscal;
                                cellData.Text = String.Format("{0:dd/MM/yyyy}", data);
                                cellData.Font.Bold = true;
                                rowFiscal.Cells.Add(cellFiscal);
                                rowFiscal.Cells.Add(cellData);
                                listaFiscalData.Rows.Add(rowFiscal);
                            }
                        }
                        break;
                    }
            }
        }

        protected void gridAnaliseDocumentacao_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gridAnaliseDocumentacao.DataBind();
        }

        protected void gridFiscalizacao_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gridFiscalizacao.DataBind();
        }

        protected void gridProcAdm_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "Situacao")
            {
                var idCon = gridProcAdm.GetRowValues(e.ListSourceRowIndex, "Id");
                if (String.IsNullOrEmpty(idCon.ToString()))
                    return;
                var controle = Singleton<VsControleEntregaAlvaraBLL>.Instance.SelectByKey(idCon);
                string situacao = "";
                if (controle.DataAssinatura == null)
                    situacao = "Aguardando assinatura";
                else if (controle.DataRetirada == null)
                    situacao = "Documento assinado, aguardando retirada";
                else if (controle.DataRetirada != null)
                    situacao = "Documento retirado";

                e.Value = situacao;
            }
            else if (e.Column.FieldName == "ProcessoNum")
            {
                var idCon = gridProcAdm.GetRowValues(e.ListSourceRowIndex, "Id");
                var controle = Singleton<VsControleEntregaAlvaraBLL>.Instance.SelectByKey(idCon);
                e.Value = controle.Processo.ToString();
            }
        }

        protected void gridProcAdm_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gridProcAdm.DataBind();
        }

        protected void gvAtos_Init(object sender, EventArgs e)
        {
            //Fixa as variaveis em session para n ter que procurar no grid novamente.
            Session["ConIdProc"] = (sender as ASPxGridView).GetMasterRowKeyValue();
            Session["ConIdBaixa"] = (sender as ASPxGridView).GetMasterRowFieldValues("ID_BAIXA_RT");
            Session["ConIdInc"] = (sender as ASPxGridView).GetMasterRowFieldValues("ID_INC_RT");
            Session["ConIdAlvSan"] = (sender as ASPxGridView).GetMasterRowFieldValues("ID_ALVARA_SANITARIO");
            Session["ConIdLicen"] = (sender as ASPxGridView).GetMasterRowFieldValues("ID_LICENCA_TRANSPORTE");
            Session["ConIdSeg"] = (sender as ASPxGridView).GetMasterRowFieldValues("ID_SEG_VIA");
            Session["ConIdPes"] = (sender as ASPxGridView).GetMasterRowFieldValues("ID_PESSOA");
            Session["ConIdIncAtiv"] = (sender as ASPxGridView).GetMasterRowFieldValues("ID_INCATIV");

            var grid = sender as ASPxGridView;
            GridViewDetailRowTemplateContainer container = grid.NamingContainer as GridViewDetailRowTemplateContainer;
            if (container == null)
                return;

            if (!VerificaSessionPreenchida("ConIdBaixa") && !VerificaSessionPreenchida("ConIdInc"))
                grid.ClientVisible = true;
            else
                grid.ClientVisible = false;

            if (VerificaSessionPreenchida("ConIdAlvSan"))
            {
                var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdAlvSan"]));
                if (alvara == null)
                    return;
                var atos = Singleton<AlvaraSanitarioAtoBLL>.Instance.RetornaAtosAtivosDoAlvara(alvara.Id);
                grid.DataSource = atos;
            }
            else if (VerificaSessionPreenchida("ConIdLicen"))
            {
                var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdLicen"]));
                if (licenca == null)
                    return;
                var atos = Singleton<LicencaTransporteAtoBLL>.Instance.RetornaAtosAtivosDoLicenca(licenca.Id);
                grid.DataSource = atos;
            }
        }

        protected void gvTec_Init(object sender, EventArgs e)
        {
            ASPxGridView grid = (sender as ASPxGridView);
            GridViewDetailRowTemplateContainer container = grid.NamingContainer as GridViewDetailRowTemplateContainer;
            if (container == null)
                return;

            if (VerificaSessionPreenchida("ConIdBaixa") || VerificaSessionPreenchida("ConIdInc"))
                grid.ClientVisible = true;
            else
                grid.ClientVisible = false;

            if (VerificaSessionPreenchida("ConIdBaixa"))
            {
                grid.DataSource = Singleton<VsAlvsanRespTecBaixaBLL>.Instance.RetornaTecnicosBaixa(Convert.ToInt32(Session["ConIdBaixa"]));
            }
            else if (VerificaSessionPreenchida("ConIdInc"))
            {
                grid.DataSource = Singleton<VsAlvsanRespTecIncBLL>.Instance.RetornaTecnicosResponsaveis(Convert.ToInt32(Session["ConIdInc"]));
            }
        }

        protected void cbpProcVisa_Callback(object sender, CallbackEventArgsBase e)
        {
            if (VerificaSessionPreenchida("ConIdProc"))
            {
                var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdProc"]));

                #region Grids
                string tp = "";
                if (!VerificaSessionPreenchida("ConIdBaixa") && !VerificaSessionPreenchida("ConIdIncAtiv") && !VerificaSessionPreenchida("ConIdInc") && VerificaSessionPreenchida("ConIdAlvSan"))
                {
                    tp = "alvara_sanitario";
                }
                else if (VerificaSessionPreenchida("ConIdIncAtiv"))
                {
                    tp = "inclusao_atividade";
                }
                else if (VerificaSessionPreenchida("ConIdLicen"))
                {
                    tp = "licenca_transporte";
                }
                else if (VerificaSessionPreenchida("ConIdSeg"))
                {
                    tp = "alvara_sanitario";
                }
                else if (VerificaSessionPreenchida("ConIdBaixa"))
                {
                    tp = "baixa_responsavel_tecnico";
                }
                else if (VerificaSessionPreenchida("ConIdInc"))
                {
                    tp = "inclusao_responsavel_tecnico";
                }
                gridAnaliseDocumentacao.DataSource = Singleton<VsAnaliseDocSetorBLL>.Instance.RetornaListaPorProcesso(processo.Id); //Singleton<VsAnaliseDocumentacaoBLL>.Instance.RetornaAnaliseDocumentacaoPorProcesso(processo.ToString(), tp);

                gridFiscalizacao.DataSource = Singleton<VsFiscalizacaoSetorBLL>.Instance.RetornaListaFiscalizacaoSetorPorProcesso(processo.Id); //Singleton<VsFiscalizacaoSetorBLL>.Instance.RetornaFiscalizacaoSetorPorProcessoTipoProcesso(processo.ToString(), tp);

                gridProcAdm.DataSource = Singleton<VsControleEntregaAlvaraBLL>.Instance.RetornaControlePorProcesso(processo.Id);

                gridAnaliseDocumentacao.DataBind();
                gridFiscalizacao.DataBind();
                gridProcAdm.DataBind();
                #endregion

                #region labels
                var ultAnalise = Singleton<VsAnaliseDocumentacaoBLL>.Instance.RetornaAnalisePorProcesso(processo.Id);
                var ultFisc = Singleton<VsFiscalizacaoBLL>.Instance.RetornaUltimaFiscPorProc(processo.Id);
                var ultAdm = Singleton<VsControleEntregaAlvaraBLL>.Instance.RetornaUltimoControlePorProcesso(processo.Id);

                var AndamentoFiscalizacao = GerenciaMensagemAndamentoFiscalizacao(ultFisc, ultAnalise);

                #region Análise
                if (ultAnalise != null)
                {
                    var listAnaliseSet = Singleton<VsAnaliseDocSetorBLL>.Instance.RetornaListaPorAnaliseDoc(ultAnalise.Id);
                    if (ultAnalise.DataConclusao != null)
                        lbAnaliseObs.Text = "Análise concluida em " + ultAnalise.DataConclusao;
                    else if (listAnaliseSet.Any())
                    {
                        foreach (var setor in listAnaliseSet)
                        {
                            var fiscais = Singleton<VsAnaliseDocFiscalBLL>.Instance.RetornaListaPorAnaliseSetor(setor.Id);
                            if (setor.DataConclusao != null && ultAnalise.DataConclusao == null)
                            {
                                lbAnaliseObs.Text = "Documentação aguardando análise da coordenação";
                                break;
                            }
                            else if (!fiscais.Any())
                            {
                                lbAnaliseObs.Text = "Aguardando envio da análise de documentação para os fiscais";
                                break;
                            }
                            else if (fiscais.Any())
                            {
                                lbAnaliseObs.Text = "Enviado para os fiscais: ";
                                foreach (var item in fiscais)
                                {
                                    lbAnaliseObs.Text += item.DataEnvio.ToString() + " - " + item.Fiscal.Usuario.Nome + "; ";
                                }
                                break;
                            }
                        }
                    }
                }
                else if (ultAnalise == null)
                    lbAnaliseObs.Text = "Aguardando envio da documentação pelo requerente/contador. O requerente/contador deve clicar em “Solicitar análise da documentação”";
                #endregion

                #region Fiscalização

                lbFiscObs.Text = AndamentoFiscalizacao.Item1;
                lbFiscObs.ForeColor = AndamentoFiscalizacao.Item2;
                #endregion

                #region Administrativos
                if (ultAdm != null)
                {
                    if (ultAdm.DataAssinatura == null)
                        lbAdmObs.Text = "Documento ja emitido, aguardando assinatura";
                    else if (ultAdm.DataAssinatura != null && ultAdm.DataRetirada == null)
                        lbAdmObs.Text = "Documento ja foi assinado, aguardando retirada";
                    else if (ultAdm.DataRetirada != null)
                        lbAdmObs.Text = "Documento retirado dia " + ultAdm.DataRetirada + ", retirado por " + ultAdm.NomePessoaRetirada;
                }
                #endregion

                #endregion
            }
        }

        public Tuple<int, string> getNomeIdade(DateTime nascimento)
        {
            //Calcular idade
            TimeSpan ts = DateTime.Today - nascimento;
            DateTime dtIdade = (new DateTime() + ts).AddYears(-1).AddDays(-1);

            //Retornar Idade e Nome utilizando Tuple
            return new Tuple<int, string>(dtIdade.Year, "Codebreak");
        }

        private Tuple<string, Color> GerenciaMensagemAndamentoFiscalizacao(VsFiscalizacaoCDL ultFisc, VsAnaliseDocumentacaoCDL ultAnalise)
        {
            if (ultFisc != null)
            {
                var ultFiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.RetornaUltimaFiscSetorDaFiscalizacao(ultFisc.Id);
                var fiscais = Singleton<FiscalizacaoFiscalBLL>.Instance.SelectFiscaisPorFiscSetor(ultFiscSetor.Id);
                var ultFiscFiscal = Singleton<FiscalizacaoFiscalBLL>.Instance.RetornaUltimaFiscFiscalDoSetor(ultFiscSetor.Id);

                if (ultFiscSetor != null)
                {
                    if (ultFiscSetor.DataConclusao != null)
                       return new Tuple<string, Color>(StatusAndamento.ConcatenaStatus(StatusAndamento.Concluida, ultFisc.DataConclusao.ToString()), StatusAndamento.Concluida.Color);

                    if (ultFiscSetor.Status == StatusFisc.IndeferidoPeloAdministrativo ||
                        ultFiscSetor.Status == StatusFisc.IndeferidoPeloCoordenador ||
                        ultFiscSetor.Status == StatusFisc.IndeferidoPeloFiscal)
                        return new Tuple<string, Color>(StatusAndamento.Indeferida.Mensagem, StatusAndamento.Indeferida.Color);

                    if (ultFiscSetor.Status == StatusFisc.AguardandoEnvioParaFiscal)
                        return new Tuple<string, Color>(StatusAndamento.AguardandoEnvio.Mensagem, StatusAndamento.AguardandoEnvio.Color);

                    if (ultFiscSetor.Status == StatusFisc.AguardandoAprovacaoDoCoordenador) //ultFiscSetor.DataConclusao != null &&
                        return new Tuple<string, Color>(StatusAndamento.AguardandoAprovacaoDoCoordenador.Mensagem, StatusAndamento.AguardandoAprovacaoDoCoordenador.Color);

                    if (ultFiscSetor.Status == StatusFisc.EnviadoParaOFiscal && fiscais.Count > 0)
                    {
                        var fiscal = string.Empty;

                        foreach (var item in fiscais)
                        {
                            fiscal += item.DataEnvioFiscal.ToString() + " - " + item.Fiscal.Usuario.Nome + "; ";
                        }
                        return new Tuple<string, Color>(StatusAndamento.ConcatenaStatus(StatusAndamento.EnviadoParaFiscais, fiscal), StatusAndamento.EnviadoParaFiscais.Color);
                    }
                }
            }
            else
            {
                return new Tuple<string, Color>(StatusAndamento.AguardandoAnaliseDocumentos.Mensagem, StatusAndamento.AguardandoAnaliseDocumentos.Color);
            }

            return new Tuple<string, Color>("", Color.Black);

            //ESTE STATUS DEVE SER COLOCADO NA ANALISE DO SETOR ADM
            //if (ultFisc.DataConclusao != null && ultFisc.StatusFiscalizacao == 1)
            //   return new Tuple<string, Color>(StatusAndamento.AguardandoParecer.Mensagem, System.Drawing.Color.Red);

        }

        protected void cbRevProc_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (VerificaSessionPreenchida("ConIdProc"))
            {
                var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdProc"]));
                var trans = Singleton<ProcessoBLL>.Instance.CurrentSession.BeginTransaction();
                try
                {
                    var analise = Singleton<VsAnaliseDocumentacaoBLL>.Instance.RetornaAnalisePorProcesso(processo.Id);
                    var fiscalizacaoList = Singleton<VsFiscalizacaoBLL>.Instance.RetornaListaFiscPorProc(processo.Id);
                    if (analise != null)
                    {
                        var analileSet = Singleton<VsAnaliseDocSetorBLL>.Instance.RetornaListaPorAnaliseDoc(analise.Id);
                        foreach (var setor in analileSet)
                        {
                            var fisc = Singleton<VsAnaliseDocFiscalBLL>.Instance.RetornaListaPorAnaliseSetor(setor.Id);
                            foreach (var fiscal in fisc)
                                Singleton<VsAnaliseDocFiscalBLL>.Instance.Delete(fiscal);
                            Singleton<VsAnaliseDocSetorBLL>.Instance.Delete(setor);
                        }
                        Singleton<VsAnaliseDocumentacaoBLL>.Instance.Delete(analise);
                    }

                    foreach (var fiscalizacao in fiscalizacaoList)
                    {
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
                    }

                    trans.Commit();
                    Master.MostrarAvisoCallback("Processo retirado do fluxo com sucesso.", cbRevProc);

                }
                catch (Exception ex)
                {
                    LogToken tk = Global.Log(ex);
                    Master.MostrarAvisoCallback("Ocorreu um erro ao retirar o processo do fluxo. Token: " + tk, cbRevProc);
                    trans.Rollback();
                }
            }
        }

        protected void lbParecer_Init(object sender, EventArgs e)
        {
            var label = sender as ASPxLabel;
            var container = label.NamingContainer as GridViewDetailRowTemplateContainer;

            var fisc = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(Convert.ToInt32(gridFiscalizacao.GetRowValues(container.VisibleIndex, "Id")));
            label.Text = fisc.Parecer;
        }

        protected void cbGeraLancamento_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            ITransaction trans = Singleton<AtoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                #region Alvará
                if (VerificaSessionPreenchida("ConIdAlvSan"))
                {
                    int idAlv = Convert.ToInt32(Session["ConIdAlvSan"]);
                    var alvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);
                    var list = Singleton<AlvaraSanitarioAtoBLL>.Instance.InstanciaListaPorId(gvAtosLanc.GetSelectedFieldValues("Id").Cast<int>().ToList());
                    TipoProcessoCDL tipoProcesso = Singleton<TipoProcessoBLL>.Instance.SelectByKey(alvaraSanitario.TipoProcesso);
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
                        var dataPet = (DateTime)alvaraSanitario.DataPeticao;
                        dataVenc = dataVenc.AddMonths(dataPet.Month);
                        dataVenc = dataVenc.AddDays(dataPet.Day);
                        dataVenc = dataVenc.AddYears(Convert.ToInt32(spExerc.Value));
                        if ((int)spExerc.Value == DateTime.Now.Year)
                            dataVenc = dataVenc.AddDays(30);
                        string s;
                        idLancamento =
                            Singleton<LancamentoVisaBLL>.Instance.GeraLancamentoAlvaraProcessoVisa(
                                valorTotal,
                                tipoProcesso,
                                alvaraSanitario.Processo.Id,
                                dataVenc,
                                string.Format("Lançamento referente ao processo {0}/{1} - {2}", alvaraSanitario.Processo.Numero, DateTime.Now.Year, tipoProcesso.Nome),
                                trans,
                                alvaraSanitario,
                                out s
                            );
                    }

                    Singleton<LancamentoBLL>.Instance.IsentarLancamentos(Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(alvaraSanitario.Pessoa.Id), alvaraSanitario.Processo, Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado(), trans);
                }
                #endregion

                #region Licença
                else if (VerificaSessionPreenchida("ConIdLicen"))
                {
                    int idLic = Convert.ToInt32(Session["ConIdLicen"]);
                    var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(idLic);
                    var lista = Singleton<LicencaTransporteAtoBLL>.Instance.InstanciaListaPorId(gvAtosLanc.GetSelectedFieldValues("Id").Cast<int>().ToList());
                    TipoProcessoCDL tpProcesso = Singleton<TipoProcessoBLL>.Instance.SelectByKey(licenca.TipoProcesso);
                    int idLanc = 0;
                    double valTotal = 0;

                    if (lista != null)
                    {
                        foreach (var item in lista)
                        {
                            valTotal += item.Ato.Valor;
                            //Evita que o NHibernate tente persistir o ato, o que causa erro devido a problema no mapeamento da classe (Ato.hbm.xml)
                            //CurrentSession.Evict(ato);
                        }
                    }

                    if (valTotal > 0)
                    {
                        DateTime dataVenc = new DateTime();
                        var dataPet = (DateTime)licenca.DataPeticao;
                        dataVenc = dataVenc.AddMonths(dataPet.Month);
                        dataVenc = dataVenc.AddDays(dataPet.Day);
                        dataVenc = dataVenc.AddYears((int)spExerc.Value);
                        if ((int)spExerc.Value == DateTime.Now.Year)
                            dataVenc = dataVenc.AddDays(30);
                        string s;
                        idLanc =
                            Singleton<LancamentoVisaBLL>.Instance.GeraLancamentoLicencaTransProcessoVisa(
                                valTotal,
                                tpProcesso,
                                licenca.Processo.Id,
                                dataVenc,
                                string.Format("Lançamento referente ao processo {0}/{1} - {2}", licenca.Processo.Numero, DateTime.Now.Year, tpProcesso.Nome),
                                trans,
                                licenca,
                                out s
                            );
                    }

                    Singleton<LancamentoBLL>.Instance.IsentarLancamentos(Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(licenca.Pessoa.Id), licenca.Processo, Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado(), trans);
                }
                #endregion

                trans.Commit();

                Master.MostrarAvisoCallback("Lançamento gerado com sucesso!", cbGeraLancamento);


            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um erro ao gerar lançamento. Erro: " + cbGeraLancamento, cbGeraLancamento);
            }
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

        protected void hlAtosLanc_Init(object sender, EventArgs e)
        {
            var link = sender as ASPxHyperLink;
            link.ClientVisible = VerificaSessionPreenchida("ConIdAlvSan") && EhCoordenador();
        }

        protected void gvAtosLanc_Load(object sender, EventArgs e)
        {
            if (VerificaSessionPreenchida("ConIdAlvSan"))
            {
                gvAtosLanc.DataSource = Singleton<AlvaraSanitarioAtoBLL>.Instance.RetornaAtosAtivosDoAlvara(Convert.ToInt32(Session["ConIdAlvSan"]));
            }
            else if (VerificaSessionPreenchida("ConIdLicen"))
            {
                gvAtosLanc.DataSource = Singleton<LicencaTransporteAtoBLL>.Instance.RetornaAtosAtivosDoLicenca(Convert.ToInt32(Session["ConIdLicen"]));

            }
        }

        protected void gvDocumentos_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvDocumentos.DataBind();
        }

        protected void gvDocumentos_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "DataEnvio")
            {
                string dataEnvio = e.GetListSourceFieldValue(e.ListSourceRowIndex, "DATA_ENVIO_DOCS").ToString();
                if (String.IsNullOrWhiteSpace(dataEnvio))
                    e.Value = "Não enviado";
                else
                    e.Value = string.Format("{0:dd/MM/yyyy}", dataEnvio);
            }
        }

        protected void gvDocumentos_CustomButtonInitialize(object sender, ASPxGridViewCustomButtonEventArgs e)
        {
            if (e.ButtonID.Equals("btnDownloadArq"))
            {
                var arqCMSDK = Convert.ToString(gvDocumentos.GetRowValues(e.VisibleIndex, "IdArquivoCMSDK"));
                if (!String.IsNullOrEmpty(arqCMSDK) && Convert.ToInt32(arqCMSDK) > 0)
                {
                    Master.FPopupAvisoBarraMaster.ApresentarMensagemPostback("Alguns documentos do processo foram anexados no ERP e não estão disponíveis para consulta através do sistema VISA.\n Caso o documento não possa ser localizado no ERP, indefira a análise e solicite que o arquivo seja enviado novamente.", 15000, Color.Yellow, Color.Gray);
                    e.Image.IconID = "actions_close_16x16office2013";
                    e.Enabled = false;
                }
            }
            else if (e.ButtonID.Equals("btnVerTodos"))
            {
                var arqCMSDK = Convert.ToString(gvDocumentos.GetRowValues(e.VisibleIndex, "IdArquivoCMSDK"));
                if (!String.IsNullOrEmpty(arqCMSDK) && Convert.ToInt32(arqCMSDK) > 0)
                {
                    e.Image.IconID = "actions_close_16x16office2013";
                    e.Enabled = false;
                }

            }
        }

        protected void rblSituacao_Init(object sender, EventArgs e)
        {
            ASPxRadioButtonList link = (sender as ASPxRadioButtonList);
            GridViewDataItemTemplateContainer container = link.NamingContainer as GridViewDataItemTemplateContainer;
            //string dataEnvio = Convert.ToString(gvDocumentos.GetRowValues(container.VisibleIndex, "DataEnvio"));
            var situacao = Convert.ToInt32(gvDocumentos.GetRowValues(container.VisibleIndex, "Situacao"));
            link.Value = situacao;
        }

        protected void txtNomeDocumento_Init(object sender, EventArgs e)
        {
            var txt = (sender as ASPxLabel);
            GridViewDataItemTemplateContainer container = txt.NamingContainer as GridViewDataItemTemplateContainer;
            int situacao = Convert.ToInt32(gvDocumentos.GetRowValues(container.VisibleIndex, "Situacao"));
            string nomeDoc = Convert.ToString(gvDocumentos.GetRowValues(container.VisibleIndex, "NomeDocumento"));
            txt.Value = nomeDoc;
            if (situacao == 4)
            {
                txt.Value += " (Não Enviado)";
            }
        }

        protected void txtObservacao_Init(object sender, EventArgs e)
        {
            var txt = (sender as ASPxLabel);
            GridViewDataItemTemplateContainer container = txt.NamingContainer as GridViewDataItemTemplateContainer;
            string nomeUsuario = Convert.ToString(gvDocumentos.GetRowValues(container.VisibleIndex, "NomeUsuarioObservacao"));
            string nomeDoc = Convert.ToString(gvDocumentos.GetRowValues(container.VisibleIndex, "Observacao"));
            txt.Value = nomeDoc;
            if (!string.IsNullOrWhiteSpace(nomeUsuario))
            {
                txt.Value += " (" + nomeUsuario + ")";
            }
        }

        protected void gvAtosInclusao_Init(object sender, EventArgs e)
        {
            var grid = sender as ASPxGridView;
            GridViewDetailRowTemplateContainer container = grid.NamingContainer as GridViewDetailRowTemplateContainer;
            if (container == null)
                return;

            if (VerificaSessionPreenchida("ConIdIncAtiv"))
            {
                var inclusao = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdIncAtiv"]));
                if (inclusao == null)
                    return;
                var atos = Singleton<VsAlvaraInclusaoAtoBLL>.Instance.RetornaItensPorInclusaoAtividade(inclusao.Id);
                grid.DataSource = atos;
                grid.ClientVisible = true;
            }
            else
                grid.ClientVisible = false;
        }

        protected void CallBackAdicionarProcessoAoFluxo_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdProc"]));

            IList<VsAnaliseDocumentacaoCDL> listaAnaliseDocumentacao = Singleton<VsAnaliseDocumentacaoBLL>.Instance.RetornaAnalisePorProcessos(processo.Id);

            IList<VsAnaliseDocSetorCDL> listaTodosAnaliseDocSetor = new List<VsAnaliseDocSetorCDL>();

            if (listaAnaliseDocumentacao.Count > 0)
            {
                foreach (var analiseDocumentacao in listaAnaliseDocumentacao)
                {
                    IList<VsAnaliseDocSetorCDL> listaAnaliseDocSetor = Singleton<VsAnaliseDocSetorBLL>.Instance.RetornaListaPorAnaliseDoc(analiseDocumentacao.Id);

                    if (listaAnaliseDocSetor.Count > 0)
                    {
                        foreach (var analiseSetor in listaAnaliseDocSetor)
                        {
                            listaTodosAnaliseDocSetor.Add(analiseSetor);
                        }
                    }
                    else
                    {
                        VsAnaliseDocSetorCDL analiseDoc = new VsAnaliseDocSetorCDL();
                        analiseDoc.AnaliseDocumentacao = analiseDocumentacao;
                        analiseDoc.DataSolicitacao = DateTime.Now;
                        analiseDoc.Setor = Singleton<SwFiscSetorBLL>.Instance.RetornaSetoresPorProcesso(processo.Id).FirstOrDefault();
                        //Singleton<VsAnaliseDocSetorBLL>.Instance.Insert(analiseDoc);

                        ITransaction trans = Singleton<VsAnaliseDocSetorBLL>.Instance.CurrentSession.BeginTransaction();
                        try
                        {
                            Singleton<VsAnaliseDocSetorBLL>.Instance.Insert(analiseDoc);
                            trans.Commit();
                            //listaTodosAnaliseDocSetor.Add(analiseDoc);
                        }
                        catch (Exception ex)
                        {
                            trans.Rollback();
                            var tk = Global.Log(ex);
                            //AVISO CUSTOMIZADO DO ERRO
                            (Master as Page).FPopupMensagem.ApresentarMensagemCallback("Ocorreu algum erro ao inserir registro, Token: " + tk, "Erro", 300, FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Erro, source as ASPxWebControl);
                        }
                    }
                }

                if (listaTodosAnaliseDocSetor.Count > 0)
                {
                    (Master as Page).FPopupMensagem.ApresentarMensagemCallback("O processo " + processo.Numero + "/" + processo.Exercicio + " já está no fluxo.", "Sucesso", 300, FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Ok, source as ASPxWebControl);
                }

            }
            else // se tiver nulo listaAnaliseDocumentacao fazer insert nas duas tabelas
            {
                VsAnaliseDocumentacaoCDL analiseDocumentacaoInserir = new VsAnaliseDocumentacaoCDL();
                analiseDocumentacaoInserir.Processo = processo;
                analiseDocumentacaoInserir.DataSolicitacao = DateTime.Now;
                analiseDocumentacaoInserir.Aprovado = false;

                ITransaction trans = Singleton<VsAnaliseDocumentacaoBLL>.Instance.CurrentSession.BeginTransaction();
                try
                {
                    Singleton<VsAnaliseDocumentacaoBLL>.Instance.Insert(analiseDocumentacaoInserir);
                    trans.Commit();

                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    var tk = Global.Log(ex);
                    //AVISO CUSTOMIZADO DO ERRO
                    (Master as Page).FPopupMensagem.ApresentarMensagemCallback("Ocorreu algum erro ao inserir registro, Token: " + tk, "Erro", 300, FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Erro, source as ASPxWebControl);
                }

                VsAnaliseDocSetorCDL analiseDoc = new VsAnaliseDocSetorCDL();
                analiseDoc.AnaliseDocumentacao = analiseDocumentacaoInserir;
                analiseDoc.DataSolicitacao = DateTime.Now;
                analiseDoc.Setor = Singleton<SwFiscSetorBLL>.Instance.RetornaSetoresPorProcesso(processo.Id).FirstOrDefault();

                ITransaction trans2 = Singleton<VsAnaliseDocSetorBLL>.Instance.CurrentSession.BeginTransaction();
                try
                {
                    Singleton<VsAnaliseDocSetorBLL>.Instance.Insert(analiseDoc);
                    trans2.Commit();
                }
                catch (Exception ex)
                {
                    trans2.Rollback();
                    var tk = Global.Log(ex);
                    //AVISO CUSTOMIZADO DO ERRO
                    (Master as Page).FPopupMensagem.ApresentarMensagemCallback("Ocorreu algum erro ao inserir registro, Token: " + tk, "Erro", 300, FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Erro, source as ASPxWebControl);
                }

                (Master as Page).FPopupMensagem.ApresentarMensagemCallback("O processo " + processo.Numero + "/" + processo.Exercicio + " foi inserido no fluxo com sucesso.", "Sucesso", 300, FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Ok, source as ASPxWebControl);

            }

        }

        protected void hlCancProc_Load(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);

            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;
            var status = Convert.ToString(gridPrincipal.GetRowValues(container.VisibleIndex, "Status"));
            link.ClientVisible = EhCoordenador() && !status.Equals("Inativo/Cancelado");
        }

        protected void hlAdicionarProcessoAoFluxo_Load(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            if (!TemAcesso())
            {
                link.ClientVisible = false;
            }
        }


        protected void hlVisTaxas_Load(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;
            link.ClientVisible = EhCoordenador();

            var idProcesso = Convert.ToInt32(gridPrincipal.GetRowValues(container.VisibleIndex, "ID_PROCESSO"));

            link.ClientSideEvents.Click = @"
                function(s, e) {
	                hfIdFiscOcorrencias.Set('id', " + idProcesso + @");
                    popcLancamTaxas.Show();
	                gridLancamentoTaxas.PerformCallback();
                    gridMotivosDeCancelamentoTaxas.Refresh();
                }";
        }

        protected void hlRemProc_Load(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            link.ClientVisible = EhCoordenador();
        }

        protected void pnRemoveProc_Load(object sender, EventArgs e)
        {
            pnRemoveProc.ClientVisible = EhCoordenador();
        }

        protected void hlSolicitarAnalise_Load(object sender, EventArgs e)
        {
            var link = sender as ASPxHyperLink;
            link.ClientVisible = EhCoordenador();
            if (EhCoordenador() && VerificaSessionPreenchida("ConIdProc"))
            {
                bool emitidoOuIndef = false;
                if (!VerificaSessionPreenchida("ConIdBaixa") && !VerificaSessionPreenchida("ConIdIncAtiv") && !VerificaSessionPreenchida("ConIdInc") && VerificaSessionPreenchida("ConIdAlvSan"))
                {
                    var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdAlvSan"]));
                    emitidoOuIndef = alvara.DataEmissao != null || alvara.Status == EnumStatusAlvara.Indeferido;
                }
                else if (VerificaSessionPreenchida("ConIdIncAtiv"))
                {
                    var incAtiv = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdIncAtiv"]));
                    emitidoOuIndef = incAtiv.DataEmissao != null || incAtiv.Situacao == SituacaoInclusaoAtividade.Indeferido;
                }
                else if (VerificaSessionPreenchida("ConIdLicen"))
                {
                    var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdLicen"]));
                    emitidoOuIndef = licenca.DataEmissao != null || licenca.Status == EnumStatusAlvara.Indeferido;
                }
                else if (VerificaSessionPreenchida("ConIdSeg"))
                {
                    emitidoOuIndef = true;
                }
                else if (VerificaSessionPreenchida("ConIdBaixa"))
                {
                    var baixaRt = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdBaixa"]));
                    emitidoOuIndef = baixaRt.DataEmissao != null || baixaRt.Situacao == EnumSituacaoBaixaRT.Reprovado;
                }
                else if (VerificaSessionPreenchida("ConIdInc"))
                {
                    var incRt = Singleton<VsAlvaraSanitIncRtBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdInc"]));
                    emitidoOuIndef = incRt.DataEmissao != null || incRt.Situacao == EnumSituacaoInclusaoRT.Reprovado;
                }

                bool variosSetores = Singleton<SwFiscSetorBLL>.Instance.RetornaSetoresPorProcesso(Convert.ToInt32(Session["ConIdProc"])).Count > 1;
                link.ClientSideEvents.Click = variosSetores ? "function(s, e) {popupSetor.Show();}" : "function(s, e) {MostrarFLoadingPanel('Carregando, por favor aguarde...');cbGravarSetor.PerformCallback();}";
                link.ClientVisible = !emitidoOuIndef;
            }
        }

        protected void cbGravarSetor_Callback(object source, CallbackEventArgs e)
        {
            var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdProc"]));

            var existeAnalisePendente = Singleton<VsAnaliseDocumentacaoBLL>.Instance.VerificaAnalisePendenteProceso(processo.Id);

            if (existeAnalisePendente)
            {
                Master.MostrarAvisoCallback("Já existe uma análise para este processo.", cbGravarSetor);
                return;
            }

            var existeAnaliseAprovada = Singleton<VsAnaliseDocumentacaoBLL>.Instance.VerificaAnaliseAprovadaProceso(processo.Id);

            if (existeAnaliseAprovada)
            {
                Master.MostrarAvisoCallback("Já existe uma análise Aprovada para este processo.", cbGravarSetor);
                return;
            }

            var setorEncaminhado = new SwFiscSetorCDL();
            var trans = Singleton<VsAnaliseDocumentacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                if (String.IsNullOrEmpty(e.Parameter.ToString()))
                {
                    AlvaraSanitarioCDL alvSan = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(processo.Id);
                    VsAlvaraSanitIncRtCDL inclusaoRT = Singleton<VsAlvaraSanitIncRtBLL>.Instance.RetornaAlvaraInclusaoRT(processo.Id);
                    VsAlvaraSanitBaixaRtCDL baixaRT = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.RetornaAlvaraBaixaRT(processo.Id);
                    LicencaTransporteCDL licenca = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(processo.Id);
                    VsAlvaraInclusaoAtividadeCDL inclusao = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.RetornaInclusaoPorProcesso(processo.Id);

                    if (inclusao != null)
                    {
                        if (inclusao.DataEmissao != null)
                        {
                            Master.MostrarAvisoCallback("Este processo já foi emitido.", cbGravarSetor);
                            trans.Rollback();
                            return;
                        }

                        if (inclusao.Situacao == SituacaoInclusaoAtividade.Indeferido)
                        {
                            Master.MostrarAvisoCallback("Este processo esta indeferido.", cbGravarSetor);
                            trans.Rollback();
                            return;
                        }

                        List<VsAtoSetorFiscalizacaoCDL> lista = new List<VsAtoSetorFiscalizacaoCDL>();
                        var atosInc = Singleton<VsAlvaraInclusaoAtoBLL>.Instance.RetornaItensPorInclusaoAtividade(inclusao.Id);
                        var listIdsAtos = new List<int>();
                        foreach (var item in atosInc)
                            listIdsAtos.Add(item.Ato.Id);
                        lista = (List<VsAtoSetorFiscalizacaoCDL>)Singleton<VsAtoSetorFiscalizacaoBLL>.Instance.RetornaListaPorListaDeAtos(listIdsAtos);
                        var setor = Singleton<SwFiscSetorBLL>.Instance.SelectByKey(lista[0].Id_Setor);
                        setorEncaminhado = setor;
                        IList<SwFiscSetorCDL> setores = new List<SwFiscSetorCDL>();
                        setores.Add(setor);
                        Singleton<VsAnaliseDocumentacaoBLL>.Instance.GravarAnaliseDocumentacao(inclusao.Processo, setores);
                    }
                    else if (alvSan != null)
                    {
                        if (alvSan.DataEmissao != null)
                        {
                            Master.MostrarAvisoCallback("Este processo já foi emitido.", cbGravarSetor);
                            trans.Rollback();
                            return;
                        }

                        if (alvSan.Status == EnumStatusAlvara.Indeferido)
                        {
                            Master.MostrarAvisoCallback("Este processo esta indeferido.", cbGravarSetor);
                            trans.Rollback();
                            return;
                        }

                        if (!Singleton<VsAtoSetorFiscalizacaoBLL>.Instance.RetornaListaPorListaDeAtos(alvSan.Atos.Select(x => x.Id).ToList()).Any())
                        {
                            Master.MostrarAvisoCallback("Existem atos não vinculados ao setor para este processo.", cbGravarSetor);
                            trans.Rollback();
                            return;
                        }

                        var lista = Singleton<SwFiscSetorBLL>.Instance.RetornaSetoresAlvara(alvSan.Id);
                        setorEncaminhado = lista[0];
                        IList<SwFiscSetorCDL> setores = new List<SwFiscSetorCDL>();
                        setores.Add(setorEncaminhado);
                        Singleton<VsAnaliseDocumentacaoBLL>.Instance.GravarAnaliseDocumentacao(alvSan.Processo, setores);
                    }
                    else if (inclusaoRT != null)
                    {
                        if (inclusaoRT.DataEmissao != null)
                        {
                            Master.MostrarAvisoCallback("Este processo já foi emitido.", cbGravarSetor);
                            trans.Rollback();
                            return;
                        }

                        if (inclusaoRT.Situacao == EnumSituacaoInclusaoRT.Reprovado)
                        {
                            Master.MostrarAvisoCallback("Este processo esta reprovado.", cbGravarSetor);
                            trans.Rollback();
                            return;
                        }

                        IList<SwFiscSetorCDL> lista = Singleton<SwFiscSetorBLL>.Instance.RetornaSetoresAlvara(inclusaoRT.AlvaraSanitario.Id);
                        IList<SwFiscSetorCDL> setores = new List<SwFiscSetorCDL>();
                        setores.Add(lista[0]);
                        setorEncaminhado = lista[0];
                        Singleton<VsAnaliseDocumentacaoBLL>.Instance.GravarAnaliseDocumentacao(inclusaoRT.Processo, setores);

                    }
                    else if (baixaRT != null)
                    {
                        if (baixaRT.DataEmissao != null)
                        {
                            Master.MostrarAvisoCallback("Este processo já foi emitido.", cbGravarSetor);
                            trans.Rollback();
                            return;
                        }

                        if (baixaRT.Situacao == EnumSituacaoBaixaRT.Reprovado)
                        {
                            Master.MostrarAvisoCallback("Este processo esta reprovado.", cbGravarSetor);
                            trans.Rollback();
                            return;
                        }

                        IList<SwFiscSetorCDL> lista = Singleton<SwFiscSetorBLL>.Instance.RetornaSetoresAlvara(baixaRT.AlvaraSanitario.Id);
                        IList<SwFiscSetorCDL> setores = new List<SwFiscSetorCDL>();
                        setores.Add(lista[0]);
                        setorEncaminhado = lista[0];
                        Singleton<VsAnaliseDocumentacaoBLL>.Instance.GravarAnaliseDocumentacao(baixaRT.Processo, setores);

                    }
                    else if (licenca != null)
                    {
                        if (licenca.DataEmissao != null)
                        {
                            Master.MostrarAvisoCallback("Este processo já foi emitido.", cbGravarSetor);
                            trans.Rollback();
                            return;
                        }

                        if (licenca.Status == EnumStatusAlvara.Indeferido)
                        {
                            Master.MostrarAvisoCallback("Este processo esta indeferido.", cbGravarSetor);
                            trans.Rollback();
                            return;
                        }

                        IList<SwFiscSetorCDL> lista = Singleton<LicencaTransporteBLL>.Instance.RetornaSetoresLicenca(licenca.Id);
                        IList<SwFiscSetorCDL> setores = new List<SwFiscSetorCDL>();
                        setores.Add(lista[0]);
                        setorEncaminhado = lista[0];
                        Singleton<VsAnaliseDocumentacaoBLL>.Instance.GravarAnaliseDocumentacao(licenca.Processo, setores);

                    }

                    int idUsuarioLogado = Convert.ToInt32(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu);

                    ViProcessoERPCDL procERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(processo.ChaveErpProtocolo);

                    if (procERP != null)
                    {
                        SwFiscFiscalizacaoBLL proc = new SwFiscFiscalizacaoBLL();
                        proc.CriaAndamentoERP(procERP.Exercicio.ToString(),
                                         procERP.Numero,
                                         int.Parse(procERP.TipoProtocolo),
                                         int.Parse(procERP.DepartamentoOrigem),
                                         int.Parse(procERP.DepartamentoDestino),
                                         0, 0, 0, DateTime.Today, "14", 0, DateTime.Today, "Aguardando análise de documentação", DateTime.Today, idUsuarioLogado);

                    }
                }
                else if (e.Parameter == "temVarios")
                {
                    AlvaraSanitarioCDL alvSan = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(processo.Id);
                    VsAlvaraSanitIncRtCDL inclusaoRT = Singleton<VsAlvaraSanitIncRtBLL>.Instance.RetornaAlvaraInclusaoRT(processo.Id);
                    VsAlvaraSanitBaixaRtCDL baixaRT = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.RetornaAlvaraBaixaRT(processo.Id);
                    LicencaTransporteCDL licenca = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(processo.Id);
                    VsAlvaraInclusaoAtividadeCDL inclusao = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.RetornaInclusaoPorProcesso(processo.Id);

                    if (inclusao != null)
                    {
                        if (inclusao.DataEmissao != null)
                        {
                            Master.MostrarAvisoCallback("Este processo já foi emitido.", cbGravarSetor);
                            trans.Rollback();
                            return;
                        }

                        if (inclusao.Situacao == SituacaoInclusaoAtividade.Indeferido)
                        {
                            Master.MostrarAvisoCallback("Este processo esta indeferido.", cbGravarSetor);
                            trans.Rollback();
                            return;
                        }
                        List<VsAtoSetorFiscalizacaoCDL> lista = new List<VsAtoSetorFiscalizacaoCDL>();
                        var atosInc = Singleton<VsAlvaraInclusaoAtoBLL>.Instance.RetornaItensPorInclusaoAtividade(inclusao.Id);
                        var listIdsAtos = new List<int>();
                        foreach (var item in atosInc)
                            listIdsAtos.Add(item.Ato.Id);
                        var setor = Singleton<SwFiscSetorBLL>.Instance.SelectByKey(cbSetores.Value);
                        IList<SwFiscSetorCDL> setores = new List<SwFiscSetorCDL>();
                        setores.Add(setor);
                        setorEncaminhado = setor;
                        Singleton<VsAnaliseDocumentacaoBLL>.Instance.GravarAnaliseDocumentacao(inclusao.Processo, setores);
                    }
                    else if (alvSan != null)
                    {
                        if (alvSan.DataEmissao != null)
                        {
                            Master.MostrarAvisoCallback("Este processo já foi emitido.", cbGravarSetor);
                            trans.Rollback();
                            return;
                        }

                        if (alvSan.Status == EnumStatusAlvara.Indeferido)
                        {
                            Master.MostrarAvisoCallback("Este processo esta indeferido.", cbGravarSetor);
                            trans.Rollback();
                            return;
                        }
                        var setor = Singleton<SwFiscSetorBLL>.Instance.SelectByKey(cbSetores.Value);
                        IList<SwFiscSetorCDL> setores = new List<SwFiscSetorCDL>();
                        setores.Add(setor);
                        setorEncaminhado = setor;
                        Singleton<VsAnaliseDocumentacaoBLL>.Instance.GravarAnaliseDocumentacao(alvSan.Processo, setores);
                    }
                    else if (inclusaoRT != null)
                    {
                        if (inclusaoRT.DataEmissao != null)
                        {
                            Master.MostrarAvisoCallback("Este processo já foi emitido.", cbGravarSetor);
                            trans.Rollback();
                            return;
                        }

                        if (inclusaoRT.Situacao == EnumSituacaoInclusaoRT.Reprovado)
                        {
                            Master.MostrarAvisoCallback("Este processo esta reprovado.", cbGravarSetor);
                            trans.Rollback();
                            return;
                        }

                        var setor = Singleton<SwFiscSetorBLL>.Instance.SelectByKey(cbSetores.Value);
                        IList<SwFiscSetorCDL> setores = new List<SwFiscSetorCDL>();
                        setores.Add(setor);
                        setorEncaminhado = setor;
                        Singleton<VsAnaliseDocumentacaoBLL>.Instance.GravarAnaliseDocumentacao(inclusaoRT.Processo, setores);

                    }
                    else if (baixaRT != null)
                    {
                        if (baixaRT.DataEmissao != null)
                        {
                            Master.MostrarAvisoCallback("Este processo já foi emitido.", cbGravarSetor);
                            trans.Rollback();
                            return;
                        }

                        if (baixaRT.Situacao == EnumSituacaoBaixaRT.Reprovado)
                        {
                            Master.MostrarAvisoCallback("Este processo esta reprovado.", cbGravarSetor);
                            trans.Rollback();
                            return;
                        }

                        var setor = Singleton<SwFiscSetorBLL>.Instance.SelectByKey(cbSetores.Value);
                        IList<SwFiscSetorCDL> setores = new List<SwFiscSetorCDL>();
                        setores.Add(setor);
                        setorEncaminhado = setor;
                        Singleton<VsAnaliseDocumentacaoBLL>.Instance.GravarAnaliseDocumentacao(baixaRT.Processo, setores);

                    }
                    else if (licenca != null)
                    {
                        if (licenca.DataEmissao != null)
                        {
                            Master.MostrarAvisoCallback("Este processo já foi emitido.", cbGravarSetor);
                            trans.Rollback();
                            return;
                        }

                        if (licenca.Status == EnumStatusAlvara.Indeferido)
                        {
                            Master.MostrarAvisoCallback("Este processo esta indeferido.", cbGravarSetor);
                            trans.Rollback();
                            return;
                        }

                        var setor = Singleton<SwFiscSetorBLL>.Instance.SelectByKey(cbSetores.Value);
                        IList<SwFiscSetorCDL> setores = new List<SwFiscSetorCDL>();
                        setores.Add(setor);
                        setorEncaminhado = setor;
                        Singleton<VsAnaliseDocumentacaoBLL>.Instance.GravarAnaliseDocumentacao(licenca.Processo, setores);

                    }

                    int idUsuarioLogado = Convert.ToInt32(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu);


                    ViProcessoERPCDL procERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(processo.ChaveErpProtocolo);

                    if (procERP != null)
                    {
                        SwFiscFiscalizacaoBLL proc = new SwFiscFiscalizacaoBLL();
                        proc.CriaAndamentoERP(procERP.Exercicio.ToString(),
                                         procERP.Numero,
                                         int.Parse(procERP.TipoProtocolo),
                                         int.Parse(procERP.DepartamentoOrigem),
                                         int.Parse(procERP.DepartamentoDestino),
                                         0, 0, 0, DateTime.Today, "14", 0, DateTime.Today, "Aguardando análise de documentação", DateTime.Today, idUsuarioLogado);

                    }
                }

                trans.Commit();
                Master.MostrarAvisoCallback("Solicitação de análise realizada. O processo " + processo.Numero + "/" + processo.Exercicio + " foi enviado para a coordenação " + setorEncaminhado.Descricao, cbGravarSetor);
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um erro durante a solicitação. Erro: " + token, cbGravarSetor);
            }
        }

        protected void odsSetores_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (VerificaSessionPreenchida("ConIdProc"))
                e.InputParameters["idProcesso"] = Convert.ToInt32(Session["ConIdProc"]);
        }

        protected void cbSetores_Callback(object sender, CallbackEventArgsBase e)
        {
            cbSetores.DataBind();
        }

        protected void gvDadosContato_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            PreencheGridContatos();
        }

        public void PreencheGridContatos()
        {
            var lista = new List<PessoaContato>();
            if (VerificaSessionPreenchida("ConIdAlvSan"))
            {
                var alvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdAlvSan"]));

                lista.Add(new PessoaContato { TipoContato = "Requerente", Nome = alvaraSanitario.Pessoa.Nome, Telefones = alvaraSanitario.Pessoa.Telefone, Email = alvaraSanitario.Pessoa.Email });

                var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(alvaraSanitario.Pessoa.Id);

                if (idContador > 0)
                {
                    var contador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador);
                    lista.Add(new PessoaContato { TipoContato = "Contador", Nome = contador.Nome, Telefones = contador.Telefone, Email = contador.Email });
                }
            }
            else if (VerificaSessionPreenchida("ConIdLicen"))
            {
                var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdLicen"]));
                lista.Add(new PessoaContato { TipoContato = "Requerente", Nome = licenca.Pessoa.Nome, Telefones = licenca.Pessoa.Telefone, Email = licenca.Pessoa.Email });

                var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(licenca.Pessoa.Id);

                if (idContador > 0)
                {
                    var contador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador);
                    lista.Add(new PessoaContato { TipoContato = "Contador", Nome = contador.Nome, Telefones = contador.Telefone, Email = contador.Email });
                }
            }
            gvDadosContato.DataSource = lista;
            gvDadosContato.DataBind();
        }

        public void selecaoAlvara(object sender, ASPxGridView e)
        {
            IList<AlvaraSanitarioCDL> listaAtivaNaoAtual = Singleton<AlvaraSanitarioBLL>.Instance.RetornaListaAlvarasNaoAtuaisPorPessoa(Convert.ToInt32(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu));

            gridSelecaoAlvara.DataSource = listaAtivaNaoAtual;
            gridSelecaoAlvara.DataBind();
        }

        protected void gridSelecaoAlvara_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gridSelecaoAlvara.DataBind();
        }

        protected void cbpSelecaoAlvara_Callback(object source, CallbackEventArgs e)
        {
            if (gridSelecaoAlvara.GetSelectedFieldValues("Id").Count == 0 || gridSelecaoAlvara.GetSelectedFieldValues("Id") == null)
            {
                Master.MostrarAvisoCallback("Selecione ao menos um Alvará.", cbpSelecaoAlvara);
                return;
            }

            var transacao = Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                if (VerificaSessionPreenchida("ConIdProc"))
                {
                    foreach (var id in gridSelecaoAlvara.GetSelectedFieldValues("Id"))
                    {
                        var alvaraSelecionado = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(id);
                        Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
                        alvaraSelecionado.AlvaraSanitarioAtual = true;
                        Singleton<AlvaraSanitarioBLL>.Instance.Update(alvaraSelecionado);
                    }
                }
                transacao.Commit();
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex);
                Master.MostrarAvisoCallback("Ocorreu um erro ao alterar o status do Alvará. Erro: " + token, cbpSelecaoAlvara);
                transacao.Rollback();
            }
        }

        protected void gridSelecaoLicencaTransporte_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gridSelecaoLicencaTransporte.DataBind();
        }

        protected void cbpSelecaoLicenca_Callback(object source, CallbackEventArgs e)
        {
            if (gridSelecaoLicencaTransporte.GetSelectedFieldValues("Id").Count == 0 || gridSelecaoLicencaTransporte.GetSelectedFieldValues("Id") == null)
            {
                Master.MostrarAvisoCallback("Selecione ao menos uma Licença.", cbpSelecaoLicenca);
                return;
            }

            var transacao = Singleton<LicencaTransporteBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                if (VerificaSessionPreenchida("ConIdProc"))
                {
                    foreach (var id in gridSelecaoLicencaTransporte.GetSelectedFieldValues("Id"))
                    {
                        var licencaSelecionada = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(id);
                        Singleton<LicencaTransporteBLL>.Instance.CurrentSession.Clear();
                        licencaSelecionada.LicencaAtual = true;
                        Singleton<LicencaTransporteBLL>.Instance.Update(licencaSelecionada);
                    }
                }
                transacao.Commit();
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex);
                Master.MostrarAvisoCallback("Ocorreu um erro ao alterar o status da Licença. Erro: " + token, cbpSelecaoLicenca);
                transacao.Rollback();
            }
        }



        protected void gvAlvAnt_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            if (VerificaSessionPreenchida("ConIdInc"))
            {
                string sql = @"select *
                              from vs_alvara_sanitario alv
                             where alv.id_pessoa = " + Session["ConIdPes"] + @"
                               and alv.ativo = 'S'
                               and alv.id <> " + Session["ConIdAlvSan"] + @"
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

            var trans = Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Convert.ToInt32(gvAlvAnt.GetSelectedFieldValues("ID")[0]));
                var alvInc = Singleton<VsAlvaraSanitIncRtBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdInc"])).AlvaraSanitario;
                alvInc.AlvaraSanitarioAnterior = alvara;
                Singleton<AlvaraSanitarioBLL>.Instance.Update(alvInc);

                if (alvInc.DataEmissao == null)
                {
                    var inclusao = Singleton<VsAlvaraSanitIncRtBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdInc"]));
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
                    Session["idAlvara"] = Session["ConIdAlvSan"].ToString();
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

        protected void gvDadosContato_Load(object sender, EventArgs e)
        {
            PreencheGridContatos();
        }

        protected void gridAnaliseDocumentacao_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName.Equals("Fiscal"))
            {
                var analiseSetor = Singleton<VsAnaliseDocSetorBLL>.Instance.SelectByKey(e.GetListSourceFieldValue(e.ListSourceRowIndex, "Id"));
                string fiscais = "";
                var fiscaisSetor = Singleton<VsAnaliseDocFiscalBLL>.Instance.RetornaListaPorAnaliseSetor(analiseSetor.Id);
                foreach (var fiscal in fiscaisSetor)
                {
                    if (String.IsNullOrEmpty(fiscais))
                    {
                        if (VerificaGrupoFiscais(Singleton<SisUsuarioBLL>.Instance.GetSisUsuario(fiscal.Fiscal.Usuario.Id)))
                            fiscais = "Fiscal: " + fiscal.Fiscal.Usuario.Nome + " (" + fiscal.DataEnvio + ")";
                        else
                            fiscais = "Usuário: " + fiscal.Fiscal.Usuario.Nome + " (" + fiscal.DataEnvio + ")";
                    }
                    else
                    {
                        if (VerificaGrupoFiscais(Singleton<SisUsuarioBLL>.Instance.GetSisUsuario(fiscal.Fiscal.Usuario.Id)))
                            fiscais += ", fiscal: " + fiscal.Fiscal.Usuario.Nome + " (" + fiscal.DataEnvio + ")";
                        else
                            fiscais += ", usuário: " + fiscal.Fiscal.Usuario.Nome + " (" + fiscal.DataEnvio + ")";
                    }
                }
                if (String.IsNullOrEmpty(fiscais))
                    fiscais = "Não foi enviado a nenhum usuário";

                e.Value = fiscais;
            }
            else if (e.Column.FieldName.Equals("Aprovado"))
            {
                var analiseSetor = Singleton<VsAnaliseDocSetorBLL>.Instance.SelectByKey(e.GetListSourceFieldValue(e.ListSourceRowIndex, "Id"));
                e.Value = analiseSetor.AnaliseDocumentacao.Aprovado;
            }
            else if (e.Column.FieldName.Equals("SETOR"))
            {
                if (VerificaSessionPreenchida("ConIdProc"))
                {
                    var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdProc"]));

                    var servicoAnaliseDocs = new AnaliseDocumentosVisa.AnaliseDocumentosSoapClient();

                    if (servicoAnaliseDocs.VerificaSeProcessoEstaNaPracaDoEmpreendedor(processo.ToString()))
                        e.Value = "Praça do Empreendedor";
                }

                if (e.Value == null)
                {
                    var analiseSetor = gridAnaliseDocumentacao.GetRow(e.ListSourceRowIndex) as VsAnaliseDocSetorCDL;

                    e.Value = analiseSetor.Setor.Descricao;
                }
            }
        }

        protected void btReabrirProcesso_Load(object sender, EventArgs e)
        {
            var button = (sender as ASPxButton);
            var container = button.NamingContainer as GridViewDetailRowTemplateContainer;
            var status = Convert.ToString(gridPrincipal.GetRowValues(container.VisibleIndex, "Status"));
            button.ClientVisible = status.Equals("Inativo/Cancelado");

            if (button.ClientVisible)
            {
                var idProcesso = Convert.ToInt32(gridPrincipal.GetRowValues(container.VisibleIndex, "ID_PROCESSO"));
                button.ClientSideEvents.Click = @"
                function(s, e) {
	                if (confirm('Deseja realmente reabrir o processo?')) {
                        ReabrirProcessoVisa(" + idProcesso + @", 'gridPrincipal.PerformCallback();');
                    }
                }";
            }
        }

        protected void gridPrincipal_HtmlRowPrepared(object sender, ASPxGridViewTableRowEventArgs e)
        {
            if (e.VisibleIndex == -1)
                return;
            string processoId = gridPrincipal.GetRowValues(e.VisibleIndex, "ID_PROCESSO").ToString();
            if (String.IsNullOrEmpty(processoId))
                return;

            var lancamentos = Singleton<LancamentoBLL>.Instance.RetornaLancamentosAbertosProcesso(Convert.ToInt32(processoId));
            if (lancamentos != null && lancamentos.Count > 0)
                e.Row.BackColor = System.Drawing.Color.AliceBlue;
        }

        protected void cbTrocaTipoProc_Callback(object source, CallbackEventArgs e)
        {
            if (VerificaSessionPreenchida("ConIdProc") && comboNovoTipoProcesso.Value != null)
            {
                var trans = Singleton<ProcessoBLL>.Instance.CurrentSession.BeginTransaction();
                try
                {


                    if (VerificaSessionPreenchida("ConIdAlvSan"))
                    {
                        int idAlv = Convert.ToInt32(Session["ConIdAlvSan"]);
                        var alvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);

                        var log = new VsVisaLogCDL();
                        log.Observacao = memoMotivo.Text;
                        log.Processo = alvaraSanitario.Processo;
                        log.Usuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                        log.Operacao = "Trocou o tipo processo de " + alvaraSanitario.TipoProcesso.Nome + " para " + Singleton<TipoProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(comboNovoTipoProcesso.Value)).Nome + ".";
                        log.DataLog = DateTime.Now;
                        Singleton<VsVisaLogBLL>.Instance.Insert(log);

                        alvaraSanitario.TipoProcesso = Singleton<TipoProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(comboNovoTipoProcesso.Value));

                        if (alvaraSanitario.TipoProcesso.Id == 3 || alvaraSanitario.TipoProcesso.Id == 7)
                        {
                            if ((gvProcAnterior.Selection.Count > 0 && alvaraSanitario.AlvaraSanitarioAnterior == null) || (gvProcAnterior.Selection.Count > 0 && Convert.ToInt32(rblProcAntSelect.Value) == 1))
                            {
                                alvaraSanitario.AlvaraSanitarioAnterior = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(gvProcAnterior.GetSelectedFieldValues("ID"));
                            }
                        }
                        else
                        {
                            alvaraSanitario.AlvaraSanitarioAnterior = null;
                        }

                        Singleton<AlvaraSanitarioBLL>.Instance.Update(alvaraSanitario);
                    }
                    else if (VerificaSessionPreenchida("ConIdLicen"))
                    {
                        int idLic = Convert.ToInt32(Session["ConIdLicen"]);
                        var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(idLic);

                        var log = new VsVisaLogCDL();
                        log.Observacao = memoMotivo.Text;
                        log.Processo = licenca.Processo;
                        log.Usuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                        log.Operacao = "Trocou o tipo processo de " + licenca.TipoProcesso.Nome + " para " + Singleton<TipoProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(comboNovoTipoProcesso.Value)).Nome + ".";
                        log.DataLog = DateTime.Now;
                        Singleton<VsVisaLogBLL>.Instance.Insert(log);

                        licenca.TipoProcesso = Singleton<TipoProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(comboNovoTipoProcesso.Value));

                        if (licenca.TipoProcesso.Id == 21 || licenca.TipoProcesso.Id == 29)
                        {
                            if ((gvProcAnterior.Selection.Count > 0 && licenca.LicencaAnterior == null) || (gvProcAnterior.Selection.Count > 0 && Convert.ToInt32(rblProcAntSelect.Value) == 1))
                            {
                                licenca.LicencaAnterior = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(gvProcAnterior.GetSelectedFieldValues("ID"));
                            }
                        }
                        else
                        {
                            licenca.LicencaAnterior = null;
                        }

                        Singleton<LicencaTransporteBLL>.Instance.Update(licenca);
                    }

                    trans.Commit();
                }
                catch (Exception ex)
                {
                    var token = Global.Log(ex);
                    trans.Rollback();
                    Master.ApresentarAvisoCallback("Ocorreu um erro durante a troca do tipo de processo. Erro:" + token.Token, cbTrocaTipoProc);
                }
            }
        }

        protected void cbpTrocaTpProc_Callback(object sender, CallbackEventArgsBase e)
        {
            comboNovoTipoProcesso.Items.Clear();
            memoMotivo.Text = "";
            #region sql's
            string sqlAlvara = @"select proc.numero || '/' || proc.exercicio processo,
                                               vs.id,
                                               vs.id_processo,
                                               vs.data_emissao,
                                               vs.data_validade,
                                               vs.data_peticao,
                                               tp.nome tipo_processo
                                          from vs_alvara_sanitario vs
                                         inner join siatublu.processo proc
                                            on proc.id_processo = vs.id_processo
                                         inner join vs_tipo_processo tp
                                            on tp.id = vs.id_tipo_processo
                                         where vs.id_pessoa = {0}
                                           and vs.data_emissao is not null
                                           and vs.ativo = 'S'
                                           and vs.id_tipo_processo in ({1})
                                           and not exists
                                         (select 1
                                                  from vs_alvara_sanitario alv
                                                 where alv.id_alvara_sanitario_anterior = vs.id)
                                         order by vs.id desc";
            string sqlLicenca = @"select proc.numero || '/' || proc.exercicio processo,
                                               vs.id,
                                               vs.id_processo,
                                               vs.data_emissao,
                                               vs.data_validade,
                                               vs.data_peticao,
                                               tp.nome tipo_processo
                                          from vs_licenca_transporte vs
                                         inner join siatublu.processo proc
                                            on proc.id_processo = vs.id_processo
                                         inner join vs_tipo_processo tp
                                            on tp.id = vs.id_tipo_processo
                                         where vs.id_pessoa = {0}
                                           and vs.data_emissao is not null
                                           and vs.ativo = 'S'
                                           and vs.id_tipo_processo in ({1})
                                           and not exists
                                         (select 1
                                                  from vs_licenca_transporte alv
                                                 where alv.id_licenca_transporte_anterior = vs.id)
                                         order by vs.id desc";
            string sqlAlvaraAnt = @"select proc.numero || '/' || proc.exercicio processo,
                                               vs.id,
                                               vs.id_processo,
                                               vs.data_emissao,
                                               vs.data_validade,
                                               vs.data_peticao,
                                               tp.nome tipo_processo
                                          from vs_alvara_sanitario vs
                                         inner join siatublu.processo proc
                                            on proc.id_processo = vs.id_processo
                                         inner join vs_tipo_processo tp
                                            on tp.id = vs.id_tipo_processo
                                         where vs.id = {0}";
            string sqlLicencaAnt = @"select proc.numero || '/' || proc.exercicio processo,
                                               vs.id,
                                               vs.id_processo,
                                               vs.data_emissao,
                                               vs.data_validade,
                                               vs.data_peticao,
                                               tp.nome tipo_processo
                                          from vs_licenca_transporte vs
                                         inner join siatublu.processo proc
                                            on proc.id_processo = vs.id_processo
                                         inner join vs_tipo_processo tp
                                            on tp.id = vs.id_tipo_processo
                                         where vs.id = {0}";
            #endregion
            if (VerificaSessionPreenchida("ConIdProc"))
            {
                if (VerificaSessionPreenchida("ConIdAlvSan"))
                {
                    int idAlv = Convert.ToInt32(Session["ConIdAlvSan"]);
                    var alvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);
                    if (alvaraSanitario.TipoProcesso.Id == 2)//Alvará inicial
                    {
                        comboNovoTipoProcesso.Items.Add("Revalidação de alvará sanitário", 3);
                        comboNovoTipoProcesso.Items.Add("Baixa de alvará sanitário", 7);
                        sqlAlvara = String.Format(sqlAlvara, alvaraSanitario.Pessoa.Id, "7,3");
                    }
                    else if (alvaraSanitario.TipoProcesso.Id == 3)//Alvará Revalidação
                    {
                        comboNovoTipoProcesso.Items.Add("Alvará sanitário inicial", 2);
                        comboNovoTipoProcesso.Items.Add("Baixa de alvará sanitário", 7);
                        sqlAlvara = String.Format(sqlAlvara, alvaraSanitario.Pessoa.Id, "7,2");
                    }
                    else
                    {
                        comboNovoTipoProcesso.Items.Add("Revalidação de alvará sanitário", 3);
                        comboNovoTipoProcesso.Items.Add("Alvará sanitário inicial", 2);
                        sqlAlvara = String.Format(sqlAlvara, alvaraSanitario.Pessoa.Id, "2,3");
                    }

                    if (alvaraSanitario.AlvaraSanitarioAnterior != null)
                    {
                        sqlAlvaraAnt = String.Format(sqlAlvaraAnt, alvaraSanitario.AlvaraSanitarioAnterior.Id);
                        hfListaTrocaProc.Set("listaProcAtual", sqlAlvaraAnt);
                        gvProcAtual.DataBind();
                        rblProcAntSelect.ClientVisible = true;
                        lbProcAnt.ClientVisible = true;
                        gvProcAtual.ClientVisible = true;
                        gvProcAnterior.ClientVisible = false;
                    }
                    else
                    {
                        rblProcAntSelect.ClientVisible = false;
                        lbProcAnt.ClientVisible = false;
                        gvProcAtual.ClientVisible = false;
                        gvProcAnterior.ClientVisible = true;
                    }

                    hfListaTrocaProc.Set("listaProcAnterior", sqlAlvara);
                    gvProcAnterior.DataBind();
                }
                else if (VerificaSessionPreenchida("ConIdLicen"))
                {
                    int idLic = Convert.ToInt32(Session["ConIdLicen"]);
                    var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(idLic);
                    if (licenca.TipoProcesso.Id == 12)//Licença inicial
                    {
                        comboNovoTipoProcesso.Items.Add("Revalidação de licença de transporte", 29);
                        comboNovoTipoProcesso.Items.Add("Baixa de licença de transporte", 21);
                        sqlLicenca = String.Format(sqlLicenca, licenca.Pessoa.Id, "21,29");
                    }
                    else if (licenca.TipoProcesso.Id == 29)//Licença Revalidação
                    {
                        comboNovoTipoProcesso.Items.Add("Licença de transporte inicial", 12);
                        comboNovoTipoProcesso.Items.Add("Baixa de licença de transporte", 21);
                        sqlLicenca = String.Format(sqlLicenca, licenca.Pessoa.Id, "12,21");
                    }
                    else
                    {
                        comboNovoTipoProcesso.Items.Add("Revalidação de licença de transporte", 29);
                        comboNovoTipoProcesso.Items.Add("Licença de transporte inicial", 12);
                        sqlLicenca = String.Format(sqlLicenca, licenca.Pessoa.Id, "12,29");
                    }

                    if (licenca.LicencaAnterior != null)
                    {
                        sqlLicencaAnt = String.Format(sqlLicencaAnt, licenca.LicencaAnterior.Id);
                        hfListaTrocaProc.Set("listaProcAtual", sqlLicencaAnt);
                        gvProcAtual.DataBind();
                        rblProcAntSelect.ClientVisible = true;
                        lbProcAnt.ClientVisible = true;
                        gvProcAtual.ClientVisible = true;
                        gvProcAnterior.ClientVisible = false;
                    }
                    else
                    {
                        rblProcAntSelect.ClientVisible = false;
                        lbProcAnt.ClientVisible = false;
                        gvProcAtual.ClientVisible = false;
                        gvProcAnterior.ClientVisible = true;
                    }

                    hfListaTrocaProc.Set("listaProcAnterior", sqlLicenca);
                    gvProcAnterior.DataBind();
                }
            }
        }

        protected void gvProcAnterior_BeforePerformDataSelect(object sender, EventArgs e)
        {
            var lista = hfListaTrocaProc.Contains("listaProcAnterior") && hfListaTrocaProc.Get("listaProcAnterior") != null ? hfListaTrocaProc.Get("listaProcAnterior").ToString() : "";
            if (!String.IsNullOrEmpty(lista))
                gvProcAnterior.DataSource = RetornaDados(lista);
        }

        protected void gvProcAtual_BeforePerformDataSelect(object sender, EventArgs e)
        {
            var lista = hfListaTrocaProc.Contains("listaProcAtual") && hfListaTrocaProc.Get("listaProcAtual") != null ? hfListaTrocaProc.Get("listaProcAtual").ToString() : "";
            if (!String.IsNullOrEmpty(lista))
                gvProcAtual.DataSource = RetornaDados(lista);
        }

        public DataView RetornaDados(string sql)
        {
            var fsql = new FSqlDataSource();
            fsql.NomeConexao = "Aquarium";
            fsql.Configurar();
            fsql.SelectCommand = sql;
            return fsql.Select(DataSourceSelectArguments.Empty) as DataView;
        }

        protected void hlAbrirOcorrencias_Load(object sender, EventArgs e)
        {
            var button = (sender as ASPxHyperLink);
            var container = button.NamingContainer as GridViewDetailRowTemplateContainer;

            var idProcesso = Convert.ToInt32(gridPrincipal.GetRowValues(container.VisibleIndex, "ID_PROCESSO"));

            button.ClientSideEvents.Click = @"
                function(s, e) {
	                hfIdFiscOcorrencias.Set('id', " + idProcesso + @");
                    gvFiscOcorrencias.Refresh();
                    popupOcorrencias.Show();
                }";
        }

        protected void btnImprimirBoleto_Click(object sender, EventArgs e)
        {
            try
            {
                var id = Convert.ToInt32(((sender as ASPxButton).NamingContainer as GridViewDataItemTemplateContainer).KeyValue);

                var lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(id);

                CriaDocArrecadacao(lancamento);
                GerarBoleto();
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex).Token;
                throw new InvalidOperationException(string.Format("Ocorreu um erro inesperado, por favor entre em contato com o suporte informado o código de erro {0}.", token));
            }
        }

        protected void btnImprimirBoleto_Init(object sender, EventArgs e)
        {
            try
            {
                var id = Convert.ToInt32(((sender as ASPxButton).NamingContainer as GridViewDataItemTemplateContainer).KeyValue);
                var lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(id);

                (sender as ASPxButton).Visible = (lancamento.LancamentoSituacao.Id == 1 && lancamento.LancamentoSituacaoMotivo.Id == 1);
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex).Token;
                throw new InvalidOperationException(string.Format("Ocorreu um erro inesperado, por favor entre em contato com o suporte informado o código de erro {0}.", token));
            }
        }

        private void CriaDocArrecadacao(LancamentoCDL lancamento)
        {
            var docArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacao(
            lancamento,
            lancamento.Pessoa.Id,
            "EMISSAO DE ALVARÁ SANITÁRIO", null, DocArrecadacaoOrigemCDL.ORIGEM_VISA);

            IList<DaParcelamentoCDL.Lancamento> ListaLancamentos = new List<DaParcelamentoCDL.Lancamento>();
            DaParcelamentoCDL.Lancamento lanc = new DaParcelamentoCDL.Lancamento();
            lanc.IdLancamento = lancamento.Id;
            lanc.Exercicio = lancamento.Exercicio;
            lanc.PrincAtualizado = (decimal)(docArrecadacao.VlrPrincipal + docArrecadacao.CorrecaoPre);
            lanc.Juros = (decimal)docArrecadacao.JurosPre;
            lanc.Multa = (decimal)docArrecadacao.MultaPre;
            lanc.Desconto = (decimal)docArrecadacao.Desconto;
            lanc.Data = docArrecadacao.DataVencimento;
            lanc.Total = lanc.PrincAtualizado + lanc.Juros + lanc.Multa - lanc.Desconto;
            ListaLancamentos.Add(lanc);


            if (docArrecadacao != null)
            {
                ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(lancamento.Tributo, DateTime.Now.Year);

                string lg = paransBanco.Banco.Sigla.Trim() + ".JPG";
                string s = Server.MapPath("~\\Images\\" + lg);

                System.IO.FileStream fs = new System.IO.FileStream(s, FileMode.Open, FileAccess.Read);
                BinaryReader sr = new BinaryReader(fs);
                byte[] logo = sr.ReadBytes(int.Parse(fs.Length.ToString()));

                Session["ImagemBoleto"] = logo;
                Session["LancamentoBoleto"] = lancamento;
                Session["LancamentosGuia"] = ListaLancamentos;
                Session["TributoBoleto"] = lancamento.Tributo;
                Session["DocBoleto"] = docArrecadacao;
                Session["ParcelamentoBoleto"] = null;
                Session["ParcelaSelecionada"] = "1";
                Session["tipoDocumento"] = "guia_recolhimento_faema";
            }
        }

        private void GerarBoleto()
        {
            var grf = new GuiaRecolhimentoVISA();
            DocArrecadacaoCDL da = (DocArrecadacaoCDL)Session["DocBoleto"];
            LancamentoCDL lancamento = Session["LancamentoBoleto"] as LancamentoCDL;
            grf.IdTributo = (Session["TributoBoleto"] as TributoCDL).Id;

            grf.Boleto_CadastrosParcelamento = (Session["Cadastros"] as string);
            grf.Boleto_DocArrecadacao = (DocArrecadacaoCDL)Session["DocBoleto"];
            grf.Boleto_Imagem = (Session["ImagemBoleto"] as byte[]);
            grf.Boleto_Lancamento = (Session["LancamentoBoleto"] as LancamentoCDL);
            grf.Boleto_Parcelas = (Session["ParcelaSelecionada"] as string);
            grf.Titulo = (Session["TituloGuia"] as string);
            grf.ListaLancamentos = Session["LancamentosGuia"] as List<DaParcelamentoCDL.Lancamento>;

            grf.GerarRelatorio();

            MemoryStream mem = new MemoryStream();
            grf.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.Flush();
        }

        protected void odsOcorrenciaFisc_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfIdFiscOcorrencias.Contains("id"))
                e.InputParameters["idProcesso"] = Convert.ToInt32(hfIdFiscOcorrencias.Get("id"));
        }

        protected void odsMotivosCancelamentosTaxas_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["tipoLog"] = EnumCodigoTipoLog.CancelamentoDeTaxa;

            if (hfIdFiscOcorrencias.Contains("id"))
                e.InputParameters["idProcesso"] = Convert.ToInt32(hfIdFiscOcorrencias.Get("id"));
        }

        protected void gridPrincipal_DetailRowExpandedChanged(object sender, ASPxGridViewDetailRowEventArgs e)
        {
            if (!e.Expanded)
                return;

            var idProcesso = Convert.ToInt32(gridPrincipal.GetRowValues(e.VisibleIndex, "ID_PROCESSO"));
            var logCancelamento = Singleton<VsVisaLogBLL>.Instance.RetornaLogPorIdProcessoCodTipoLog(idProcesso, EnumCodigoTipoLog.CancelamentoDeProcesso);

            var ucAlerta = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "UcAlerta") as UcAlerta;

            if (logCancelamento == null || logCancelamento.Count == 0)
            {
                ucAlerta.Visible = false;
                return;
            }

            ucAlerta.ListaEntrada = logCancelamento.Select(item => new ItemAlerta(item.Observacao)).ToList();
            ucAlerta.Processamento();

        }
    }

    class PessoaContato
    {
        public string TipoContato { get; set; }
        public string Nome { get; set; }
        public string Telefones { get; set; }
        public string Email { get; set; }
    }
    public class StatusAndamento
    {
        private StatusAndamento(string value, Color color)
        {
            Mensagem = value;
        }

        public string Mensagem { get; set; }
        public Color Color { get; set; }

        public static StatusAndamento AguardandoAnaliseDocumentos { get { return new StatusAndamento("Aguardando a análise dos documentos", Color.Black); } }
        public static StatusAndamento AguardandoEnvio { get { return new StatusAndamento("Fiscalização aguardando envio para os fiscais", Color.Black); } }
        public static StatusAndamento AguardandoAprovacaoDoCoordenador { get { return new StatusAndamento("Fiscalização aguardando a aprovação do coordenador", Color.Black); } }
        public static StatusAndamento EnviadoParaFiscais { get { return new StatusAndamento("Enviado para os fiscais: ", Color.Black); } }
        public static StatusAndamento AguardandoParecer { get { return new StatusAndamento("Fiscalização aguardando parecer do setor administrativo", Color.Black); } }
        public static StatusAndamento Indeferida { get { return new StatusAndamento("Fiscalização indeferida", System.Drawing.Color.Black); } }
        public static StatusAndamento Concluida { get { return new StatusAndamento("Fiscalização concluída dia ", Color.Black); } }

        public static string ConcatenaStatus(StatusAndamento status, string complemento)
        {
            return string.Format("{0} {1}", status.Mensagem, complemento);
        }

    }
}
