using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using System.Collections.Generic;
using Microsoft.Reporting.WebForms;
using FEESC.Framework;

namespace Visa.Pages.Relatorio.Licenca
{
    public partial class LicencaTransporte : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            CriaReportDatasource();
            CriaRelatorioPDF(ReportViewer1.LocalReport);
        }

        /// <summary>
        /// Retorna o alvará conforme ID passado como parâmetro GET da página
        /// </summary>
        /// <returns></returns>
        private LicencaTransporteCDL RetornaLicencaTransporte()
        {
            int idLicenca = Convert.ToInt32(this.Page.Request.Params["ID"]);
            if (idLicenca != 0)
                return Singleton<LicencaTransporteBLL>.Instance.SelectByKey(idLicenca);
            return null;
        }

        private void CriaReportDatasource()
        {
            List<LicencaTransporteCDL> listaLicenca = new List<LicencaTransporteCDL>();
            listaLicenca.Add(RetornaLicencaTransporte());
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
        /// Cria uma lista com os atos a serem escritos no alvará
        /// </summary>
        /// <param name="alvara"></param>
        /// <returns></returns>
        private String CriaParametrosListaAtos(LicencaTransporteCDL licenca)
        {
            String listaAtos = "";
            if (licenca != null)
            {
                var list = Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtosAtivos(licenca.Id);
                if (list != null)
                {
                    foreach (AtoCDL ato in list)
                    {
                        LicencaTransporteAtoCDL atoLicenca =
                            Singleton<LicencaTransporteAtoBLL>.Instance.retornaAtoPorIdAto(
                                licenca.Id,
                                ato.Id);
                        if (atoLicenca.Status == 1 || atoLicenca.Status == 2)
                            listaAtos += ato.Descricao + "; ";
                    }
                }
            }
            return listaAtos;
        }

        /// <summary>
        /// Cria o parâmetro com a lista dos atos
        /// </summary>
        /// <param name="alvara"></param>
        private void CriaParametrosRelatorio(LicencaTransporteCDL licenca)
        {
            ReportParameter[] RptParameters = new ReportParameter[6];
            RptParameters[0] = new ReportParameter("Atos", CriaParametrosListaAtos(licenca));
            if (licenca.Pessoa.EnderecoFisico != null)
            {
                if (licenca.Pessoa.EnderecoFisico.Numero != null)
                    RptParameters[1] = new ReportParameter("Logradouro", licenca.Pessoa.EnderecoFisico.Endereco.ToString() + "," + licenca.Pessoa.EnderecoFisico.Numero.ToString());
                else
                    RptParameters[1] = new ReportParameter("Logradouro", licenca.Pessoa.EnderecoFisico.Endereco.ToString());
                RptParameters[2] = new ReportParameter("Municipio", licenca.Pessoa.EnderecoFisico.Municipio.ToString());
                RptParameters[3] = new ReportParameter("Bairro", licenca.Pessoa.EnderecoFisico.Bairro.ToString());
                if (licenca.Pessoa.EnderecoFisico.Cep != null)
                    RptParameters[4] = new ReportParameter("Cep", licenca.Pessoa.EnderecoFisico.Cep.ToString());
                else
                    RptParameters[4] = new ReportParameter("Cep", "");
            }
            else if (licenca.Pessoa.EnderecoCorrespondencia != null)
            {
                if (licenca.Pessoa.EnderecoCorrespondencia.Numero != null)
                    RptParameters[1] = new ReportParameter("Logradouro", licenca.Pessoa.EnderecoCorrespondencia.Endereco.ToString() + "," + licenca.Pessoa.EnderecoCorrespondencia.Numero.ToString());
                else
                    RptParameters[1] = new ReportParameter("Logradouro", licenca.Pessoa.EnderecoCorrespondencia.Endereco.ToString());
                RptParameters[2] = new ReportParameter("Municipio", licenca.Pessoa.EnderecoCorrespondencia.Municipio.ToString());
                RptParameters[3] = new ReportParameter("Bairro", licenca.Pessoa.EnderecoCorrespondencia.Bairro.ToString());
                if (licenca.Pessoa.EnderecoCorrespondencia.Cep != null)
                    RptParameters[4] = new ReportParameter("Cep", licenca.Pessoa.EnderecoCorrespondencia.Cep.ToString());
                else
                    RptParameters[4] = new ReportParameter("Cep", "");

            }
            else if (licenca.Pessoa != null)
            {
                if (licenca.Pessoa.Numero != null)
                    RptParameters[1] = new ReportParameter("Logradouro", licenca.Pessoa.Logradouro.ToString() + "," + licenca.Pessoa.Numero.ToString());
                else
                    RptParameters[1] = new ReportParameter("Logradouro", licenca.Pessoa.Logradouro.ToString());
                RptParameters[2] = new ReportParameter("Municipio", licenca.Pessoa.Municipio.ToString());
                RptParameters[3] = new ReportParameter("Bairro", licenca.Pessoa.Bairro.ToString());
                RptParameters[4] = new ReportParameter("Cep", licenca.Pessoa.Cep.ToString());
            }
            RptParameters[5] = new ReportParameter("Pessoa", licenca.RazaoSocial.ToString());
            ReportViewer1.LocalReport.SetParameters(RptParameters);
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

    }
}
