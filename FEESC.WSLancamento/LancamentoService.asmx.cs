using CodigoDeBarras;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Framework.DAL;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using LancamentoService.Servico;
using NHibernate;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.Services;
using FEESC.Report.Visa.GuiaRecolhimento;
using DevExpress.Data;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using System.ComponentModel;


namespace FEESC.WSLancamento
{
    /// <summary>
    /// Summary description for Service1
    /// </summary>
    [WebService(Namespace = "feesc.org.br")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class LancamentoService : System.Web.Services.WebService
    {

        /// <summary>
        /// Gera Lancamento, LancamentoComponenteVisa, Carne e CarneLancamento
        /// </summary>
        /// <param name="valorLancamento"></param>
        /// <param name="idPessoa"></param>
        /// <param name="idProcesso"></param>
        /// <returns></returns>
        /// 

        private void AlteraSituacaoLancamento(int idLancamento)
        {
            var lancamento = Singleton<LancamentoSiatuBLL>.Instance.SelectByKey(idLancamento);

            lancamento.LancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(2);// Inativo
            lancamento.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(4);// Cancelado

            Singleton<LancamentoSiatuBLL>.Instance.Update(lancamento);
        }

        private void InsereLancOcorrencia(int idLancamento, string inicio, string fim, string observacao)
        {
            var lancOcorrencia = new LancamentoOcorrenciaCDL();

            lancOcorrencia.DataOcorrencia = DateTime.Now;
            lancOcorrencia.DataInicio = Convert.ToDateTime(inicio);
            lancOcorrencia.Observacoes = observacao;
            lancOcorrencia.DataFim = Convert.ToDateTime(fim);
            lancOcorrencia.Lancamento = Singleton<LancamentoSiatuBLL>.Instance.SelectByKey(idLancamento);
            lancOcorrencia.LancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(lancOcorrencia.Lancamento.LancamentoSituacao.Id);
            lancOcorrencia.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(lancOcorrencia.Lancamento.LancamentoSituacaoMotivo.Id);

            UsuarioCDL usuario = Singleton<UsuarioBLL>.Instance.SelectByKey(118236);

            lancOcorrencia.Usuario = usuario;

            Singleton<LancamentoOcorrenciaBLL>.Instance.Insert(lancOcorrencia);
        }

        private void CancelaClassContabil(int idLancamento, ITransaction transaction)
        {
            Singleton<LancamentoBLL>.Instance.PrCancelaLancClassContabil(idLancamento, transaction);
            Singleton<LancamentoBLL>.Instance.PrCancelaClassContabil(idLancamento, transaction);
        }

        [WebMethod]
        public void CancelaLancamento(int idLancamento, string inicio, string fim, string observacao)
        {

            using (var session = ConnectionFactory.Instance().Session.OpenSession())
            {
                ITransaction trans = session.BeginTransaction();

                try
                {
                    AlteraSituacaoLancamento(idLancamento);
                    InsereLancOcorrencia(idLancamento, inicio, fim, observacao);
                    CancelaClassContabil(idLancamento, trans);

                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    var tk = Global.Log(ex);
                }
            }
        }

        [WebMethod]
        public int GerarLancamento(double valorLancamentoEmReais, int idPessoa, int idProcesso = 0, string pdataVencimento = "")
        {
            Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();

            var idLancamento = 0;

            ITransaction trans = Singleton<LancamentoBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                DateTime dataVencimento = DocArrecadacaoBLL.NextDiaUtil(DateTime.Now.AddDays(30));

                if (!pdataVencimento.Equals(""))
                    dataVencimento = DateTime.Parse(pdataVencimento);

                int idTributo = (int)Tributo.VigilanciaSanitaria; //de início será gerado somente para tributo alvara vigilancia sanitaria(89).

                var valorLancamentoEmUFIR = Convert.ToDouble(DocArrecadacaoBLL.ToUfir(valorLancamentoEmReais, DateTime.Now));

                //idLancamento = GerarLancamentos(valorLancamentoEmUFIR, idPessoa, idTributo,trans, 0, dataVencimento.ToString());

                idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                                                                           DateTime.Now.Date,
                                                                           DateTime.Now.Date.Year,
                                                                           valorLancamentoEmUFIR,
                                                                           idPessoa,
                                                                           idProcesso,
                                                                           idTributo,
                                                                           trans);

                //GeraLancamentoComponenteVisa(idLancamento, valorLancamentoEmUFIR, trans);
                Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                   idLancamento,
                   valorLancamentoEmUFIR,
                   100,
                   "Alvará - VIGILANCIA SANITARIA",
                   2678, //classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
                   trans);

                InserirCarneECarneLancamento(idLancamento, dataVencimento, DateTime.Now, "Alvará Vigilancia Sanitária", valorLancamentoEmUFIR, trans);

                trans.Commit();

            }
            catch (Exception ex)
            {
                trans.Rollback();

                var token = Global.Log(ex).Token;

                throw new InvalidOperationException(string.Format("Ocorreu um erro inesperado, por favor entre em contato com o suporte informado o código de erro {0}.", token));
            }
            
            return idLancamento;

        }
        
        [WebMethod]
        public LancamentoSerial lancamento(int idLancamento)
        {
            var lancamento = Singleton<LancamentoBLL>.Instance.RetornaConsultaLancamento(idLancamento);
            LancamentoSerial dadosLancamento = new LancamentoSerial();
            dadosLancamento.Id = lancamento.Id;
            dadosLancamento.Id_Situacao = lancamento.LancamentoSituacao.Id;
            dadosLancamento.Situacao = lancamento.LancamentoSituacao.Descricao;
            dadosLancamento.Id_Motivo = lancamento.LancamentoSituacaoMotivo.Id;
            dadosLancamento.Motivo = lancamento.LancamentoSituacaoMotivo.Descricao;
            return dadosLancamento;
        }
        [Serializable]
        public class LancamentoSerial
        {
            public int Id { get; set; }
            public int Id_Motivo { get; set; }
            public string Motivo { get; set; }
            public int Id_Situacao { get; set; }
            public string Situacao { get; set; }
        }

        /// <summary>
        /// Retorna uma string em formato base64 do boleto
        /// </summary>
        /// <param name="idLancamento"></param>
        /// <returns></returns>
        /// 

        private void InsereNumeroProcVisaNoLanc(int idLancamento, string NumeroProcesso)
        {

            LancamentoSiatuCDL lanc = Singleton<LancamentoSiatuBLL>.Instance.SelectByKey(idLancamento);
            lanc.Numero_Processo_Visa = NumeroProcesso;
            Singleton<LancamentoSiatuBLL>.Instance.Update(lanc);

        }

        [WebMethod]
        public ArmazenaBoletoVisaCDL GerarBoletoProcessoBase64(int idLancamento, string NumeroProcesso)
        {
            try
            {
                AumentaTempo();
                var lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);

                InsereNumeroProcVisaNoLanc(idLancamento, NumeroProcesso);

                var docArrecadacao = CriaDocArrecadacao(lancamento, "Emissao Alvará Sanitario.");

                var ListaLancamentos = GeraParcelamentoVisa(lancamento, docArrecadacao);

                return GerarBoleto(lancamento, docArrecadacao, RetornarLogoBanco(lancamento), ListaLancamentos, NumeroProcesso);
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex).Token;

                throw new InvalidOperationException(string.Format("Ocorreu um erro inesperado, por favor entre em contato com o suporte informado o código de erro {0}.", token));
            }
        }

        [WebMethod]
        public ArmazenaBoletoVisaCDL GerarBoletoBase64(int idLancamento)
        {
            try
            {
                AumentaTempo();
                var lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);

                var docArrecadacao = CriaDocArrecadacao(lancamento, "Emissao Alvará Sanitario.");

                var ListaLancamentos = GeraParcelamentoVisa(lancamento, docArrecadacao);

                return GerarBoleto(lancamento, docArrecadacao, RetornarLogoBanco(lancamento), ListaLancamentos);
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex).Token;

                throw new InvalidOperationException(string.Format("Ocorreu um erro inesperado, por favor entre em contato com o suporte informado o código de erro {0}.", token));
            }
        }

        private byte[] RetornarLogoBanco(LancamentoCDL lancamento)
        {
            ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(lancamento.Tributo, DateTime.Now.Year);

            string lg = paransBanco.Banco.Sigla.Trim() + ".JPG";

            string s = Server.MapPath("~\\Images\\" + lg);

            System.IO.FileStream fs = new System.IO.FileStream(s, FileMode.Open, FileAccess.Read);

            BinaryReader sr = new BinaryReader(fs);

            return sr.ReadBytes(int.Parse(fs.Length.ToString()));
        }

        private ArmazenaBoletoVisaCDL GerarBoleto(LancamentoCDL lancamento, DocArrecadacaoCDL docArrecadacao, byte[] logo, IList<DaParcelamentoCDL.Lancamento> ListaLancamentos)
        {
            var grf = new GuiaRecolhimentoVISA();
            grf.IdTributo = lancamento.Tributo.Id;
            grf.Boleto_CadastrosParcelamento = null;
            grf.Boleto_DocArrecadacao = docArrecadacao;
            grf.Boleto_Imagem = logo;
            grf.Boleto_Lancamento = lancamento;
            grf.Boleto_Parcelas = "1";
            grf.Titulo = null;
            grf.ListaLancamentos = ListaLancamentos;

            grf.GerarRelatorio();

            MemoryStream mem = new MemoryStream();
            grf.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();

            ArmazenaBoletoVisaCDL guardaBoleto = new ArmazenaBoletoVisaCDL();
            guardaBoleto.IdLancamento = lancamento.Id;
            guardaBoleto.Boleto = ConverterBoletoEmBase64(rel);
            Singleton<ArmazenaBoletoVisaBLL>.Instance.Insert(guardaBoleto);

            return guardaBoleto;
        }

        private ArmazenaBoletoVisaCDL GerarBoleto(LancamentoCDL lancamento, DocArrecadacaoCDL docArrecadacao, byte[] logo, IList<DaParcelamentoCDL.Lancamento> ListaLancamentos, string numero_processo)
        {
            var grf = new GuiaRecolhimentoVISA();
            grf.IdTributo = lancamento.Tributo.Id;
            grf.Boleto_CadastrosParcelamento = null;
            grf.Boleto_DocArrecadacao = docArrecadacao;
            grf.Boleto_Imagem = logo;
            grf.Boleto_Lancamento = lancamento;
            grf.Boleto_Parcelas = "1";
            grf.Titulo = null;
            grf.ListaLancamentos = ListaLancamentos;
            grf.NumeroProcesso = numero_processo;

            grf.GerarRelatorio();

            MemoryStream mem = new MemoryStream();
            grf.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();

            ArmazenaBoletoVisaCDL guardaBoleto = new ArmazenaBoletoVisaCDL();
            guardaBoleto.IdLancamento = lancamento.Id;
            guardaBoleto.Boleto = ConverterBoletoEmBase64(rel);
            Singleton<ArmazenaBoletoVisaBLL>.Instance.Insert(guardaBoleto);

            return guardaBoleto;
        }


        [SettingsBindableAttribute(true)]
        public int Timeout { get; set; }
        private int AumentaTempo()
        {

            Timeout = 1500;
            return Timeout;
        }

        /// <summary>
        /// Este método será substituido por um serviço REST que será implementado no siatu(refatoração).
        /// </summary>
        /// <param name="valor"></param>
        /// <param name="idPessoa"></param>
        /// <param name="idTributo"></param>
        /// <param name="idProcesso"></param>
        /// <returns></returns>
        //public int GerarLancamentos(double valor, int idPessoa, int idTributo, ITransaction transc, int idProcesso = 0, string pdataVencimento = "")
        //{
        //    //Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();

        //    //ITransaction transc = ConnectionFactory.Instance().Session.GetCurrentSession().BeginTransaction();

        //    //try
        //    //{
        //        //int idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
        //        //                                                           DateTime.Now.Date,
        //        //                                                           DateTime.Now.Date.Year,
        //        //                                                           valor,
        //        //                                                           idPessoa,
        //        //                                                           idProcesso,
        //        //                                                           idTributo,
        //        //                                                           transc);

        //        ////transc.Commit();

        //        //return idLancamento;

        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    transc.Rollback();
        //    //    throw;
        //    //}
        //}

        //public void GeraLancamentoComponenteVisa(int idLancamento, double valor, ITransaction transc)
        //{
        //    Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();
        //    //ITransaction transc = ConnectionFactory.Instance().Session.GetCurrentSession().BeginTransaction();

        //    try
        //    {
        //        Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
        //            idLancamento,
        //            valor,
        //            100,
        //            "Alvará - VIGILANCIA SANITARIA",
        //            2678, //classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
        //            transc);

        //        transc.Commit();
        //    }
        //    catch (Exception ex)
        //    {
        //        transc.Rollback();
        //        throw;
        //    }
        //}

        public int InserirCarneECarneLancamento(int idLancamento, DateTime dataVencimento, DateTime dataGeracao, string obs, double valorPrincipal, ITransaction transc)
        {
            //Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();
            //ITransaction transc = ConnectionFactory.Instance().Session.GetCurrentSession().BeginTransaction();

            //try
            //{
                var carne = Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(
                                                                Convert.ToString(idLancamento),
                                                                dataVencimento,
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

            //    transc.Commit();

                return carne;
            //}
            //catch (Exception ex)
            //{
            //    transc.Rollback();
            //    throw;
            //}
        }

        private DocArrecadacaoCDL CriaDocArrecadacao(LancamentoCDL lancamento, string obs)
        {
            return Singleton<BoletoBLL>.Instance.CriaDocArrecadacao(
            lancamento,
            lancamento.Pessoa.Id,
            obs, // exemplo : "EMISSAO DE ALVARÁ SANITÁRIO".
            null, DocArrecadacaoOrigemCDL.ORIGEM_VISA);

        }

        private IList<DaParcelamentoCDL.Lancamento> GeraParcelamentoVisa(LancamentoCDL lancamento, DocArrecadacaoCDL docArrecadacao)
        {
            //CriaParcelamento(lista de parcelas)
            IList<DaParcelamentoCDL.Lancamento> ListaLancamentos = new List<DaParcelamentoCDL.Lancamento>();
            //Cria parcela para adicionar na lista de parcelas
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

            return ListaLancamentos;
        }

        private string ConverterBoletoEmBase64(byte[] boletoEmBytes)
        {
            return Convert.ToBase64String(boletoEmBytes);
        }

        private byte[] ConverterBoletoEmBytes(string boletoEmBase64)
        {
            return Convert.FromBase64String(boletoEmBase64);
        }
    }
}
