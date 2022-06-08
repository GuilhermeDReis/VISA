using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using FEESC.Framework;
using System.IO;

namespace Visa.Pages.Relatorio.Alvara
{
    public partial class Ato : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            CriaReportDatasource();
            //CriaRelatorioPDF(ReportViewer1.LocalReport);
        }

        private void CriaRelatorioPDF(LocalReport pRelatorio)
        {
            string mimeType = null;
            string encoding = null;
            string fileNameExtension = null;
            string[] streams = null;
            Warning[] warnings = null;
            byte[] bytes = pRelatorio.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

            Response.Buffer = true;
            Response.Clear();

            Response.ContentType = "text/pdf";
            Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}.pdf", "Relatório" + this.Page.Title));

            Response.BinaryWrite(bytes);
            Response.Flush();
            Response.End();
        }

        private void CriaReportDatasource()
        {
            ReportDataSource ds = new ReportDataSource();
            ds.Value = (IList<ViRelatorioAtoCDL>)Session["ListaAto"];
            ds.Name = "ViRelatorioAtoCDL";
            ReportViewer1.LocalReport.DataSources.Clear();
            ReportViewer1.LocalReport.DataSources.Add(ds);
            ReportViewer1.DataBind();
            ReportViewer1.LocalReport.Refresh();
        }
    }
}
