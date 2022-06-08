using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.FiscalizacaoProcesso.UserControls
{
    public partial class UcLancamentos : System.Web.UI.UserControl
    {
        public ProcessoCDL processo { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void odsLancamentos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idProcesso"] = processo.Id;
        }
    }
}