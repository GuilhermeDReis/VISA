using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using DevExpress.Web;
using FEESC.Model.CDL.Visa;

namespace Visa.Pages.Afe
{
    public partial class ConsultaAfe : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void ASPxGridView1_CustomButtonCallback(object sender, DevExpress.Web.ASPxGridViewCustomButtonCallbackEventArgs e)
        {
            if (e.ButtonID == "emitir")
            {
                var autorizacao = ASPxGridView1.GetRow(e.VisibleIndex) as VsAutorizacaoFuncionamentoCDL;
                if (autorizacao != null)
                    ASPxWebControl.RedirectOnCallback("ImprimirAutorizacaoFuncionamento.aspx?ID=" + autorizacao.Id);
            }
        }
    }
}
