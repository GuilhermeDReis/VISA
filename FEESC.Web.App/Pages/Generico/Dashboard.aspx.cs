using DevExpress.Utils;
using DevExpress.XtraCharts;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Generico
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void cbpDkNovidades_Load(object sender, EventArgs e)
        {
            lbSaudacao.Text = "Olá " + Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Nome.Split(' ')[0] + ".";
            var frase = Singleton<FraseBLL>.Instance.RetornaFraseAleatoria();
            hlNumNovasOc.Text = "'" + frase.Descricao + "' - " + frase.Autor;
        }

        protected void hlLinkOcEmDesen_Load(object sender, EventArgs e)
        {
            try
            {
                var fiscs = Singleton<VsFiscalizacaoBLL>.Instance.RetornaFiscalizacoesAguardandoFiscalizacaoFiscal(
               Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(
                   Convert.ToInt32(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu)).Id);
                hlLinkOcEmDesen.Text = Convert.ToString(fiscs.Count);
            }
            catch (Exception)
            {
            }
        }

        protected void hlLinkCardEmDesenv_Load(object sender, EventArgs e)
        {
            try
            {
                var funcs = Singleton<VsAnaliseDocumentacaoBLL>.Instance.RetornaAnalisesEnviadaAguardandoAnaliseFiscal(
               Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(
                   Convert.ToInt32(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu)).Id);

                hlLinkCardEmDesenv.Text = Convert.ToString(funcs.Count);
            }
            catch (Exception)
            {
            }
        }

        protected void gfOcorrencia_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //var graficoPorcentagem = dataViewGraficos.TemplateControl.FindControl("graficoPorcentagem") as WebChartControl;
                var ocorrencias = Singleton<ProcessoBLL>.Instance.RetornaListaEstatisticasProcessosVisa();
                if (ocorrencias == null)
                    return;
                Series serie = gfProcessos.Series[0];
                serie.ToolTipEnabled = DefaultBoolean.True;
                foreach (var item in ocorrencias)
                {
                    var point = new SeriesPoint()
                    {
                        ToolTipHint = item["ESTAGIO"].ToString()
                        ,
                        Values = new[] { Convert.ToDouble(item["QTD"]) },

                        Argument = item["ESTAGIO"].ToString()
                    };
                    serie.Points.Add(point);
                }
                serie.ToolTipPointPattern = "{HINT}: {V} ({VP:P2})";
                gfProcessos.SeriesSelectionMode = SeriesSelectionMode.Argument;
                gfProcessos.SelectionMode = ElementSelectionMode.Single;
            }
        }

        protected void gfCards_Load(object sender, EventArgs e)
        {

        }

        protected void cbDivs_Load(object sender, EventArgs e)
        {

        }
    }
}