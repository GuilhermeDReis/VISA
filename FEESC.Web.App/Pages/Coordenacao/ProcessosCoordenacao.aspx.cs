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
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Fluxo;
using NHibernate;
using System.Data;
using FEESC.Componentes.Log.Token;
using FEESC.Framework.BLL.WSEmail;
using System.IO;
using System.Web.UI.HtmlControls;
using FEESC.Framework.CDL;
using System.Text;

namespace Visa.Pages.Coordenacao
{
    public partial class ProcessosCoordenacao : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            FButton3.ClientEnabled = cbxFiscal.ClientEnabled;
            cbxSetores.DataBind();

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
                cbxFiscal.Value != null ? (int)cbxFiscal.Value : 0,
                cbxSomenteAguardAnalise.Checked,
                cbFinalizados.Checked,
                ini,
                fim,
                atos,
                (int)rblAnalisesFisc.Value);

            gvAlvaras.DataBind();

            if (gvAlvaras.DetailRows.VisibleCount > 0)
                PreencheGridContatos();

        }

        #region Alvarás

        protected void gvAlvaras_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            if (string.IsNullOrEmpty(e.Parameters))
            {
                gvAlvaras.DataBind();
            }
        }

        protected void btAddDoc_Click(object sender, EventArgs e)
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

            var docProcesso = new VsDocProcessoCDL();
            docProcesso.Aprovado = false;
            docProcesso.DataGeracao = DateTime.Now;
            docProcesso.IdDocumento = (int)cbxDocumento.Value;
            docProcesso.IdProcesso = processo.Id;

            Singleton<VsDocProcessoBLL>.Instance.Insert(docProcesso);
            popupAddDoc.ShowOnPageLoad = false;

            var pcAlvaras = gvAlvaras.FindDetailRowTemplateControl(visibleIndex, "pcAlvaras") as ASPxPageControl;
            if (pcAlvaras == null)
                return;

            var gvDocProcessoAguardEnvio = pcAlvaras.FindControl("gvDocProcessoAguardEnvio") as ASPxGridView;
            if (gvDocProcessoAguardEnvio != null)
            {
                gvDocProcessoAguardEnvio.DataSource = Singleton<VsDocProcessoBLL>.Instance.RetornaListaDocumentosProcessoAguardEnvio(processo.Id);
                gvDocProcessoAguardEnvio.DataBind();
            }
        }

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

                var procFile = Singleton<VsDocProcessoUploadBLL>.Instance.SelectByKey(proc);
                if (procFile.Arquivo != null)
                    arquivo = procFile.Arquivo.Arquivo;

                if (arquivo == null)
                    Master.MostrarAvisoCallback("O arquivo parece estar corrompido. É necessário indeferir a análise de documentos e solicitar o reenvio do arquivo.", gvAlvaras);
                else
                    ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/Alvara/DocumentosPendentes/BaixarArquivo.aspx?id=" + proc);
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

            var trans = Singleton<VsDocProcessoUploadBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {

                var idProcUpload = (int)gvUltArquivo.GetRowValues(int.Parse(hfMotIndef["index"].ToString()), "Id");
                var procAtualizado = Singleton<VsDocProcessoUploadBLL>.Instance.SelectByKey(idProcUpload);

                procAtualizado.Data_deferimento = DateTime.Now;
                procAtualizado.Descricao_deferido = memoIndeferimento.Text;

                Singleton<VsDocProcessoUploadBLL>.Instance.Update(procAtualizado);

                var docAtualizar = Singleton<VsDocProcessoBLL>.Instance.SelectByKey(procAtualizado.Id_doc_processo);
                docAtualizar.Aprovado = false;

                Singleton<VsDocProcessoBLL>.Instance.Update(docAtualizar);

                memoIndeferimento.Text = "";

                popupIndef.ShowOnPageLoad = false;
                popupArquivo.ShowOnPageLoad = false;

                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao concluir análise. Erro: " + tk.Token + ".", gvAlvaras);
            }
        }

        #endregion

        #region Remover fiscais

        protected void odsFiscaisProcesso_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (!hfAlvara.Contains("visibleIndex"))
                return;

            int visibleIndex = int.Parse(hfAlvara["visibleIndex"].ToString());

            e.InputParameters["idSetor"] = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_SETOR").ToString());
            e.InputParameters["idProcesso"] = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_PROCESSO").ToString());
        }

        protected void gvFiscaisProcessoRemover_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvFiscaisProcessoRemover.DataBind();
        }

        protected void btRemoverFiscais_Click(object sender, EventArgs e)
        {
            var idsArray = gvFiscaisProcessoRemover.GetSelectedFieldValues("Id");
            if (idsArray == null || idsArray.Count == 0)
            {
                Master.MostrarAvisoPostback("Selecione ao menos um fiscal para remover!");
                return;
            }

            Singleton<VsAnaliseDocFiscalBLL>.Instance.CurrentSession.Clear();
            var trans = Singleton<VsAnaliseDocFiscalBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                foreach (var id in idsArray.Cast<Int32>())
                {
                    Singleton<VsAnaliseDocFiscalBLL>.Instance.Delete(id);
                }
                trans.Commit();

                popupFiscaisProcessoRetirar.ShowOnPageLoad = false;
            }
            catch (Exception ex)
            {
                trans.Rollback();
                Master.MostrarAvisoPostback(ex.Message);
            }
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
                        Master.MostrarAvisoCallback("O arquivo parece estar corrompido. É necessário indeferir a análise de documentos e solicitar o reenvio do arquivo.", gvArquivosHist);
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
            e.InputParameters["idUsuario"] = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id;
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

            if (gvAlvaras.GetRowValues(visibleIndex, "ID_ALVARA_SANITARIO") == null)
                return;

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

            if (e.Column.Name == "Fiscais")
            {
                Table listaFiscalData = gvAlvaras.FindRowCellTemplateControl(e.ListSourceRowIndex, gvAlvaras.Columns["Fiscais"] as GridViewDataColumn, "tbFiscalData") as Table;
                if (listaFiscalData != null)
                {
                    var analiseSetor = Singleton<VsAnaliseDocSetorBLL>.Instance.SelectByKey(int.Parse(gvAlvaras.GetRowValues(e.ListSourceRowIndex, "ID_ANALISE_DOC_SETOR").ToString()));
                    var lista = Singleton<VsAnaliseDocFiscalBLL>.Instance.RetornaListaPorAnaliseSetor(analiseSetor.Id);

                    foreach (var item in lista)
                    {
                        TableRow rowFiscal = new TableRow();
                        TableCell cellFiscal = new TableCell();
                        TableCell cellData = new TableCell();
                        cellFiscal.Text = item.Fiscal.Usuario.Nome + ":";
                        var data = item.DataEnvio;
                        cellData.Text = String.Format("{0:dd/MM/yyyy}", data);
                        cellData.Font.Bold = true;
                        rowFiscal.Cells.Add(cellFiscal);
                        rowFiscal.Cells.Add(cellData);
                        listaFiscalData.Rows.Add(rowFiscal);
                    }
                }
            }
        }

        protected void odsFiscal_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (cbxSetores.SelectedItem != null)
                e.InputParameters["idSetor"] = (int)cbxSetores.SelectedItem.Value;
            else
                e.Cancel = true;
        }

        protected void cbxFiscal_Callback(object sender, CallbackEventArgsBase e)
        {
            cbxFiscal.DataBind();
        }

        protected void addFiscalBnt_Click(object sender, EventArgs e)
        {
            IList<SwFiscFiscalSetorCDL> listaFiscais = new List<SwFiscFiscalSetorCDL>();

            if (hfFiscais.Contains("listaId") && hfFiscais.Get("listaId") != null)
            {
                string[] split = hfFiscais.Get("listaId").ToString().Split(',');

                List<int> idList = split.Select(item => int.Parse(item)).ToList<int>();

                listaFiscais = Singleton<SwFiscFiscalSetorBLL>.Instance.InstanciaListaPorId(idList);

            }

            var addFisc = Singleton<SwFiscFiscalSetorBLL>.Instance.SelectByKey((int)cbxListaFiscal.SelectedItem.Value);

            listaFiscais.Add(addFisc);
            string idFiscais = string.Join(",", listaFiscais.Select(fiscais => fiscais.Id.ToString()).ToArray());
            hfFiscais.Set("listaId", idFiscais);
            gvListaFiscal.DataSource = listaFiscais;

            gvListaFiscal.DataBind();
        }

        protected void gravarFiscBtn_Click(object sender, EventArgs e)
        {
            if (!hfFiscais.Contains("listaId") || hfFiscais.Get("listaId") == null)
                return;

            var trans = Singleton<VsAlvaraSanitarioAnaliseBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var split = hfFiscais.Get("listaId").ToString().Split(',');
                var visibleIndex = int.Parse(hfAlvara.Get("visibleIndex").ToString());
                VsAnaliseDocSetorCDL analiseDocSetor = Singleton<VsAnaliseDocSetorBLL>.Instance.SelectByKey(Convert.ToInt32(hfAlvara.Get("idAnalise")));
                //var idProcesso = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_PROCESSO").ToString());
                //var idSetor = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_SETOR").ToString());

                foreach (var idFiscSetor in split)
                {
                    Singleton<VsAnaliseDocFiscalBLL>.Instance.GravarAnaliseDocFiscal(analiseDocSetor, int.Parse(idFiscSetor));
                }

                trans.Commit();

                hfFiscais.Set("listaId", null);
                cbxListaFiscal.SelectedIndex = -1;
                popupEncFisc.ShowOnPageLoad = false;
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoPostback("Ocorreu um problema ao gravar o fiscal. Erro: " + tk.Token + ".");
            }
        }

        protected void gvListaFiscal_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            IList<SwFiscFiscalSetorCDL> listaFiscais = new List<SwFiscFiscalSetorCDL>();

            if (hfFiscais.Contains("listaId") && !String.IsNullOrEmpty(hfFiscais.Get("listaId").ToString()))
            {
                string[] split = hfFiscais.Get("listaId").ToString().Split(';');

                List<int> idList = split.Select(item => int.Parse(item)).ToList<int>();

                listaFiscais = Singleton<SwFiscFiscalSetorBLL>.Instance.InstanciaListaPorId(idList);

            }

            gvListaFiscal.DataSource = listaFiscais;
            gvListaFiscal.DataBind();
        }

        protected void odsFiscalSetores_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfAlvara.Contains("visibleIndex") && hfAlvara.Get("visibleIndex") != null)
            {
                e.InputParameters["idSetor"] = int.Parse(gvAlvaras.GetRowValues(int.Parse(hfAlvara.Get("visibleIndex").ToString()), "ID_SETOR").ToString()); //cbxSetoresPopup.Value;
            }
        }

        protected void cbxListaFiscal_Callback(object sender, CallbackEventArgsBase e)
        {
            cbxListaFiscal.DataBind();
        }

        protected void odsSetoresComum_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfAlvara.Contains("visibleIndex") && hfAlvara.Get("visibleIndex") != null)
            {
                int idAlv = int.Parse(gvAlvaras.GetRowValues(int.Parse(hfAlvara.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
                e.InputParameters["idAlvara"] = idAlv;
            }
            else
                e.Cancel = true;
        }

        protected void cbxSetoresPopup_Callback(object sender, CallbackEventArgsBase e)
        {
            //cbxSetoresPopup.DataBind();
        }

        protected void cbpGravarHistPopup_Callback(object sender, CallbackEventArgsBase e)
        {
            var user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();

            lbUser.Text = "Usuário(a): " + user.Nome;
            lbData.Text = "Data do histórico: " + DateTime.Now.ToString();

        }

        protected void btnGravarHist_Click(object sender, EventArgs e)
        {
            if (memTextHist.Text.Length > 4000)
            {
                DevExpressMessage.ShowMessage("Descrição contem mais de 4000 caracteres.");
                lbUser.Text = "Usuário(a): " + Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Nome;
                lbData.Text = "Data do histórico: " + DateTime.Now.ToString();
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

                Singleton<VsProcessoHistoricoBLL>.Instance.CurrentSession.Clear();
                Singleton<VsProcessoHistoricoBLL>.Instance.Insert(procHist);

                trans.Commit();

                lbUser.Text = "Usuário(a): " + Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Nome;
                lbData.Text = "Data do histórico: " + DateTime.Now.ToString();
                memTextHist.Text = null;
                popupGravarHist.ShowOnPageLoad = false;
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoPostback("Ocorreu um problema ao gravar o histórico. Erro: " + tk.Token + ".");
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

        protected void gvAlvaras_Init(object sender, EventArgs e)
        {
            gvAlvaras.DataBind();
        }

        protected void gvListaFiscalSet_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvListaFiscalSet.DataBind();
        }

        protected void cbxListaFisc_Callback(object sender, CallbackEventArgsBase e)
        {
            cbxListaFisc.DataBind();
        }

        protected void cbxSetoresComum_Callback(object sender, CallbackEventArgsBase e)
        {
            //cbxSetoresComum.DataBind();
        }

        protected void odsFiscalSetor_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfAlvara.Contains("visibleIndex") && hfAlvara.Get("visibleIndex") != null && gvAlvaras.GetRowValues(int.Parse(hfAlvara.Get("visibleIndex").ToString()), "ID_SETOR") != null)
            {
                e.InputParameters["idSetor"] = int.Parse(gvAlvaras.GetRowValues(int.Parse(hfAlvara.Get("visibleIndex").ToString()), "ID_SETOR").ToString()); //cbxSetoresComum.Value;
            }
        }

        protected void odsSetoresComumUser_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfAlvara.Contains("visibleIndex") && hfAlvara.Get("visibleIndex") != null && gvAlvaras.GetRowValues(int.Parse(hfAlvara.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO") != null)
            {
                int idAlv = int.Parse(gvAlvaras.GetRowValues(int.Parse(hfAlvara.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
                e.InputParameters["idAlvara"] = idAlv;
            }
            else
                e.Cancel = true;
        }

        protected void odsFiscProc_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (!hfAlvara.Contains("visibleIndex"))
                return;

            int visibleIndex = int.Parse(hfAlvara["visibleIndex"].ToString());

            if (gvAlvaras.GetRowValues(visibleIndex, "ID_SETOR") == null || gvAlvaras.GetRowValues(visibleIndex, "ID_PROCESSO") == null)
                return;

            e.InputParameters["idSetor"] = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_SETOR").ToString());
            e.InputParameters["idProcesso"] = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_PROCESSO").ToString());
        }

        protected void cbEncFiscSet_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            int userAdd = Singleton<SwFiscFiscalSetorBLL>.Instance.SelectByKey(int.Parse(cbxListaFisc.Value.ToString())).Fiscal.Id;
            bool exist = false;

            for (int i = 0; i < gvListaFiscalSet.VisibleRowCount; i++)
            {
                if (userAdd == int.Parse(gvListaFiscalSet.GetRowValues(i, "Fiscal.Id").ToString()))
                {
                    exist = true;
                }
            }

            if (exist)
            {
                e.Result = "error";
                return;
            }

            var trans = Singleton<VsAlvaraSanitarioAnaliseBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var idFiscSetor = Singleton<SwFiscFiscalSetorBLL>.Instance.SelectByKey(int.Parse(cbxListaFisc.Value.ToString()));
                var visibleIndex = int.Parse(hfAlvara.Get("visibleIndex").ToString());
                VsAnaliseDocSetorCDL analiseDocSetor = Singleton<VsAnaliseDocSetorBLL>.Instance.SelectByKey(Convert.ToInt32(hfAlvara.Get("idAnalise")));
                //var idProcesso = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_PROCESSO").ToString());
                //var idSetor = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_SETOR").ToString());

                Singleton<VsAnaliseDocFiscalBLL>.Instance.GravarAnaliseDocFiscal(analiseDocSetor, idFiscSetor.Id);

                trans.Commit();

                //cbxListaFisc.SelectedIndex = -1;
                //popupEncFisc.ShowOnPageLoad = false;
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao gravar os fiscais. Erro: " + tk.Token + ".", cbEncFiscSet);
                e.Result = "fail";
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

            var trans = Singleton<VsDocProcessoUploadBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {

                var idProcUpload = (int)gvUltArquivo.GetRowValues(int.Parse(hfMotIndef["index"].ToString()), "Id");
                var procAtualizado = Singleton<VsDocProcessoUploadBLL>.Instance.SelectByKey(idProcUpload);

                procAtualizado.Data_deferimento = DateTime.Now;
                procAtualizado.Descricao_deferido = memoIndeferimento.Text;

                Singleton<VsDocProcessoUploadBLL>.Instance.Update(procAtualizado);

                var docAtualizar = Singleton<VsDocProcessoBLL>.Instance.SelectByKey(procAtualizado.Id_doc_processo);
                docAtualizar.Aprovado = false;

                Singleton<VsDocProcessoBLL>.Instance.Update(docAtualizar);

                memoIndeferimento.Text = "";

                popupIndef.ShowOnPageLoad = false;
                popupArquivo.ShowOnPageLoad = false;

                gvAlvaras.DataBind();

                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao concluir análise. Erro: " + tk.Token + ".", gvAlvaras);
            }
        }

        //TODO:###Colocar este método num serviceProject ou webApi
        //TODO:###separar regra de negocio da tela
        protected void cbConcAnalise_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (!hfAlvara.Contains("visibleIndex"))
                return;

            int visibleIndex = int.Parse(hfAlvara["visibleIndex"].ToString());
            var idAnaliseSetor = int.Parse(hfAlvara["idAnalise"].ToString());
            var analiseDocSet = Singleton<VsAnaliseDocSetorBLL>.Instance.SelectByKey(idAnaliseSetor);
            int idProc = analiseDocSet.AnaliseDocumentacao.Processo.Id;
            var alvara = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(idProc);
            //var idAlv = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_ALVARA_SANITARIO").ToString());
            //var idProc = int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_PROCESSO").ToString());
            //int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_SETOR").ToString());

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

                bool analiseStats = (int)cbxAnaliseStats.Value == 0 ? true : false;//0=deferido; 1=indeferido
                var observacaoParam = analiseStats ? "" : memoObsConcAnalise.Text;
                Singleton<VsAnaliseDocSetorBLL>.Instance.ConcluirAnaliseSetor(alvara.ImovelUnidade, alvara.Pessoa, analiseDocSet.Setor.Id, idProc, analiseStats, observacaoParam);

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
                        e.Result = alvara.Id + ";" + idProc;
                        trans.Commit();
                        return;
                    }
                    else
                    {
                        if (listDocRep.Any() && (int)cbxAnaliseStats.Value == 1)
                            htmlEmail += ulDadosReq + text + spanDocsPend + ulDocs + "</body></html>";
                        else
                            htmlEmail += ulDadosReq + "</body></html>";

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
                e.Result = "close";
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
            var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(gvAlvaras.GetRowValues(container.VisibleIndex, "ID_ALVARA_SANITARIO").ToString()));
            if (alvara == null)
                return;
            var hlGravaHist = link;

            hlGravaHist.ClientEnabled = !cbFinalizados.Checked;
            hlGravaHist.ForeColor = cbFinalizados.Checked ? Color.Gray : System.Drawing.ColorTranslator.FromHtml("#3390E1");
            hlGravaHist.Cursor = cbFinalizados.Checked ? "default" : "hand";
        }

        protected void FHyperLink2_Init(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;
            var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(gvAlvaras.GetRowValues(container.VisibleIndex, "ID_ALVARA_SANITARIO").ToString()));
            if (alvara == null)
                return;
            var hlEncFisc = link;

            hlEncFisc.ClientEnabled = !cbFinalizados.Checked;
            hlEncFisc.ForeColor = cbFinalizados.Checked ? Color.Gray : System.Drawing.ColorTranslator.FromHtml("#3390E1");
            hlEncFisc.Cursor = cbFinalizados.Checked ? "default" : "hand";
        }

        protected void FHyperLink1_Init(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;
            var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(gvAlvaras.GetRowValues(container.VisibleIndex, "ID_ALVARA_SANITARIO").ToString()));
            if (alvara == null)
                return;
            var hlConcAnalise = link;

            hlConcAnalise.ClientEnabled = !cbFinalizados.Checked;
            hlConcAnalise.ForeColor = cbFinalizados.Checked ? Color.Gray : System.Drawing.ColorTranslator.FromHtml("#3390E1");
            hlConcAnalise.Cursor = cbFinalizados.Checked ? "default" : "hand";
        }

        protected void odsAtos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (cbxSetores.Value != null)
                e.InputParameters["idSetor"] = cbxSetores.Value;
        }

        protected void tkAtos_Callback(object sender, CallbackEventArgsBase e)
        {
            tkAtos.DataBind();
        }

        protected void odsAguardando_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (!hfAlvara.Contains("visibleIndex") || hfAlvara.Get("visibleIndex") == null)
                return;

            int visibleIndex = int.Parse(hfAlvara["visibleIndex"].ToString());
            if (String.IsNullOrEmpty(gvAlvaras.GetRowValues(visibleIndex, "ID_PROCESSO").ToString()))
                return;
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

        protected void cbGravaFiscs_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var visibleIndex = int.Parse(hfAlvara.Get("visibleIndex").ToString());
            VsAnaliseDocSetorCDL analiseDocSetor = Singleton<VsAnaliseDocSetorBLL>.Instance.SelectByKey(Convert.ToInt32(hfAlvara.Get("idAnalise")));
            //var idProcesso = //int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_PROCESSO").ToString());
            //var idSetor = //int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_SETOR").ToString());

            IList<SwFiscFiscalSetorCDL> listaFiscais = new List<SwFiscFiscalSetorCDL>();

            if (hfFiscais.Contains("listaId") && hfFiscais.Get("listaId") != null)
            {
                string[] split = hfFiscais.Get("listaId").ToString().Split(';');

                List<int> idList = split.Select(item => int.Parse(item)).ToList<int>();

                listaFiscais = Singleton<SwFiscFiscalSetorBLL>.Instance.InstanciaListaPorId(idList);

            }

            var trans = Singleton<VsAlvaraSanitarioAnaliseBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                foreach (var item in listaFiscais)
                {
                    Singleton<VsAnaliseDocFiscalBLL>.Instance.GravarAnaliseDocFiscal(analiseDocSetor, item.Id);
                }
                trans.Commit();

                //cbxListaFisc.SelectedIndex = -1;
                //popupEncFisc.ShowOnPageLoad = false;
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao gravar os fiscais. Erro: " + tk.Token + ".", cbEncFiscSet);
                e.Result = "fail";
            }

        }

        protected void cbAlteraSetor_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var trans = Singleton<VsAnaliseDocumentacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var visibleIndex = int.Parse(hfAlvara.Get("visibleIndex").ToString());
                var analise = Singleton<VsAnaliseDocumentacaoBLL>.Instance.RetornaAnalisePorProcesso(int.Parse(gvAlvaras.GetRowValues(visibleIndex, "ID_PROCESSO").ToString()));

                if (analise != null)
                {
                    var analiseSetor = Singleton<VsAnaliseDocSetorBLL>.Instance.RetornaListaPorAnaliseDoc(analise.Id);
                    foreach (var item in analiseSetor)
                    {
                        var fiscais = Singleton<VsAnaliseDocFiscalBLL>.Instance.RetornaListaPorAnaliseSetor(item.Id);

                        foreach (var fisc in fiscais)
                            Singleton<VsAnaliseDocFiscalBLL>.Instance.Delete(fisc);

                        item.Setor = Singleton<SwFiscSetorBLL>.Instance.SelectByKey(Convert.ToInt32(cbxSetoresAnalise.Value));
                        Singleton<VsAnaliseDocSetorBLL>.Instance.Update(item);
                    }
                }

                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken token = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um erro ao alterar o setor da análise. Erro: " + token, cbAlteraSetor);
            }
        }

        protected void cbxSetoresAnalise_Callback(object sender, CallbackEventArgsBase e)
        {
            cbxSetoresAnalise.DataBind();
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

            var trans = Singleton<VsDocProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var docProcesso = new VsDocProcessoCDL();
                docProcesso.Aprovado = false;
                docProcesso.DataGeracao = DateTime.Now;
                docProcesso.IdDocumento = (int)cbxDocumento.Value;
                docProcesso.IdProcesso = processo.Id;

                Singleton<VsDocProcessoBLL>.Instance.Insert(docProcesso);
                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken token = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um erro ao fazer a solicitação. Erro: " + token, cbAddDoc);
            }
        }

        protected void gvAlvaras_HtmlRowPrepared(object sender, ASPxGridViewTableRowEventArgs e)
        {
            if (e.VisibleIndex >= 0)
            {
                var row = Singleton<VsAnaliseDocumentacaoBLL>.Instance.RetornaAnalisePorProcessos(int.Parse(gvAlvaras.GetRowValues(e.VisibleIndex, "ID_PROCESSO").ToString()));
                if (!row.Any())
                    return;

                if (row.Count > 1)
                {
                    e.Row.BackColor = (Color)new ColorConverter().ConvertFrom("#B2E6FF");
                }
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

        protected void lbSetores_Load(object sender, EventArgs e)
        {
            var label = sender as ASPxLabel;
            GridViewDetailRowTemplateContainer container = label.NamingContainer as GridViewDetailRowTemplateContainer;
            var idProc = gvAlvaras.GetRowValues(container.VisibleIndex, "ID_PROCESSO");

            var setores = Singleton<VsAnaliseDocSetorBLL>.Instance.RetornaListaPorProcesso(Convert.ToInt32(idProc));
            if (setores.Count <= 1)
            {
                label.Visible = false;
            }
            else
            {
                StringBuilder builder = new StringBuilder();
                foreach (var setor in setores)
                {
                    if (builder.Length > 0)
                        builder.Append(", ");
                    else
                        builder.Append(label.Text);
                    builder.Append(setor.Setor.Descricao);
                }
                label.Text = builder.ToString();
            }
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