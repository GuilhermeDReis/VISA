using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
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
    public partial class AutoImposicaoConsulta : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(tbProcesso.Text) && !processoValido(tbProcesso.Text))
            {
                gvAutos.DataSource = odsAutosPadrao;
            }
            else if (processoValidoComMsg(tbProcesso.Text, gvAutos))
            {
                gvAutos.DataSource = odsAuto;
            }
            gvAutos.DataBind();
        }

        protected void odsAuto_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (!String.IsNullOrEmpty(tbProcesso.Text) && processoValido(tbProcesso.Text))
            {
                var proc = tbProcesso.Text.Split('/');
                var processoVisa = Singleton<ProcessoBLL>.Instance.RetornaProcessoDeAutoImpVisaPorExercENum(Convert.ToInt32(proc[0]), Convert.ToInt32(proc[1]));
                //odsAuto.SelectMethod = "RetornaAutoPorIdProcessoAdm";
                //Parameter p1 = new Parameter("idProcesso", TypeCode.Int32);
                //odsAuto.SelectParameters.Add(p1);
                if (processoVisa == null)
                {
                    e.Cancel = true;
                    return;
                }
                e.InputParameters["idProcesso"] = processoVisa.Id;
            }
        }

        bool processoValidoComMsg(string processo, ASPxWebControl sender)
        {
            if (String.IsNullOrEmpty(processo) || !processo.Contains('/'))
            {
                Master.ApresentarAvisoCallback("Processo inválido. Digite um processo válido no formato número/exercício.", sender);
                return false;
            }
            var proc = processo.Split('/');
            int teste;
            if (String.IsNullOrEmpty(proc[0]) || String.IsNullOrEmpty(proc[1]) || !Int32.TryParse(proc[0], out teste) || !Int32.TryParse(proc[1], out teste))
            {
                Master.ApresentarAvisoCallback("Processo inválido. Digite um processo válido no formato número/exercício.", sender);
                return false;
            }

            var processoVisa = Singleton<ProcessoBLL>.Instance.SelectByNumeroExercicio(Convert.ToInt32(proc[0]), Convert.ToInt32(proc[1]));
            if (processoVisa == null)
            {
                Master.ApresentarAvisoCallback("Processo não encontrado.", sender);
                return false;
            }

            return true;
        }

        bool processoValido(string processo)
        {
            if (String.IsNullOrEmpty(processo) || !processo.Contains('/'))
            {
                return false;
            }
            var proc = processo.Split('/');
            int teste;
            if (String.IsNullOrEmpty(proc[0]) || String.IsNullOrEmpty(proc[1]) || !Int32.TryParse(proc[0], out teste) || !Int32.TryParse(proc[1], out teste))
            {
                return false;
            }

            var processoVisa = Singleton<ProcessoBLL>.Instance.SelectByNumeroExercicio(Convert.ToInt32(proc[0]), Convert.ToInt32(proc[1]));
            if (processoVisa == null)
            {
                return false;
            }

            return true;
        }

        protected void gvAutos_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            //if (String.IsNullOrEmpty(tbProcesso.Text) && !processoValido(tbProcesso.Text))
            //{
            //    gvAutos.DataSource = odsAutosPadrao;
            //}
            //else if (processoValidoComMsg(tbProcesso.Text, gvAutos))
            //{
            //    gvAutos.DataSource = odsAuto;
            //}
            gvAutos.DataBind();
        }

        protected void gvAutos_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            var procId = e.GetListSourceFieldValue(e.ListSourceRowIndex, "ProcessoAdministrativo.Id");
            var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(procId);
            if (processo == null)
                return;
            var pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(processo.IdPessoa);
            var auto = Singleton<VsAutoImposicaoPenalidadeBLL>.Instance.SelectByKey(e.GetListSourceFieldValue(e.ListSourceRowIndex, "Id"));
            switch (e.Column.FieldName)
            {
                case "ProcessoNum": e.Value = processo.ToString();
                    break;
                case "CpfCnpj": e.Value = pessoa.CpfCnpj;
                    break;
                case "PessoaNome": e.Value = pessoa.Nome;
                    break;
                case "Cmc": e.Value = pessoa.Cmc;
                    break;
                case "TemMulta": e.Value = auto.Multa != null;
                    break;
            }
        }

        protected void cbEmitirMulta_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (!String.IsNullOrEmpty(e.Parameter.ToString()))
            {
                var auto = Singleton<VsAutoImposicaoPenalidadeBLL>.Instance.RetornaAutoPorIdProcessoAdm(Convert.ToInt32(e.Parameter));
                if (auto.Multa == null)
                    cbEmitirMulta.JSProperties["cpNewWindowUrl"] = Singleton<ClassUCrypt>.Instance.Encrypt(e.Parameter.ToString());
                else
                {
                    cbEmitirMulta.JSProperties["cpNewWindowUrl"] = null;
                    Master.ApresentarAvisoCallback("Este Auto de imposição de penalidade já tem uma multa.", cbEmitirMulta);
                }
            }
            else
                cbEmitirMulta.JSProperties["cpNewWindowUrl"] = null;
        }

        protected void cbImprimir_Callback(object source, CallbackEventArgs e)
        {
            if (String.IsNullOrWhiteSpace(e.Parameter.ToString()))
                return;

            int idAutoImposicao = Convert.ToInt32(gvAutos.GetRowValues(Convert.ToInt32(e.Parameter.ToString()), "Id"));
            var autoImposicao = Singleton<VsAutoImposicaoPenalidadeBLL>.Instance.SelectByKey(idAutoImposicao);
            if (autoImposicao == null || autoImposicao.Multa == null)
                return;
            LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.RetornaLancamentoPorIdMulta(autoImposicao.Multa.Id);

            int idGuia = lancamento.GuiaLancamento.FirstOrDefault(x => x.VlrTotal == lancamento.ValorLancamentoUfir).Guia.Id;

            var trans = Singleton<ProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            DocArrecadacaoCDL docArrecadacao = null;
            try
            {
                int idDocArrecadacaoGerado = ObterIdArrecadacaoGuia(lancamento, idGuia, trans);
                docArrecadacao = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(idDocArrecadacaoGerado);

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
            }

            if (docArrecadacao != null)
            {
                EmitirBoletoMulta(autoImposicao, lancamento, docArrecadacao);
            }
        }

        protected void cbImpAuto_Callback(object source, CallbackEventArgs e)
        {
            Session["IdAutoPenalidade"] = e.Parameter.ToString();
            ASPxWebControl.RedirectOnCallback("~/Pages/Administrativo/EmitirAutoPenalidade.aspx");
        }

        protected void cbImprimirDesconto_Callback(object source, CallbackEventArgs e)
        {
            if (String.IsNullOrWhiteSpace(e.Parameter.ToString()))
                return;
            int idAutoImposicao = Convert.ToInt32(gvAutos.GetRowValues(Convert.ToInt32(e.Parameter.ToString()), "Id"));
            var autoImposicao = Singleton<VsAutoImposicaoPenalidadeBLL>.Instance.SelectByKey(idAutoImposicao);
            if (autoImposicao == null || autoImposicao.Multa == null)
                return;
            LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.RetornaLancamentoPorIdMulta(autoImposicao.Multa.Id);

            double valorDesconto = lancamento.ValorLancamentoUfir * .2;
            double valorLancamentoDescontado = lancamento.ValorLancamentoUfir - valorDesconto;
            GuiaLancamentoCDL guiaLancamento = lancamento.GuiaLancamento.FirstOrDefault(x => x.VlrTotal == valorLancamentoDescontado);
            int idGuia = -1;
            if (guiaLancamento != null)
            {
                idGuia = guiaLancamento.Guia.Id;
            }
            DocArrecadacaoCDL docArrecadacao = null;
            var trans = Singleton<ProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                if (idGuia == -1)
                {
                    idGuia =
                        Singleton<DocArrecadacaoBLL>.Instance.InseriGuia(DateTime.Now.AddDays(30),
                                                                        DateTime.Now.Date,
                                                                        "EMISSÃO DE " + lancamento.Tributo.Sigla,
                                                                        0,
                                                                        trans);
                    Singleton<DocArrecadacaoBLL>.Instance.InseriGuiaLancamento(
                                                                    idGuia,
                                                                    100,
                                                                    lancamento.ValorLancamentoUfir,
                                                                    0, 0, 0, valorDesconto,
                                                                    valorLancamentoDescontado,
                                                                    0,
                                                                    lancamento.Id,
                                                                    trans);
                }
                Singleton<DocArrecadacaoBLL>.Instance.AtualizaPercentualGuia(idGuia, trans);
                int idDocArrecadacaoGerado = ObterIdArrecadacaoGuia(lancamento, idGuia, trans);
                docArrecadacao = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(idDocArrecadacaoGerado);
                trans.Commit();
            }
            catch
            {
                trans.Rollback();
            }
            if (docArrecadacao != null)
            {
                EmitirBoletoMulta(autoImposicao, lancamento, docArrecadacao, Convert.ToDecimal(valorDesconto));
            }
        }

        private static int ObterIdArrecadacaoGuia(LancamentoCDL lancamento, int idGuia, NHibernate.ITransaction trans)
        {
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
            return idDocArrecadacaoGerado;
        }

        private void EmitirBoletoMulta(FEESC.Model.CDL.Visa.VsAutoImposicaoPenalidadeCDL auto,
            LancamentoCDL lancamento,
            DocArrecadacaoCDL docArrecadacao,
            decimal descontoBoleto = 0,
            decimal jurosBoleto = 0,
            decimal multaBoleto = 0)
        {
            var lanc = new DaParcelamentoCDL.Lancamento();
            lanc.IdLancamento = Convert.ToInt32(lancamento.Id);
            lanc.Exercicio = Convert.ToInt32(lancamento.Exercicio);
            lanc.PrincAtualizado = Convert.ToDecimal(lancamento.ValorLancamento);
            lanc.Juros = jurosBoleto;
            lanc.Multa = multaBoleto;
            lanc.Desconto = descontoBoleto;
            lanc.Data = lancamento.DataEmissao;
            lanc.Total = Convert.ToDecimal(lancamento.ValorLancamento);

            var ListaLancamentos = new List<DaParcelamentoCDL.Lancamento>();
            ListaLancamentos.Add(lanc);

            ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(lancamento.Tributo, DateTime.Now.Year);
            string nomeLogoBanco = paransBanco.Banco.Sigla + ".JPG";
            string caminhoLogoBanco = Server.MapPath("~\\Images\\" + nomeLogoBanco);

            System.IO.FileStream fsLogoBanco = new System.IO.FileStream(caminhoLogoBanco, FileMode.Open, FileAccess.Read);
            BinaryReader binaryReader = new BinaryReader(fsLogoBanco);
            byte[] bytesLogoBanco = binaryReader.ReadBytes(int.Parse(fsLogoBanco.Length.ToString()));

            Session["ImagemBoleto"] = bytesLogoBanco;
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
    }
}