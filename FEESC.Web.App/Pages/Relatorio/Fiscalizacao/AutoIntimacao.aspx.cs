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
using NHibernate.Mapping;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using Microsoft.Reporting.WebForms;
using System.Collections.Generic;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Visa;
using Visa.Reports.Fiscalizacao;
using System.IO;
using DevExpress.XtraReports.Web;

namespace Visa
{
    public partial class AutoIntimacao : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Visa.Reports.Fiscalizacao.RelAutoIntimacao relauto = new Visa.Reports.Fiscalizacao.RelAutoIntimacao(Convert.ToInt32(this.Page.Request.Params["ID"]));
            ReportViewer1.Report = relauto;
        }
    }
}
