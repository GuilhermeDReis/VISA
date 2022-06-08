using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Report.Genérico;
using FEESC.Report.Siatu.Boleto;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Administrativo
{
    public partial class EmissaoBoleto : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["DocBoleto"] != null)
            {
                object tipoDocumento = Session["tipoDocumento"];
                if (tipoDocumento == "carne")
                    geraBoleto();
                else if (tipoDocumento == "guia_recolhimento")
                    geraGuiaRecolhimento();
                else if (tipoDocumento == "boleto_visa_pas")
                    GeraBoletoVisaComAR();
                else if (tipoDocumento == "guia_recolhimentoISS")
                    geraGuiaRecolhimentoISS();
                else if (tipoDocumento == "guia_recolhimentoDA")
                    geraGuiaRecolhimentoDA();
                else if (tipoDocumento == "parcelamentoDA")
                    geraParcelaDA();
                else if (tipoDocumento.ToString().Equals("contrib_batalhao"))
                    GeraContribuicaoBatalhao();
                else if (tipoDocumento.ToString().Equals("guia_recolhimento_faema"))
                {
                    GerarBoletoFAEMA();
                }
                //rvBoleto.Report = Boleto;
            }
        }

        private void GerarBoletoFAEMA()
        {
            GuiaRecolhimentoFAEMA grf = new GuiaRecolhimentoFAEMA();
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
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.Flush();
            Response.End();
        }

        private void GeraBoletoVisaComAR()
        {
            List<MemoryStream> lista = new List<MemoryStream>();
            var mem = new MemoryStream();
            FEESC.Report.Siatu.Boleto.Boleto Boleto = new FEESC.Report.Siatu.Boleto.Boleto();
            Boleto.CadastrosParcelamento = (string)Session["Cadastros"];
            Boleto.InformacoesParcelamento = null;
            Boleto.Imagem = (byte[])Session["ImagemBoleto"];
            Boleto.Parcelas = (string)Session["ParcelaSelecionada"];
            Boleto.GeraBoleto((TributoCDL)Session["TributoBoleto"], (LancamentoCDL)Session["LancamentoBoleto"], (DocArrecadacaoCDL)Session["DocBoleto"], false, null);
            var boletoArq = new MemoryStream();
            Boleto.ExportToPdf(boletoArq);
            lista.Add(boletoArq);

            var auto = Singleton<VsAutoImposicaoPenalidadeBLL>.Instance.SelectByKey(Convert.ToInt32(Session["IdAutoPenalidade"]));
            FEESC.Report.Visa.Auto_de_penalidade.AutoPenalidade autoPdf = new FEESC.Report.Visa.Auto_de_penalidade.AutoPenalidade();
            autoPdf.autoImp = auto;
            autoPdf.CarregaDados();
            var autoDoc = new MemoryStream();
            autoPdf.ExportToPdf(autoDoc);
            lista.Add(autoDoc);

            var pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(Convert.ToInt32(Session["IdPessoa"]));
            arAvisoDeRecebimento Ar = new arAvisoDeRecebimento();
            Ar.Endereco = pessoa.EnderecoCorrespondencia != null ? pessoa.EnderecoCorrespondencia : pessoa.EnderecoFisico;
            Ar.Pessoa = pessoa;
            Ar.NumeroNotificao = Session["NumeroInfracao"].ToString();
            RemetenteAr remetente = new RemetenteAr();
            remetente.Bairro = "CENTRO";
            remetente.Cep = "89015-000";
            remetente.Cidade = "BLUMENAU";
            remetente.Uf = "SC";
            remetente.Secretaria = "SEMUS - VIGILÂNCIA SANITÁRIA";
            remetente.Numero = 92;
            remetente.NomeRemetente = "MARCELO ROEPCKE";
            remetente.Logradouro = "RUA ALWIN SCHRADER";
            remetente.Complemento = "";
            Ar.EnderecoRemetente = remetente;
            var arDoc = new MemoryStream();
            Ar.ExportToPdf(arDoc);
            lista.Add(arDoc);

            mem = ImpressoesVISA.MergePdfs(lista);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Documentos.pdf");
            Response.AddHeader("Content-Length", rel.Length + "");
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();
        }

        private void geraBoleto()
        {
            FEESC.Report.Siatu.Boleto.Boleto Boleto = new FEESC.Report.Siatu.Boleto.Boleto();
            Boleto.CadastrosParcelamento = (string)Session["Cadastros"];
            Boleto.InformacoesParcelamento = null;
            Boleto.Imagem = (byte[])Session["ImagemBoleto"];
            Boleto.Parcelas = (string)Session["ParcelaSelecionada"];
            Boleto.GeraBoleto((TributoCDL)Session["TributoBoleto"], (LancamentoCDL)Session["LancamentoBoleto"], (DocArrecadacaoCDL)Session["DocBoleto"], false, null);

            MemoryStream mem = new MemoryStream();
            Boleto.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();
        }

        private void geraGuiaRecolhimento()
        {
            GuiaRecolhimento gr = new GuiaRecolhimento();
            DocArrecadacaoCDL da = (DocArrecadacaoCDL)Session["DocBoleto"];
            LancamentoCDL lancamento = Session["LancamentoBoleto"] as LancamentoCDL;
            gr.Carne = Singleton<ViLancamentoCarneBLL>.Instance.RetornaLancamentoCarnePorIdLancamento(lancamento.Id);
            gr.Parcelas = Singleton<ParcelaDocArrecadacaoBLL>.Instance.retornaParcelasDocArrecadacao(da.Id);
            gr.IdTributo = (Session["TributoBoleto"] as TributoCDL).Id;

            gr.Boleto_CadastrosParcelamento = (Session["Cadastros"] as string);
            gr.Boleto_DocArrecadacao = (DocArrecadacaoCDL)Session["DocBoleto"];
            gr.Boleto_Imagem = (Session["ImagemBoleto"] as byte[]);
            gr.Boleto_Lancamento = (Session["LancamentoBoleto"] as LancamentoCDL);
            gr.Titulo = (Session["TituloGuia"] as string);
            gr.Boleto_Parcelas = (Session["ParcelaSelecionada"] as string);

            gr.GerarRelatorio();

            MemoryStream mem = new MemoryStream();
            gr.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();
        }

        private void geraGuiaRecolhimentoISS()
        {
            GuiaRecolhimentoISSHomolog gr = new GuiaRecolhimentoISSHomolog();
            DocArrecadacaoCDL da = (DocArrecadacaoCDL)Session["DocBoleto"];
            LancamentoCDL lancamento = Session["LancamentoBoleto"] as LancamentoCDL;
            int idCarne = (int)Session["idParcelamentoISS"];
            gr.Carne = Singleton<ViLancamentoCarneBLL>.Instance.RetornaLancamentoCarnePorIdLancamentoIdCarne(lancamento.Id, idCarne);
            gr.Parcelas = Singleton<ParcelaDocArrecadacaoBLL>.Instance.retornaParcelasDocArrecadacao(da.Id);
            gr.IdTributo = (Session["TributoBoleto"] as TributoCDL).Id;

            gr.Boleto_CadastrosParcelamento = (Session["Cadastros"] as string);
            gr.Boleto_DocArrecadacao = (DocArrecadacaoCDL)Session["DocBoleto"];
            gr.Boleto_Imagem = (Session["ImagemBoleto"] as byte[]);
            gr.Boleto_Lancamento = (Session["LancamentoBoleto"] as LancamentoCDL);
            gr.Titulo = (Session["TituloGuia"] as string);
            gr.Boleto_Parcelas = (Session["ParcelaSelecionada"] as string);

            gr.GerarRelatorio();

            MemoryStream mem = new MemoryStream();
            gr.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();
        }

        private void GeraContribuicaoBatalhao()
        {
            ContribuicaoBatalhao cb = new ContribuicaoBatalhao();
            DocArrecadacaoCDL da = (DocArrecadacaoCDL)Session["DocBoleto"];
            LancamentoCDL lancamento = Session["LancamentoBoleto"] as LancamentoCDL;
            cb.IdTributo = (Session["TributoBoleto"] as TributoCDL).Id;

            cb.Boleto_CadastrosParcelamento = (Session["Cadastros"] as string);
            cb.Boleto_DocArrecadacao = (DocArrecadacaoCDL)Session["DocBoleto"];
            cb.Boleto_Imagem = (Session["ImagemBoleto"] as byte[]);
            cb.Boleto_Lancamento = (Session["LancamentoBoleto"] as LancamentoCDL);
            cb.Boleto_Parcelas = (Session["ParcelaSelecionada"] as string);
            cb.Titulo = (Session["TituloGuia"] as string);
            cb.ListaLancamentos = Session["LancamentosGuia"] as List<DaParcelamentoCDL.Lancamento>;

            cb.GerarRelatorio();

            MemoryStream mem = new MemoryStream();
            cb.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Contribuição_do_10º_BPM.pdf");
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();
        }

        private void geraGuiaRecolhimentoDA()
        {
            GuiaRecolhimentoGuia gr = new GuiaRecolhimentoGuia();
            DocArrecadacaoCDL da = (DocArrecadacaoCDL)Session["DocBoleto"];
            LancamentoCDL lancamento = Session["LancamentoBoleto"] as LancamentoCDL;
            gr.IdTributo = (Session["TributoBoleto"] as TributoCDL).Id;

            gr.Boleto_CadastrosParcelamento = (Session["Cadastros"] as string);
            gr.Boleto_DocArrecadacao = (DocArrecadacaoCDL)Session["DocBoleto"];
            gr.Boleto_Imagem = (Session["ImagemBoleto"] as byte[]);
            gr.Boleto_Lancamento = (Session["LancamentoBoleto"] as LancamentoCDL);
            gr.Boleto_Parcelas = (Session["ParcelaSelecionada"] as string);
            gr.Titulo = (Session["TituloGuia"] as string);
            gr.ListaLancamentos = Session["LancamentosGuia"] as List<DaParcelamentoCDL.Lancamento>;

            gr.GerarRelatorio();

            MemoryStream mem = new MemoryStream();
            gr.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();
        }

        private void geraParcelaDA()
        {
            InformacoesBoleto relBoleto = new InformacoesBoleto(Session["LancamentoBoleto"] as LancamentoCDL,
                                                                   (DocArrecadacaoCDL)Session["DocBoleto"],
                                                                    (DaParcelamentoCDL)Session["ParcelamentoBoleto"],
                                                                    1, true, (string)Session["ListaExercicios"]);
            relBoleto.LogoBanco = (Session["ImagemBoleto"] as byte[]);

            MemoryStream mem = new MemoryStream();
            relBoleto.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();
        }
    }
}