using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;

namespace Visa.Pages.Relatorio.Fiscalizacao
{
    public partial class AutoPenalidade : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            CriaRelatorio();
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

        private AutoPenalidadeCDL RetornaPenalidade()
        {
            int idPenalidade = Convert.ToInt32(this.Page.Request.Params["ID"]);
            return Singleton<AutoPenalidadeBLL>.Instance.SelectByKey(idPenalidade);
        }

        private void CriaRelatorio()
        {
            AutoPenalidadeCDL penalidade = RetornaPenalidade();
            ReportViewer1.LocalReport.DataSources.Clear();
            ReportViewer1.LocalReport.DataSources.Add(RetornaDataSourceAlvara(penalidade));
            ReportViewer1.LocalReport.DataSources.Add(RetornaDataSourceCiencia(penalidade));
            ReportViewer1.LocalReport.DataSources.Add(RetornaDataSourceInfracao(penalidade));
            ReportViewer1.LocalReport.DataSources.Add(RetornaDataSourceItensPenalidade(penalidade));
            ReportViewer1.LocalReport.DataSources.Add(RetornaDataSourcePenalidade(penalidade));
            ReportViewer1.LocalReport.DataSources.Add(RetornaDataSourcePessoa(penalidade));
            ReportViewer1.LocalReport.SetParameters(RetornaParametros(penalidade));
            ReportViewer1.LocalReport.Refresh();
        }


        /// <summary>
        /// Cria DataSource com dados da penalidade
        /// </summary>
        /// <param name="penalidade"></param>
        /// <returns></returns>
        private ReportDataSource RetornaDataSourcePenalidade(AutoPenalidadeCDL penalidade)
        {
            IList<AutoPenalidadeCDL> dsPenalidade = new List<AutoPenalidadeCDL>();
            dsPenalidade.Add(penalidade);
            ReportDataSource ds = new ReportDataSource("AutoPenalidadeCDL");
            ds.Value = dsPenalidade;
            return ds;
        }

        /// <summary>
        /// Cria Data Source dos itens da penalidade
        /// </summary>
        /// <param name="penalidade"></param>
        /// <returns></returns>
        private ReportDataSource RetornaDataSourceItensPenalidade(AutoPenalidadeCDL penalidade)
        {
            ReportDataSource ds = new ReportDataSource("PenalidadeItemCDL");
            ds.Value = penalidade.Itens;
            return ds;
        }

        /// <summary>
        /// Cria Data Source das ciências da penalidade
        /// </summary>
        /// <param name="penalidade"></param>
        /// <returns></returns>
        private ReportDataSource RetornaDataSourceCiencia(AutoPenalidadeCDL penalidade)
        {
            ReportDataSource ds = new ReportDataSource("VsPenalidadeCienciaCDL");
            ds.Value = penalidade.Ciencias;
            return ds;
        }

        private ReportDataSource RetornaDataSourceInfracao(AutoPenalidadeCDL penalidade)
        {
            ReportDataSource ds = new ReportDataSource("AutoInfracaoCDL");
            IList<AutoInfracaoCDL> lista = new List<AutoInfracaoCDL>();
            lista.Add(penalidade.AutoInfracao);
            ds.Value = lista;
            return ds;
        }

        private ReportDataSource RetornaDataSourceAlvara(AutoPenalidadeCDL penalidade)
        {
            IList<AlvaraSanitarioCDL> dsAlvara = new List<AlvaraSanitarioCDL>();
            dsAlvara.Add(penalidade.AutoInfracao.FiscalizacaoOcorrencia.Fiscalizacao.AlvaraSanitario);
            ReportDataSource ds = new ReportDataSource("AlvaraSanitarioCDL");
            ds.Value = dsAlvara;
            return ds;
        }

        private ReportDataSource RetornaDataSourcePessoa(AutoPenalidadeCDL penalidade)
        {
            IList<ViPessoaTodasCDL> pessoa = new List<ViPessoaTodasCDL>();
            pessoa.Add(penalidade.AutoInfracao.FiscalizacaoOcorrencia.Fiscalizacao.Pessoa);
            ReportDataSource ds = new ReportDataSource("ViPessoaTodasCDL");
            ds.Value = pessoa;
            return ds;
        }



        private IList<ReportParameter> RetornaParametros(AutoPenalidadeCDL penalidade)
        {
            IList<ReportParameter> parametros = new List<ReportParameter>();

            StringBuilder sbObs = new StringBuilder();
            StringBuilder sbNro = new StringBuilder();
            StringBuilder sbAtv = new StringBuilder();
            StringBuilder sbPen = new StringBuilder();

            if (penalidade.AutoInfracao.FiscalizacaoOcorrencia.Intimacoes != null)
            {
                foreach (AutoIntimacaoCDL obj in penalidade.AutoInfracao.FiscalizacaoOcorrencia.Intimacoes)
                {
                    sbObs.AppendLine("(" + obj.DataIntimacao + ") " + obj.Observacao);
                    sbNro.Append(obj.NumeroIntimacao + ", ");
                }
            }

            if (penalidade.AutoInfracao.FiscalizacaoOcorrencia.Fiscalizacao.Pessoa.AtividadesCNAE != null)
            {
                foreach (AtividadeEconomicaCNAECDL obj in penalidade.AutoInfracao.FiscalizacaoOcorrencia.Fiscalizacao.Pessoa.AtividadesCNAE)
                {
                    sbAtv.Append(obj.Descricao + ";");
                }
            }
            ReportParameter Parametro = new ReportParameter("Atividades", sbAtv.ToString());

            if (penalidade.DispositivosLegais != null)
            {
                foreach (VsDispLegalPenalidadeCDL obj in penalidade.DispositivosLegais)
                {
                    sbPen.Append(obj.DispositivoLegal.Descricao + ";");
                }
            }

            parametros.Add(new ReportParameter("DescIntimacao", sbObs.ToString()));
            parametros.Add(new ReportParameter("NroIntimacao", sbNro.ToString()));
            parametros.Add(new ReportParameter("DispLegal", sbPen.ToString()));
            parametros.Add(new ReportParameter("Atividades", sbAtv.ToString()));
            parametros.Add(new ReportParameter("EnderecoVisa", Singleton<SisParametroBLL>.Instance.RetornaParametro(3,1).Valor));
            parametros.Add(new ReportParameter("NumPenalidade", penalidade.Id.ToString()));

            PreencheParametroItens(penalidade, parametros);

            return parametros;
        }

        private void PreencheParametroItens(AutoPenalidadeCDL penalidade, IList<ReportParameter> parametros)
        {
            foreach (PenalidadeItemCDL item in penalidade.Itens)
            {
                switch (item.PenalidadeTipo.Codigo)
                {
                    case 1: { parametros.Add(new ReportParameter("tipo1", "x")); break; }
                    case 2: { parametros.Add(new ReportParameter("tipo2", "x")); break; }
                    case 3: { parametros.Add(new ReportParameter("tipo3", "x")); break; }
                    case 4: { parametros.Add(new ReportParameter("tipo4", "x")); break; }
                    case 5: { parametros.Add(new ReportParameter("tipo5", "x")); break; }
                    case 6: { parametros.Add(new ReportParameter("tipo6", "x")); break; }
                    case 7: { parametros.Add(new ReportParameter("tipo7", "x")); break; }
                    case 8: { parametros.Add(new ReportParameter("tipo8", "x")); break; }
                    case 9: { parametros.Add(new ReportParameter("tipo9", "x")); break; }
                    case 10: { parametros.Add(new ReportParameter("tipo10", "x")); break; }
                    case 11: { parametros.Add(new ReportParameter("tipo11", "x")); break; }
                    case 12: { parametros.Add(new ReportParameter("tipo12", "x")); break; }
                    case 13: { parametros.Add(new ReportParameter("tipo13", "x")); break; }
                }
            }

        }

    }
}
