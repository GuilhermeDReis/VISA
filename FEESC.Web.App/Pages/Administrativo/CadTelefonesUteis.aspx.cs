using DevExpress.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Administrativo
{
    public partial class CadTelefonesUteis : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void gridTelefonesUteis_RowDeleted(object sender, DevExpress.Web.Data.ASPxDataDeletedEventArgs e)
        {
            ExibirMensagem("deletado", sender);
        }

        protected void gridTelefonesUteis_RowInserted(object sender, DevExpress.Web.Data.ASPxDataInsertedEventArgs e)
        {
            ExibirMensagem("cadastrado", sender);
        }

        protected void gridTelefonesUteis_RowUpdated(object sender, DevExpress.Web.Data.ASPxDataUpdatedEventArgs e)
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