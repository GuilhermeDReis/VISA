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
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;

namespace Visa
{
    public partial class PageLogin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Login.Focus();
        }

        protected void Login_LoggedIn(object sender, EventArgs e)
        {
            try
            {
                FormsAuthentication.RedirectFromLoginPage(Login.UserName, true);
            }
            catch
            {
                string aUrl = Request.QueryString["ReturnUrl"];
                FormsAuthentication.SetAuthCookie(Login.UserName, false);
                Response.Redirect(aUrl);
            }
        }

    }
}
