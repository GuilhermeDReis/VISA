using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Framework.BLL;

namespace Visa.Pages
{
    public partial class Fiscais_Processos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                hf.Value = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id.ToString();
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["FiscalProcesso"] = null;
            TabContainerProcessos.Visible = false;

            Session["FiscalProcesso"] = GridView1.SelectedValue;
            TabContainerProcessos.Visible = true;
        }

        protected void GridView1_PageIndexChanged(object sender, EventArgs e)
        {
            Session["FiscalProcesso"] = null;
            TabContainerProcessos.Visible = false;
            GridView1.SelectedIndex = -1;
        }
    }
}
