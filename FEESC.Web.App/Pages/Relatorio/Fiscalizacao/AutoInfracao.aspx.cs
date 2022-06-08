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
using NHibernate.Mapping;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using Microsoft.Reporting.WebForms;
using System.Collections.Generic;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Visa;


namespace Visa
{
    public partial class AutoInfracao : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            CriaRelatorioInfracao();
        }
        public void CriaRelatorioInfracao()
        {
            int idInfracao = Convert.ToInt32(this.Page.Request.Params["ID"]);
            RWInfracao.LocalReport.DataSources.Clear();
            
            AutoInfracaoCDL autoI = Singleton<AutoInfracaoBLL>.Instance.SelectByKey(idInfracao);
            ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(autoI.FiscalizacaoOcorrencia.Fiscalizacao.Pessoa.Id);
            AlvaraSanitarioCDL alv = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvaraPessoaVisa(pessoa.Id);
            IList<UsuarioCDL> listaFiscais = Singleton<FiscalizacaoFiscalBLL>.Instance.SelectFiscaisByOcorrencia(autoI.FiscalizacaoOcorrencia.Id);

            IList<AtividadeEconomicaCNAECDL> listaAtivCNAE = pessoa.AtividadesCNAE;
            ReportDataSource dsCNAE = new ReportDataSource();
            dsCNAE.Value = listaAtivCNAE;
            dsCNAE.Name = "AtividadeEconomicaCNAECDL";
            RWInfracao.LocalReport.DataSources.Add(dsCNAE);

            ReportDataSource dsLF = new ReportDataSource();
            dsLF.Value = listaFiscais;
            dsLF.Name = "UsuarioCDL";
            RWInfracao.LocalReport.DataSources.Add(dsLF);

            List<AutoInfracaoCDL> listaAuInfr = new List<AutoInfracaoCDL>();
            listaAuInfr.Add(autoI);
            ReportDataSource dsA = new ReportDataSource();
            dsA.Value = listaAuInfr;
            dsA.Name = "AutoInfracaoCDL";
            RWInfracao.LocalReport.DataSources.Add(dsA);

            List<ViPessoaTodasCDL> listaP = new List<ViPessoaTodasCDL>();
            listaP.Add(pessoa);
            ReportDataSource ds = new ReportDataSource();
            ds.Value = listaP;
            ds.Name = "ViPessoaTodasCDL";
            RWInfracao.LocalReport.DataSources.Add(ds);

            List<AlvaraSanitarioCDL> listaAlvara = new List<AlvaraSanitarioCDL>();
            listaAlvara.Add(alv);
            ReportDataSource dsAL = new ReportDataSource();
            dsAL.Value = listaAlvara;
            dsAL.Name = "AlvaraSanitarioCDL";
            RWInfracao.LocalReport.DataSources.Add(dsAL);

            IList<ViPessoaTodasCDL> listaRespPro = Singleton<PessoaPjContResponsavelBLL>.Instance.SelectResponsaveis(pessoa);
            ReportParameter[] RptParameters = new ReportParameter[2];
            SisUsuarioCDL usuariologado = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            RptParameters[0] = new ReportParameter("UserName", usuariologado.Nome);

            if (listaRespPro.Count > 0)
            {
                RptParameters[1] = new ReportParameter("RespPro", listaRespPro[0].Nome);
            }
            else
            {
                RptParameters[1] = new ReportParameter("RespPro", " ");
            }

            string mimeType = null;
            string encoding = null;
            string fileNameExtension = null;
            string[] streams = null;
            Warning[] warnings = null;
            RWInfracao.LocalReport.SetParameters(RptParameters);
            byte[] bytes = RWInfracao.LocalReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

            Response.Buffer = true;
            Response.Clear();

            Response.ContentType = "text/pdf";
            Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}.pdf", autoI.Id));

            Response.BinaryWrite(bytes);
            Response.Flush();
            Response.End();
            
            //ReportViewer1.DataBind();
            //ReportViewer1.LocalReport.Refresh();
        }
    }
}
