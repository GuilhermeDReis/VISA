using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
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
    public partial class CadResponsaveisTecnicos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void CallbackConselho_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            //Deserializa objeto vindo do javascript
            JavaScriptSerializer ser = new JavaScriptSerializer();

            var dict = ser.Deserialize<Dictionary<string, object>>(e.Parameter);

            //Monta consulta para inserir no banco
            var r = new ResponsavelTecnicoCDL();

            r.ConselhoTecnico = Singleton<ConselhoTecnicoBLL>.Instance.SelectByKey(Convert.ToInt32(dict["IdConselho"]));

            r.NroConselho = dict["NroConselho"].ToString();

            r.Aprovado = dict["Aprovado"] == null ? false : Boolean.Parse(dict["Aprovado"].ToString());

            r.Pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(Convert.ToInt32(dict["IdPessoa"]));


            //Persistencia
            var i = Singleton<ResponsavelTecnicoBLL>.Instance;

            ITransaction trans = i.CurrentSession.BeginTransaction();
            try
            {
                i.Insert(r);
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