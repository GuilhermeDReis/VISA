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
    public partial class LogradourosBairros : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void gridLogradourosBairros_RowDeleted(object sender, DevExpress.Web.Data.ASPxDataDeletedEventArgs e)
        {
            ExibirMensagem("deletado", sender);
        }

        protected void gridLogradourosBairros_RowInserted(object sender, DevExpress.Web.Data.ASPxDataInsertedEventArgs e)
        {
            ExibirMensagem("cadastrado", sender);
        }

        protected void gridLogradourosBairros_RowUpdated(object sender, DevExpress.Web.Data.ASPxDataUpdatedEventArgs e)
        {
            ExibirMensagem("alterado", sender);

        }

        private void ExibirMensagem(string tipoCadastro, object sender)
        {
            //Aviso Sucesso
            (Master as Page).FPopupMensagem.ApresentarMensagemCallback("Registro " + tipoCadastro + " com sucesso.", "Sucesso", 300,
                FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Ok, sender as ASPxWebControl);
        }

        protected void gridLogradourosBairros_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            //TipoLogradouro
            var grid = sender as ASPxGridView;
            var id = Convert.ToInt32(grid.GetRowValues(e.ListSourceRowIndex, "IdLogradouro"));

            if (e.Column.FieldName.Equals("TipoLogradouro"))
            {
                e.Value = Singleton<LogradouroBLL>.Instance.SelectByKey(id).LogradouroTipo.Descricao;
            }
        }

    }
}