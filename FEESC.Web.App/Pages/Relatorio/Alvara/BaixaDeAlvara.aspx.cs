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

namespace Visa.Pages.Relatorio.Alvara
{
    public partial class BaixaDeAlvara : System.Web.UI.Page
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
            ReportParameter[] RptParameters = new ReportParameter[8];
            RptParameters[0] = new ReportParameter("Atos", CriaParametrosListaAtos(alvara));
            RptParameters[1] = new ReportParameter("Socios", CriaParametrosListaSocios(alvara));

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
                if (alvara.ImovelUnidade != null)
                {
                    RptParameters[2] = new ReportParameter("Logradouro", alvara.ImovelUnidade.Imovel.LogradouroImovel);
                    RptParameters[3] = new ReportParameter("Numero", alvara.ImovelUnidade.Imovel.NumeroImovel);
                    RptParameters[4] = new ReportParameter("Bairro", alvara.ImovelUnidade.Imovel.BairroImovel);
                    RptParameters[5] = new ReportParameter("Municipio", alvara.ImovelUnidade.Imovel.CidadeImovel);
                }
                else
                    if (alvara.Pessoa.Logradouro != null)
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

            if (alvara.Processo != null)
            {
                RptParameters[6] = new ReportParameter("Processo", alvara.Processo.Numero.ToString());
                RptParameters[7] = new ReportParameter("Exercicio", alvara.Processo.Exercicio.ToString());
            }
            else
            {
                RptParameters[6] = new ReportParameter("Processo", "");
                RptParameters[7] = new ReportParameter("Exercicio", "");
            }

            ReportViewer1.LocalReport.SetParameters(RptParameters);
        }

        private string CriaParametrosListaSocios(AlvaraSanitarioCDL alvara)
        {
            String listaSocios = "";
            if (alvara != null)
            {
                if (alvara.Pessoa != null)
                {
                    if (alvara.Pessoa.Socios != null)
                    {
                        foreach (ViPessoaTodasCDL socio in alvara.Pessoa.Socios)
                        {
                            listaSocios += socio.Nome + ", ";
                        }
                    }
                }
            }
            return listaSocios;
        }

        /// <summary>
        /// Cria uma lista com os atos a serem escritos no alvará
        /// </summary>
        /// <param name="alvara"></param>
        /// <returns></returns>
        private String CriaParametrosListaAtos(AlvaraSanitarioCDL alvara)
        {
            String listaAtos = "";
            if (alvara != null)
            {
                if (alvara.Atos != null)
                {
                    foreach (AtoCDL ato in alvara.Atos)
                    {
                        listaAtos += ato.Descricao + ", ";
                    }
                }
            }
            return listaAtos;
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
