using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Globalization;
using FEESC.Model.BLL.Faema;
using FEESC.Framework;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Report.FAEMA.Requerimento;
using System.Collections.Generic;
using FEESC.Model.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using FEESC.Componentes.Log.Token;
using FEESC.Componentes.Log;

namespace FEESC.Report.FAEMA.Licencas
{
    public partial class ParecerAmbiental : DevExpress.XtraReports.UI.XtraReport
    {
        public ParecerAmbiental()
        {
            InitializeComponent();
        }

        private void ParecerAmbiental_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GnProcessoCDL proc = Singleton<GnProcessoBLL>.Instance.SelectByKey(int.Parse(Parameters["idProcesso"].Value.ToString()));
            GnLicencaImovelCDL licenca = (GnLicencaImovelCDL)Parameters["LicencaObject"].Value;

            if (licenca == null)
            {
                e.Cancel = true;
                return;
            }

            lblProcesso.Text = Singleton<ProcessoBLL>.Instance.GetNumeroExercicioFormattedByGnProcesso(proc.Id, '/', true);
            string licencaEquivalente = string.Empty;
            lblTipoProcesso.Text = string.Empty;
            if (!string.IsNullOrEmpty(proc.EquivaleLP) && proc.EquivaleLP.ToUpper().Equals("S"))
            {
                licencaEquivalente += "Licença Prévia - LP";
            }
            if (!string.IsNullOrEmpty(proc.EquivaleLI) && proc.EquivaleLI.Equals("S"))
            {
                if (!string.IsNullOrEmpty(licencaEquivalente))
                {
                    licencaEquivalente += " / ";
                }
                licencaEquivalente += "Licença de Instalação - LI";
            }
            if (!string.IsNullOrEmpty(licencaEquivalente))
            {
                lblTipoProcesso.Text = licencaEquivalente + " / ";
            }
            lblTipoProcesso.Text += proc.TipoProcesso.AssuntoErp.Assunto;

            lblNumExerc.Text = licenca.Numero.ToString() + "/" + licenca.Exercicio.ToString();
            //if (licenca.DataCriacao == null)
            //    lblData.Text = string.Format("Blumenau, {0} de {1} de {2}.", DateTime.Now.Day.ToString(), CultureInfo.CurrentCulture.DateTimeFormat.MonthNames[DateTime.Now.Month - 1], DateTime.Now.Year.ToString());
            //else
            //    lblData.Text = string.Format("Blumenau, {0} de {1} de {2}.", Convert.ToDateTime(licenca.DataCriacao).Day.ToString(), CultureInfo.CurrentCulture.DateTimeFormat.MonthNames[Convert.ToDateTime(licenca.DataCriacao).Month - 1], Convert.ToDateTime(licenca.DataCriacao).Year.ToString());
            lblData.Text = DateTime.Now.ToString("Blu\\menau,  dd \\de MMMM \\de yyyy");

            #region subreport requerente/empreendimento
            ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.GetImovelLicencaFAEMA(proc.Id);

            RequerimentoFAEMARequerenteEmpreendimento reqSubReport = new RequerimentoFAEMARequerenteEmpreendimento(proc, imovel);

            xrSubRequerenteEmpreendimento.ReportSource = reqSubReport;
            #endregion
            #region Sessoes
            subParecerAmbiental subPA = new subParecerAmbiental(this);
            subPA.CarregaSessoes(licenca);
            subSessoes.ReportSource = subPA;
            #endregion
            #region documentos processo
            //srDocumentosProcesso docsProcesso = new srDocumentosProcesso();
            //docsProcesso.CarregarDocumentosProcesso(proc.Id);
            //xrDocumentosProcesso.ReportSource = docsProcesso;
            #endregion
            #region despacho
            try
            {

                FmParecerDespachoCDL despacho = Singleton<FmParecerDespachoBLL>.Instance.GetDespachoByParecer(licenca.Id);
                if (despacho != null)
                {
                    srDespachoParecer despachoParecer = new srDespachoParecer();
                    despachoParecer.CarregarDespachoParecer(despacho);
                    subDespacho.ReportSource = despachoParecer;
                }
            }
            catch (Exception)
            {
                throw new Exception("Está retornando mais de um despacho!");
            }
            #endregion
            #region Assinaturas
            //srAssinaturas assinaturas = new srAssinaturas();
            //assinaturas.PreencherDadosAssinaturas(proc.Id);
            //subAssinaturas.ReportSource = assinaturas;
            #endregion

        }

    }
}
