using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Administrativo
{
    public partial class CadTipoProcesso : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void CallBackDocumentosVincular_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            //Deserializa objeto vindo do javascript
            JavaScriptSerializer ser = new JavaScriptSerializer();
            var dict = ser.Deserialize<Dictionary<string, object>>(e.Parameter);

            var idTipoProcesso = Convert.ToInt32(gridTipoProcesso.GetRowValues(Convert.ToInt32(dict["LinhaExpandida"].ToString()), "Id"));
            var idDocumento = Convert.ToInt32(dict["idDocumento"]);

            var i = Singleton<DocumentoBLL>.Instance;

            ITransaction trans = i.CurrentSession.BeginTransaction();
            try
            {
                i.VinculaDocumentoTipoProcesso(idDocumento, idTipoProcesso);
                trans.Commit();
                (Master as Page).FPopupMensagem.ApresentarMensagemCallback("Registro adicionado com sucesso.", "Sucesso", 300, FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Ok, source as ASPxWebControl);

            }
            catch (Exception ex)
            {
                trans.Rollback();
                var tk = Global.Log(ex);
                //AVISO CUSTOMIZADO DO ERRO
                (Master as Page).FPopupMensagem.ApresentarMensagemCallback("Ocorreu algum erro ao inserir registro, Token: " + tk, "Erro", 300, FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Erro, source as ASPxWebControl);
            }
        }

        protected void odsDocumentos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            var numLinhaExpandida = hfLinhaExpandida.Get("index");
            var id = Convert.ToInt32(gridTipoProcesso.GetRowValues(Convert.ToInt32(numLinhaExpandida), "Id"));
            e.InputParameters["idTipoProcesso"] = id;
        }

        protected void CallBackDesvincularDocumento_Callback(object source, CallbackEventArgs e)
        {
            ASPxGridView gridDocumentos = gridTipoProcesso.FindDetailRowTemplateControl(Convert.ToInt32(hfLinhaExpandida.Get("index")), "gridDocumentos") as ASPxGridView;


            var numLinhaExpandida = hfLinhaExpandida.Get("index");

            var idDocumento = Convert.ToInt32(gridDocumentos.GetRowValues(Convert.ToInt32(e.Parameter), "Id"));

            var idTipoProcesso = Convert.ToInt32(gridTipoProcesso.GetRowValues(Convert.ToInt32(numLinhaExpandida), "Id"));

            var i = Singleton<DocumentoBLL>.Instance;

            ITransaction trans = i.CurrentSession.BeginTransaction();

            var idDeletar = i.RetornaIdDocumentoTipoProcesso(idTipoProcesso, idDocumento);

            try
            {
                i.DesvinculaDocumentoTipoProcesso(idDeletar);
                trans.Commit();
                (Master as Page).FPopupMensagem.ApresentarMensagemCallback("Registro deletado com sucesso.", "Sucesso", 300, FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Ok, source as ASPxWebControl);

            }
            catch (Exception ex)
            {
                trans.Rollback();
                var tk = Global.Log(ex);
                //AVISO CUSTOMIZADO DO ERRO
                (Master as Page).FPopupMensagem.ApresentarMensagemCallback("Ocorreu algum erro ao deletar registro, Token: " + tk, "Erro", 300, FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Erro, source as ASPxWebControl);
           
            }
        }
    }
}