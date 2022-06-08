using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.EmitirProcesso.UserControl
{
    public partial class UcAlteraDataValidade : System.Web.UI.UserControl
    {
        public ProcessoCDL processo { get; set; }
        public TipoProcessoCDL tipoProcesso { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnAlteraDataValidade_Load(object sender, EventArgs e)
        {
            if (processo != null)
                btnAlteraDataValidade.ClientSideEvents.Click = "function(s,e){ AlterarDataValidade(" + processo.Id + ", dtNovaDataVenc.GetValue(), 'popupAlterarDataVenc.Hide();cbConteudoPag.PerformCallback();'); }";
        }

        protected void hlDataValidade_Load(object sender, EventArgs e)
        {
            hlDataValidade.ClientVisible = tipoProcesso != null && (tipoProcesso.Id == 2 || tipoProcesso.Id == 3 || tipoProcesso.Id == 12 || tipoProcesso.Id == 29);
        }
    }
}