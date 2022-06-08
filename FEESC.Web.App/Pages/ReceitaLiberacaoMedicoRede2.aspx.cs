using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL;
using FEESC.Framework.DynamicFactory.Mensagens;
using NHibernate;
using System.IO;
using FEESC.Report.Visa.Receituario;

namespace Visa.Pages
{
    public partial class ReceitaLiberacaoMedicoRede2 : System.Web.UI.Page
    {

        private List<ReceitaLiberacaoTipoCDL> Tipos
        {
            get
            {
                if (Session["tipos"] == null)
                    Session["tipos"] = new List<ReceitaLiberacaoTipoCDL>();
                return (List<ReceitaLiberacaoTipoCDL>)Session["tipos"];
            }
        }

        private int IdReceitaLiberacaoGerada {
            set { ViewState["IdReceitaLiberacaoGerada"] = value; }
            get { return int.Parse(ViewState["IdReceitaLiberacaoGerada"].ToString()); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            UcLookupPostoSaude.ListaEntrada = Singleton<ViPessoaPfPjSiatuBLL>.Instance.RetornaPessoaCpfCnpj("82640558000104");
            if (UcLookupPostoSaude.Selecionado > 0)
            {
                UcLookupPostoSaudeColaboradorMedico.ListaEntrada = Singleton<VsPostoSaudeColaboradorBLL>.Instance.retornaMedicosPostoSaude(UcLookupPostoSaude.Selecionado);
                UcLookupPostoSaudeColaboradorResponsavel.ListaEntrada = Singleton<VsPostoSaudeColaboradorBLL>.Instance.retornaColaboradoresPostoSaude(UcLookupPostoSaude.Selecionado);
            }

            UcLookupReceitaTipo.ListaEntrada = Singleton<ReceitaTipoBLL>.Instance.Select();

            UcSelecaoLiberacaoReceitaTipo.ListaEntrada = Tipos;
            UcSelecaoLiberacaoReceitaTipo.Processamento();

            if (!IsPostBack)
            {
                Tipos.Clear();
            }
        }

        protected void btAdicionar_Click(object sender, EventArgs e)
        {
            if (UcLookupReceitaTipo.Selecionado <= 0)
            {
                DevExpressMessage.ShowMessage("É necessário selecionar o tipo da receita.");
                return;
            }

            if (String.IsNullOrEmpty(txtNumeracaoInicial.Text))
            {
                DevExpressMessage.ShowMessage("É necessário informar a numeração inicial.");
                return;
            }

            if (String.IsNullOrEmpty(txtQtdFolhas.Text))
            {
                DevExpressMessage.ShowMessage("É necessário informar a quantidade de folhas.");
                return;
            }

            ReceitaTipoCDL receitaTipo = Singleton<ReceitaTipoBLL>.Instance.SelectByKey(UcLookupReceitaTipo.Selecionado);
            ReceitaLiberacaoTipoCDL tipo = new ReceitaLiberacaoTipoCDL();
            tipo.ReceitaTipo = receitaTipo;
            tipo.NumInicio = int.Parse(txtNumeracaoInicial.Text);
            tipo.NumFinal = tipo.NumInicio + int.Parse(txtQtdFolhas.Text) - 1;

            //antes de inserir, verifica se a numeração está dentro do fornecido para a secretaria de saúde
            bool numeracaoValida =
                Singleton<VsLoteReceituarioSecSaudeBLL>.Instance.loteDentroDaNumeracaoFornecida(tipo.NumInicio, tipo.NumFinal, receitaTipo);

            if (!numeracaoValida)
            {
                DevExpressMessage.ShowMessage(@"A numeração informada não está dentro dos lotes liberados para a Secretaria de Saúde.");
                return;
            }

            //adiciona um Id randômico para permitir adição e remoção na lista
            Random r = new Random();
            tipo.Id = r.Next();

            Tipos.Add(tipo);
            UcSelecaoLiberacaoReceitaTipo.ListaEntrada = Tipos;
            UcSelecaoLiberacaoReceitaTipo.Processamento();

            UcLookupReceitaTipo.Selecionado = 0;
            UcLookupReceitaTipo.Limpar();

            txtNumeracaoInicial.Text = "";
            txtQtdFolhas.Text = "";
        }

        protected void btRemover_Click(object sender, EventArgs e)
        {
            if (UcSelecaoLiberacaoReceitaTipo.Selecionado > 0)
            {
                var lista = Tipos.FindAll(x => x.Id == UcSelecaoLiberacaoReceitaTipo.Selecionado);
                Tipos.Remove(lista[0]);
            }
            else
            {
                DevExpressMessage.ShowMessage("Nenhum tipo de receita está selecionada.");
                return;
            }

            UcSelecaoLiberacaoReceitaTipo.ListaEntrada = Tipos;
            UcSelecaoLiberacaoReceitaTipo.Processamento();
        }

        protected void btSalvar_Click(object sender, EventArgs e)
        {
            if (UcLookupPostoSaude.Selecionado == 0)
            {
                DevExpressMessage.ShowMessage("É necessário informar a Unidade de Saúde.");
                return;
            }

            if (UcLookupPostoSaudeColaboradorMedico.Selecionado == 0)
            {
                DevExpressMessage.ShowMessage("É necessário informar o Médico.");
                return;
            }

            if (UcLookupPostoSaudeColaboradorResponsavel.Selecionado == 0)
            {
                DevExpressMessage.ShowMessage("É necessário informar Responsável que está retirando o receituário.");
                return;
            }

            if (Tipos.Count == 0)
            {
                DevExpressMessage.ShowMessage("Não foi informado nenhum tipo de receita.");
                return;
            }

            ITransaction trans = Singleton<ReceitaLiberacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                ViPessoaPfPjSiatuCDL posto = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(UcLookupPostoSaude.Selecionado);
                VsPostoSaudeColaboradorCDL colaboradorMedico = Singleton<VsPostoSaudeColaboradorBLL>.Instance.SelectByKey(UcLookupPostoSaudeColaboradorMedico.Selecionado);
                VsPostoSaudeColaboradorCDL colaboradorResponsavel = Singleton<VsPostoSaudeColaboradorBLL>.Instance.SelectByKey(UcLookupPostoSaudeColaboradorResponsavel.Selecionado);

                Tipos.ForEach(x => x.Id = 0);

                ReceitaLiberacaoCDL receita =
                    Singleton<ReceitaLiberacaoBLL>.Instance.InserirReceitaLiberacaoRedePublica(
                            colaboradorMedico.MedicoDentista,
                            colaboradorResponsavel.Pessoa,
                            memoObservacoes.Text,
                            posto,
                            Tipos
                        );

                IdReceitaLiberacaoGerada = receita.Id;

                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                DevExpressMessage.ShowMessage("Ocorreu um erro ao gravar a receita.");
            }

            //UcLookupPostoSaude.Limpar();
            //UcLookupPostoSaudeColaboradorMedico.Limpar();
            //UcLookupPostoSaudeColaboradorResponsavel.Limpar();
            //UcLookupReceitaTipo.Limpar();
            //UcSelecaoLiberacaoReceitaTipo.ListaEntrada.Clear();
            //UcSelecaoLiberacaoReceitaTipo.Processamento();
            //txtNumeracaoInicial.Text = "0";
            //txtQtdFolhas.Text = "0";
            //memoObservacoes.Text = "";
        }

        protected void btImprimir_Click(object sender, EventArgs e)
        {
            LiberacaoReceituarioRedePublica Relatorio = new LiberacaoReceituarioRedePublica();
            Relatorio.IdReceitaLiberacao = IdReceitaLiberacaoGerada;
            Relatorio.GerarRelatorio();

            MemoryStream mem = new MemoryStream();
            Relatorio.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Session.Remove("feesc_session_report");
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=" + "Receituário" + ".pdf");
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();
        }
    }
}
