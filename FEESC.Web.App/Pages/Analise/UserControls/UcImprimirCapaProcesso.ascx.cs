using DevExpress.Web;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Analise.UserControls
{
    public partial class UcImprimirCapaProcesso : System.Web.UI.UserControl
    {
        public ProcessoCDL processo { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void cbImpCapa_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            Session["idProcesso"] = processo.Id;
            ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/EmissaoAlvara/EmissaoCapaProc.aspx");
        }
    }
}