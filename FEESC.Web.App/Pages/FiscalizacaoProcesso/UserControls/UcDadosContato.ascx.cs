using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using Visa.Pages.Coordenacao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.FiscalizacaoProcesso.UserControls
{
    public partial class UcDadosContato : System.Web.UI.UserControl
    {
        public ProcessoCDL processo { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void odsDadosParaContato_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["processo"] = processo;
        }

        protected void gvDadosContato_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvDadosContato.DataBind();
        }
    }
}