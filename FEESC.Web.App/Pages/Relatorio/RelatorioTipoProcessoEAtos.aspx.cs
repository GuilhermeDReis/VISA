using DevExpress.Export;
using DevExpress.XtraPrinting;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Relatorio
{
    public partial class RelatorioTipoProcessoEAtos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btExportarResultados_Click(object sender, EventArgs e)
        {
            AtualizarGrid();

            gridRelatorioExporter.WriteXlsxToResponse(new XlsxExportOptionsEx { ExportType = ExportType.WYSIWYG });
        }

        private void AtualizarGrid()
        {
            var parameters = hfFiltro.Get("filtro").ToString().Split('|');

            gridRelatorio.DataSource = Singleton<AlvaraSanitarioBLL>.Instance.RetornaRelatorioTipoProcessoAto(parameters[0], parameters[1]);
            gridRelatorio.DataBind();
        }

        protected void gridRelatorio_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            AtualizarGrid();
        }

        protected void gridRelatorio_PageIndexChanged(object sender, EventArgs e)
        {
            AtualizarGrid();
        }
    }
}