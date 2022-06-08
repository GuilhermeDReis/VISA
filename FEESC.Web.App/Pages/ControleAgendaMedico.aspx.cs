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

namespace Visa.Pages {
    public partial class ControleAgendaMedico : System.Web.UI.Page {
        protected void Page_Load(object sender, EventArgs e) {
            TextBox1.Focus();
            }

        protected void btnFiltrar_Click(object sender, EventArgs e) {
            Session["DATA_AGENDA"] = TextBox1.Text;
            }
        }
    }
