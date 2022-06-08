using DevExpress.Web;
using FEESC.Framework;
using FEESC.Framework.BLL;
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
    public partial class CadIsencoes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void CallbackVinculaDados_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            //Deserializa objeto vindo do javascript
            JavaScriptSerializer ser = new JavaScriptSerializer();
            var dict = ser.Deserialize<Dictionary<string, object>>(e.Parameter);

            var alvaraLicenca = new VsAlvaraLicencaIsencaoCDL();

            alvaraLicenca.Alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Convert.ToInt32(dict["IdAlvara"]));
            
            alvaraLicenca.Licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(Convert.ToInt32(dict["IdLicenca"]));
            
            alvaraLicenca.Situacao = Convert.ToInt32(dict["IdSituacao"]);

            alvaraLicenca.DataParecer = DateTime.Now;

            alvaraLicenca.Usuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            
            var i = Singleton<VsAlvaraLicencaIsencaoBLL>.Instance;

            ITransaction trans = i.CurrentSession.BeginTransaction();
            try
            {
                i.Insert(alvaraLicenca);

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
    }
}