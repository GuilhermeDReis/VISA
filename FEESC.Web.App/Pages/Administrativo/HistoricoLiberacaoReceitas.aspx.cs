using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Administrativo
{
    public partial class HistoricoLiberacaoReceitas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        //protected void gridHistoricoLiberacaoReceitas_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        //{
        //    var idUsuario = Convert.ToInt32(e.NewValues["Usuario.Id"]);

        //    var idMedicoDentista = Convert.ToInt32(e.NewValues["MedicoDentista.Id"]);

        //    e.NewValues.Add("Usuario", Singleton<SisUsuarioSiatuBLL>.Instance.SelectByKey(idUsuario));

        //    e.NewValues.Add("MedicoDentista", Singleton<MedicoDentistaBLL>.Instance.SelectByKey(idMedicoDentista));

        //    e.NewValues.Remove("Usuario.Id");

        //    e.NewValues.Remove("Usuario.Nome");

        //    e.NewValues.Remove("MedicoDentista.Id");

        //}
             
        protected void odsLiberacaoTipo_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            var numLinhaExpandida = hfLinhaExpandida.Get("index");
            var id = Convert.ToInt32(gridHistoricoLiberacaoReceitas.GetRowValues(Convert.ToInt32(numLinhaExpandida), "Id"));
            
            e.InputParameters["idReceitaLiberacao"] = id;
        }

        protected void ASPxPopupMenu1_ItemClick(object source, DevExpress.Web.MenuItemEventArgs e)
        {

        }
       
    }
}