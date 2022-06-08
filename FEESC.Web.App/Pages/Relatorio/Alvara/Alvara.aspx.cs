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
using System.Text;


namespace Visa.Reports.Alvara
{
    public partial class Alvara : System.Web.UI.Page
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
            ReportParameter[] RptParameters = new ReportParameter[7];
            RptParameters[0] = new ReportParameter("Atos", CriaParametrosListaAtos(alvara));
            RptParameters[1] = new ReportParameter("Responsaveis", CriaParametrosListaResponsavel(alvara));
            RptParameters[2] = new ReportParameter("Socios", CriaParametrosListaSocios(alvara));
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

            string logradouroStr = "";
            string numeroStr = "";
            string bairroStr = "";

            if (logradouro != null && bairro != null)
            {
                if (logradouro.Descricao != null)
                    logradouroStr = logradouro.Descricao;
                if (alvara.NumeroParede != null)
                    numeroStr = alvara.NumeroParede;
                if (bairro.Descricao != null)
                    bairroStr = bairro.Descricao;
            }
            else if (alvara.ImovelUnidade != null)
            {
                if (alvara.ImovelUnidade.Imovel.LogradouroImovel != null)
                    logradouroStr = alvara.ImovelUnidade.Imovel.LogradouroImovel;
                if (alvara.ImovelUnidade.Imovel.NumeroImovel != null)
                    numeroStr = alvara.ImovelUnidade.Imovel.NumeroImovel;
                if (alvara.ImovelUnidade.Imovel.BairroImovel != null)
                    bairroStr = alvara.ImovelUnidade.Imovel.BairroImovel;
            }
            else if (alvara.Pessoa.EnderecoFisico != null)
            {
                if (alvara.Pessoa.Logradouro != null)
                    logradouroStr = alvara.Pessoa.Logradouro;
                if (alvara.Pessoa.Numero != null)
                    numeroStr = alvara.Pessoa.Numero;
                if (alvara.Pessoa.Bairro != null)
                    bairroStr = alvara.Pessoa.Bairro;
            }
            else
            {
                if (alvara.Pessoa.EnderecoCorrespondencia.Endereco != null)
                    logradouroStr = alvara.Pessoa.EnderecoCorrespondencia.Endereco;
                if (alvara.Pessoa.EnderecoCorrespondencia.Numero != null)
                    numeroStr = alvara.Pessoa.EnderecoCorrespondencia.Numero;
                if (alvara.Pessoa.EnderecoCorrespondencia.Bairro != null)
                    bairroStr = alvara.Pessoa.EnderecoCorrespondencia.Bairro;
            }
            RptParameters[3] = new ReportParameter("Logradouro", logradouroStr);
            RptParameters[4] = new ReportParameter("Numero", numeroStr);
            RptParameters[5] = new ReportParameter("Bairro", bairroStr);

            RptParameters[6] = new ReportParameter("Pessoa", alvara.RazaoSocial);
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
                            listaSocios += socio.Nome + "; ";
                        }
                    }
                }
            }
            return listaSocios;
        }

        /// <summary>
        /// Cria uma lista com os responsáveis a serem escritos no alvará
        /// </summary>
        /// <param name="alvara"></param>
        /// <returns></returns>
        private string CriaParametrosListaResponsavel(AlvaraSanitarioCDL alvara)
        {
            String listaResponsavel = "";
            StringBuilder sb = new StringBuilder();
            if (alvara != null)
            {
                if (alvara.Tecnicos != null)
                {
                    foreach (ResponsavelTecnicoCDL tecnico in alvara.Tecnicos)
                    {
                        sb.Append(tecnico.Pessoa.Nome);
                        if (!String.IsNullOrEmpty(tecnico.NroConselho) && tecnico.NroConselho != "0")
                        {
                            sb.Append(" - ");
                            sb.Append(tecnico.ConselhoTecnico.Sigla);
                            sb.Append(" ");
                            sb.Append(tecnico.NroConselho);
                        }
                        else
                        {
                            sb.AppendLine();
                        }
                        sb.Append("; ");
                    }
                }
            }
            return sb.ToString();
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
                IList<AlvaraSanitarioAtoCDL> ListaAtos = Singleton<AlvaraSanitarioAtoBLL>.Instance.SelectAlvarasSanitariosAtos(alvara.Id);
                if (ListaAtos.Count > 0)
                {
                    foreach (AlvaraSanitarioAtoCDL atos in ListaAtos)
                    {
                        listaAtos += atos.Ato.Descricao + "; ";
                    }
                }
            }
            return listaAtos;
        }


    }
}
