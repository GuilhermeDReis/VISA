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
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;

namespace Visa.Pages.Relatorio.ResponsavelTecnico
{
    public partial class CertidaoDeBaixa : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            CriaReportDatasource();
        }

        /// <summary>
        /// Retorna o alvará conforme ID passado como parâmetro GET da página
        /// </summary>
        /// <returns></returns>
        private ResponsavelTecnicoCDL RetornaResponsavelTecnico()
        {
            int idObject = Convert.ToInt32(this.Page.Request.Params["ID"]);
            ResponsavelTecnicoBaixaCDL alvtecBaixa;
            if (idObject != 0)
            {
                alvtecBaixa = Singleton<ResponsavelTecnicoBaixaBLL>.Instance.SelectByKey(idObject);
                Cache["nroBaixa"] = alvtecBaixa.Id;
                if (alvtecBaixa != null)
                    return alvtecBaixa.ResponsavelTecnico;
            }
            return null;
        }
        private void CriaParametrosRelatorio(ResponsavelTecnicoCDL responsavel)
        {
            string atividades = "";
            ReportParameter[] RptParameters = new ReportParameter[7];
            ResponsavelTecnicoBaixaCDL resp = Singleton<ResponsavelTecnicoBaixaBLL>.Instance.SelectByKey(Convert.ToInt32(this.Page.Request.Params["ID"]));
            AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(resp.Alvara.Id);
            foreach (AtoCDL ativ in alvara.Atos)
            {
                atividades += ativ.Descricao + ",";
            }
            RptParameters[0] = new ReportParameter("nroBaixa", Cache["nroBaixa"].ToString());
            RptParameters[1] = new ReportParameter("Atividades", atividades);
            int log = 0;
            int bair = 0;

            if (alvara.IdLogradouro != null)
            {
                log = alvara.IdLogradouro;
            }
            if (alvara.IdBairro != null)
            {
                bair = alvara.IdBairro;
            }
            LogradouroCDL logradouro = Singleton<LogradouroBLL>.Instance.SelectByKey(log);
            BairroCDL bairro = Singleton<BairroBLL>.Instance.SelectByKey(bair);

            if ((logradouro != null) && (bairro != null))
            {
                RptParameters[2] = new ReportParameter("Logradouro", logradouro.Descricao);
                RptParameters[3] = new ReportParameter("Numero", alvara.NumeroParede);
                RptParameters[4] = new ReportParameter("Bairro", bairro.Descricao);
                if (alvara.Pessoa.Logradouro != null)
                {
                    RptParameters[5] = new ReportParameter("Municipio", alvara.Pessoa.Municipio);
                }
                else
                    RptParameters[5] = new ReportParameter("Municipio", "");
            }
            else
            if (resp.Alvara.ImovelUnidade != null)
            {
                RptParameters[2] = new ReportParameter("Logradouro", resp.Alvara.ImovelUnidade.Imovel.LogradouroImovel);
                RptParameters[3] = new ReportParameter("Numero", resp.Alvara.ImovelUnidade.Imovel.NumeroImovel);
                RptParameters[4] = new ReportParameter("Bairro", resp.Alvara.ImovelUnidade.Imovel.BairroImovel);
                RptParameters[5] = new ReportParameter("Municipio", resp.Alvara.ImovelUnidade.Imovel.CidadeImovel);
            }
            else if (alvara.Pessoa.Logradouro != null)
            {
                RptParameters[2] = new ReportParameter("Logradouro", alvara.Pessoa.Logradouro);
                RptParameters[3] = new ReportParameter("Numero", alvara.Pessoa.Numero);
                RptParameters[4] = new ReportParameter("Bairro", alvara.Pessoa.Bairro);
                RptParameters[5] = new ReportParameter("Municipio", alvara.Pessoa.Municipio);
            }
            else
            {
                RptParameters[2] = new ReportParameter("Logradouro", "");
                RptParameters[3] = new ReportParameter("Numero", "");
                RptParameters[4] = new ReportParameter("Bairro", "");
                RptParameters[5] = new ReportParameter("Municipio", "");
            }
            RptParameters[6] = new ReportParameter("Empresa", alvara.RazaoSocial);
            
            ReportViewer1.LocalReport.SetParameters(RptParameters);
        }

        private void CriaReportDatasource()
        {
            List<ResponsavelTecnicoCDL> listaResponsavel = new List<ResponsavelTecnicoCDL>();
            listaResponsavel.Add(RetornaResponsavelTecnico());
            if (listaResponsavel.Count > 0)
            {
                ReportDataSource ds = new ReportDataSource();
                ds.Value = listaResponsavel;
                ds.Name = "ResponsavelTecnicoCDL";
                ReportViewer1.LocalReport.DataSources.Clear();
                CriaParametrosRelatorio(listaResponsavel[0]);
                // CriaParametrosRelatorio();
                ReportViewer1.LocalReport.DataSources.Add(ds);
                ReportViewer1.DataBind();
                ReportViewer1.LocalReport.Refresh();
            }
        }


        private void CriaParametrosRelatorio()
        {
            ReportParameter[] RptParameters = new ReportParameter[1];
            RptParameters[0] = new ReportParameter("nroBaixa", Cache["nroBaixa"].ToString());
            ReportViewer1.LocalReport.SetParameters(RptParameters);
        }
    }
}
