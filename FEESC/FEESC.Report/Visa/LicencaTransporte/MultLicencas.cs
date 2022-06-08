using FEESC.Model.CDL.Visa;
using FEESC.Report.Visa.LicencaTransporte;
using System.Collections.Generic;

namespace FEESC.Report.Visa.AlvaraSanitario
{
    public partial class MultLicencas : DevExpress.XtraReports.UI.XtraReport
    {
        public MultLicencas()
        {
            InitializeComponent();
        }

        IList<LicencaTransporteCDL> _listLicen = null;

        public IList<LicencaTransporteCDL> ListaLicen
        {
            get { return _listLicen; }
            set { _listLicen = value; }
        }


        public void CarregarDados()
        {
            bsMultLicen.DataSource = ListaLicen;
        }

        private void xrSubreport1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var licenca = (LicencaTransporteCDL)GetCurrentRow();
            if (licenca != null)
            {
                if (licenca.TipoProcesso.Id == 21)
                {
                    var report = new BaixaLicencaTransporte();
                    report.LicencaTransporteCDL = licenca;
                    report.GerarRelatorio();
                    xrSubreport1.ReportSource = report;
                }
                else
                {
                    var report = new FEESC.Report.Visa.LicencaTransporte.LicencaTransporte();
                    report.LicencaTransporteCDL = licenca;
                    report.GerarRelatorio();
                    xrSubreport1.ReportSource = report;
                }
            }
        }
    }
}
