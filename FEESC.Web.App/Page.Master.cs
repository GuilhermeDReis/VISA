using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using FEESC.Framework.CDL;
using FEESC.Framework;
using FEESC.Framework.BLL;
using DevExpress.Web;
using FEESC.Componentes.Generico;

public partial class Page : System.Web.UI.MasterPage
{

    public Coolite.Ext.Web.ScriptManager ScriptManagerMaster
    {
        get { return ScriptManagerCoolite; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        
    }

    public void MostrarAvisoPostback(string msg)
    {
        FPopupAvisoCallback1.MostraAvisoPopupPostback(msg);
    }

    public void MostrarAvisoCallback(string msg, ASPxWebControl webControl)
    {
        FPopupAvisoCallback1.MostraAvisoPopupCallback(msg, webControl);
    }

    public void ApresentarAvisoPostback(string msg)
    {
        //FPopupAvisoCallback1.MostraAvisoPopupPostback(msg);
        FPopupMensagem1.ApresentarMensagemPostback(msg);
    }

    public void ApresentarAvisoCallback(string msg, ASPxWebControl webControl)
    {
        //FPopupAvisoCallback1.MostraAvisoPopupCallback(msg, webControl);
        FPopupMensagem1.ApresentarMensagemCallback(msg, webControl);
    }

    public FPopupMensagem FPopupMensagem { get { return FPopupMensagem1; } }
    public FPopupAvisoBarra FPopupAvisoBarraMaster { get { return FPopupAvisoBarra1; } }

}
