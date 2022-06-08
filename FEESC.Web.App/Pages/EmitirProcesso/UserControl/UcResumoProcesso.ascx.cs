using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.EmitirProcesso.UserControl
{
    public partial class UcResumoProcesso : System.Web.UI.UserControl
    {
        public ProcessoCDL processo { get; set; }
        public TipoProcessoCDL tipoProcesso { get; set; }
        public AlvaraSanitarioCDL AlvaraSanitario { get; set; }
        public LicencaTransporteCDL LicencaTransporte { get; set; }
        public VsFiscalizacaoCDL Fiscalizacao { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void cbpResumoProcesso_Load(object sender, EventArgs e)
        {
            if (tipoProcesso == null)
                return;
            if (tipoProcesso.Id == 2 || tipoProcesso.Id == 3)
            {
                AlvaraSanitarioCDL alvara = AlvaraSanitario == null ? Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(processo.Id) : AlvaraSanitario;
                lbDataValidade.Text = alvara.DataValidade != null ? "Validade: " + Convert.ToDateTime(alvara.DataValidade).Date.ToString() : "";
                lbDataValidade.ClientVisible = alvara.DataValidade != null;
            }
            else if (tipoProcesso.Id == 12 || tipoProcesso.Id == 29)
            {
                LicencaTransporteCDL licenca = LicencaTransporte == null ? Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(processo.Id) : LicencaTransporte;
                lbDataValidade.Text = licenca.DataValidade != null ? "Validade: " + Convert.ToDateTime(licenca.DataValidade).Date.ToString() : "";
                lbDataValidade.ClientVisible = licenca.DataValidade != null;

                if (!string.IsNullOrWhiteSpace(licenca.Placa))
                    lbVeiculo.Text = "Placa: " + licenca.Placa;
                if (!string.IsNullOrWhiteSpace(licenca.Renavam))
                    lbVeiculo.Text += " / Renavam: " + licenca.Renavam;
            }

            IList<LancamentoCDL> lancamentos = Singleton<LancamentoBLL>.Instance.RetornaLancamentosPorProcesso(processo.Id);
            if (lancamentos.Count >= 1)
                lbSituacaoLancamentos.Text = lancamentos.Where(n => n.LancSituacao == "ATIVO/EM ABERTO").Count() >= 1 ? "Este processo possui taxas em aberto." : "Este processo não possui taxas em aberto.";
            else
                lbSituacaoLancamentos.Text = "Não há lançamentos para este processo.";

            VsFiscalizacaoCDL fiscalizacao = Singleton<VsFiscalizacaoBLL>.Instance.RetornaUltimaFiscPorProc(processo.Id);
            if (fiscalizacao == null) return;
            IList<VsFiscalizacaoSetorCDL> fiscSetores = Singleton<VsFiscalizacaoSetorBLL>.Instance.RetornaFiscSetoresAtuaisDaFiscalizacao(fiscalizacao.Id);

            lbParecerFiscal.Text = "";
            foreach (var fiscSet in fiscSetores)
            {
                if (fiscSet.FiscalParecer != null)
                    lbParecerFiscal.Text += "Setor: " + fiscSet.Setor.Descricao + " - " + " Fiscal: " + fiscSet.FiscalParecer.Usuario.Nome + " - " + "Parecer: " + fiscSet.Parecer + "<br />";
            }
        }
    }
}