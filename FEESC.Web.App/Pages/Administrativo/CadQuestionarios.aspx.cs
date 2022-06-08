using DevExpress.Web;
using DevExpress.Web.Data;
using FEESC.Framework;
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
    public partial class CadQuestionarios : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void gridQuestionario_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {
            e.NewValues.Add("IdAplicacao", 3);
        }

        protected void gridQuestionario_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            e.NewValues.Add("IdAplicacao", 3);
        }

        protected void odsQuestionarioQuestao_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            var numLinhaExpandida = hfLinhaExpandida.Get("index");
            var id = Convert.ToInt32(gridQuestionario.GetRowValues(Convert.ToInt32(numLinhaExpandida), "Id"));
            e.InputParameters["idQuestionario"] = id;
        }

        protected void CallbackQuestoes_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var numLinhaExpandida = hfLinhaExpandida.Get("index");
            var idQuestionario = Convert.ToInt32(gridQuestionario.GetRowValues(Convert.ToInt32(numLinhaExpandida), "Id"));
            int idQuestao = Convert.ToInt32(e.Parameter);

            var questionarioQuestao = new QuestionarioQuestaoCDL();
            questionarioQuestao.Questionario = Singleton<QuestionarioBLL>.Instance.SelectByKey(idQuestionario);
            questionarioQuestao.Questao = Singleton<QuestaoBLL>.Instance.SelectByKey(idQuestao);

            ITransaction trans = Singleton<VsAtoSetorFiscalizacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                Singleton<QuestionarioQuestaoBLL>.Instance.Insert(questionarioQuestao);
                trans.Commit();
                (Master as Page).FPopupMensagem.ApresentarMensagemCallback("Questão vinculada com sucesso.", "Sucesso", 300, FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Ok, source as ASPxWebControl);
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var tk = Global.Log(ex);
                //AVISO CUSTOMIZADO DO ERRO     
                (Master as Page).FPopupMensagem.ApresentarMensagemCallback("Ocorreu algum erro inserir uma Questão, Token: " + tk, "Erro", 300, FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Erro, source as ASPxWebControl);
            }

        }

        protected void CallbackInserirQuestoes_Callback(object source, CallbackEventArgs e)
        {

            //Deserializa objeto vindo do javascript
            JavaScriptSerializer ser = new JavaScriptSerializer();
            var dict = ser.Deserialize<Dictionary<string, object>>(e.Parameter);

            var questao = new QuestaoCDL();
            questao.Texto = dict["Texto"].ToString();
            questao.Tipo = Convert.ToInt32(dict["Tipo"].ToString());
            questao.DispositivoLegal = Singleton<DispositivoLegalBLL>.Instance.SelectByKey(Convert.ToInt32(dict["IdDispositivoLegal"]));
            questao.QuestaoClassificacao = Singleton<QuestaoClassificacaoBLL>.Instance.SelectByKey(Convert.ToInt32(dict["IdQuestaoClassificacao"]));
            questao.Ativo = dict["Ativo"] == null ? false : Convert.ToBoolean(dict["Ativo"].ToString());
            questao.IdAplicacao = 3;

            var i = Singleton<QuestaoBLL>.Instance;

            ITransaction trans = i.CurrentSession.BeginTransaction();
            try
            {
                i.Insert(questao);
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
        
        protected void gridQuestoes_RowDeleting1(object sender, ASPxDataDeletingEventArgs e)
        {
            var numLinhaExpandida = hfLinhaExpandida.Get("index");
            var idQuestionario = Convert.ToInt32(gridQuestionario.GetRowValues(Convert.ToInt32(numLinhaExpandida), "Id"));
            int idQuestao = Convert.ToInt32(e.Values["Id"]);

            //Transação
            ITransaction trans = Singleton<QuestionarioQuestaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                //var id = Convert.ToInt32(e.Values["Id"]);

                //Insere do usuario.
                Singleton<QuestionarioQuestaoBLL>.Instance.DesvincularQuestaoDoQuestionario(idQuestao, idQuestionario, trans);

                trans.Commit();

                //Aviso Sucesso
                (Master as Page).FPopupMensagem.ApresentarMensagemCallback("Registro deletado com sucesso.", "Sucesso", 300,
                    FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Ok, sender as ASPxWebControl);
            }
            catch (Exception ex)
            {
                trans.Rollback();

                var tk = Global.Log(ex);

                //AVISO ERRO     
                (Master as Page).FPopupMensagem.ApresentarMensagemCallback("Ocorreu algum erro ao deletar Usuário, Token: " + tk, "Erro", 300,
                    FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Erro, sender as ASPxWebControl);
            }
        }
        
    }
}