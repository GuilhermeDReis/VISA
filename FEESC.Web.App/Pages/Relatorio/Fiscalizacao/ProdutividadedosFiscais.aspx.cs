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
using FEESC.Framework.Web.Report;
using Microsoft.Reporting.WebForms;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using System.Collections.Generic;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework.CooliteTool.MessageFactory;

namespace Visa.Pages.Relatorio.Fiscalizacao
{
    public partial class ProdutividadedosFiscais : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        public void CriaRelatorioQtd()
        {
            if (DateFieldInicio.IsNull || DateFieldFIm.IsNull)
                CooliteMsg.ShowMessageAviso("Informar as Datas para Impressão do Relatório!");

            else
            {
                try
                {
                    DateTime dta1 = Convert.ToDateTime(DateFieldInicio.Value);
                    DateTime dta2 = Convert.ToDateTime(DateFieldFIm.Value);

                    IList<UsuarioQuantidadeCDL> user = Singleton<UsuarioQuantidadeBLL>.Instance.GetProdutividadeFiscais(dta1, dta2);
                    ReportDataSource ds = new ReportDataSource();
                    ds.Name = "UsuarioQuantidadeCDL";
                    ds.Value = user;
                    ReportViewer1.LocalReport.DataSources.Add(ds);
                                      
                    ReportParameter[] RptParameters = new ReportParameter[2];
                    RptParameters[0] = new ReportParameter("D_FIM", dta2.ToString("dd/MM/yyyy"));
                    RptParameters[1] = new ReportParameter("D_INICIO", dta1.ToString("dd/MM/yyyy"));
                    ReportViewer1.LocalReport.SetParameters(RptParameters);
                                      
                    string mimeType = null;
                    string encoding = null;
                    string fileNameExtension = null;
                    string[] streams = null;
                    Warning[] warnings = null;
                    
                    byte[] bytes = ReportViewer1.LocalReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

                    Response.Buffer = true;
                    Response.Clear();
                    Response.ContentType = "text/pdf";
                    Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}.pdf", user));
                    Response.BinaryWrite(bytes);
                    Response.Flush();
                    Response.End();
                }
                catch(Exception ex)
                {
                    CooliteMsg.ShowMessageAviso(ex.Message);
                }
            }
        }

        protected void btnImprimir_Click(object sender, EventArgs e)
        {
            CriaRelatorioQtd();
        }

        protected void BtnCancelar_Click(object sender, EventArgs e)
        {
            DateFieldFIm.Value = null;
            DateFieldInicio.Value = null;
        }
    }
}
