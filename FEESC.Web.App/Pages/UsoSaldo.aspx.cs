using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using NHibernate;
using FEESC.Framework.DynamicFactory.Mensagens;
using System.Text;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Siatu;

namespace Visa.Pages
{
    public partial class UsoSaldo : System.Web.UI.Page
    {
        private int idSolicitacao
        {
            set { ViewState["idSolicitacao"] = value; }
            get
            {
                if (ViewState["idSolicitacao"] == null)
                    ViewState["idSolicitacao"] = 0;
                return int.Parse(ViewState["idSolicitacao"].ToString());
            }
        }

        private StringBuilder mensagens
        {
            get;
            set;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.Params["id"] == null)
                    Response.Redirect("~/Default.aspx");
                else
                {
                    idSolicitacao = Convert.ToInt32(Request.Params["id"]);

                    VsSolicitacaoUsoSaldoCDL solicitacao =
                        Singleton<VsSolicitacaoUsoSaldoBLL>.Instance.SelectByKey(idSolicitacao);

                    comboSituacao.SelectedItem = comboSituacao.Items.FindByValue(((int)solicitacao.Status).ToString());
                    VsSaldoDevolucaoTaxaCDL saldo =
                        Singleton<VsSaldoDevolucaoTaxaBLL>.Instance.retornaSaldoPorPessoa(
                        solicitacao.AlvaraSanitario != null ? solicitacao.AlvaraSanitario.Pessoa.Id : solicitacao.LicencaTransporte.Pessoa.Id
                        );

                    if (saldo != null)
                        lblSaldo.Text = String.Format("{0:C}", saldo.Saldo);
                    else
                    {
                        Singleton<VsSaldoDevolucaoTaxaMovBLL>.Instance.lancamentoSaldo(335781, 150, 'C', "teste");
                        lblSaldo.Text = String.Format("{0:C}", 0);
                    }
                }
            }
        }

        protected void btGalvar_Click(object sender, EventArgs e)
        {
            mensagens = new StringBuilder();
            EnumStatusSolicitacaoUsoSaldo status = (EnumStatusSolicitacaoUsoSaldo)Convert.ToInt32(comboSituacao.SelectedItem.Value);

            if (status != EnumStatusSolicitacaoUsoSaldo.Pendente)
            {
                ITransaction trans = Singleton<VsSolicitacaoUsoSaldoBLL>.Instance.CurrentSession.BeginTransaction();
                VsSolicitacaoUsoSaldoCDL solicitacao =
                            Singleton<VsSolicitacaoUsoSaldoBLL>.Instance.SelectByKey(idSolicitacao);
                try
                {
                    bool usarSaldo = status == EnumStatusSolicitacaoUsoSaldo.Aprovado;

                    if (solicitacao.AlvaraSanitario != null)
                        lancamentoAlvaraSanitario(solicitacao.AlvaraSanitario, usarSaldo, trans);
                    else
                        lancamentoLicencaTransporte(solicitacao.LicencaTransporte, usarSaldo, trans);

                    Singleton<VsSolicitacaoUsoSaldoBLL>.Instance.informarParecer(
                    idSolicitacao,
                    memoParecer.Text,
                    status
                    );
                    trans.Commit();

                    lblResultado.Text = mensagens.ToString();
                    MultiView1.SetActiveView(ViewResultado);
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    DevExpressMessage.ShowMessage("Ocorreu um erro ao gravar o parecer.");
                }
            }
        }

        private void lancamentoAlvaraSanitario(AlvaraSanitarioCDL alvara, bool usarSaldo, ITransaction trans)
        {
            //calcula valor dos atos atuais
            IList<AlvaraSanitarioAtoCDL> atos = Singleton<AlvaraSanitarioAtoBLL>.Instance.SelectAlvarasSanitariosAtos(alvara.Id);
            double novoValor = calculaValorAtos(atos);

            //verificar o valor total pago
            IList<AlvaraSanitarioLancamentoCDL> lista =
                Singleton<AlvaraSanitarioLancamentoBLL>.Instance.GetLancamentosAlvaraPago(alvara.Id);

            double valorPago = 0;
            if (lista != null)
            {
                foreach (var l in lista)
                {
                    if (l.Lancamento.Tributo.Id != 21)
                        valorPago += l.Lancamento.ValorLancamentoUfir;
                }
            }

            double valorPendente;
            if (valorPago > 0)
                valorPendente = valorPago - novoValor;
            else
                valorPendente = novoValor;

            VsSaldoDevolucaoTaxaCDL saldo =
                Singleton<VsSaldoDevolucaoTaxaBLL>.Instance.retornaSaldoPorPessoa(alvara.Pessoa.Id);

            double valorLancamento = valorPendente;
            double valorBaixa = 0;

            if (usarSaldo)
            {
                double saldoReal = Singleton<UfirBLL>.Instance.ConverteRealParaUfir(saldo.Saldo, alvara.Processo.Exercicio);
                if (saldoReal < valorPendente)
                {
                    valorLancamento = valorPendente - saldoReal;
                    valorBaixa = saldoReal;
                }
                else
                {
                    valorLancamento = 0;
                    valorBaixa = valorPendente;
                }
            }

            if (valorLancamento > 0)
            {
                TipoProcessoCDL tipoProcesso = alvara.TipoProcesso;
                string msg;
                int idLancamento = Singleton<LancamentoVisaBLL>.Instance.GeraLancamentoComplementarVisa(
                    valorLancamento,
                    tipoProcesso,
                    alvara.Processo.Id,
                    alvara.Pessoa.Id,
                    alvara,
                    trans,
                    out msg
                    );
            }

            if (valorBaixa > 0)
            {
                //da a baixa no saldo
                Singleton<VsSaldoDevolucaoTaxaMovBLL>.Instance.lancamentoSaldo(
                    alvara.Pessoa.Id,
                    Singleton<UfirBLL>.Instance.ConverteUfirParaReal(valorBaixa, alvara.Processo.Exercicio),
                    'D',
                    memoParecer.Text
                    );
            }
            mensagens.AppendLine(
                string.Format(
                    "O valor original da taxa do alvará é de {0:C}.", 
                    Singleton<UfirBLL>.Instance.ConverteUfirParaReal(
                        valorPendente, 
                        alvara.Processo.Exercicio
                        )
                    )
                );

            mensagens.AppendLine(
                String.Format(
                    "Foi abatido o valor de {0:C} da taxa, resultando em um lançamento no valor de {1:C}.", 
                    Singleton<UfirBLL>.Instance.ConverteUfirParaReal(
                        valorBaixa, 
                        alvara.Processo.Exercicio
                    ), 
                    Singleton<UfirBLL>.Instance.ConverteUfirParaReal(
                        valorLancamento, 
                        alvara.Processo.Exercicio
                    )
                )
            );
        }

        private void lancamentoLicencaTransporte(LicencaTransporteCDL licenca, bool usarSaldo, ITransaction trans)
        {
            //calcula valor dos atos atuais
            IList<LicencaTransporteAtoCDL> atos = Singleton<LicencaTransporteAtoBLL>.Instance.SelectLicencaTransporteAtos(licenca.Id);
            double novoValor = calculaValorAtos(atos);

            //verificar o valor total pago
            IList<AlvaraSanitarioLancamentoCDL> lista =
                Singleton<AlvaraSanitarioLancamentoBLL>.Instance.GetLancamentosAlvaraPago(licenca.Id);

            double valorPago = 0;
            if (lista != null)
            {
                foreach (var l in lista)
                {
                    if (l.Lancamento.Tributo.Id != 21)
                        valorPago += l.Lancamento.ValorLancamentoUfir;
                }
            }

            double valorPendente;
            if (valorPago > 0)
                valorPendente = valorPago - novoValor;
            else
                valorPendente = novoValor;

            VsSaldoDevolucaoTaxaCDL saldo =
                Singleton<VsSaldoDevolucaoTaxaBLL>.Instance.retornaSaldoPorPessoa(licenca.Pessoa.Id);

            double valorLancamento = valorPendente;
            double valorBaixa = 0;

            if (usarSaldo)
            {
                double saldoReal = Singleton<UfirBLL>.Instance.ConverteRealParaUfir(saldo.Saldo, licenca.Processo.Exercicio);
                if (saldoReal < valorPendente)
                {
                    valorLancamento = valorPendente - saldoReal;
                    valorBaixa = saldoReal;
                }
                else
                {
                    valorLancamento = 0;
                    valorBaixa = valorPendente;
                }
            }

            if (valorLancamento > 0)
            {
                TipoProcessoCDL tipoProcesso = licenca.TipoProcesso;
                string msg;
                Singleton<LancamentoVisaBLL>.Instance.GeraLancamentoComplementarLicencaTransporteVisa(
                    valorLancamento,
                    tipoProcesso,
                    licenca.Processo.Id,
                    licenca.Pessoa.Id,
                    licenca,
                    trans,
                    out msg
                    );
            }

            if (valorBaixa > 0)
            {
                //da a baixa no saldo
                Singleton<VsSaldoDevolucaoTaxaMovBLL>.Instance.lancamentoSaldo(
                    licenca.Pessoa.Id,
                    Singleton<UfirBLL>.Instance.ConverteUfirParaReal(valorBaixa, licenca.Processo.Exercicio),
                    'D',
                    memoParecer.Text
                    );
            }
            mensagens.AppendLine(
                string.Format(
                    "O valor original da taxa da licença de transporte é de {0:C}.",
                    Singleton<UfirBLL>.Instance.ConverteUfirParaReal(
                        valorPendente,
                        licenca.Processo.Exercicio
                        )
                    )
                );

            mensagens.AppendLine(
                String.Format(
                    "Foi abatido o valor de {0:C} da taxa, resultando em um lançamento no valor de {1:C}.",
                    Singleton<UfirBLL>.Instance.ConverteUfirParaReal(
                        valorBaixa,
                        licenca.Processo.Exercicio
                    ),
                    Singleton<UfirBLL>.Instance.ConverteUfirParaReal(
                        valorLancamento,
                        licenca.Processo.Exercicio
                    )
                )
            );
        }

        public double calculaValorAtos(IList<LicencaTransporteAtoCDL> atos)
        {
            double valorTotal = 0;
            foreach (LicencaTransporteAtoCDL ato in atos)
            {
                valorTotal += ato.Ato.Valor;
            }

            return valorTotal;
        }

        public double calculaValorAtos(IList<AlvaraSanitarioAtoCDL> atos)
        {
            double valorTotal = 0;
            foreach (AlvaraSanitarioAtoCDL ato in atos)
            {
                if (ato.Ato.RequerQtdade)
                {
                    if (ato.Qtde == 0)
                        throw new Exception(string.Concat("O Ato: ", ato.Ato.Descricao, " requer a uma quantidade de quartos maior que ZERO."));
                    else
                    {
                        valorTotal += ato.Ato.Valor * ato.Qtde;
                    }
                }
                else
                    valorTotal += ato.Ato.Valor;
            }

            return valorTotal;
        }
    }
}
