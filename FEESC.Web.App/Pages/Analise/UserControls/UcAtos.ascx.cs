using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Analise.UserControls
{
    public partial class UcAtos : System.Web.UI.UserControl
    {
        public TipoProcessoCDL tipoProcesso { get; set; }
        public ProcessoCDL processo { get; set; }
        public AlvaraSanitarioCDL AlvaraSanitario { get; set; }
        public LicencaTransporteCDL LicencaTransporte { get; set; }

        public void AtualizaComponentes()
        {
            gvAtos.DataBind();
            gvAtosInseridos.DataBind();
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void gvAtos_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvAtos.DataBind();
        }

        protected void pAtosInseridos_Init(object sender, EventArgs e)
        {
            if(tipoProcesso != null)
                pAtosInseridos.ClientVisible = tipoProcesso.Id == 61;
        }

        protected void odsAtosUniversal_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["tipoProcesso"] = tipoProcesso;
            e.InputParameters["processo"] = processo;
            e.InputParameters["alvaraSanitario"] = AlvaraSanitario;
            e.InputParameters["licencaTransporte"] = LicencaTransporte;
        }

        protected void odsAtosInseridos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            var inclusao = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.RetornaInclusaoPorProcesso(processo.Id);
            if (inclusao == null)
            {
                e.Cancel = true;
                return;
            }
            e.InputParameters["idInclusao"] = inclusao.Id;
        }

        protected void gvAtosInseridos_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvAtosInseridos.DataBind();
        }

        protected void gvAtos_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "ValorTotal")
            {
                decimal price = Convert.ToDecimal(e.GetListSourceFieldValue("ValorReal"));
                int quantity = Convert.ToInt32(e.GetListSourceFieldValue("Quantidade"));
                e.Value = price * quantity;
            }
        }

        protected void gvAtosInseridos_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "ValorTotal")
            {
                decimal price = Convert.ToDecimal(e.GetListSourceFieldValue("Ato.ValorReal"));
                int quantity = Convert.ToInt32(e.GetListSourceFieldValue("Quantidade"));
                e.Value = price * quantity;
            }
        }
    }
}