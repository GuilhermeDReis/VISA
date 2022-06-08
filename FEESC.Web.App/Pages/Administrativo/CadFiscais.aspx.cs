using DevExpress.Web;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.Faema;
using FEESC.Model.BLL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Administrativo
{
    public partial class CadFiscais : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void gridFiscais_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {

            var idUsuario = Convert.ToInt32(e.NewValues["Usuario.Nome"]);

            e.NewValues.Add("Usuario", Singleton<UsuarioBLL>.Instance.SelectByKey(idUsuario));

            e.NewValues.Remove("Usuario.Nome");
                     
            var idTipoFiscal = Convert.ToInt32(e.NewValues["TipoFiscal.Id"]);

            e.NewValues.Add("TipoFiscal", Singleton<GnTipoFiscalBLL>.Instance.SelectByKey(idTipoFiscal));

            e.NewValues.Remove("TipoFiscal.Id");

            e.NewValues.Remove("Usuario.Nome");

            e.NewValues.Remove("Usuario.Id");

            e.NewValues.Add("Aplicacao", Singleton<SisAplicacaoBLL>.Instance.SelectByKey(3));
            
        }

        protected void gridFiscais_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {

            var idUsuario = 0;


            if (e.OldValues["Usuario.Nome"].ToString() == e.NewValues["Usuario.Nome"].ToString())
            {
                idUsuario = Convert.ToInt32(e.NewValues["Usuario.Id"]);
            }
            else
            {
                idUsuario = Convert.ToInt32(e.NewValues["Usuario.Nome"]);
            }


            if (e.OldValues["Ativo"].ToString() != e.NewValues["Ativo"].ToString() && e.NewValues["Ativo"].ToString() == "False")
            {
                e.NewValues.Add("DataHoraInativacao", DateTime.Now);
            }
            else
            {
                e.NewValues["ObsInativacao"] = "";
            }

            e.NewValues.Add("Usuario", Singleton<UsuarioBLL>.Instance.SelectByKey(idUsuario));

            var idTipoFiscal = Convert.ToInt32(e.NewValues["TipoFiscal.Id"]);

            e.NewValues.Add("TipoFiscal", Singleton<GnTipoFiscalBLL>.Instance.SelectByKey(idTipoFiscal));

            e.NewValues.Add("Aplicacao", Singleton<SisAplicacaoBLL>.Instance.SelectByKey(3));


            e.NewValues.Remove("Usuario.Nome");
            e.OldValues.Remove("Usuario.Nome");

            e.NewValues.Remove("Usuario.Id");
            e.OldValues.Remove("Usuario.Id");

            e.NewValues.Remove("TipoFiscal.Id");
            e.OldValues.Remove("TipoFiscal.Id");

        }

       
        protected void gridFiscais_RowInserted(object sender, DevExpress.Web.Data.ASPxDataInsertedEventArgs e)
        {
            ExibirMensagem("cadastrado", sender);

        }

        protected void gridFiscais_RowDeleted(object sender, DevExpress.Web.Data.ASPxDataDeletedEventArgs e)
        {
            ExibirMensagem("deletado", sender);

        }

        protected void gridFiscais_RowUpdated(object sender, DevExpress.Web.Data.ASPxDataUpdatedEventArgs e)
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