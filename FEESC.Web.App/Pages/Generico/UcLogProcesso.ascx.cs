using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Generico
{
    public partial class UcLogProcesso : System.Web.UI.UserControl
    {
        public int IdProcesso { get; set; }

        public ProcessoCDL Processo { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            Processo = Processo == null? Singleton<ProcessoBLL>.Instance.SelectByKey(IdProcesso) : Processo;

            //gvAndamentosProc.DataSource = Singleton<VsVisaLogBLL>.Instance.RetornaLogsVisaDoProcesso(Processo.Id);
            gvAndamentosProc.DataSource = Singleton<VsVisaLogBLL>.Instance.RetornaLogsDoProcesso(Processo.Id);
            gvAndamentosProc.DataBind();
        }

        protected void gvAndamentosProc_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if(e.Column.FieldName.Equals("ProcessoStr"))
            {
                var proc = Processo; //Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(e.GetListSourceFieldValue("Processo")));
                e.Value = proc.ToString();
            }
            else if(e.Column.FieldName.Equals("Usuario"))
            {
                var idUser = Convert.ToInt32(e.GetListSourceFieldValue("IdUsuario"));
                if (idUser > 0)
                    e.Value = Singleton<SisUsuarioBLL>.Instance.SelectByKey(idUser).Nome;
            }
        }
    }
}