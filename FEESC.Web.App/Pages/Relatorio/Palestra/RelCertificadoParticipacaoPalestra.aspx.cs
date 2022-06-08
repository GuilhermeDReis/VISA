using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;

namespace Visa.Pages.Relatorio.Palestra
{
    public partial class RelCertificadoParticipacaoPalestra : System.Web.UI.Page
    {
        protected PalestraColaboradorCDL PalestraColaborador
        {
            get
            {
                if (Session["RelCertificadoParticipacaoPalestra_PalestraColaboradorCDL"] != null)
                    return Singleton<PalestraColaboradorBLL>.Instance.SelectByKey(int.Parse(Session["RelCertificadoParticipacaoPalestra_PalestraColaboradorCDL"].ToString()));
                else
                    return null;
            }
            set { Session["RelCertificadoParticipacaoPalestra_PalestraColaboradorCDL"] = value.Id; }
        }

        protected ConsultaMedColaboradorCDL ConsultaMedColaborador
        {
            get
            {
                if (Session["RelCertificadoParticipacaoPalestra_ConsultaMedColaboradorCDL"] != null)
                    return Singleton<ConsultaMedColaboradorBLL>.Instance.SelectByKey(int.Parse(Session["RelCertificadoParticipacaoPalestra_ConsultaMedColaboradorCDL"].ToString()));
                else
                    return null;
            }
            set { Session["RelCertificadoParticipacaoPalestra_PalestraColaboradorCDL"] = value.Id; }
        }

        protected PalestraAgendaCDL PalestraAgenda
        {
            get
            {
                if (Session["RelCertificadoParticipacaoPalestra_PalestraAgendaCDL"] != null)
                    return Singleton<PalestraAgendaBLL>.Instance.SelectByKey(int.Parse(Session["RelCertificadoParticipacaoPalestra_PalestraAgendaCDL"].ToString()));
                else
                    return null;
            }
            set { Session["RelCertificadoParticipacaoPalestra_PalestraAgendaCDL"] = value.Id; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            PalestraColaboradorCDL pc = PalestraColaborador;
            ViPessoaFisicaSiatuCDL pes = Singleton<ViPessoaFisicaSiatuBLL>.Instance.SelectByKey(pc.IdPessoaPf);
            ConsultaMedColaboradorCDL cmd = ConsultaMedColaborador;
            PalestraAgendaCDL pa = PalestraAgenda;

            string mes = "";
            switch (pa.DataPalestra.Month)
            {
                case 1: mes = "JANEIRO"; break;
                case 2: mes = "FEVEREIRO"; break;
                case 3: mes = "MARÇO"; break;
                case 4: mes = "ABRIL"; break;
                case 5: mes = "MAIO"; break;
                case 6: mes = "JUNHO"; break;
                case 7: mes = "JULHO"; break;
                case 8: mes = "AGOSTO"; break;
                case 9: mes = "SETEMBRO"; break;
                case 10: mes = "OUTUBRO"; break;
                case 11: mes = "NOVEMBRO"; break;
                case 12: mes = "DEZEMBRO"; break;
            }

            ReportViewer1.LocalReport.DataSources.Clear();
            IList<ReportParameter> lrp = new List<ReportParameter>();
            lrp.Add(new ReportParameter("NomePessoa", pes.RazaoSocial.ToUpper()));
            lrp.Add(new ReportParameter("Identidade", pes.Rg));
            lrp.Add(new ReportParameter("DiaPalestra", pa.DataPalestra.Day.ToString()));
            lrp.Add(new ReportParameter("MesPalestra", mes));
            lrp.Add(new ReportParameter("AnoPalestra", pa.DataPalestra.Year.ToString().Substring(2,2)));
            lrp.Add(new ReportParameter("NomePalestrante", pa.Palestra.IdPalestrante.usuarioSiatu.Nome.ToUpper()));
            if (cmd != null) {
                lrp.Add(new ReportParameter("DataAgenda", cmd.AgMedCartSaude.DataAgenda.ToString("dd/MM/yyyy")));
                lrp.Add(new ReportParameter("HoraAgenda", cmd.AgMedCartSaude.HoraInicio.ToString("HH:mm")));
            }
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
            Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}.pdf", "RelCertificadoParticipacaoPalestra"+pc.Id.ToString()));

            Response.BinaryWrite(bytes);
            Response.Flush();
            Response.End();
        }
    }
}
