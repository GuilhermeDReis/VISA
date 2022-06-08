using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Framework.BLL;
using NHibernate;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Model.CDL.Visa;
using System.IO;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Faema;

namespace Visa.Pages.AutorizacaoVacinacao
{
    public partial class AutorizacaoVacinacao : System.Web.UI.Page
    {
        private int idAutorizacao
        {
            set
            {
                ViewState["idautorizacao"] = value;
            }
            get
            {
                if (ViewState["idautorizacao"] == null)
                    ViewState["idautorizacao"] = 0;
                return Convert.ToInt32(ViewState["idautorizacao"]);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (UcSelecaoPessoa.Selecionado > 0)
                UcLookupProcesso1.ListaEntrada = Singleton<ProcessoBLL>.Instance.retornaProcesso(UcSelecaoPessoa.Selecionado, 61881);
            UcSelecaoPessoa.DelegateIndexChange = verificaAlvaraSanitarioRequerente;
        }

        private void verificaAlvaraSanitarioRequerente()
        {
            if (!chkRequerenteOutraCidade.Checked)
            {
                AlvaraSanitarioCDL ultimoAlvara = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvaraPessoaVisaComDataValidade(UcSelecaoPessoa.Selecionado);
                if (ultimoAlvara == null)
                {
                    UcLookupProcesso1.ListaEntrada.Clear();
                    UcSelecaoPessoa.Selecionado = 0;
                    DevExpressMessage.ShowMessage("O requerente não possui alvará sanitário válido.");
                    btGravar.Enabled = false;
                }
                else
                {
                    bool possuiAlvaraSanitarioValido = false;
                    IList<AlvaraSanitarioCDL> ilist_alvaras =
                        Singleton<AlvaraSanitarioBLL>.Instance.retornaAlvaraPessoaPorAto(UcSelecaoPessoa.Selecionado, 194);

                    if (ilist_alvaras != null)
                    {
                        List<AlvaraSanitarioCDL> alvaras = ilist_alvaras.ToList();
                        possuiAlvaraSanitarioValido = alvaras.Exists(x => !x.AlvaraVencido());
                    }

                    if (possuiAlvaraSanitarioValido)
                    {
                        btGravar.Enabled = true;
                    }
                    else
                    {
                        UcLookupProcesso1.ListaEntrada.Clear();
                        UcSelecaoPessoa.Selecionado = 0;
                        DevExpressMessage.ShowMessage("O requerente não possui alvará sanitário ativo, e que autorize o ato de vacinação.");
                        btGravar.Enabled = false;
                    }
                }
            }
        }

        protected void btGravar_Click(object sender, EventArgs e)
        {
            if (UcSelecaoPessoa.Selecionado <= 0)
            {
                DevExpressMessage.ShowMessage("Informe a pessoa que irá realizar a vacinação.");
                return;
            }

            if (String.IsNullOrEmpty(txtEnderecoVacinacao.Text))
            {
                DevExpressMessage.ShowMessage("Informe o endereço onde será realizada a vacinação.");
                return;
            }

            if (dtVacinacao.SelectedDates.Count == 0)
            {
                DevExpressMessage.ShowMessage("Informe a data da vacinação.");
                return;
            }

            if (String.IsNullOrEmpty(memoRelacaoResponsaveisTecnicos.Text) && chkRequerenteOutraCidade.Checked)
            {
                DevExpressMessage.ShowMessage("Informe a relação de responsáveis técnicos do alvará sanitário do requerente.");
                return;
            }

            if (String.IsNullOrEmpty(memoRelacaoFuncionarios.Text))
            {
                DevExpressMessage.ShowMessage("Informe a relação de funcionários que irá realizar a vacinação.");
                return;
            }

            if (UcLookupProcesso1.Selecionado == 0)
            {
                DevExpressMessage.ShowMessage("Informe o processo para qual será gerada a taxa.");
                return;
            }

            ITransaction trans = Singleton<VsAutorizacaoVacinacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                VsAutorizacaoVacinacaoCDL autorizacao =
                    Singleton<VsAutorizacaoVacinacaoBLL>.Instance.inserirAutorizacao(
                        UcSelecaoPessoa.Selecionado,
                        UcLookupProcesso1.Selecionado,
                        txtEnderecoVacinacao.Text,
                        dtVacinacao.SelectedDates.ToList<DateTime>(),
                        memoRelacaoFuncionarios.Text,
                        Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado(),
                        DateTime.Now,
                        chkRequerenteOutraCidade.Checked,
                        memoRelacaoResponsaveisTecnicos.Text
                    );

                Singleton<VsAutorizacaoVacinacaoBLL>.Instance.gerarLancamento(autorizacao.Id, trans);

                trans.Commit();
                btGravar.Enabled = false;
                btImprimir.Enabled = true;
                DevExpressMessage.ShowMessage("Autorização gravada com sucesso!");
                idAutorizacao = autorizacao.Id;
            }
            catch (Exception ex)
            {
                trans.Rollback();
                DevExpressMessage.ShowMessage("Ocorreu um erro ao gravar a autorização.");
            }
        }

        protected void btImprimir_Click(object sender, EventArgs e)
        {
            FEESC.Report.Visa.AutorizacaoVacinacao.AutorizacaoVacinacao Relatorio =
                new FEESC.Report.Visa.AutorizacaoVacinacao.AutorizacaoVacinacao();
            Relatorio.Autorizacao = Singleton<VsAutorizacaoVacinacaoBLL>.Instance.SelectByKey(idAutorizacao);
            Relatorio.gerarRelatorio();

            MemoryStream mem = new MemoryStream();
            Relatorio.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Session.Remove("feesc_session_report");
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=" + "AutorizacaoVacinacao.pdf");
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();
        }

        protected void chkRequerenteOutraCidade_CheckedChanged(object sender, EventArgs e)
        {
            listaResponsaveisTecnicos.Visible = chkRequerenteOutraCidade.Checked;

            if (!chkRequerenteOutraCidade.Checked)
            {
                memoRelacaoResponsaveisTecnicos.Text = "";
            }
        }
    }
}
