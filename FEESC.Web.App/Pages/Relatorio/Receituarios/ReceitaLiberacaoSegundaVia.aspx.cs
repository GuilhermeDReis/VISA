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
using FEESC.Model.BLL;

namespace Visa.Pages.Relatorio.Receituarios
{
    public partial class ReceitaLiberacaoSegundaVia : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            CriarRelatorio();
        }

        public void CriarRelatorio()
        {
            int idLiberacao = Convert.ToInt32(this.Page.Request.Params["ID"]);
            ReceitaLiberacaoCDL ReceitaLiberada = Singleton<ReceitaLiberacaoBLL>.Instance.SelectByKey(idLiberacao);
            string rotuloPosto, Especialidade, nomePosto = "";

            var enderecoConsultorio = Singleton<VsEnderecoConsultorioMedicoBLL>.Instance.RetornaEnderecoPorIdMedicoDentista(ReceitaLiberada.MedicoDentista.Id);

            if (ReceitaLiberada.PessoaPostoSaude == null)
            {
                nomePosto = "";
                rotuloPosto = "";
            }
            else
            {
                nomePosto = ReceitaLiberada.PessoaPostoSaude.Nome;
                rotuloPosto = "Posto:";
            }

            if (ReceitaLiberada.MedicoDentista.AtivMedica == null)
                Especialidade = "";
            else
                Especialidade = ReceitaLiberada.MedicoDentista.AtivMedica.Descricao;

            ReportDataSource ds = new ReportDataSource();
            ReportDataSource dsTipo = new ReportDataSource();
            List<ReceitaLiberacaoCDL> listaReceita = new List<ReceitaLiberacaoCDL>();
            listaReceita.Add(ReceitaLiberada);
            ds.Name = "ReceitaLiberacaoCDL";
            ds.Value = listaReceita;
            dsTipo.Name = "ReceitaLiberacaoTipoCDL";
            List<ReceitaLiberacaoTipoCDL> receita = new List<ReceitaLiberacaoTipoCDL>();
            int i = 0;
            string tipoA = "N";

            foreach (ReceitaLiberacaoTipoCDL receitaTipo in listaReceita[0].LiberacaoTipo)
            {
                if (receitaTipo.ReceitaTipo.Codigo == "A" && listaReceita[0].LiberacaoTipo.Count == 1)
                {
                    receita.Add(listaReceita[0].LiberacaoTipo[i]);
                    tipoA = "S";
                    i++;
                }
                else if (receitaTipo.ReceitaTipo.Codigo != "A")
                {
                    receita.Add(listaReceita[0].LiberacaoTipo[i]);
                    i++;
                }
                else
                    i++;
            }

            dsTipo.Value = receita;
            ReportViewer1.LocalReport.DataSources.Clear();
            ReportViewer1.LocalReport.DataSources.Add(ds);
            ReportViewer1.LocalReport.DataSources.Add(dsTipo);

            ReportParameter[] RptParameters = new ReportParameter[7];
            SisUsuarioCDL usuariologado = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();

            RptParameters[0] = new ReportParameter("USUARIO_LOGADO", usuariologado.Nome);
            RptParameters[1] = new ReportParameter("NOMEPOSTO", nomePosto);
            RptParameters[2] = new ReportParameter("ROTULOPOSTO", rotuloPosto);
            RptParameters[3] = new ReportParameter("ESPECIALIDADE", Especialidade);
            RptParameters[4] = new ReportParameter("TIPOA", tipoA);

            string nomeRequisitante = ReceitaLiberada.NomeMedicoDentista;

            if (ReceitaLiberada.MedicoDentista.PfPjSiatu.CpfCnpj == "07.821.223/0001-69")
                nomeRequisitante = "Secretaria Municipal de Promoção da Saúde";

            RptParameters[5] = new ReportParameter("NOMEREQUISITANTE", String.IsNullOrEmpty(nomeRequisitante) ? "" : nomeRequisitante);
            RptParameters[6] = new ReportParameter("ENDERECOCONSULTORIO", enderecoConsultorio != null ? enderecoConsultorio.RetornaEnderecoCompleto() : "");

            string mimeType = null;
            string encoding = null;
            string fileNameExtension = null;
            string[] streams = null;
            Warning[] warnings = null;

            ReportViewer1.LocalReport.SetParameters(RptParameters);
            byte[] bytes = ReportViewer1.LocalReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);
            Response.Buffer = true;
            Response.Clear();

            Response.ContentType = "text/pdf";
            Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}.pdf", ReceitaLiberada.Id));

            Response.BinaryWrite(bytes);
            Response.Flush();
            Response.End();
        }
    }
}
