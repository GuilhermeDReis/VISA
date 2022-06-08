using CodigoDeBarras;
using DevExpress.Web;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.DAL;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Faema;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Report.Visa.GuiaRecolhimento;
using NHibernate;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Visa.LancamentoService;

namespace Visa.Pages.Administrativo
{
    /*
     PAGINA UTILIZADA PARA TESTAR SERVIÇO LANÇAMENTO
     */


    public partial class GeraLancamento : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void ASPxButton4_Click(object sender, EventArgs e)
        {
            //var FlFiltro = nvOpcoes.Groups[0].FindControl("flFiltro") as ASPxFormLayout;
            //RbNaoEnviados = FlFiltro.FindControl("rbNaoEnviados") as ASPxRadioButton;

            //var cbData = flFiltro.FindControl("cbDataVencimento") as ASPxDateEdit;
            //valor lacto
            var valor = flFiltro.FindControl("valorLancamento") as ASPxTextBox;
            //id pessoa
            var pessoa = flFiltro.FindControl("idPessoa") as ASPxTextBox;
            //id processo
            var processo = flFiltro.FindControl("idProcesso") as ASPxTextBox;

            double valorLancamento = Convert.ToDouble(valor.Value);
            int idPessoa = Convert.ToInt32(pessoa.Value);// (int)pessoa.Value;
            int idProcesso = Convert.ToInt32(processo.Value);// (int)processo.Value;

            //DateTime dtadaVencimento = cbData.Value();

            //ASPxDateEdit dateEdit = flFiltro.FindControl("cbDataVencimento") as ASPxDateEdit;
            //var dataVencimento = dateEdit.Value;

            //var idLancamento = GeraLancamentos(100, 192813, 0, 89);  //4614199;

            //GeraLancamentoComponenteVisa(idLancamento);

            //var carne = InserirCarneECarneLancamento(idLancamento, DateTime.Now, DateTime.Now, "Teste boleto", 100);


            //Instanciando web service
            LancamentoService.LancamentoServiceSoapClient ws = new LancamentoService.LancamentoServiceSoapClient();

            // consome servico para retornar idLancamento
            var idLancamento = ws.GerarLancamento(valorLancamento, idPessoa, idProcesso); //idpessoa = 799485

            //var idPessoaLoagada = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id;

            //consome serviço para retornar bas64
            var boletoBase64 = ws.GerarBoletoProcessoBase64(idLancamento,"123/2018");

            ImprimirBoleto(boletoBase64.Boleto);
        }

        public int GeraLancamentos(double valor, int idPessoa, int idProcesso, int idTributo)
        {
            Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();
            ITransaction transc = ConnectionFactory.Instance().Session.GetCurrentSession().BeginTransaction();

            try
            {
                int idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                                                                           DateTime.Now.Date,
                                                                           DateTime.Now.Date.Year,
                                                                           valor,
                                                                           idPessoa,
                                                                           idProcesso,
                                                                           idTributo,
                                                                           transc);

                return idLancamento;

                transc.Commit();
            }
            catch (Exception ex)
            {
                transc.Rollback();
                throw;
            }
        }

        public void GeraLancamentoComponenteVisa(int idLancamento)
        {
            Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();
            ITransaction transc = ConnectionFactory.Instance().Session.GetCurrentSession().BeginTransaction();

            try
            {
                // percentual = (((ato.Valor / 12) * mesesAlvara) * 100) / ((valorTotal / 12) * mesesAlvara);
                Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                    idLancamento,
                    100,
                    100,
                    "Descricao",
                    2678, //classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
                    transc);

                transc.Commit();
            }
            catch (Exception ex)
            {
                transc.Rollback();
                throw;
            }
        }

        public int InserirCarneECarneLancamento(int idLancamento, DateTime dataVcto, DateTime dataGeracao, string obs, double valorPrincipal)
        {
            Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();
            ITransaction transc = ConnectionFactory.Instance().Session.GetCurrentSession().BeginTransaction();

            try
            {
                var carne = Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(
                                                                Convert.ToString(idLancamento),
                                                                dataVcto,
                                                                dataGeracao,
                                                                obs,
                                                                0,
                                                                0,
                                                                valorPrincipal,
                                                                0,
                                                                0,
                                                                0,
                                                                0,
                                                               valorPrincipal,
                                                                0,
                                                                idLancamento,
                                                                transc);

                transc.Commit();

                return carne;
            }
            catch (Exception ex)
            {
                transc.Rollback();
                throw;
            }
        }



        private string ConverterBoletoEmBase64(byte[] boletoEmBytes)
        {
            return Convert.ToBase64String(boletoEmBytes);
        }

        private byte[] ConverterBoletoEmBytes(string boletoEmBase64)
        {
            return Convert.FromBase64String(boletoEmBase64);
        }

        private void CriaDocArrecadacao(LancamentoCDL lancamento, string obs)
        {
            var docArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacao(
            lancamento,
            lancamento.Pessoa.Id,
            obs,// exemplo : "EMISSAO DE ALVARÁ SANITÁRIO".
            null, DocArrecadacaoOrigemCDL.ORIGEM_VISA);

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

        private void GerarBoleto(string boletoBase64)
        {
            //var grf = new GuiaRecolhimentoVISA();
            //DocArrecadacaoCDL da = (DocArrecadacaoCDL)Session["DocBoleto"];
            //LancamentoCDL lancamento = Session["LancamentoBoleto"] as LancamentoCDL;
            //grf.IdTributo = (Session["TributoBoleto"] as TributoCDL).Id;

            //grf.Boleto_CadastrosParcelamento = (Session["Cadastros"] as string);
            //grf.Boleto_DocArrecadacao = (DocArrecadacaoCDL)Session["DocBoleto"];
            //grf.Boleto_Imagem = (Session["ImagemBoleto"] as byte[]);
            //grf.Boleto_Lancamento = (Session["LancamentoBoleto"] as LancamentoCDL);
            //grf.Boleto_Parcelas = (Session["ParcelaSelecionada"] as string);
            //grf.Titulo = (Session["TituloGuia"] as string);
            //grf.ListaLancamentos = Session["LancamentosGuia"] as List<DaParcelamentoCDL.Lancamento>;

            //grf.GerarRelatorio();

            //MemoryStream mem = new MemoryStream();
            //grf.ExportToPdf(mem);
            //byte[] rel = mem.ToArray();
            //mem.Flush();
            //mem.Close();

            //string boletoBase64 = ConverterBoletoEmBase64(rel);
            byte[] boletoBytes = ConverterBoletoEmBytes(boletoBase64);

            //RETORNA O BOLETO EM PDF...
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(boletoBytes);
            Response.Flush();
        }

        protected void ImprimirBoleto(string boletoBase64)
        {
            try
            {
                //var lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);

                //CriaDocArrecadacao(lancamento, "Emissao Alvará Sanitario.");

                GerarBoleto(boletoBase64);
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex).Token;
                throw new InvalidOperationException(string.Format("Ocorreu um erro inesperado, por favor entre em contato com o suporte informado o código de erro {0}.", token));
            }
        }

    }
}