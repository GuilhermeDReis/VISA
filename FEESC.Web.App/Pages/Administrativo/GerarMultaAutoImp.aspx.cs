using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace Visa.Pages.Administrativo
{
    public partial class GerarMultaAutoImp : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void cbpProcesso_Load(object sender, EventArgs e)
        {
            var processoId = Convert.ToInt32(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idProcesso"].ToString()));
            var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(processoId);
            var pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(processo.IdPessoa);
            var auto = Singleton<VsAutoImposicaoPenalidadeBLL>.Instance.RetornaAutoPorIdProcessoAdm(processoId);
            lbNome.Text = pessoa.Nome;
            lbCmc.Text = pessoa.Cmc != null ? pessoa.Cmc.ToString() : "";
            lbCpfCnpj.Text = pessoa.CpfCnpj.Length == 11 ? string.Format(@"{0:000\.000\.000\-00}", long.Parse(pessoa.CpfCnpj.ToString())) : string.Format(@"{0:00\.000\.000\/0000\-00}", long.Parse(pessoa.CpfCnpj.ToString()));
            lbEndereco.Text = Singleton<PessoaBLL>.Instance.MontaEndereco(pessoa);
            lbNumAuto.Text = auto.NumeroAutoInfracao;
            lbData.Text = string.Format("{0:dd/MM/yyyy}", auto.Data);
            lbDispLegal.Text = auto.DispositivoLegal.Descricao;
            lbFiscalCiente.Text = auto.FiscalCiencia.Usuario.Nome;
            lbTipoPenalidade.Text = auto.PenalidadeTipo.Descricao;
            lbObs.Text = auto.Descricao;
        }

        protected void cbGerarMulta_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var trans = Singleton<ProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var processoId = Convert.ToInt32(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idProcesso"].ToString()));
                var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(processoId);
                var pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(processo.IdPessoa);
                var auto = Singleton<VsAutoImposicaoPenalidadeBLL>.Instance.RetornaAutoPorIdProcessoAdm(processoId);
                ;
                if (auto.Multa != null)
                {
                    Master.ApresentarAvisoCallback("Já existe uma multa gerada para o auto em questão.", cbpProcesso);
                    trans.Rollback();
                    return;
                }
                var multa = new MultaCDL();
                multa.NumeroMulta = Convert.ToInt32(tbNumero.Value);
                multa.DataEmissao = dtVencimento.Date;
                multa.MultaNivel = Singleton<MultaNivelBLL>.Instance.SelectByKey(Convert.ToInt32(cbNivelMulta.Value));
                multa.Pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(pessoa.Id);
                multa.Observacao = memoObs.Text;
                multa.Valor = Singleton<UfirBLL>.Instance.ConverteRealParaUfir(Convert.ToDouble(seValorMulta.Value), DateTime.Now.Year);
                multa.Exercicio = processo.Exercicio;

                if (pessoa.EnderecoFisico != null)
                    multa.Endereco = Singleton<ViEnderecoBLL>.Instance.SelectByKey(pessoa.EnderecoFisico.Id);
                else if (pessoa.EnderecoCorrespondencia != null)
                    multa.Endereco = Singleton<ViEnderecoBLL>.Instance.SelectByKey(pessoa.EnderecoCorrespondencia.Id);
                else
                {
                    Master.MostrarAvisoCallback("Atenção, esta pessoa não possui nenhum endereço cadastrado.", cbGerarMulta);
                    trans.Rollback();
                    return;
                }

                multa.Fiscais = Singleton<FiscaisBLL>.Instance.SelectByKey(4);
                multa.IdLancamentoSituacaoMotivo = 1;
                Singleton<MultaBLL>.Instance.Insert(multa);

                auto.Multa = multa;
                Singleton<VsAutoImposicaoPenalidadeBLL>.Instance.Update(auto);

                var idLancamento = Singleton<LancamentoVisaBLL>.Instance.GerLancamentoProcessoAdm(
                                            Singleton<UfirBLL>.Instance.ConverteRealParaUfir(Convert.ToDouble(seValorMulta.Value), DateTime.Now.Year),
                                            processo.Id,
                                            string.Format("Lançamento referente ao processo {0}/{1}", processo.Numero, processo.Exercicio),
                                            trans,
                                            Convert.ToInt32(processo.Exercicio));

                var lancamento = Singleton<LancamentoSiatuBLL>.Instance.SelectByKey(idLancamento);

                lancamento.IdMulta = multa.Id;

                Singleton<LancamentoSiatuBLL>.Instance.Update(lancamento);

                int idGuia = Singleton<DocArrecadacaoBLL>.Instance.InseriGuia(DateTime.Now.AddDays(30),
                    DateTime.Now.Date,
                    "EMISSÃO DE " + lancamento.Tributo.Sigla,
                    0,
                    trans);

                Singleton<DocArrecadacaoBLL>.Instance.InseriGuiaLancamento(
                    idGuia,
                    100,
                    lancamento.ValorLancamento,
                    0, 0, 0, 0,
                    lancamento.ValorLancamento,
                    0,
                    lancamento.Id,
                    trans);

                Singleton<DocArrecadacaoBLL>.Instance.AtualizaPercentualGuia(idGuia, trans);

                /*int idGuia = Singleton<DocArrecadacaoBLL>.Instance.InseriGuiaAndGuiaLancamento(
                    idLancamento.ToString(),
                    DateTime.Now.AddDays(30),
                    DateTime.Now,
                    "EMISSÃO DE " + lancamento.Tributo.Sigla,
                    0,
                    100,
                    lancamento.ValorLancamento,
                    0,
                    0,
                    0,
                    0,
                    lancamento.ValorLancamento,
                    0,
                    idLancamento,
                    trans);*/

                var idDocArrecadacaoGerado = Convert.ToInt32(
                        Singleton<DocArrecadacaoBLL>.Instance.GeraDocArrecadacaoGuia(
                                               "",
                                               DateTime.Now.AddDays(30),
                                               idGuia,
                                               lancamento.Tributo.Id,
                                               null,
                                               null,
                                               1,//modalidade
                                               "N",
                                               true,
                                               Convert.ToInt32(Singleton<SisUsuarioSiatuBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu),
                                               DocArrecadacaoOrigemCDL.ORIGEM_VISA,
                                               0,
                                               trans));
                trans.Commit();
                DocArrecadacaoCDL docArrecadacao = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(idDocArrecadacaoGerado);

                if (docArrecadacao != null)
                {
                    var lanc = new DaParcelamentoCDL.Lancamento();
                    lanc.IdLancamento = Convert.ToInt32(lancamento.Id);
                    lanc.Exercicio = Convert.ToInt32(lancamento.Exercicio);
                    lanc.PrincAtualizado = Convert.ToDecimal(DocArrecadacaoBLL.ToReal(lancamento.ValorLancamento, DateTime.Now));
                    lanc.Juros = 0;
                    lanc.Multa = 0;
                    lanc.Desconto = 0;
                    lanc.Data = lancamento.DataEmissao;
                    lanc.Total = Convert.ToDecimal(DocArrecadacaoBLL.ToReal(lancamento.ValorLancamento, DateTime.Now));

                    var ListaLancamentos = new List<DaParcelamentoCDL.Lancamento>();
                    ListaLancamentos.Add(lanc);

                    ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(lancamento.Tributo, DateTime.Now.Year);
                    string lg = paransBanco.Banco.Sigla + ".JPG";
                    string s = Server.MapPath("~\\Images\\" + lg);

                    System.IO.FileStream fs = new System.IO.FileStream(s, FileMode.Open, FileAccess.Read);
                    BinaryReader sr = new BinaryReader(fs);
                    byte[] logo = sr.ReadBytes(int.Parse(fs.Length.ToString()));

                    Session["ImagemBoleto"] = logo;
                    Session["LancamentoBoleto"] = Singleton<LancamentoBLL>.Instance.SelectByKey(lancamento.Id);
                    Session["LancamentosGuia"] = ListaLancamentos;
                    Session["TributoBoleto"] = lancamento.Tributo;
                    Session["DocBoleto"] = docArrecadacao;
                    Session["ParcelamentoBoleto"] = null;
                    Session["ParcelaSelecionada"] = "1";
                    Session["tipoDocumento"] = "boleto_visa_pas";
                    Session["TituloGuia"] = "GUIA DE RECOLHIMENTO";
                    Session["IdPessoa"] = auto.Pessoa.Id;
                    Session["NumeroInfracao"] = auto.NumeroAutoInfracao.ToString();
                    Session["IdAutoPenalidade"] = auto.Id.ToString();


                    ASPxWebControl.RedirectOnCallback("~/Pages/Administrativo/EmissaoBoleto.aspx");
                }
                Master.ApresentarAvisoCallback("Multa gerada com sucesso.", cbGerarMulta);
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex);
                Master.ApresentarAvisoCallback("Ocorreu um erro ao gerar multa. Token: " + token.Token, cbGerarMulta);
                trans.Rollback();
            }
        }

        protected void memoObs_Init(object sender, EventArgs e)
        {
            var processoId = Convert.ToInt32(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idProcesso"].ToString()));
            var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(processoId);
            memoObs.Text = "Julgamento do processo administrativo sanitário " + processo.Numero + "/" + processo.Exercicio;
        }

        protected void cbpMulta_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            var processoId = Convert.ToInt32(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idProcesso"].ToString()));
            var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(processoId);
            if (String.IsNullOrEmpty(cbNivelMulta.Value.ToString()))
                return;

            var nivelMulta = Singleton<MultaNivelBLL>.Instance.SelectByKey(Convert.ToInt32(cbNivelMulta.Value));

            if (nivelMulta == null)
                return;

            lbExercicio.Text = processo.Exercicio.ToString();
            seValorMulta.MaxValue = Convert.ToDecimal(Singleton<UfirBLL>.Instance.ConverteUfirParaReal(Convert.ToDouble(nivelMulta.ValorFinal), processo.Exercicio));
            seValorMulta.MinValue = Convert.ToDecimal(Singleton<UfirBLL>.Instance.ConverteUfirParaReal(Convert.ToDouble(nivelMulta.ValorInicial), processo.Exercicio));
            seValorMulta.Value = seValorMulta.MinValue;
            lbValores.Text = "Valor da multa de R$" + seValorMulta.MinValue + " até R$" + seValorMulta.MaxValue;
        }
    }
}