using DevExpress.Web;
using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using NHibernate;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Serialization;

namespace Visa.Pages.Administrativo
{
    public partial class VoltarProcesso : System.Web.UI.Page
    {
        private int IdProcesso { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            sqlControle.SelectCommand = FiltroSql();

            if (VerificaSessionPreenchida("ConIdProc"))
            {
                var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(Session["ConIdProc"]));
                IList<AlvaraSanitarioCDL> listaAtivaNaoAtual = Singleton<AlvaraSanitarioBLL>.Instance.RetornaListaAlvarasNaoAtuaisPorPessoa(Convert.ToInt32(processo.IdPessoa));
            }
        }

        public string FiltroSql()
        {
            var sql = string.Empty;
            if (string.IsNullOrEmpty(tbProc.Text))
                return sql;

            sql = Singleton<ProcessoBLL>.Instance.RetornaProcessoParaControleVISA(null, null, tbProc.Text.Trim(), null, null, null, false);

            //string sql = cbPagos.Checked ?
            //    Singleton<ProcessoBLL>.Instance.RetornaProcessoParaControleVISAJaPagos(tbCpf.Text.Trim(), tbProc.Text.Trim(), tbPlaca.Text.Trim(), tbRenavam.Text.Trim(), tbNome.Text.Trim(), false)
            //    : Singleton<ProcessoBLL>.Instance.RetornaProcessoParaControleVISA(tbCpf.Text.Trim(), tbProc.Text.Trim(), tbPlaca.Text.Trim(), tbRenavam.Text.Trim(), tbNome.Text.Trim(), false);

            return sql;
        }

        protected void sqlControle_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
        {
            //sqlControle.SelectCommand = Singleton<ProcessoBLL>.Instance.RetornaProcessoParaControleVISA(tbCpf.Value.ToString(), tbProc.Value.ToString(), tbPlaca.Value.ToString(), tbRenavam.Value.ToString());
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

        protected void gridPrincipal_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gridPrincipal.DataBind();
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
        }

        protected void gridAnaliseDocumentacao_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gridAnaliseDocumentacao.DataBind();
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

        protected void gridFiscalizacao_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gridFiscalizacao.DataBind();
        }

        private string RetornaSituacaoEntregaProcesso(string idControleEntrega)
        {

            var controle = Singleton<VsControleEntregaAlvaraBLL>.Instance.SelectByKey(Convert.ToInt32(idControleEntrega));
            string situacao = string.Empty;

            if (controle.DataAssinatura == null)
                situacao = "Aguardando assinatura";
            else if (controle.DataRetirada == null)
                situacao = "Documento assinado, aguardando retirada";
            else if (controle.DataRetirada != null)
                situacao = "Documento retirado";

            return situacao;
        }

        protected void lbParecer_Init(object sender, EventArgs e)
        {
            var label = sender as ASPxLabel;
            var container = label.NamingContainer as GridViewDetailRowTemplateContainer;

            var fisc = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(Convert.ToInt32(gridFiscalizacao.GetRowValues(container.VisibleIndex, "Id")));
            label.Text = fisc.Parecer;
        }

        protected void gridProcAdm_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gridProcAdm.DataBind();
        }

        protected void gridProcAdm_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "Situacao")
            {
                var idCon = gridProcAdm.GetRowValues(e.ListSourceRowIndex, "Id");
                if (String.IsNullOrEmpty(idCon.ToString()))
                    return;

                e.Value = RetornaSituacaoEntregaProcesso(idCon.ToString());
            }
            else if (e.Column.FieldName == "ProcessoNum")
            {
                var idCon = gridProcAdm.GetRowValues(e.ListSourceRowIndex, "Id");
                var controle = Singleton<VsControleEntregaAlvaraBLL>.Instance.SelectByKey(idCon);
                e.Value = controle.Processo.ToString();
            }
        }

        protected void hlCancProc_Load(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);

            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;
            var status = Convert.ToString(gridPrincipal.GetRowValues(container.VisibleIndex, "Status"));
            link.ClientVisible = EhCoordenador() && !status.Equals("Inativo/Cancelado");
        }

        protected void hlVisTaxas_Load(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;
            link.ClientVisible = EhCoordenador();
        }

        protected void hlRemProc_Load(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            link.ClientVisible = EhCoordenador();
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
            var idProcesso = Convert.ToInt32(gridPrincipal.GetRowValues(0, "ID_PROCESSO"));

            var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);

            #region Grids

            gridAnaliseDocumentacao.DataSource = Singleton<VsAnaliseDocSetorBLL>.Instance.RetornaListaPorProcesso(processo.Id);
            gridFiscalizacao.DataSource = Singleton<VsFiscalizacaoSetorBLL>.Instance.RetornaListaFiscalizacaoSetorPorProcesso(processo.Id);
            gridProcAdm.DataSource = Singleton<VsControleEntregaAlvaraBLL>.Instance.RetornaControlePorProcesso(processo.Id);

            gridAnaliseDocumentacao.DataBind();
            gridFiscalizacao.DataBind();
            gridProcAdm.DataBind();
            #endregion

            #region labels
            var ultAnalise = Singleton<VsAnaliseDocumentacaoBLL>.Instance.RetornaAnalisePorProcesso(processo.Id);
            var ultFisc = Singleton<VsFiscalizacaoBLL>.Instance.RetornaUltimaFiscPorProc(processo.Id);
            var ultAdm = Singleton<VsControleEntregaAlvaraBLL>.Instance.RetornaUltimoControlePorProcesso(processo.Id);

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
            if (ultFisc != null)
            {
                var fiscais = Singleton<FiscalizacaoFiscalBLL>.Instance.SelectFiscaisPorFiscalizacao(ultFisc.Id);
                if (ultFisc.DataConclusao != null && ultFisc.Status == 2)
                    lbFiscObs.Text = "Fiscalização concluida dia " + ultFisc.DataConclusao;
                else if (ultFisc.DataConclusao != null && ultFisc.StatusFiscalizacao == 1)
                    lbFiscObs.Text = "Fiscalização aguardando parecer do setor administrativo";
                else if (ultFisc.DataConclusao != null && ultFisc.StatusFiscalizacao == 3)
                    lbFiscObs.Text = "Fiscalização indeferida";
                else if (!fiscais.Any())
                    lbFiscObs.Text = "Fiscalização aguardando envio para os fiscais";
                else if (fiscais.Any())
                {
                    lbAnaliseObs.Text = "Enviado para os fiscais: ";
                    foreach (var item in fiscais)
                    {
                        lbAnaliseObs.Text += item.DataEnvioFiscal.ToString() + " - " + item.Fiscal.Usuario.Nome + "; ";
                    }
                }
            }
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



        protected void callbackVoltarProcesso_Callback(object sender, CallbackEventArgsBase e)
        {
            //PEGA DADOS E SITUAÇÃO DO PROCESSO 
            string mensagem = string.Empty;
            var acao = hfVoltarProcesso.Get("statusVoltarProcesso");
            //string situacao = string.Empty;
            IList<VsFiscalizacaoSetorCDL> fiscSetor = new List<VsFiscalizacaoSetorCDL>();
            VsFiscalizacaoSetorCDL fiscalizacaoSetor = new VsFiscalizacaoSetorCDL();

            var idProcesso = gridAnaliseDocumentacao.GetRowValues(0, "AnaliseDocumentacao.Processo.Id");
            var fiscalizacao = Singleton<VsFiscalizacaoBLL>.Instance.RetornaUltimaFiscPorProc(Convert.ToInt32(idProcesso));

            if (fiscalizacao != null)
            {
                fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.RetornaFiscSetoresDaFiscalizacao(fiscalizacao.Id);
                fiscalizacaoSetor = fiscSetor.FirstOrDefault();
            }

            var idControle = gridProcAdm.GetRowValues(0, "Id") == null ? "" : gridProcAdm.GetRowValues(0, "Id");

            //apaga registros            
            switch (acao.ToString())
            {
                case "0"://RETORNA AGUARDANDO ENVIO PARA FISCAIS
                    mensagem = "Processo retornado para 'aguardando envio para fiscais'.";

                    ApagarDadosEntrega(Convert.ToInt32(idProcesso));

                    //vs_fiscalizacao_setor alterar status para 0
                    fiscalizacaoSetor.Status = StatusFisc.AguardandoEnvioParaFiscal;
                    //data_parecer = deletar
                    fiscalizacaoSetor.DataParecer = null;
                    //id_usuario_deferimento = deletar
                    fiscalizacaoSetor.UsuarioDeferimento = null;
                    //data_deferimento = deletar
                    fiscalizacaoSetor.DataDeferimento = null;
                    //parecer = deletar
                    fiscalizacaoSetor.Parecer = null;
                    //id_fiscal_parecer = deletar
                    fiscalizacaoSetor.FiscalParecer = null;
                    //indeferido 
                    fiscalizacaoSetor.Deferido = DeferidoFisc.Indeferido;

                    GerenciaFiscalizacaoSetor_VoltarProcesso(fiscalizacaoSetor);

                    fiscalizacao.StatusFiscalizacao = 1;

                    fiscalizacao.DataConclusao = null;

                    GerenciaFiscalizacao_VoltarProcesso(fiscalizacao);

                    break;

                case "1": //RETORNA PARA FISCAL

                    mensagem = "Processo retornado para fiscal.";

                    ApagarDadosEntrega(Convert.ToInt32(idProcesso));

                    ApagaFiscalizacaoFiscal_VoltarProcesso(fiscalizacao.Id, fiscalizacaoSetor.Id);

                    ApagaOcorrenciasDeFiscalizacao_VoltarProcesso(fiscalizacao.Id);

                    ApagaPareceres_VoltarProcesso(fiscalizacao.Id);

                    //vs_fiscalizacao_setor alterar status para 1
                    fiscalizacaoSetor.Status = StatusFisc.EnviadoParaOFiscal;
                    //data_parecer = deletar
                    fiscalizacaoSetor.DataParecer = null;
                    //id_usuario_deferimento = deletar
                    fiscalizacaoSetor.UsuarioDeferimento = null;
                    //data_deferimento = deletar
                    fiscalizacaoSetor.DataDeferimento = null;
                    //parecer = deletar
                    fiscalizacaoSetor.Parecer = null;
                    //id_fiscal_parecer = deletar
                    fiscalizacaoSetor.FiscalParecer = null;
                    //deferido
                    fiscalizacaoSetor.Deferido = DeferidoFisc.Deferido;

                    GerenciaFiscalizacaoSetor_VoltarProcesso(fiscalizacaoSetor);

                    fiscalizacao.StatusFiscalizacao = 1;

                    fiscalizacao.DataConclusao = null;

                    GerenciaFiscalizacao_VoltarProcesso(fiscalizacao);

                    var idFiscal = hfFiscal.Get("IdFiscal");

                    AlteraFiscal_vsFiscalizacaoFiscal(fiscSetor.FirstOrDefault().Id, Convert.ToInt32(idFiscal));

                    break;
                case "2"://RETORNA PARA COORDENADOR

                    mensagem = "Processo retornado para coordenador.";

                    ApagarDadosEntrega(Convert.ToInt32(idProcesso));

                    //vs_fiscalizacao_setor alterar para status  = 2
                    fiscalizacaoSetor.Status = StatusFisc.AguardandoAprovacaoDoCoordenador;
                    //ID-usuario_deferimento excluir
                    fiscalizacaoSetor.UsuarioDeferimento = null;
                    //data_deferimento = excluir
                    fiscalizacaoSetor.DataDeferimento = null;

                    GerenciaFiscalizacaoSetor_VoltarProcesso(fiscalizacaoSetor);

                    break;
            }


            (Master as Page).FPopupMensagem.ApresentarMensagemCallback(mensagem, "Sucesso", 300,
                   FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Ok, sender as ASPxWebControl);

        }

        public void GerenciaFiscalizacaoSetor_VoltarProcesso(VsFiscalizacaoSetorCDL fiscalizacaoSetor)
        {
            ITransaction trans = Singleton<VsFiscalizacaoSetorBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                Singleton<VsFiscalizacaoSetorBLL>.Instance.Update(fiscalizacaoSetor);
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var tk = Global.Log(ex);
            }
        }

        public void GerenciaFiscalizacao_VoltarProcesso(VsFiscalizacaoCDL fiscalizacao)
        {
            ITransaction trans = Singleton<VsFiscalizacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                Singleton<VsFiscalizacaoBLL>.Instance.Update(fiscalizacao);
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var tk = Global.Log(ex);
            }
        }

        public void AlteraFiscal_vsFiscalizacaoFiscal(int idFiscalizacaoSetor, int idFiscalAlterar = 0)
        {
            var fiscalizacaoAlterar = Singleton<FiscalizacaoFiscalBLL>.Instance.SelectFiscaisPorFiscSetor(idFiscalizacaoSetor);

            //se nao tiver fiscal selecionado, continua com o fiscal anterior.
            var fiscal = idFiscalAlterar == 0 ? fiscalizacaoAlterar.FirstOrDefault().Fiscal : Singleton<FiscalBLL>.Instance.SelectByKey(idFiscalAlterar);

            fiscalizacaoAlterar.FirstOrDefault().Fiscal = fiscal;

            ITransaction trans = Singleton<FiscalizacaoFiscalBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                Singleton<FiscalizacaoFiscalBLL>.Instance.Update(fiscalizacaoAlterar.FirstOrDefault());
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var tk = Global.Log(ex);
            }

        }

        public void ApagaOcorrenciasDeFiscalizacao_VoltarProcesso(int idFiscalizacao)
        {
            ITransaction trans = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                //vs_fiscalizacao_ocorrencia 
                var listaOcorrencias = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.RetornaListaOcorrenPorFiscalizacao(idFiscalizacao);
                foreach (var item in listaOcorrencias)
                {
                    GravaInsertsEmArquivo(Singleton<FiscalizacaoOcorrenciaBLL>.Instance.DeleteERetornaInsertString(item, trans), idFiscalizacao.ToString());
                }
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var tk = Global.Log(ex);
            }
        }

        private void ApagaFiscalizacaoFiscal_VoltarProcesso(int idFiscalizacao, int idFiscalizacaoSetor)
        {
            ITransaction trans = Singleton<FiscalizacaoFiscalBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                //pega todos fiscalizacao fiscal por fiscalização menos o atual
                var listaFiscais = Singleton<FiscalizacaoFiscalBLL>.Instance.SelectFiscaisPorFiscalizacao(idFiscalizacao)
                                   .Where(x => x.FiscalizacaoSetor.Id != idFiscalizacaoSetor);
                foreach (var item in listaFiscais)
                {
                    GravaInsertsEmArquivo(Singleton<FiscalizacaoFiscalBLL>.Instance.DeleteERetornaInsertString(item, trans), idFiscalizacao.ToString());
                }

                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var tk = Global.Log(ex);
            }
        }

        private void ApagaPareceres_VoltarProcesso(int idFiscalizacao)
        {
            ITransaction trans = Singleton<VsFiscalizacaoParecerFiscalBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                //deletar todos os pareceres
                var listaPareceres = Singleton<VsFiscalizacaoParecerFiscalBLL>.Instance.RetornaListaPorIdFiscalizacao(idFiscalizacao);
                foreach (var item in listaPareceres)
                {
                    GravaInsertsEmArquivo(Singleton<VsFiscalizacaoParecerFiscalBLL>.Instance.DeleteERetornaInsertString(item, trans), idFiscalizacao.ToString());
                }

                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var tk = Global.Log(ex);
            }
        }

        public void ApagarDadosEntrega(int idProcesso)
        {
            var listaEntrega = Singleton<VsControleEntregaAlvaraBLL>.Instance.RetornaControlePorProcesso(idProcesso);

            foreach (var item in listaEntrega)
            {
                ITransaction trans = Singleton<VsControleEntregaAlvaraBLL>.Instance.CurrentSession.BeginTransaction();
                try
                {
                    GravaInsertsEmArquivo(Singleton<VsControleEntregaAlvaraBLL>.Instance.DeleteERetornaInsertString(item, trans), idProcesso.ToString());
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    var tk = Global.Log(ex);
                }
            }
        }

        private void GravaInsertsEmArquivo(string sqlInsert, string idLinha)
        {
            try
            {
                StreamWriter writer = new StreamWriter(GerarNomeArquivo(idLinha), true);
                using (writer)
                {
                    // Escreve uma nova linha no final do arquivo
                    writer.WriteLine(sqlInsert);
                }
            }
            catch (Exception ex)
            {
                var x = ex.Message;
            }

        }

        private string GerarNomeArquivo(string idLinha)
        {
            string formato = DiretorioUploadArquivos("C:/INSERTS/") + "inserts-{0}-{1}.txt";

            return string.Format(formato, idLinha, DateTime.Now.ToString("yyyyMMddHHmm"));
        }

        public String DiretorioUploadArquivos(string destino)
        {
            if (!System.IO.Directory.Exists(destino))
                System.IO.Directory.CreateDirectory(destino);

            return destino;
        }

        //public void ApagaFiscalizacaoSetor_VoltarProcesso(int idFiscalizacao)
        //{
        //    ITransaction trans = Singleton<VsFiscalizacaoSetorBLL>.Instance.CurrentSession.BeginTransaction();
        //    try
        //    {
        //        //trazer todas as fiscalizações menos a atual para deletar
        //        var listaFiscalizacoes = Singleton<VsFiscalizacaoSetorBLL>.Instance.RetornaFiscSetoresDaFiscalizacao(idFiscalizacao)
        //                                 .Where(x => x.AnaliseAtual != true).OrderBy(y => y.Id);
        //        foreach (var item in listaFiscalizacoes)
        //        {
        //            //retira Id que aponta para propria tabela e impede de deletar;
        //            item.AnaliseAnterior = null;
        //            Singleton<VsFiscalizacaoSetorBLL>.Instance.Update(item);

        //            Singleton<VsFiscalizacaoSetorBLL>.Instance.Delete(item.Id);
        //        }
        //        trans.Commit();
        //    }
        //    catch (Exception ex)
        //    {
        //        trans.Rollback();
        //        var tk = Global.Log(ex);
        //    }
        //}
    }
}
