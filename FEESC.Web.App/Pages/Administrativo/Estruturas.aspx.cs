using DevExpress.Web;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Visa;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace Visa.Pages.Administrativo
{
    public partial class Estruturas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void CallbackInsert_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            //Deserializa objeto vindo do javascript
            JavaScriptSerializer ser = new JavaScriptSerializer();
            var dict = ser.Deserialize<Dictionary<string, object>>(e.Parameter);
            var id =  hfEstrutura.Get("Id").ToString();

            SisEstruturaCDL estr = null; //? new SisEstruturaCDL() : Singleton<SisEstruturaBLL>.Instance.SelectByKey(Convert.ToInt32(hfEstrutura.Get("Id")));
            estr =  string.Equals(id,"0") ? new SisEstruturaCDL() : Singleton<SisEstruturaBLL>.Instance.SelectByKey(Convert.ToInt32(hfEstrutura.Get("Id")));
                        
            //ESTRUTURAS
            estr.Tipo = (FEESC.Framework.CDL.SisEstruturaCDL.EstruturaTipo)Convert.ToInt32(dict["Tipo"].ToString());
            estr.EstruturaPai = Singleton<SisEstruturaBLL>.Instance.SelectByKey(Convert.ToInt32(dict["EstruturaPaiId"].ToString()));
            estr.Titulo = dict["Titulo"].ToString();
            estr.VerNoMenu = Convert.ToBoolean(dict["VisualizarMenu"].ToString());

            //FORMULARIO
            estr.Controller = dict["Controller"].ToString() == "" ? null : dict["Controller"].ToString();
            estr.CtrlFilterFields = dict["CampoLigacaoPai"].ToString() == "" ? null : dict["CampoLigacaoPai"].ToString();
            estr.CtrlStartArgument = dict["ParametroInicialController"].ToString() == "" ? null : dict["ParametroInicialController"].ToString();
            estr.CtrlStartCommand = dict["ComandoInicialController"].ToString() == "" ? null : dict["ComandoInicialController"].ToString();
            estr.CtrlView = dict["VisaoInicial"].ToString() == "" ? null : dict["VisaoInicial"].ToString();
            estr.CtrlSelectionMode = dict["SelecaoGrid"].ToString() == "" ? 0 :
                 (FEESC.Framework.CDL.SisEstruturaCDL.EstruturaSelection)Convert.ToInt32(dict["SelecaoGrid"].ToString());

            //PAGINA
            estr.Url = dict["URL"].ToString() == "" ? null : dict["URL"].ToString();

            //AGENDA
            estr.AgendaCampoFim = dict["DataFim"].ToString() == "" ? null : dict["DataFim"].ToString();
            estr.AgendaCampoInicio = dict["DataInicio"].ToString() == "" ? null : dict["DataInicio"].ToString();
            estr.AgendaCampoTexto = dict["TextoAgenda"].ToString() == "" ? null : dict["TextoAgenda"].ToString();
            estr.AgendaCampoId = dict["ChavePrimaria"].ToString() == "" ? null : dict["ChavePrimaria"].ToString();

            var i = Singleton<SisEstruturaBLL>.Instance;

            ITransaction trans = i.CurrentSession.BeginTransaction();
            try
            {

                if (estr.Id == 0)
                {
                    i.Insert(estr);
                }
                else
                {
                    i.Update(estr);
                }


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

        protected void gridEstruturas_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {


        }

        protected void CallbackUpdate_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (!String.IsNullOrEmpty(e.Parameter.ToString()))
            {
                var estrutura = Singleton<SisEstruturaBLL>.Instance.SelectByKey(Convert.ToInt32(e.Parameter));

                JavaScriptSerializer js = new JavaScriptSerializer();

                var estr = new
                {
                    Id = estrutura.Id,
                    Tipo = estrutura.Tipo,
                    EstruturaPaiId = estrutura.EstruturaPai.Id,
                    EstruturaPaiTitulo = estrutura.EstruturaPai.Titulo.ToString(),
                    Titulo = estrutura.Titulo,
                    VisualizarMenu = estrutura.VerNoMenu,
                    Controller = estrutura.Controller,
                    CampoLigacaoPai = estrutura.CtrlFilterFields,
                    VisaoInicial = estrutura.CtrlView,
                    ComandoInicialController = estrutura.CtrlStartCommand,
                    ParametroInicialController = estrutura.CtrlStartArgument,
                    SelecaoGrid = estrutura.CtrlSelectionMode,
                    URL = estrutura.Url,
                    ChavePrimaria = estrutura.AgendaCampoId,
                    TextoAgenda = estrutura.AgendaCampoTexto,
                    DataInicio = estrutura.AgendaCampoInicio,
                    DataFim = estrutura.AgendaCampoFim
                };

                string json = js.Serialize(estr);
                e.Result = json;
            }
        }
    }
}