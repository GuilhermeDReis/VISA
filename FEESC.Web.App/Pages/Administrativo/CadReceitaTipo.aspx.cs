using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Administrativo
{
    public partial class CadReceitaTipo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void gridTipoReceituario_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            var grid = sender as ASPxGridView;

            var idParam = Convert.ToInt32(grid.GetRowValues(e.ListSourceRowIndex, "ReceitaParametro.Id"));

            var p = Singleton<ReceitaTipoBLL>.Instance.RetornaParametroPorId(idParam);

            if (e.Column.FieldName.Equals("Parametros"))
            {
                e.Value = p.CodigoRegiao + "/" + p.CodigoMunicipio + "/" + p.UF;
            }

        }

        protected void gridTipoReceituario_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {
            var idParam = Convert.ToInt32(e.NewValues["Parametros"]);
            e.NewValues.Add("ReceitaParametro", Singleton<ReceitaTipoBLL>.Instance.RetornaParametroPorId(idParam));

            e.NewValues.Remove("ReceitaParametro.Id");
            e.NewValues.Remove("Parametros");
        }

        protected void gridTipoReceituario_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {           

            if (e.NewValues["Parametros"].ToString().IndexOf("/") == -1) 
            {
                var idParam = Convert.ToInt32(e.NewValues["Parametros"]);
                e.NewValues.Add("ReceitaParametro", Singleton<ReceitaTipoBLL>.Instance.RetornaParametroPorId(idParam));
            }
            else
            {
                var grid = sender as ASPxGridView;

                var id = Convert.ToInt32(grid.GetRowValues(grid.EditingRowVisibleIndex, "Id"));
                
                e.NewValues.Add("ReceitaParametro", Singleton<ReceitaTipoBLL>.Instance.SelectByKey(id).ReceitaParametro);
                
            }                     

                e.NewValues.Remove("ReceitaParametro.Id");
                e.NewValues.Remove("Parametros");
        }

        protected void gridTipoReceituario_RowDeleted(object sender, DevExpress.Web.Data.ASPxDataDeletedEventArgs e)
        {
            ExibirMensagem("deletado", sender);
        }

        protected void gridTipoReceituario_RowInserted(object sender, DevExpress.Web.Data.ASPxDataInsertedEventArgs e)
        {
            ExibirMensagem("cadastrado", sender);

        }

        protected void gridTipoReceituario_RowUpdated(object sender, DevExpress.Web.Data.ASPxDataUpdatedEventArgs e)
        {
            ExibirMensagem("alterado", sender);
        }


        private void ExibirMensagem(string tipoCadastro, object sender)
        {
            //Aviso Sucesso
            (Master as Page).FPopupMensagem.ApresentarMensagemCallback("Registro " + tipoCadastro + " com sucesso.", "Sucesso", 300,
                FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Ok, sender as ASPxWebControl);
        }

    }
}