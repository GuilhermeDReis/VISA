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
using NHibernate;
using System.Data;
using System.IO;
using FEESC.Componentes.Log.Token;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Fluxo;

namespace Visa.Pages.Alvara.DocumentosPendentes
{
    public partial class AlvaraDocumentosPendentes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            cbxSetores.DataBind();

            var user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            var userFisc = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));
            if (userFisc == null)
                return;

            DateTime ini = dtInicio.Value == null ? new DateTime() : (DateTime)dtInicio.Value;
            DateTime fim = dtFim.Value == null ? new DateTime() : (DateTime)dtFim.Value;
            tkAtos.DataBind();
            List<AtoCDL> atos = new List<AtoCDL>();
            string[] a = tkAtos.Value.ToString().Split(';');
            foreach (var ato in a)
            {
                if (!String.IsNullOrEmpty(ato))
                    atos.Add(Singleton<AtoBLL>.Instance.SelectByKey(int.Parse(ato.ToString())));
            }
            FSqlDataSource1.SelectCommand = Singleton<VsAnaliseDocumentacaoBLL>.Instance.SqlRetornaAnalisesDocumentacao(
                cbxSomenteDocPend.Checked,
                cbxBairros.Value != null ? (int)cbxBairros.Value : 0,
                cbxSetores.Value != null ? (int)cbxSetores.Value : 0,
                userFisc.Id,
                cbxSomenteAguardAnalise.Checked,
                cbFinalizados.Checked,
                ini,
                fim,
                atos,
                3);

            gvAlvaras.DataBind();

            if (gvAlvaras.DetailRows.VisibleCount > 0)
                PreencheGridContatos();
        }

        #region Alvarás

        private void AprovarDocumentacaoAlvara()
        {
            if (!hfAlvara.Contains("visibleIndex"))
                return;

            int visibleIndex = int.Parse(hfAlvara["visibleIndex"].ToString());

            var idAlv = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_ALVARA_SANITARIO").ToString());

            var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);

            if (!Singleton<AlvaraSanitarioDocsPendentesBLL>.Instance.VerificaSePodeConcluirDocumentacao(alvara.Id))
            {
                var popup = gvAlvaras.FindTitleTemplateControl("ASPxPopupControl1") as ASPxPopupControl;
                if (popup != null)
                {
                    var labelAviso = popup.FindControl("ASPxLabelAviso") as ASPxLabel;
                    labelAviso.Text = "Não foi possível aprovar a documentação. Favor verificar os documentos aguardando análise.";
                    popup.ShowOnPageLoad = true;
                }
                return;
            }

            alvara.DocumentacaoPendente = false;

            Singleton<AlvaraSanitarioBLL>.Instance.Update(alvara);

            gvAlvaras.DataBind();
        }

        protected void odsAlvaraDocPend_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["somenteDocPendente"] = cbxSomenteDocPend.Checked;
            e.InputParameters["idBairro"] = cbxBairros.Value != null ? (int)cbxBairros.Value : 0;
            e.InputParameters["idSetor"] = cbxSetores.Value != null ? (int)cbxSetores.Value : 0;
            e.InputParameters["somenteDocAguardAnalise"] = cbxSomenteAguardAnalise.Checked;
        }

        protected void gvAlvaras_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            if (string.IsNullOrEmpty(e.Parameters))
            {
                gvAlvaras.DataBind();
            }
            else if (e.Parameters == "aprovarDoc")
            {
                ConcluirAnalise();
                gvAlvaras.DataBind();
            }
        }


        #endregion

        #region Documentos
        protected void gvDocProcAnalise_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            AtualizarColunaDescricaoDocumento(sender, e);
        }

        protected void gvDocProcessoAguardEnvio_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            AtualizarColunaDescricaoDocumento(sender, e);
        }

        protected void gvDocProcessoAprovado_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            AtualizarColunaDescricaoDocumento(sender, e);
        }

        #endregion

        #region Documento Upload - Arquivo

        private void BaixarArquivo(VsDocProcessoUploadSemArquivoCDL proc)
        {
            if (proc != null)
            {
                byte[] arquivo = null;

                var procFile = Singleton<VsDocProcessoUploadBLL>.Instance.SelectByKey(proc.Id);
                if (procFile.Arquivo != null)
                    arquivo = procFile.Arquivo.Arquivo;

                if (arquivo == null)
                    Master.MostrarAvisoCallback("O arquivo parece estar corrompido. É necessário indeferir a análise de documentos e solicitar o reenvio do arquivo.", gvAlvaras);
                else
                    ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/Alvara/DocumentosPendentes/BaixarArquivo.aspx?id=" + proc.Id);
            }
        }

        private void AprovarArquivo(VsDocProcessoUploadCDL procAtualizado)
        {
            procAtualizado.Deferido = true;
            procAtualizado.Data_deferimento = DateTime.Now;

            Singleton<VsDocProcessoUploadBLL>.Instance.Update(procAtualizado);

            var docAtualizar = Singleton<VsDocProcessoBLL>.Instance.SelectByKey(procAtualizado.Id_doc_processo);
            docAtualizar.Aprovado = true;

            Singleton<VsDocProcessoBLL>.Instance.Update(docAtualizar);
        }

        protected void btGravarMotIndef_Click(object sender, EventArgs e)
        {
            if (!hfMotIndef.Contains("index"))
                return;

            int visibleIndex = int.Parse(hfAlvara["visibleIndex"].ToString());
            var idAlv = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_ALVARA_SANITARIO").ToString());

            var processo = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv).Processo;
            if (processo == null)
                return;

            var idProcUpload = (int)gvUltArquivo.GetRowValues(int.Parse(hfMotIndef["index"].ToString()), "Id");
            var procAtualizado = Singleton<VsDocProcessoUploadBLL>.Instance.SelectByKey(idProcUpload);

            procAtualizado.Data_deferimento = DateTime.Now;
            procAtualizado.Descricao_deferido = memoIndeferimento.Text;

            Singleton<VsDocProcessoUploadBLL>.Instance.Update(procAtualizado);

            memoIndeferimento.Text = "";

            popupIndef.ShowOnPageLoad = false;
            popupArquivo.ShowOnPageLoad = false;

            gvAlvaras.DataBind();
        }

        #endregion

        private void AtualizarColunaDescricaoDocumento(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.Name != "DescricaoDocumento")
                return;

            var row = ((ASPxGridView)sender).GetRow(e.ListSourceRowIndex) as VsDocProcessoCDL;
            if (row != null)
            {
                var documento = Singleton<DocumentoBLL>.Instance.SelectByKey(row.IdDocumento);
                e.Value = documento.Descricao;
            }
        }

        protected void gvUltArquivo_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            if (string.IsNullOrEmpty(e.Parameters))
                return;

            var idDocProcesso = int.Parse(e.Parameters);

            gvUltArquivo.DataSource = Singleton<VsDocProcessoUploadSemArquivoBLL>.Instance.RetornaListaArquivoAnalise(idDocProcesso);
            gvUltArquivo.DataBind();
        }

        protected void gvArquivosHist_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            if (string.IsNullOrEmpty(e.Parameters))
                return;

            var split = e.Parameters.Split(';');
            var idDocProcesso = int.Parse(split[1]);

            if (split[0] == "analise" || split[0] == "aguardEnvio")
            {
                gvArquivosHist.DataSource = Singleton<VsDocProcessoUploadSemArquivoBLL>.Instance.RetornaListaArquivoAnaliseHist(idDocProcesso);
            }
            else
            {
                gvArquivosHist.DataSource = Singleton<VsDocProcessoUploadSemArquivoBLL>.Instance.RetornaListaArquivoAprovadoHist(idDocProcesso);
            }
            gvArquivosHist.DataBind();
        }

        protected void gvUltArquivo_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            AtualizarColunaPessoaArquivo(sender, e);
        }

        protected void gvArquivosHist_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            AtualizarColunaPessoaArquivo(sender, e);
        }

        private void AtualizarColunaPessoaArquivo(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "Pessoa")
            {
                var doc = ((ASPxGridView)sender).GetRow(e.ListSourceRowIndex) as VsDocProcessoUploadSemArquivoCDL;
                if (doc == null)
                    return;

                if (doc.Id_pessoa_upload > 0)
                {
                    var pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(doc.Id_pessoa_upload);
                    if (pessoa != null)
                        e.Value = pessoa.Nome;
                    else
                        e.Value = doc.Id_pessoa_upload;
                }
                else if (doc.Id_usuario_upload > 0)
                {
                    var usuario = Singleton<UsuarioBLL>.Instance.SelectByKey(doc.Id_usuario_upload);
                    if (usuario != null)
                        e.Value = usuario.Nome;
                    else
                        e.Value = doc.Id_usuario_upload;
                }
            }
        }

        protected void gvUltArquivo_CustomButtonCallback(object sender, ASPxGridViewCustomButtonCallbackEventArgs e)
        {
            if (e.ButtonID == "baixarArquivoUlt")
            {
                var proc = (int)((ASPxGridView)sender).GetRowValues(e.VisibleIndex, "Id");
                if (proc != null)
                {
                    byte[] arquivo = null;

                    var procFile = Singleton<VsDocProcessoUploadBLL>.Instance.SelectByKey(proc);
                    if (procFile.Arquivo != null)
                        arquivo = procFile.Arquivo.Arquivo;

                    if (arquivo == null)
                        Master.MostrarAvisoCallback("O arquivo parece estar corrompido. É necessário indeferir a análise de documentos e solicitar o reenvio do arquivo.", gvUltArquivo);
                    else
                        ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/Alvara/DocumentosPendentes/BaixarArquivo.aspx?id=" + proc);
                }
            }
            else if (e.ButtonID == "aprovarArquivo")
            {
                var proc = (int)((ASPxGridView)sender).GetRowValues(e.VisibleIndex, "Id");
                AprovarArquivo(Singleton<VsDocProcessoUploadBLL>.Instance.SelectByKey(proc));
            }
        }

        protected void gvDocProcAnalise_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            ASPxGridView grid = sender as ASPxGridView;
            grid.DataBind();
        }

        protected void gvDocProcessoAguardEnvio_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            ASPxGridView grid = sender as ASPxGridView;
            grid.DataBind();
        }

        protected void gvDocProcessoAprovado_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            ASPxGridView grid = sender as ASPxGridView;
            grid.DataBind();
        }

        protected void gvArquivosHist_CustomButtonCallback(object sender, ASPxGridViewCustomButtonCallbackEventArgs e)
        {
            var proc = (int)((ASPxGridView)sender).GetRowValues(e.VisibleIndex, "Id");
            if (proc != null)
            {
                byte[] arquivo = null;

                var procFile = Singleton<VsDocProcessoUploadBLL>.Instance.SelectByKey(proc);
                if (procFile.Arquivo != null)
                    arquivo = procFile.Arquivo.Arquivo;

                if (arquivo == null)
                    Master.MostrarAvisoCallback("O arquivo parece estar corrompido. É necessário indeferir a análise de documentos e solicitar o reenvio do arquivo.", gvArquivosHist);
                else
                    ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/Alvara/DocumentosPendentes/BaixarArquivo.aspx?id=" + proc);
            }
        }

        protected void odsSetoresUsuario_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            var user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            e.InputParameters["idFiscal"] = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu.ToString())).Id;
        }

        protected void gvAtosAlvara_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvAtosAlvara.DataBind();
        }

        protected void odsAtosAlvara_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (!hfAlvara.Contains("visibleIndex"))
                return;

            int visibleIndex = int.Parse(hfAlvara["visibleIndex"].ToString());

            var idAlv = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_ALVARA_SANITARIO").ToString());

            e.InputParameters["idAlvara"] = idAlv;
        }

        protected void gvDadosContato_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            PreencheGridContatos();
        }

        public void PreencheGridContatos()
        {
            var lista = new List<PessoaContato>();

            if (!hfAlvara.Contains("visibleIndex"))
                return;

            int visibleIndex = int.Parse(hfAlvara["visibleIndex"].ToString());

            if (gvAlvaras.GetRowValues(visibleIndex, "ID_ALVARA_SANITARIO") == null)
                return;

            var idAlv = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_ALVARA_SANITARIO").ToString());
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

        protected void gvAlvaras_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.Name == "QtdDocsAnalise")
            {
                var processo = gvAlvaras.GetRowValues(e.ListSourceRowIndex, "ID_PROCESSO");
                if (processo == null)
                    return;

                var qtd = Singleton<VsDocProcessoBLL>.Instance.RetornaQtdDocumentosProcessoAnalise(int.Parse(processo.ToString()));
                e.Value = qtd;
            }
            else if (e.Column.Name == "CpfCnpj")
            {
                var cpfCnpj = gvAlvaras.GetRowValues(e.ListSourceRowIndex, "CPF_CNPJ");

                if (cpfCnpj == null || string.IsNullOrEmpty(cpfCnpj.ToString()))
                {
                    e.Value = "";
                    return;
                }

                if (cpfCnpj.ToString().Length == 11)
                    e.Value = string.Format(@"{0:000\.000\.000\-00}", long.Parse(cpfCnpj.ToString()));
                else
                    e.Value = string.Format(@"{0:00\.000\.000\/0000\-00}", long.Parse(cpfCnpj.ToString()));
            }
        }

        protected void cbpGravarHistPopup_Callback(object sender, CallbackEventArgsBase e)
        {
            var user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();

            lbUser.Text = "Usuário(a): " + user.Nome;
            lbData.Text = "Data do histórico: " + DateTime.Now.ToString();
        }

        protected void gvListHistProc_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvListHistProc.DataBind();
        }

        protected void gvListHistProc_DetailRowExpandedChanged(object sender, ASPxGridViewDetailRowEventArgs e)
        {
            var lbDescHist = gvListHistProc.FindDetailRowTemplateControl(int.Parse(hfHistProc.Get("visibleIndex").ToString()), "lbDescHist") as ASPxMemo;
            if (lbDescHist != null)
            {
                var parametro = (int)gvListHistProc.GetRowValues(int.Parse(hfHistProc.Get("visibleIndex").ToString()), "Id");

                lbDescHist.Text = Singleton<VsProcessoHistoricoBLL>.Instance.SelectByKey(parametro).Descricao;
            }
        }

        protected void odsHistProc_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfAlvara.Contains("visibleIndex") && hfAlvara.Get("visibleIndex") != null)
            {
                var idAlv = int.Parse(gvAlvaras.GetRowValues(int.Parse(hfAlvara.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
                e.InputParameters["idProc"] = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv).Processo.Id;
            }
            else
                e.Cancel = true;
        }

        protected void gvAlvaras_Init(object sender, EventArgs e)
        {
            gvAlvaras.DataBind();
        }

        private void ConcluirAnalise()
        {
            if (!hfAlvara.Contains("visibleIndex"))
                return;

            int visibleIndex = int.Parse(hfAlvara["visibleIndex"].ToString());
            var idAlv = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_ALVARA_SANITARIO").ToString());
            var idProcesso = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_PROCESSO").ToString());
            var idSetor = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_SETOR").ToString());

            var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);

            var trans = Singleton<AlvaraSanitarioDocsPendentesBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                if (!Singleton<AlvaraSanitarioDocsPendentesBLL>.Instance.VerificaSePodeConcluirDocumentacao(idProcesso))
                {
                    Master.MostrarAvisoCallback("Existem documentos que foram enviados pelo requerente, e que ainda não foram aprovados. Para visualizar e aprovar/reprovar estes documentos, vá até a guia “Aguardando análise”.", gvAlvaras);
                    return;
                }
                //Singleton<VsAnaliseDocSetorBLL>.Instance.ConcluirAnaliseSetor(idAlv, idSetor, idProcesso);


                var listDocRep = Singleton<VsDocProcessoBLL>.Instance.RetornaListaDocumentosProcessoReprovados(idProcesso);
                if (listDocRep.Any())
                {
                    string[] destEmail = new string[2];
                    destEmail[0] = alvara.Pessoa.Email;

                    var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(alvara.Pessoa.Id);

                    if (idContador > 0)
                    {
                        var contador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador);
                        destEmail[1] = contador.Email;
                    }

                    if (String.IsNullOrEmpty(destEmail[0]) && String.IsNullOrEmpty(destEmail[1]))
                        Master.MostrarAvisoCallback("Os contatos deste alvará não possuem email, favor entrar em contato.", gvAlvaras);
                    else
                    {
                        string htmlEmail = @"<html>
                                                <head>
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
                                                    Os arquivos listados abaixo não foram aprovados, favor reenviar o(s) mesmo(s) ou entrar em contato com a vigilância sanitária para mais informações ou dúvidas.
                                                </span>";

                        var ulDadosReq = "<ul style='list-style-type:none;' id='dadosReq'><li><span>Requerente:</span> " + alvara.Pessoa.Nome + "</li><li><span>CPF/CNPJ:</span> " + alvara.Pessoa.CpfCnpjFormatado + "</li><li><span>Número Protocolo:</span> " + alvara.Processo + "</li></ul>";
                        var ulDocs = "<ul id='listaDoc'>";
                        foreach (var item in listDocRep)
                        {
                            var documento = Singleton<DocumentoBLL>.Instance.SelectByKey(item.IdDocumento);
                            var desc = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaDocProcUploadPorIdDocProcesso(item.Id);
                            ulDocs += "<li><span class='nomeDocumento'>" + documento.Descricao + "</span><br><span class='motivoTitulo'>Motivo:</span> <span class='motivo'> " + desc.Descricao_deferido + "</span></li>";
                        }

                        ulDocs += "</ul>";
                        htmlEmail += ulDadosReq + ulDocs + "</body></html>";


                        var retorno = FEESC.Framework.BLL.EmailService.Enviar(new FEESC.Framework.BLL.WSEmail.ParametroEnvioEmail
                        {
                            Assunto = "Documentos Indeferidos",
                            Mensagem = htmlEmail,
                            Remetente = "egoverno@blumenau.sc.gov.br",
                            Destinatarios = destEmail,
                            Anexos = null
                        });

                        Console.WriteLine(retorno.Token.Token);

                        var retornoConsulta = FEESC.Framework.BLL.EmailService.ConsultarEnvioEmail(retorno.Token.Token);

                        Console.Write(retornoConsulta.Situacao);
                    }
                }

                trans.Commit();

                gvAlvaras.DataBind();
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao concluir análise. Erro: " + tk.Token + ".", gvAlvaras);
            }
        }

        protected void gvTecnicos_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvTecnicos.DataBind();
        }

        protected void odsTecnicos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfAlvara.Contains("visibleIndex")
                && hfAlvara.Get("visibleIndex") != null
                && gvAlvaras.GetRowValues(int.Parse(hfAlvara.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO") != null
                && gvAlvaras.GetRowValues(int.Parse(hfAlvara.Get("visibleIndex").ToString()), "ID_INCLUSAO") != null
                && gvAlvaras.GetRowValues(int.Parse(hfAlvara.Get("visibleIndex").ToString()), "ID_BAIXA") != null)
            {
                var alvSan = gvAlvaras.GetRowValues(int.Parse(hfAlvara.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString();
                var alvSanInc = gvAlvaras.GetRowValues(int.Parse(hfAlvara.Get("visibleIndex").ToString()), "ID_INCLUSAO").ToString();
                var alvSanBaixa = gvAlvaras.GetRowValues(int.Parse(hfAlvara.Get("visibleIndex").ToString()), "ID_BAIXA").ToString();
                int id;
                if (String.IsNullOrEmpty(alvSanInc) && String.IsNullOrEmpty(alvSanBaixa))
                {
                    id = int.Parse(alvSan);
                    e.InputParameters["tp_analise"] = 0;
                }
                else if (!String.IsNullOrEmpty(alvSanInc) && String.IsNullOrEmpty(alvSanBaixa))
                {
                    id = int.Parse(alvSanInc);
                    e.InputParameters["tp_analise"] = 1;
                }
                else if (String.IsNullOrEmpty(alvSanInc) && !String.IsNullOrEmpty(alvSanBaixa))
                {
                    id = int.Parse(alvSanBaixa);
                    e.InputParameters["tp_analise"] = 2;
                }
                else
                    return;

                e.InputParameters["id_analise"] = id;

            }
        }

        protected void cbGravarMot_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (!hfMotIndef.Contains("index"))
                return;

            int visibleIndex = int.Parse(hfAlvara["visibleIndex"].ToString());
            var idAlv = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_ALVARA_SANITARIO").ToString());

            var processo = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv).Processo;
            if (processo == null)
                return;

            var idProcUpload = (int)gvUltArquivo.GetRowValues(int.Parse(hfMotIndef["index"].ToString()), "Id");
            var procAtualizado = Singleton<VsDocProcessoUploadBLL>.Instance.SelectByKey(idProcUpload);

            procAtualizado.Data_deferimento = DateTime.Now;
            procAtualizado.Descricao_deferido = memoIndeferimento.Text;

            Singleton<VsDocProcessoUploadBLL>.Instance.Update(procAtualizado);

            memoIndeferimento.Text = "";

            popupIndef.ShowOnPageLoad = false;
            popupArquivo.ShowOnPageLoad = false;

            gvAlvaras.DataBind();
        }

        //TODO:###Colocar este método num serviceProject ou webApi
        //TODO:###separar regra de negocio da tela
        protected void cbConcAnalise_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (!hfAlvara.Contains("visibleIndex"))
                return;

            int visibleIndex = int.Parse(hfAlvara["visibleIndex"].ToString());
            var idAlv = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_ALVARA_SANITARIO").ToString());
            var idSetor = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_SETOR").ToString());
            var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);
            var idProc = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_PROCESSO").ToString());

            var trans = Singleton<AlvaraSanitarioDocsPendentesBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                if (!Singleton<AlvaraSanitarioDocsPendentesBLL>.Instance.VerificaSePodeConcluirDocumentacao(idProc))
                {
                    Master.MostrarAvisoCallback("Existem documentos que foram enviados pelo requerente, e que ainda não foram aprovados. Para visualizar e aprovar/reprovar estes documentos, vá até a guia “Aguardando análise”.", cbConcAnalise);
                    return;
                }

                //var listDocRep = Singleton<VsDocProcessoBLL>.Instance.RetornaListaDocumentosProcessoReprovados(idProc);
                //if (listDocRep.Any() && (int)cbxAnaliseStats.Value == 0)
                //{
                //    Master.MostrarAvisoCallback("Existem documentos reprovados, não é possível deferir esta análise.", cbConcAnalise);
                //    e.Result = "close";
                //    return;
                //}
                var listDocRep = new List<VsDocProcessoCDL>();
                var listDocs = Singleton<VsDocProcessoBLL>.Instance.RetornaListaDocumentosProcesso(idProc);
                foreach (var doc in listDocs)
                {
                    var docRep = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaDocProcUploadPorIdDocProcesso(doc.Id);
                    if (docRep == null)
                        continue;

                    if (docRep.Deferido == false)
                        listDocRep.Add(doc);
                }
                if (listDocRep.Any() && (int)cbxAnaliseStats.Value == 0)
                {
                    Master.MostrarAvisoCallback("Existem documentos reprovados, não é possível deferir esta análise.", cbConcAnalise);
                    e.Result = "close";
                    return;
                }

                if (memoObsConcAnalise.Text.Length > 4000)
                {
                    Master.MostrarAvisoCallback("O campo observação contém mais de 4000 caracteres.", cbConcAnalise);
                    return;
                }
                ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectByKey(idProc);
                ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(proc.ChaveErpProtocolo);
                SisUsuarioCDL usuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();

                bool analiseStats = (int)cbxAnaliseStats.Value == 0 ? true : false; //0=deferido; 1=indeferido
                var observacaoParam = analiseStats ? "" : memoObsConcAnalise.Text;
                Singleton<VsAnaliseDocSetorBLL>.Instance.ConcluirAnaliseSetor(alvara.ImovelUnidade, alvara.Pessoa, idSetor, idProc, analiseStats, observacaoParam);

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
                    if (processoERP != null)
                        Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoERP(processoERP.Exercicio.ToString(),
                                         processoERP.Numero,
                                         18,
                                         int.Parse(processoERP.DepartamentoOrigem),
                                         int.Parse(processoERP.DepartamentoDestino),
                                         0, 0, 0, null, "14", 0, DateTime.Today, "Aguardando envio de documentação", DateTime.Today, int.Parse(usuario.IdUsuarioSiatu));


                    string[] destEmailComCont = new string[2];
                    string[] destEmailSemCont = new string[1];

                    destEmailComCont[0] = alvara.Pessoa.Email;
                    destEmailSemCont[0] = alvara.Pessoa.Email;

                    var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(alvara.Pessoa.Id);

                    if (idContador > 0)
                    {
                        var contador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador);
                        destEmailComCont[1] = contador.Email;
                    }


                    string htmlEmail = @"<html>
                                                <head>
                                                    <title>email</title>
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

                                                       #dadosReqTd {
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                            font-weight: bold;
                                                            background-color: lightgray;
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
                                            <body>";

                    var text = @"<span>
                                                    Existem pendências na documentação enviada referente ao protocolo " + alvara.Processo + @". Confira abaixo o parecer da Vigilância Sanitária:
                                                </span><br />
                                                <span>
                                                    " + memoObsConcAnalise.Text + @"
                                                </span><br />";

                    var spanDocsPend = "<br /><span>Os arquivos listados abaixo não foram aprovados, favor reenviar o(s) mesmo(s) ou entrar em contato com a vigilância sanitária para mais informações ou dúvidas.</span>";
                    var ulDadosReq = @"<table id='dadosReq' style='min-width: 250;'>
                                            <tbody><tr>
                                              <td id='dadosReqTd'>Requerente:</td>
                                              <td style='background-color: snow;'>" + alvara.Pessoa.Nome + @"</td> 
                                            </tr>
                                            <tr>
                                              <td id='dadosReqTd'>CPF/CNPJ:</td>
                                              <td style='background-color: snow;'>" + alvara.Pessoa.CpfCnpjFormatado + @"</td> 
                                            </tr>
                                            <tr>
                                              <td id='dadosReqTd'>Protocolo:</td>
                                              <td style='background-color: snow;'>" + alvara.Processo + @"</td> 
                                            </tr>
                                            </tbody></table>
                                            <br/>";
                    var ulDocs = "<ul style='list-style-type:none;padding: 0;' id='listaDoc'>";
                    foreach (var item in listDocRep)
                    {
                        var documento = Singleton<DocumentoBLL>.Instance.SelectByKey(item.IdDocumento);
                        var desc = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaDocProcUploadPorIdDocProcesso(item.Id);
                        ulDocs += "<li><span class='nomeDocumento'>" + documento.Descricao + "</span><br><span class='motivoTitulo'>Motivo:</span> <span class='motivo'> " + desc.Descricao_deferido + "</span></li>";
                    }

                    ulDocs += "</ul>";

                    if (String.IsNullOrEmpty(destEmailComCont[0]) && String.IsNullOrEmpty(destEmailComCont[1]))
                    {
                        e.Result = idAlv + ";" + idProc;
                        trans.Commit();
                        return;
                    }
                    else
                    {
                        if (listDocRep.Any() && (int)cbxAnaliseStats.Value == 1)
                            htmlEmail += ulDadosReq + text + spanDocsPend + ulDocs + "</body></html>";
                        else
                            htmlEmail += ulDadosReq + text +"</body></html>";

                        var retorno = FEESC.Framework.BLL.EmailService.Enviar(new FEESC.Framework.BLL.WSEmail.ParametroEnvioEmail
                        {
                            Assunto = "Análise Indeferida",
                            Mensagem = htmlEmail,
                            Remetente = "egoverno@blumenau.sc.gov.br",
                            Destinatarios = destEmailComCont[1] == null ? destEmailSemCont : destEmailComCont,
                            Anexos = null
                        });

                        Console.WriteLine(retorno.Token.Token);

                        var retornoConsulta = FEESC.Framework.BLL.EmailService.ConsultarEnvioEmail(retorno.Token.Token);

                        Console.Write(retornoConsulta.Situacao);
                    }
                }

                trans.Commit();
                e.Result = "close";
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao concluir análise. Erro: " + tk.Token + ".", cbConcAnalise);
            }
        }

        protected void popupAvisoConc_WindowCallback(object source, PopupWindowCallbackArgs e)
        {
            if (!String.IsNullOrEmpty(e.Parameter.ToString()))
            {
                var param = e.Parameter.Split(';');

                var idAlv = param[0];
                var idProc = param[1];

                var alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(idAlv));

                lbTextMensagem.Text = "O protocolo " + alv.Processo.Numero + "/" + alv.Exercicio +
                       " não possui email para contato, favor entrar em contato para solicitar envio de documentos.";

                lbDadosContatClient.Text = "Nome: " + alv.Pessoa.Nome + ", telefone para contato do cliente: " + alv.Pessoa.Telefone;

                var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(alv.Pessoa.Id);

                if (idContador > 0)
                {
                    var contador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador);
                    lbDadosContatCont.Text = "Nome: " + contador.Nome + "  Telefone para contato do contador: " + contador.Telefone;
                }

                lbAnaliseMot.Text = Singleton<VsAnaliseDocumentacaoBLL>.Instance.RetornaUltimaAnalisePorProcesso(int.Parse(idProc)).Observacao;

                var listDocRep = Singleton<VsDocProcessoBLL>.Instance.RetornaListaDocumentosProcessoReprovados(int.Parse(idProc));
                if (listDocRep.Any())
                {
                    lbTextTableAviso.Text = "Os arquivos listados abaixo não foram aprovados, favor reenviar o(s) mesmo(s) ou entrar em contato com a vigilância sanitária para mais informações ou dúvidas.";

                    foreach (var item in listDocRep)
                    {
                        var documento = Singleton<DocumentoBLL>.Instance.SelectByKey(item.IdDocumento);
                        var desc = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaDocProcUploadPorIdDocProcesso(item.Id);

                        TableRow rowDoc = new TableRow();
                        TableCell cellNome = new TableCell();
                        TableCell cellMotivo = new TableCell();
                        cellNome.Text = "Documento: " + documento.Descricao;
                        cellMotivo.Text = "Motivo: " + desc.Descricao_deferido;
                        cellMotivo.Style.Add("word-wrap", "break-word");
                        cellNome.Font.Bold = true;
                        rowDoc.Cells.Add(cellNome);
                        rowDoc.Cells.Add(cellMotivo);
                        tbListaDocsAnalise.Rows.Add(rowDoc);
                    }
                }

            }
        }

        protected void FHyperLink6_Init(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;
            var licenca = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(gvAlvaras.GetRowValues(container.VisibleIndex, "ID_ALVARA_SANITARIO").ToString()));
            if (licenca == null)
                return;
            var hlGravaHist = link;

            hlGravaHist.ClientEnabled = !cbFinalizados.Checked;
            hlGravaHist.ForeColor = cbFinalizados.Checked ? Color.Gray : System.Drawing.ColorTranslator.FromHtml("#3390E1");
            hlGravaHist.Cursor = cbFinalizados.Checked ? "default" : "hand";
        }

        protected void FHyperLink1_Init(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;
            var licenca = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(gvAlvaras.GetRowValues(container.VisibleIndex, "ID_ALVARA_SANITARIO").ToString()));
            if (licenca == null)
                return;
            var hlConcAnalise = link;

            hlConcAnalise.ClientEnabled = !cbFinalizados.Checked;
            hlConcAnalise.ForeColor = cbFinalizados.Checked ? Color.Gray : System.Drawing.ColorTranslator.FromHtml("#3390E1");
            hlConcAnalise.Cursor = cbFinalizados.Checked ? "default" : "hand";
        }

        protected void tkAtos_Callback(object sender, CallbackEventArgsBase e)
        {
            tkAtos.DataBind();
        }

        protected void odsAtos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (cbxSetores.Value != null)
                e.InputParameters["idSetor"] = cbxSetores.Value;
        }

        protected void odsAguardando_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (!hfAlvara.Contains("visibleIndex") || hfAlvara.Get("visibleIndex") == null)
                return;

            int visibleIndex = int.Parse(hfAlvara["visibleIndex"].ToString());
            e.InputParameters["idProcesso"] = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_PROCESSO").ToString());
        }

        protected void odsAguardEnvio_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (!hfAlvara.Contains("visibleIndex") || hfAlvara.Get("visibleIndex") == null)
                return;

            int visibleIndex = int.Parse(hfAlvara["visibleIndex"].ToString());
            e.InputParameters["idProcesso"] = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_PROCESSO").ToString());
        }

        protected void odsAprovados_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (!hfAlvara.Contains("visibleIndex") || hfAlvara.Get("visibleIndex") == null)
                return;

            int visibleIndex = int.Parse(hfAlvara["visibleIndex"].ToString());
            e.InputParameters["idProcesso"] = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_PROCESSO").ToString());
        }

        protected void cbGravaHist_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (memTextHist.Text.Length > 4000)
            {
                Master.MostrarAvisoCallback("Descrição contem mais de 4000 caracteres.", cbGravaHist);
                return;
            }

            ITransaction trans = Singleton<VsProcessoHistoricoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                VsProcessoHistoricoCDL procHist = new VsProcessoHistoricoCDL();
                var idAlv = int.Parse(gvAlvaras.GetRowValues(int.Parse(hfAlvara.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
                var alvaraSan = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);
                procHist.Usuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                procHist.Descricao = memTextHist.Text;
                procHist.Data = DateTime.Now;
                procHist.Processo = alvaraSan.Processo;
                Singleton<VsProcessoHistoricoBLL>.Instance.Insert(procHist);

                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken token = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um erro ao gravar o histórico de contato. Erro: " + token, cbGravaHist);
            }
        }

        protected void cbAddDoc_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (!hfAlvara.Contains("visibleIndex"))
                return;

            int visibleIndex = int.Parse(hfAlvara["visibleIndex"].ToString());
            if (gvAlvaras.GetRowValues(visibleIndex, "ID_ALVARA_SANITARIO") == null)
                return;

            var idAlv = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_ALVARA_SANITARIO").ToString());

            var processo = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv).Processo;
            if (processo == null)
                return;

            var trans = Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var docProcesso = new VsDocProcessoCDL();
                docProcesso.Aprovado = false;
                docProcesso.DataGeracao = DateTime.Now;
                docProcesso.IdDocumento = Convert.ToInt32(cbxDocumento.Value);
                docProcesso.IdProcesso = processo.Id;

                Singleton<VsDocProcessoBLL>.Instance.Insert(docProcesso);
                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken token = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um erro ao adicionar a solicitação de arquivo. Erro: " + token, cbAddDoc);
            }
        }

        protected void cbImpCapa_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (hfAlvara.Contains("visibleIndex") && hfAlvara.Get("visibleIndex") != null)
            {
                Session["idProcesso"] = int.Parse(gvAlvaras.GetRowValues(int.Parse(hfAlvara.Get("visibleIndex").ToString()), "ID_PROCESSO").ToString());
                ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/EmissaoAlvara/EmissaoCapaProc.aspx");
            }
        }

        protected void gvAtosInclusao_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvAtosInclusao.DataBind();
        }

        protected void odsAtosInclusao_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (!hfAlvara.Contains("visibleIndex"))
                return;

            int visibleIndex = int.Parse(hfAlvara["visibleIndex"].ToString());

            if (gvAlvaras.GetRowValues(visibleIndex, "ID_INCLUSAO_ATIV") == null)
                return;

            var idInc = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_INCLUSAO_ATIV").ToString());

            e.InputParameters["idInclusao"] = idInc;
        }

        protected void FHyperLink9_Init(object sender, EventArgs e)
        {
            var link = sender as ASPxHyperLink;
            if (!hfAlvara.Contains("visibleIndex"))
                return;

            int visibleIndex = int.Parse(hfAlvara["visibleIndex"].ToString());
            link.ClientVisible = !(gvAlvaras.GetRowValues(visibleIndex, "ID_INCLUSAO_ATIV") == null);
        }

        protected void cbpDefAnalise_Callback(object sender, CallbackEventArgsBase e)
        {
            if (!hfAlvara.Contains("visibleIndex"))
                return;

            int visibleIndex = int.Parse(hfAlvara["visibleIndex"].ToString());

            if (gvAlvaras.GetRowValues(visibleIndex, "ID_INCLUSAO_ATIV") == null)
                return;

            var idAnaliseSetor = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_ANALISE_DOC_SETOR").ToString());
            var analise = Singleton<VsAnaliseDocSetorBLL>.Instance.SelectByKey(idAnaliseSetor);
            var listDocs = Singleton<VsDocProcessoBLL>.Instance.RetornaListaDocumentosProcesso(analise.AnaliseDocumentacao.Processo.Id);
            string textoMemo = "";
            foreach (var doc in listDocs)
            {
                var docRep = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaDocProcUploadPorIdDocProcesso(doc.Id);
                if (docRep == null)
                    continue;

                if (docRep.Deferido == false)
                {
                    cbxAnaliseStats.Value = 1;
                    cbxAnaliseStats.ClientEnabled = false;
                    textoMemo += Singleton<DocumentoBLL>.Instance.SelectByKey(doc.IdDocumento).Descricao + ": " + docRep.Descricao_deferido + "\n";
                    memoObsConcAnalise.Text = textoMemo;
                }
            }
        }
    }

    class PessoaContato
    {
        public string TipoContato { get; set; }
        public string Nome { get; set; }
        public string Telefones { get; set; }
        public string Email { get; set; }
    }
}