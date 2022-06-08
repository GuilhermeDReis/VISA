using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.EmitirProcesso.UserControl
{
    public partial class UcDadosAlvaraAnterior : System.Web.UI.UserControl
    {
        public AlvaraSanitarioCDL AlvaraSanitarioAnterior;
        public LicencaTransporteCDL LicencaAnterior;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        private void PreencherDadosAlvara()
        {
            lbDataValidadeAlvAnt.Text = "Validade do alvará sanitário anterior: " + AlvaraSanitarioAnterior.DataValidade;
            lbProcAlvAnt.Text = "Processo: " + AlvaraSanitarioAnterior.Processo.ToString();

            var respsTecsAlv = Singleton<AlvaraSanitarioTecnicoBLL>.Instance.RetornaTecnicosPorAlvara(AlvaraSanitarioAnterior.Id);
            if (respsTecsAlv != null && respsTecsAlv.Count > 0)
            {
                lbRespTecsAlvAnt.Text = "Responsáveis: ";
                int tec = 0;
                foreach (var item in respsTecsAlv)
                {
                    if (tec.Equals(0))
                        lbRespTecsAlvAnt.Text += item.ResponsavelTecnico.Pessoa.Nome;
                    else
                        lbRespTecsAlvAnt.Text += ", " + item.ResponsavelTecnico.Pessoa.Nome;

                    tec++;
                }
            }
        }

        private void PreencherDadosLicenca()
        {
            lbDataValidadeAlvAnt.Text = "Validade da licença de transporte anterior: " + LicencaAnterior.DataValidade;
            lbProcAlvAnt.Text = "Processo: " + LicencaAnterior.Processo.ToString();
            lbRespTecsAlvAnt.Text += string.Empty;
        }

        protected void cbpDadosAlvAnt_Load(object sender, EventArgs e)
        {
            cbpDadosAlvAnt.ClientVisible = AlvaraSanitarioAnterior != null || LicencaAnterior != null;

            if (AlvaraSanitarioAnterior != null)
                PreencherDadosAlvara();
            else if (LicencaAnterior != null)
                PreencherDadosLicenca();
        }
    }
}