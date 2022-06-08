using DevExpress.Web;
using FEESC.Framework;
using FEESC.Framework.BLL;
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
    public partial class ConsultaAutorizacoesEmitidas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void gridAutorizacaoVacinacao_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
        }


        protected void gridAutorizacaoVacinacao_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {
            var idPessoa = Convert.ToInt32(e.NewValues["Pessoa.Nome"]);
            var idUsuario = Convert.ToInt32(e.NewValues["UsuarioAutorizacao.Nome"]);

            e.NewValues.Add("Pessoa", Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(idPessoa));
            e.NewValues.Add("UsuarioAutorizacao", Singleton<SisUsuarioBLL>.Instance.SelectByKey(idUsuario));

            e.NewValues.Remove("Pessoa.Nome");
            e.NewValues.Remove("UsuarioAutorizacao.Nome");
        }

        protected void CallbackUpdate_Callback(object source, CallbackEventArgs e)
         {
            //Deserializa objeto vindo do javascript
            JavaScriptSerializer ser = new JavaScriptSerializer();
            var dict = ser.Deserialize<Dictionary<string, object>>(e.Parameter);

            //var emissao = dict["DataEmissao"] == null ? new DateTime(1900, 01, 01).ToString() : dict["DataEmissao"];            
            DateTime date = txtDataEmissao.Date;   // DateTime.ParseExact(emissao.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

            var aut = new VsAutorizacaoVacinacaoCDL();
            aut.Pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(dict["IdRequerente"]);
            aut.RequerenteOutraCidade = Convert.ToBoolean(dict["OutraCidade"]);
            aut.Processo = Singleton<ProcessoBLL>.Instance.SelectByKey(dict["IdProcesso"]);
            aut.UsuarioAutorizacao = Singleton<SisUsuarioBLL>.Instance.SelectByKey(dict["IdRequerente"]);
            aut.Endereco = dict["Endereco"].ToString();
            aut.UsuarioAutorizacao = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            aut.RelacaoFuncionarios = dict["RelacaoFuncionarios"].ToString();
            aut.RelacaoResponsaveisAlvara = dict["RelacaoResponsaveis"].ToString();

            aut.DataEmissao = date;

            var i = Singleton<VsAutorizacaoVacinacaoBLL>.Instance;

            ITransaction trans = i.CurrentSession.BeginTransaction();
            try
            {
                i.Insert(aut);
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