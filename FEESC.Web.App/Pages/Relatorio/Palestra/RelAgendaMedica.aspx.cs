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
using FEESC.Framework;
using FEESC.Model.CDL.Visa;
using Coolite.Ext.Web;
using FEESC.Framework.CooliteTool.MessageFactory;
using FEESC.Model.BLL.Visa;
using Microsoft.Reporting.WebForms;
using System.Collections.Generic;

namespace Visa.Pages.Relatorio.Palestra
{
    public partial class RelAgendaMedica : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btConfirmar_Click(object sender, EventArgs e)
        {
            try
            {
                RowSelectionModel smProcessos = this.GridPanelProcessos.SelectionModel.Primary as RowSelectionModel;
                if (smProcessos.SelectedRows.Count == 0)
                    CooliteMsg.ShowMessageAviso("Selecione uma agenda");
                else
                {
                    Int32 RecordID = Int32.Parse(smProcessos.SelectedRows[smProcessos.SelectedRows.Count-1].RecordID);
                    System.Collections.Generic.IList<IdNomePessoaCDL> lista = 
                        Singleton<ConsultaMedColaboradorBLL>.Instance.GetColaboradoresAgendaMedica(RecordID);
                    if (lista.Count == 0)
                    {
                        CooliteMsg.ShowMessageAviso("Agenda vazia");
                        StoreProcessos.DataBind();
                    }
                    else
                    {
                        AgendaMedicoCartSaudeCDL amcs = Singleton<AgendaMedicoCartSaudeBLL>.Instance.SelectByKey(RecordID);

                        ReportViewer1.LocalReport.DataSources.Clear();
                        ReportDataSource ds = new ReportDataSource();
                        ds.Name = "IdNomePessoaCDL";
                        ds.Value = lista;
                        ReportViewer1.LocalReport.DataSources.Add(ds);

                        IList<ReportParameter> lrp = new List<ReportParameter>();
                        lrp.Add(new ReportParameter("NomeMedico", amcs.MedicoCarteiraSaude.PfSiatu.Nome.ToUpper()));
                        lrp.Add(new ReportParameter("DataAgenda", amcs.DataAgenda.ToString("dd/MM/yyyy")));
                        lrp.Add(new ReportParameter("HoraInicio", amcs.HoraInicio.ToString("HH:mm")));
                        ReportViewer1.LocalReport.SetParameters(lrp);

                        string mimeType = null;
                        string encoding = null;
                        string fileNameExtension = null;
                        string[] streams = null;
                        Microsoft.Reporting.WebForms.Warning[] warnings = null;
                        byte[] bytes = ReportViewer1.LocalReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

                        Response.Buffer = true;
                        Response.Clear();

                        Response.ContentType = "text/pdf";
                        Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}.pdf", "RelAgendaMedica"));

                        Response.BinaryWrite(bytes);
                        Response.Flush();
                        Response.End();
                    }
                }
            }
            catch (Exception ex)
            {
                CooliteMsg.ShowMessageException(ex);
            }
        }
    }
}
