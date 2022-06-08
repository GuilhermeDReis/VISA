using DevExpress.Web;
using FEESC.Framework;
using FEESC.Framework.List;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Administrativo
{
    public partial class CadDocumentosAto : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void ASPxCallbackAtos_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            string[] ids = e.Parameter.Split('|');

            var idAto = Convert.ToInt32(ids[0]);
            var idDoc = Convert.ToInt32(ids[1]);

            //monta objeto
            var docAto = new VsDocumentoAtoCDL();
            docAto.Ato = Singleton<AtoBLL>.Instance.SelectByKey(idAto);
            docAto.Documento = Singleton<DocumentoBLL>.Instance.SelectByKey(idDoc);

            ITransaction trans = Singleton<VsDocumentoAtoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                Singleton<VsDocumentoAtoBLL>.Instance.Insert(docAto);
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

        protected void CallBackInserirAto_Callback(object source, CallbackEventArgs e)
        {
            //Deserializa objeto vindo do javascript
            JavaScriptSerializer ser = new JavaScriptSerializer();
            var dict = ser.Deserialize<Dictionary<string, object>>(e.Parameter);

            var validade = dict["ValidadeAlvaraInicial"] == null ? new DateTime(1900, 01, 01).ToString() : dict["ValidadeAlvaraInicial"];

            var ato = new AtoCDL();
            ato.GrupoAto = Singleton<GrupoAtoBLL>.Instance.SelectByKey(Convert.ToInt32(dict["GrupoAto"]));
            ato.RiscoEpidemiologico = Singleton<VsRiscoEpidemiologicoBLL>.Instance.SelectByKey(Convert.ToInt32(dict["RiscoEpidemiologico"]));
            ato.Cnae = Singleton<AtividadeEconomicaCNAEBLL>.Instance.SelectByKey(Convert.ToInt32(dict["AtividadeEconomicaCNAE"]));
            ato.Codigo = dict["Codigo"].ToString();
            ato.Descricao = dict["Descricao"].ToString();
            ato.RequerAnalise = Convert.ToBoolean(dict["RequerAnalise"].ToString());
            ato.RequerTecnico = Convert.ToBoolean(dict["RequerTecnico"].ToString());
            ato.RequerQtdade = Convert.ToBoolean(dict["RequerQtdade"].ToString());
            ato.AtoPessoaFisica = Convert.ToBoolean(dict["AtoPessoaFisica"].ToString());
            ato.AtoTransporte = Convert.ToBoolean(dict["AtoTransporte"].ToString());
            ato.Exclusivo = Convert.ToBoolean(dict["Exclusivo"].ToString());
            ato.Ativo = Convert.ToBoolean(dict["Ativo"].ToString());
            ato.Valor = Convert.ToDouble(dict["Valor"].ToString());
            ato.Observacao = dict["Observacao"].ToString();
            ato.ValidadeAlvaraInicial = DateTime.Parse(validade.ToString(), CultureInfo.InvariantCulture);

            var i = Singleton<AtoBLL>.Instance;

            ITransaction trans = i.CurrentSession.BeginTransaction();
            try
            {
                i.Insert(ato);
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

        protected void CallBackAto_Callback(object source, CallbackEventArgs e)
        {
            var ato = Singleton<AtoBLL>.Instance.SelectByKey(Convert.ToInt32(e.Parameter));
            
            Session.Add("Descricao", ato.Descricao);

        }

        protected void CallBackInserirDocumento_Callback(object source, CallbackEventArgs e)
        {
            //Deserializa objeto vindo do javascript
            JavaScriptSerializer ser = new JavaScriptSerializer();
            var dict = ser.Deserialize<Dictionary<string, object>>(e.Parameter);

            var documento = new DocumentoCDL();
            documento.TipoDocumento = Singleton<ViTipoDocumentoBLL>.Instance.SelectByKey(Convert.ToInt32(dict["TipoDocumento"]));
            documento.Descricao = dict["Descricao"].ToString();
            documento.Aplicacao = 3;

            var i = Singleton<DocumentoBLL>.Instance;

            ITransaction trans = i.CurrentSession.BeginTransaction();
            try
            {
                i.Insert(documento);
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

        protected void ASPxGridView1_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {
            var idGrupoAto = Convert.ToInt32(e.NewValues["GrupoAto.Descricao"]);
            e.NewValues.Add("GrupoAto", Singleton<GrupoAtoBLL>.Instance.SelectByKey(idGrupoAto));
            e.NewValues.Remove("GrupoAto.Descricao");

            var idRisco = Convert.ToInt32(e.NewValues["RiscoEpidemiologico.Descricao"]);
            e.NewValues.Add("RiscoEpidemiologico", Singleton<VsRiscoEpidemiologicoBLL>.Instance.SelectByKey(idRisco));
            e.NewValues.Remove("RiscoEpidemiologico.Descricao");

            var idCNAE = Convert.ToInt32(e.NewValues["Cnae.Descricao"]);
            e.NewValues.Add("Cnae", Singleton<AtividadeEconomicaCNAEBLL>.Instance.SelectByKey(idCNAE));
            e.NewValues.Remove("Cnae.Descricao");
           
        }
       
    }
}