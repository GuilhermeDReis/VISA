using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;

namespace FEESC.Report.Visa.AlvaraSanitario
{
    public partial class MultCapaProcesso : DevExpress.XtraReports.UI.XtraReport
    {
        public IList<ProcessoCDL> Processos { get; set; }

        public MultCapaProcesso()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            objectDataSource1.DataSource = Processos;
        }

        private void srpCapaProcesso_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var proc = (ProcessoCDL)GetCurrentRow();

            var capaProcesso = new CapaProcesso();
            if (proc != null)
            {
                capaProcesso.Processo = proc;
                capaProcesso.GerarRelatorio();
                srpCapaProcesso.ReportSource = capaProcesso;
            }
        }

    }
}
