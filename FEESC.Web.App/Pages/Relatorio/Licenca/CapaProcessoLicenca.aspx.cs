using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Collections.Generic;
using System.Web.UI.HtmlControls;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using Microsoft.Reporting.WebForms;
using FEESC.Framework.List;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;


namespace Visa.Reports.Licenca
{
    public partial class CapaProcessoLicenca : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            CriaReportDatasource();
            CriaRelatorioPDF(ReportViewer1.LocalReport);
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

        /// <summary>
        /// Retorna o alvará conforme ID passado como parâmetro GET da página
        /// </summary>
        /// <returns></returns>
        private LicencaTransporteCDL RetornaIdLicenca()
        {
            int licenca = Convert.ToInt32(this.Page.Request.Params["ID"]);
            if (licenca != 0)
                return Singleton<LicencaTransporteBLL>.Instance.SelectByKey(licenca);
            return null;
        }

        /// <summary>
        /// Cria o datasource para o relatório de alvará
        /// </summary>
        private void CriaReportDatasource()
        {
            List<LicencaTransporteCDL> listaLicenca = new List<LicencaTransporteCDL>();
            listaLicenca.Add(RetornaIdLicenca());
            if (listaLicenca.Count > 0)
            {
                ReportDataSource ds = new ReportDataSource();
                ds.Value = listaLicenca;
                ds.Name = "LicencaTransporteCDL";
                ReportViewer1.LocalReport.DataSources.Clear();
                CriaParametrosRelatorio(listaLicenca[0]);
                ReportViewer1.LocalReport.DataSources.Add(ds);
                ReportViewer1.DataBind();
                ReportViewer1.LocalReport.Refresh();
            }
        }

        /// <summary>
        /// Cria o parâmetro com a lista dos atos
        /// </summary>
        /// <param name="licenca"></param>
        private void CriaParametrosRelatorio(LicencaTransporteCDL licenca)
        {
            ReportParameter[] RptParameters = new ReportParameter[6];

            if (licenca.Pessoa.EnderecoFisico != null)
            {
                if (licenca.Pessoa.Logradouro != null)
                    RptParameters[0] = new ReportParameter("Logradouro", licenca.Pessoa.Logradouro.ToString());
                else
                    RptParameters[0] = new ReportParameter("Logradouro", "");

                if (licenca.Pessoa.Numero != null)
                    RptParameters[1] = new ReportParameter("Numero", licenca.Pessoa.Numero.ToString());
                else
                    RptParameters[1] = new ReportParameter("Numero", "");

                if (licenca.Pessoa.Bairro != null)
                    RptParameters[2] = new ReportParameter("Bairro", licenca.Pessoa.Bairro.ToString());
                else
                    RptParameters[2] = new ReportParameter("Bairro", "");

                if (licenca.Pessoa.Complemento != null)
                    RptParameters[3] = new ReportParameter("Complemento", licenca.Pessoa.Complemento.ToString());
                else
                    RptParameters[3] = new ReportParameter("Complemento", "");
            }
            else
            {
                RptParameters[0] = new ReportParameter("Logradouro", licenca.Pessoa.EnderecoCorrespondencia.Endereco.ToString());
                RptParameters[1] = new ReportParameter("Numero", licenca.Pessoa.EnderecoCorrespondencia.Numero.ToString());
                RptParameters[2] = new ReportParameter("Bairro", licenca.Pessoa.EnderecoCorrespondencia.Bairro.ToString());
                RptParameters[3] = new ReportParameter("Complemento", licenca.Pessoa.EnderecoCorrespondencia.Complemento.ToString());
            }
            RptParameters[4] = new ReportParameter("Pessoa", licenca.RazaoSocial.ToString());
            RptParameters[5] = new ReportParameter("TipoProcesso", licenca.TipoProcesso.Nome.ToString());
            ReportViewer1.LocalReport.SetParameters(RptParameters);
        }
    }
}
