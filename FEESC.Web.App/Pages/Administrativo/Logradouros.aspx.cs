using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Administrativo
{
    public partial class Logradouros : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

       
        protected void gridLogradouros_CustomUnboundColumnData1(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            //TipoLogradouro
            var grid = sender as ASPxGridView;
            var id = Convert.ToInt32(grid.GetRowValues(e.ListSourceRowIndex, "Id"));

            if (e.Column.FieldName.Equals("Tipo"))
            {
                e.Value = Singleton<LogradouroBLL>.Instance.SelectByKey(id).LogradouroTipo.Descricao;
            }
        }

    }
}