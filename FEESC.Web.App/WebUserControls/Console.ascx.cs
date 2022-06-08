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

namespace Visa.WebUserControls {
    public partial class Console : System.Web.UI.UserControl {
        /// <summary>
        /// Endereço da página que corresponde a tela de Help
        /// </summary>
        public String UrlHelp {
            get {
                if (ViewState["UrlHelp"] != null) {
                    return ViewState["UrlHelp"].ToString();
                } else
                    return "";
            }
            set { ViewState["UrlHelp"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e) {

        }

        protected void lkBtHelp_Click(object sender, EventArgs e) {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Ajuda", "parent.CreateWindow('HelpPage', 'Help','Help/HelpVisa.htm');", true);            
        }
    }
}