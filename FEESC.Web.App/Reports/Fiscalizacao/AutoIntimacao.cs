using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using System.Collections.Generic;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.Siatu;

namespace FEESC.Web.App.Reports.Fiscalizacao
{
    public partial class AutoIntimacao : DevExpress.XtraReports.UI.XtraReport
    {
        int AidIntimacao = 0;
        public AutoIntimacao(int idIntimacao)
        {
            AidIntimacao = idIntimacao;
            InitializeComponent();
        }

        private void AutoIntimacao_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            AutoIntimacaoCDL auto = Singleton<AutoIntimacaoBLL>.Instance.SelectByKey(AidIntimacao);
            ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(auto.FiscalizacaoOcorrencia.Fiscalizacao.Pessoa.Id);
            AutoInfracaoCDL infracao = Singleton<AutoInfracaoBLL>.Instance.SelectByOcorrencia(auto.FiscalizacaoOcorrencia);
            AlvaraSanitarioCDL alv = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvaraPessoaVisa(pessoa.Id);
            IList<AutoIntimacaoExigenciaCDL> listaAIExigencia = Singleton<AutoIntimacaoExigenciaBLL>.Instance.SelectByIntimacao(auto);
            IList<AutoIntimacaoIrregularidadeCDL> listaAIIrregularidade = Singleton<AutoIntimacaoIrregularidadeBLL>.Instance.SelectByIntimacao(auto);
            IList<AtividadeEconomicaCNAECDL> listaAtivCNAE = pessoa.AtividadesCNAE;
            IList<ViPessoaTodasCDL> listaRespPro = Singleton<PessoaPjContResponsavelBLL>.Instance.SelectResponsaveis(pessoa);

            lbNumIntimacao.Text = auto.NumeroIntimacao.ToString();
            lbNomePessoa.Text = pessoa.Nome;
            lbCPF_CNPJ.Text = pessoa.CpfCnpjFormatado;
            lbEnderecoPessoa.Text = pessoa.Logradouro + "," + pessoa.Numero.ToString() + ","
                 + pessoa.Complemento + ", "
                 + pessoa.Bairro + ", "
                 + pessoa.Municipio + ","
                 + pessoa.Cep.ToString();

            if (listaRespPro.Count > 0)
                lbResp.Text = listaRespPro[0].Nome;

            lbAtividade.Text = "";
            int x = 0;
            foreach (AtividadeEconomicaCNAECDL atividade in listaAtivCNAE)
            {
                if (x == 0)
                    lbAtividade.Text = atividade.Descricao;
                else
                    lbAtividade.Text = lbAtividade.Text + "," + atividade.Descricao;
                x++;
            }

            if (alv != null)
                lbNumAlvara.Text = alv.NumeroAlvara + "/" + alv.Exercicio.ToString();
            lbDispositivo.Text = auto.Observacao;
            if (infracao != null)
                lbNumInfracao.Text = infracao.NumeroInfracao.ToString();

            lbIrregularidades.Text = "";
            x = 0;
            foreach (AutoIntimacaoIrregularidadeCDL irregularidade in listaAIIrregularidade)
            {
                if (x == 0)
                    lbIrregularidades.Text = irregularidade.Descricao;
                else
                    lbIrregularidades.Text = lbIrregularidades.Text + "," + irregularidade.Descricao;
                x++;
            }

            lbExigencias.Text = "";
            x = 0;
            foreach (AutoIntimacaoExigenciaCDL exigencia in listaAIExigencia)
            {
                if (x == 0)
                {
                    if (exigencia.PrazoImediato)
                        lbExigencias.Text = exigencia.Descricao + ",Prazo: Imediato";
                    else
                        lbExigencias.Text = exigencia.Descricao + ",Prazo: " + exigencia.PrazoDias.ToString();
                }
                else
                    if (exigencia.PrazoImediato)
                        lbExigencias.Text = lbExigencias.Text + " - " + exigencia.Descricao + ",Prazo: Imediato";
                    else
                        lbExigencias.Text = lbExigencias.Text + " - " + exigencia.Descricao + ",Prazo: " + exigencia.PrazoDias.ToString();
                x++;
            }
        }
    }
}
