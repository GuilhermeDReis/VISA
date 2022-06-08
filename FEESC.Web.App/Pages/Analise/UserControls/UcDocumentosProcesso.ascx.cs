using DevExpress.Web;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using Visa.Pages;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace Visa.Pages.Analise.UserControls
{
    public partial class UcDocumentosProcesso : System.Web.UI.UserControl
    {
        public ProcessoCDL processo { get; set; }
        public VsAnaliseDocSetorCDL analiseSetor { get; set; }

        public void AtualizaComponentes()
        {
            gvDocumentos.DataBind();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            UcEnvioAnalise.processo = processo;
            UcEnvioAnalise.analiseSetor = analiseSetor;
            UcImprimirCapaProcesso.processo = processo;
            var callbackId = Page.Request.Params["__CALLBACKID"];
            var eventTarget = Page.Request.Params["__EVENTTARGET"];

            var EhCallbackNoGrid = !string.IsNullOrEmpty(callbackId) && callbackId.Contains("$gvDocumentos");
            if (ckbSetorAtual.Checked && EhCallbackNoGrid)
            {
                fsqlDocumentos.SelectCommand = Singleton<VsDocProcessoBLL>.Instance.RetornaSQLDocProcessoPorProcessoESetor(processo.Id, analiseSetor.Setor.Id);
                //fsqlDocumentos.CodigoSql = 71;
                //fsqlDocumentos.AdicionarParametro("IdProcesso", processo.Id);
                //fsqlDocumentos.AdicionarParametro("IdSetor", analiseSetor.Setor.Id);

            }
            else if (EhCallbackNoGrid)
            {
                fsqlDocumentos.SelectCommand = Singleton<VsDocProcessoBLL>.Instance.RetornaSQLDocProcessoPorProcesso(processo.Id);//1499489
                //fsqlDocumentos.CodigoSql = 47;
                //fsqlDocumentos.AdicionarParametro("IdProcesso", processo.Id); //Código Sql = 47 / Retorna lista de DocProcessoCDL por IdProcesso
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

        bool EhFiscalDaAnalise()
        {
            SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));
            var analiseFiscais = Singleton<VsAnaliseDocFiscalBLL>.Instance.RetornaListaPorAnaliseSetor(analiseSetor.Id);
            foreach (var item in analiseFiscais)
            {
                if (item.Fiscal == fiscal)
                    return true;
            }

            return false;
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
                if (String.IsNullOrEmpty(dataEnvio))
                    e.Value = "Não enviado";
                else
                    e.Value = string.Format("{0:dd/MM/yyyy}", dataEnvio);
            }
            if (e.Column.FieldName == "obsDoc")
            {
                string dataEnvio = e.GetListSourceFieldValue(e.ListSourceRowIndex, "PARECER_DOCS").ToString();
                if (String.IsNullOrEmpty(dataEnvio) || analiseSetor.DataConclusao != null)
                    e.Value = false;
                else
                    e.Value = true;
            }
        }

        protected void cbConcluir_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(processo.IdPessoa);
            var trans = Singleton<ProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                if (!Singleton<AlvaraSanitarioDocsPendentesBLL>.Instance.VerificaSePodeConcluirDocumentacao(processo.Id))
                {
                    cbConcluir.JSProperties["cpMensagemErro"] = "Existem documentos que foram enviados pelo requerente, e que ainda não foram análisados.";
                    trans.Rollback();
                    return;
                }

                if (memoObsConcAnalise.Text.Length > 4000)
                {
                    cbConcluir.JSProperties["cpMensagemErro"] = "O campo observação contém mais de 4000 caracteres.";
                    trans.Rollback();
                    return;
                }

                ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(processo.ChaveErpProtocolo);
                SisUsuarioCDL usuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();

                bool analiseStats = (int)cbxAnaliseStats.Value == 0;
                var observacaoParam = analiseStats ? "" : memoObsConcAnalise.Text;
                analiseSetor.DataConclusao = DateTime.Now;
                analiseSetor.Aprovada = analiseStats;
                if (!analiseStats)
                    analiseSetor.Observacao = memoObsConcAnalise.Text;
                Singleton<VsAnaliseDocSetorBLL>.Instance.Update(analiseSetor);
                Singleton<VsAnaliseDocSetorBLL>.Instance.FinalizaAnaliseSetor(analiseSetor);

                if (analiseStats)
                    if (processoERP != null)
                        Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoERP(processoERP.Exercicio.ToString(),
                                         processoERP.Numero,
                                         18,
                                         int.Parse(processoERP.DepartamentoOrigem),
                                         int.Parse(processoERP.DepartamentoDestino),
                                         0, 0, 0, null, "14", 0, DateTime.Today, "Aguardando vistoria", DateTime.Today, int.Parse(usuario.IdUsuarioSiatu));

                if ((int)cbxAnaliseStats.Value == 1)
                {
                    var parametro = new Dictionary<string, object>();
                    parametro.Add("IdProcesso", processo.Id);
                    parametro.Add("IdSetor", analiseSetor.Setor.Id);

                    IList<Hashtable> listHashtable = Singleton<VsSolicitacaoDocSetorBLL>.Instance.ExecutaSqlQueryAsHashtable(Singleton<VsSolicitacaoDocSetorBLL>.Instance.RetornaSqlPorCodigo(71, parametro));
                    List<VsDocProcessoCDL> docsRep = new List<VsDocProcessoCDL>();
                    var listaDocs = Singleton<VsDocProcessoBLL>.Instance.RetornaListaDocumentosProcesso(analiseSetor.AnaliseDocumentacao.Processo.Id);
                    foreach (var item in listaDocs)
                    {
                        var docUp = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaUltimoDocProcUploadPorIdDocProcesso(item.Id);
                        var situacao = docUp != null && docUp.Data_deferimento != null ? (docUp.Deferido ? 1 : 2) : (docUp != null ? 0 : 4);

                        if (situacao == 2)
                        {
                            if (String.IsNullOrEmpty(item.Descricao))
                            {
                                item.Descricao = memoObsConcAnalise.Text;
                                Singleton<VsDocProcessoBLL>.Instance.Update(item);
                            }

                            docsRep.Add(item);

                            if (docUp != null)
                            {
                                docUp.Descricao_deferido = item.Descricao;
                                Singleton<VsDocProcessoUploadBLL>.Instance.Update(docUp);
                            }
                        }
                    }
                    foreach (var doc in docsRep)
                    {
                        var docUpload = Singleton<VsDocProcessoUploadBLL>.Instance.GetUltimoUploadDocumentoProcesso(doc.Id);
                        docUpload.Deferido = false;
                        docUpload.Data_deferimento = DateTime.Now;
                        docUpload.Descricao_deferido = "Indeferido";
                        Singleton<VsDocProcessoUploadBLL>.Instance.Update(docUpload);
                    }

                    if (processoERP != null)
                        Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoERP(processoERP.Exercicio.ToString(),
                                         processoERP.Numero,
                                         18,
                                         int.Parse(processoERP.DepartamentoOrigem),
                                         int.Parse(processoERP.DepartamentoDestino),
                                         0, 0, 0, null, "14", 0, DateTime.Today, "Aguardando envio de documentação", DateTime.Today, int.Parse(usuario.IdUsuarioSiatu));

                    string[] destEmailComCont = new string[2];
                    string[] destEmailSemCont = new string[1];

                    destEmailComCont[0] = pessoa.Email;
                    destEmailSemCont[0] = pessoa.Email;

                    var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(pessoa.Id);
                    if (idContador > 0)
                    {
                        var contador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador);
                        destEmailComCont[1] = contador.Email;
                    }
                    if (String.IsNullOrEmpty(destEmailComCont[0]) && String.IsNullOrEmpty(destEmailComCont[1]))
                    {
                        cbConcluir.JSProperties["cpMensagemErro"] = "O requerente não tem nenhum e-mail válido. Ligar no numero " + pessoa.Telefone + " para entrar em contato com o requerente.";
                        return;
                    }
                    else if (String.IsNullOrEmpty(destEmailComCont[0]) && !String.IsNullOrEmpty(destEmailComCont[1]))
                        destEmailComCont[0] = destEmailComCont[1];
                    string[] destEmail = String.IsNullOrEmpty(destEmailComCont[1]) ? destEmailSemCont : destEmailComCont;
                    Singleton<RotinasEnvioEmailVISA>.Instance.EnviaEmailAnaliseIndeferida(processo, memoObsConcAnalise.Text, (List<VsDocProcessoCDL>)docsRep, destEmail);
                }
                Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, "Concluida a análise de documentação.", "A análise de documentação em questão foi dada como" + (analiseStats ? " aprovada." : " reprovada."));
                cbConcluir.JSProperties["cpMensagem"] = "Concluida com sucesso.";
                trans.Commit();
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex);
                trans.Rollback();
                cbConcluir.JSProperties["cpMensagemErro"] = "Ocorreu um erro ao tentar concluir a análise. Erro: " + token;
            }
        }

        protected void cbAddDoc_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var trans = Singleton<VsDocProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var docProcesso = new VsDocProcessoCDL();
                docProcesso.Aprovado = false;
                docProcesso.DataGeracao = DateTime.Now;
                docProcesso.IdDocumento = (int)cbxDocumento.Value;
                docProcesso.IdProcesso = processo.Id;
                docProcesso.Descricao = memoObsDocumento.Text;
                Singleton<VsDocProcessoBLL>.Instance.Insert(docProcesso);

                var solicDocSetor = new VsSolicitacaoDocSetorCDL();
                solicDocSetor.DocProcesso = docProcesso;
                solicDocSetor.Setor = analiseSetor.Setor;
                solicDocSetor.Situacao = 0;
                Singleton<VsSolicitacaoDocSetorBLL>.Instance.Insert(solicDocSetor);
                Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, "Foi adicionado a requisição de um documento para o requerente enviar.", "Documento: " + Singleton<DocumentoBLL>.Instance.SelectByKey(docProcesso.IdDocumento).Descricao);
                trans.Commit();
                cbAddDoc.JSProperties["cpMensagem"] = "Documento adicionado com sucesso.";
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex);
                trans.Rollback();
                cbAddDoc.JSProperties["cpcpMensagemErro"] = "Ocorreu um erro ao fazer a solicitação. Erro: " + token;
            }
        }

        protected void cbDownloadTodos_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            Session["Processo"] = processo;
            Session["ListaDocumentos"] = Singleton<VsDocProcessoBLL>.Instance.GetListaTodosDocProcesso(processo.Id);
        }

        protected void rblSituacao_Init(object sender, EventArgs e)
        {
            ASPxRadioButtonList link = (sender as ASPxRadioButtonList);
            GridViewDataItemTemplateContainer container = link.NamingContainer as GridViewDataItemTemplateContainer;
            var docUpload = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaUltimoDocProcUploadPorIdDocProcesso(Convert.ToInt32(gvDocumentos.GetRowValues(container.VisibleIndex, "ID_DOCP")));
            var situacao = docUpload != null && docUpload.Data_deferimento > DateTime.MinValue ? (docUpload.Deferido ? 1 : 2) : (docUpload != null ? 0 : 4);

            link.Value = situacao;
            bool docNaoEnviado = situacao == 4;
            int idSetor = analiseSetor.Setor.Id; //Convert.ToInt32(gvDocumentos.GetRowValues(container.VisibleIndex, "ID_ST"));
            if (docNaoEnviado || !idSetor.Equals(analiseSetor.Setor.Id) || (!EhCoordenador() && !EhFiscalDaAnalise()) || analiseSetor.DataConclusao != null)
            {
                link.ClientEnabled = false;
            }
            else
            {
                link.ClientEnabled = true;
            }
        }

        /// <summary>
        /// Fica então este método que retorna uma lista de todos os valores do grid da forma ID;STATUS
        /// </summary>
        /// <returns></returns>
        List<string> RetornaLinhasGrid()
        {
            List<string> lista = new List<string>();
            for (int i = 0; i <= gvDocumentos.VisibleRowCount - 1; i++)
            {
                string linha = "";
                var id = gvDocumentos.GetRowValues(i, "ID_DOCP");
                if (String.IsNullOrEmpty(id.ToString()))
                    continue;
                var rblStatus = gvDocumentos.FindRowCellTemplateControl(i, gvDocumentos.DataColumns["situacao"], "rblSituacao") as ASPxRadioButtonList;
                if (rblStatus == null)
                    continue;
                var status = rblStatus.Value;
                linha = id + ";" + status;
                lista.Add(linha);
            }
            return lista;
        }

        protected void cbAcaoGrid_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var trans = Singleton<VsSolicitacaoDocSetorBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                if (e.Parameter.Contains(';'))
                {
                    string[] parametros = e.Parameter.Split(';');
                    if (!String.IsNullOrEmpty(parametros[0]) && parametros[0].Equals("Download"))
                    {
                        VsDocProcessoCDL docProcesso = Singleton<VsDocProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(parametros[1]));
                        var doc = Singleton<VsDocProcessoUploadBLL>.Instance.GetUltimoUploadDocumentoProcesso(docProcesso.Id);
                        if (doc != null)
                        {
                            byte[] arquivo = null;

                            var procFile = Singleton<VsDocProcessoUploadBLL>.Instance.SelectByKey(doc.Id);
                            if (procFile.Arquivo != null)
                                arquivo = procFile.Arquivo.Arquivo;

                            if (arquivo == null || arquivo.Length <= 0)
                                cbAcaoGrid.JSProperties["cpMensagemErro"] = "O arquivo parece estar corrompido. É necessário indeferir a análise de documentos e solicitar o reenvio do arquivo.";
                            else
                                ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/Alvara/DocumentosPendentes/BaixarArquivo.aspx?id=" + doc.Id);

                            trans.Rollback();
                        }
                        else
                        {
                            trans.Rollback();
                            cbAcaoGrid.JSProperties["cpMensagemErro"] = "O arquivo não foi enviado ainda.";
                        }
                    }
                    if (!String.IsNullOrEmpty(parametros[0]) && parametros[0].Equals("AdicionarObs"))
                    {
                        VsDocProcessoUploadCDL docUp = Singleton<VsDocProcessoUploadBLL>.Instance.SelectByKey(Convert.ToInt32(parametros[1]));
                        docUp.Descricao_deferido = parametros[2];
                        Singleton<VsDocProcessoUploadBLL>.Instance.Update(docUp);
                        trans.Commit();
                        cbAcaoGrid.JSProperties["cpMensagem"] = "Observação salva com sucesso.";
                    }
                }
                else if (e.Parameter.Equals("Salvar"))
                {
                    var lista = RetornaLinhasGrid();
                    List<VsDocProcessoCDL> docIndeferidos = new List<VsDocProcessoCDL>();
                    foreach (var item in lista)
                    {
                        string[] parametros = item.Split(';');
                        var doc = Singleton<VsDocProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(parametros[0]));
                        switch (Convert.ToInt32(parametros[1]))
                        {
                            case 4:
                            case 0:
                                break;
                            //deferido
                            case 1:
                                doc.Aprovado = true;
                                Singleton<VsDocProcessoBLL>.Instance.Update(doc);
                                var docUp = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaUltimoDocProcUploadPorIdDocProcesso(doc.Id);
                                if (docUp != null)
                                {
                                    docUp.Deferido = true;
                                    docUp.Data_deferimento = DateTime.Now;
                                    Singleton<VsDocProcessoUploadBLL>.Instance.Update(docUp);
                                }
                                break;
                            //indeferido
                            case 2:
                                doc.Aprovado = false;
                                Singleton<VsDocProcessoBLL>.Instance.Update(doc);
                                var docUpIndef = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaUltimoDocProcUploadPorIdDocProcesso(doc.Id);
                                if (docUpIndef != null)
                                {
                                    docUpIndef.Deferido = false;
                                    docUpIndef.Data_deferimento = DateTime.Now;
                                    Singleton<VsDocProcessoUploadBLL>.Instance.Update(docUpIndef);
                                }
                                break;
                        };
                    }
                    trans.Commit();
                    cbAcaoGrid.JSProperties["cpMensagem"] = "Salvo com sucesso.";
                }
                else if (e.Parameter.Equals("Cancelar"))
                {
                    e.Result = "Cancelar";
                    trans.Rollback();
                    return;
                }
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var token = Global.Log(ex);
                cbAcaoGrid.JSProperties["cpMensagemErro"] = "Ocorreu um erro ao salvar as alterações. Erro: " + token;
            }
        }

        protected void hlConcAnalise_Load(object sender, EventArgs e)
        {
            hlConcAnalise.ClientVisible = (EhCoordenador() || EhFiscalDaAnalise()) && analiseSetor.DataConclusao == null;
        }

        protected void hlSolicitarDoc_Load(object sender, EventArgs e)
        {
            hlSolicitarDoc.ClientVisible = (EhCoordenador() || EhFiscalDaAnalise()) && analiseSetor.DataConclusao == null;
        }

        protected void cbpConcAnalise_Callback(object sender, CallbackEventArgsBase e)
        {
            var documentos = Singleton<VsDocProcessoBLL>.Instance.RetornaListaDocumentosProcesso(processo.Id);
            foreach (var item in documentos)
            {
                var docUpload = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaUltimoDocProcUploadPorIdDocProcesso(item.Id);
                var situacao = docUpload != null && docUpload.Data_deferimento != null ? (docUpload.Deferido ? 1 : 2) : (docUpload != null ? 0 : 4);
                if (situacao == 2)
                {
                    memoObsConcAnalise.ClientVisible = true;
                    //REGRA ALTERADA PARA ATENDER CHAMADO - 1103/1003/1070
                    //cbxAnaliseStats.Value = 1;
                    //cbxAnaliseStats.ClientEnabled = false;
                    break;
                }
            }
        }

        protected void cbpObsDocSetor_Callback(object sender, CallbackEventArgsBase e)
        {
            if (!String.IsNullOrEmpty(e.Parameter))
            {
                VsDocProcessoCDL doc = Singleton<VsDocProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(e.Parameter));
                var docUp = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaUltimoDocProcUploadPorIdDocProcesso(doc.Id);
                memoObservacaoDoc.Text = docUp.Descricao_deferido;
                btnSalvarObsDoc.ClientSideEvents.Click = "function (s, e) { cbAcaoGrid.PerformCallback('AdicionarObs;" + docUp.Id + ";' + memoObservacaoDoc.GetValue());popupObsDoc.Hide(); }";
            }
        }

        protected void ckbSetorAtual_Load(object sender, EventArgs e)
        {
            ckbSetorAtual.Text = "Somente documentos do setor de " + analiseSetor.Setor.Descricao;
            IList<SwFiscSetorCDL> listaSetores = Singleton<SwFiscSetorBLL>.Instance.RetornaSetorPorAnaliseDoc(analiseSetor.AnaliseDocumentacao.Id);
            ckbSetorAtual.ClientVisible = false;
        }

        protected void btnDownloadArq_Init(object sender, EventArgs e)
        {
            var button = sender as ASPxButton;
            var container = button.NamingContainer as GridViewDataItemTemplateContainer;
            VsDocProcessoCDL docProcesso = Singleton<VsDocProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(container.Grid.GetRowValues(container.VisibleIndex, "ID_DOCP")));
            var doc = Singleton<VsDocProcessoUploadBLL>.Instance.GetUltimoUploadDocumentoProcesso(docProcesso.Id);
            if (doc != null)
            {
                byte[] arquivo = null;

                var procFile = Singleton<VsDocProcessoUploadBLL>.Instance.SelectByKey(doc.Id);
                if (procFile.Arquivo != null)
                    arquivo = procFile.Arquivo.Arquivo;

                if (arquivo == null || arquivo.Length <= 0)
                    cbAcaoGrid.JSProperties["cpMensagemErro"] = "O arquivo parece estar corrompido. É necessário indeferir a análise de documentos e solicitar o reenvio do arquivo.";
                else
                    button.ClientSideEvents.Click = "function(s, e){ window.open('../../Pages/Generico/VisualizarArquivo.aspx?idArq=" + Singleton<ClassUCrypt>.Instance.Encrypt(Convert.ToString(doc.Arquivo.Id)) + "');}";
            }
        }

        protected void btnAddObs_Init(object sender, EventArgs e)
        {
            var button = sender as ASPxButton;
            var container = button.NamingContainer as GridViewDataItemTemplateContainer;
            button.ClientSideEvents.Click = "function(s, e){cbpObsDocSetor.PerformCallback(gvDocumentos.GetRowKey(" + container.VisibleIndex + ")); popupObsDoc.Show();}";
        }

    }
}