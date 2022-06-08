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


namespace Visa.Reports.Alvara
{
    public partial class CapaProcessoAlvara : System.Web.UI.Page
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
        private AlvaraSanitarioCDL RetornaIdAlvara()
        {
            int idAlvara = Convert.ToInt32(this.Page.Request.Params["ID"]);
            if (idAlvara != 0)
                return Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlvara);
            return null;
        }

        /// <summary>
        /// Cria o datasource para o relatório de alvará
        /// </summary>
        private void CriaReportDatasource()
        {
            List<AlvaraSanitarioCDL> listaAlvara = new List<AlvaraSanitarioCDL>();
            listaAlvara.Add(RetornaIdAlvara());
            if (listaAlvara.Count > 0)
            {
                ReportDataSource ds = new ReportDataSource();
                ds.Value = listaAlvara;
                ds.Name = "AlvaraSanitarioCDL";
                ReportViewer1.LocalReport.DataSources.Clear();
                CriaParametrosRelatorio(listaAlvara[0]);
                ReportViewer1.LocalReport.DataSources.Add(ds);
                ReportViewer1.DataBind();
                ReportViewer1.LocalReport.Refresh();
            }
        }

        /// <summary>
        /// Cria o parâmetro com a lista dos atos
        /// </summary>
        /// <param name="alvara"></param>
        private void CriaParametrosRelatorio(AlvaraSanitarioCDL alvara)
        {
            ReportParameter[] RptParameters = new ReportParameter[6];

            if (alvara.Pessoa.EnderecoFisico != null)
            {
                if (alvara.Pessoa.Logradouro != null)
                    RptParameters[0] = new ReportParameter("Logradouro", alvara.Pessoa.Logradouro.ToString());
                else
                    RptParameters[0] = new ReportParameter("Logradouro", "");

                if (alvara.Pessoa.Numero != null)
                    RptParameters[1] = new ReportParameter("Numero", alvara.Pessoa.Numero.ToString());
                else
                    RptParameters[1] = new ReportParameter("Numero", "");

                if (alvara.Pessoa.Bairro != null)
                    RptParameters[2] = new ReportParameter("Bairro", alvara.Pessoa.Bairro.ToString());
                else
                    RptParameters[2] = new ReportParameter("Bairro", "");

                if (alvara.Pessoa.Complemento != null)
                    RptParameters[3] = new ReportParameter("Complemento", alvara.Pessoa.Complemento.ToString());
                else
                    RptParameters[3] = new ReportParameter("Complemento", "");
            }
            else if (alvara.ImovelUnidade != null)
            {
                RptParameters[0] = new ReportParameter("Logradouro", alvara.ImovelUnidade.Imovel.LogradouroImovel.ToString());
                RptParameters[1] = new ReportParameter("Numero", alvara.ImovelUnidade.Imovel.NumeroImovel.ToString());
                RptParameters[2] = new ReportParameter("Bairro", alvara.ImovelUnidade.Imovel.BairroImovel.ToString());
                RptParameters[3] = new ReportParameter("Complemento", alvara.ImovelUnidade.Imovel.ComplementoImovel.ToString());
            }
            else
            {
                RptParameters[0] = new ReportParameter("Logradouro", alvara.Pessoa.EnderecoCorrespondencia.Endereco.ToString());
                RptParameters[1] = new ReportParameter("Numero", alvara.Pessoa.EnderecoCorrespondencia.Numero.ToString());
                RptParameters[2] = new ReportParameter("Bairro", alvara.Pessoa.EnderecoCorrespondencia.Bairro.ToString());
                RptParameters[3] = new ReportParameter("Complemento", alvara.Pessoa.EnderecoCorrespondencia.Complemento.ToString());
            }
            RptParameters[4] = new ReportParameter("Pessoa", alvara.RazaoSocial.ToString());
            RptParameters[5] = new ReportParameter("TipoProcesso", alvara.TipoProcesso.Nome.ToString());
            ReportViewer1.LocalReport.SetParameters(RptParameters);
        }
    }
}
