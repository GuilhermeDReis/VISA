using DevExpress.Web;
using DevExpress.Web.ASPxHtmlEditor;
using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Generico
{
    public partial class UcEnviaEmail : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void upcAnexoEmail_FileUploadComplete(object sender, DevExpress.Web.FileUploadCompleteEventArgs e)
        {
            if (Session["enviar_email_arquivos"] == null)
                Session["enviar_email_arquivos"] = new List<Arquivo>();

            (Session["enviar_email_arquivos"] as List<Arquivo>).Add(new Arquivo()
            {
                FileName = e.UploadedFile.FileName,
                Bytes = e.UploadedFile.FileBytes
            });
        }

        class Arquivo
        {
            public string FileName { get; set; }
            public byte[] Bytes { get; set; }
        }

        protected void cbEnvioDeEmail_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            ITransaction trans = Singleton<ProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                SisUsuarioCDL usuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                UsuarioCDL usuarioSiatu = Singleton<UsuarioBLL>.Instance.SelectByKey(Convert.ToInt32(usuario.IdUsuarioSiatu));
                var htmlTextoEmail = flEmailLayout.FindControl("htmlTextoEmail") as ASPxHtmlEditor;
                var tkbEmailDestinatario = flEmailLayout.FindControl("tkbEmailDestinatario") as ASPxTokenBox;
                var tkbCcEmail = flEmailLayout.FindControl("tkbCcEmail") as ASPxTokenBox;
                var tkbCcoEmail = flEmailLayout.FindControl("tkbCcoEmail") as ASPxTokenBox;
                var tbAssuntoEmail = flEmailLayout.FindControl("tbAssuntoEmail") as ASPxTextBox;

                var arquivos = Session["enviar_email_arquivos"] as List<Arquivo>;
                FEESC.Framework.BLL.WSEmail.Anexo[] anexosEmail = null;
                if (arquivos != null)
                {
                    anexosEmail = new FEESC.Framework.BLL.WSEmail.Anexo[arquivos.Count];
                    for (int i = 0; i < arquivos.Count; i++)
                    {
                        var anexo = new FEESC.Framework.BLL.WSEmail.Anexo();
                        anexo.Arquivo = arquivos[i].Bytes;
                        anexo.Nome = arquivos[i].FileName;
                        anexosEmail[i] = anexo;
                    }
                }

                var retorno = FEESC.Framework.BLL.EmailService.Enviar(new FEESC.Framework.BLL.WSEmail.ParametroEnvioEmail
                {
                    Assunto = tbAssuntoEmail.Text,
                    Mensagem = "<p>FAVOR RESPONDER ESTE E-MAIL PARA: " + usuarioSiatu.Email + "</p><br/><br/>" + htmlTextoEmail.Html,
                    Remetente = "egoverno@blumenau.sc.gov.br",
                    Destinatarios = tkbEmailDestinatario.Text.Split(','),
                    DestinatariosCC = String.IsNullOrEmpty(tkbCcEmail.Text) ? null : tkbCcEmail.Text.Split(','),
                    DestinatariosCCO = String.IsNullOrEmpty(tkbCcoEmail.Text) ? null : tkbCcoEmail.Text.Split(','),
                    Anexos = anexosEmail
                });

                var retornoConsulta = FEESC.Framework.BLL.EmailService.ConsultarEnvioEmail(retorno.Token.Token);
                if (Convert.ToInt32(retornoConsulta.Situacao) > 1)
                {
                    cbEnvioDeEmail.JSProperties["cpMensagemErro"] = "Não foi possivel enviar o e-mail. Erro:" + retornoConsulta.Token;
                }
                else 
                {
                    cbEnvioDeEmail.JSProperties["cpMensagem"] = "E-mail enviado com sucesso.";
                    var contatosObj = Singleton<FeescContatoEmailUsuarioBLL>.Instance.RetornaContatosPorUsuario(usuario.Id);
                    var contatos = new List<string>();

                    foreach (var cont in contatosObj)
                        contatos.Add(cont.Contato);

                    var destinatario = tkbEmailDestinatario.Text.Split(',');
                    foreach(var dest in destinatario)
                        if(!contatos.Contains(dest))
                        {
                            contatos.Add(dest);
                            FeescContatoEmailUsuarioCDL contatoNovo = new FeescContatoEmailUsuarioCDL();
                            contatoNovo.Contato = dest;
                            contatoNovo.Usuario = usuario;
                            Singleton<FeescContatoEmailUsuarioBLL>.Instance.Insert(contatoNovo);
                        }

                    var cc = tkbCcEmail.Text.Split(',');
                    foreach (var ccDest in cc)
                        if (!contatos.Contains(ccDest))
                        {
                            contatos.Add(ccDest);
                            FeescContatoEmailUsuarioCDL contatoNovo = new FeescContatoEmailUsuarioCDL();
                            contatoNovo.Contato = ccDest;
                            contatoNovo.Usuario = usuario; 
                            Singleton<FeescContatoEmailUsuarioBLL>.Instance.Insert(contatoNovo);
                        }

                    var cco = tkbCcoEmail.Text.Split(',');
                    foreach (var ccoDest in cco)
                        if (!contatos.Contains(ccoDest))
                        {
                            contatos.Add(ccoDest);
                            FeescContatoEmailUsuarioCDL contatoNovo = new FeescContatoEmailUsuarioCDL();
                            contatoNovo.Contato = ccoDest;
                            contatoNovo.Usuario = usuario;
                            Singleton<FeescContatoEmailUsuarioBLL>.Instance.Insert(contatoNovo);
                        }
                }
                trans.Commit();

            }
            catch(Exception ex)
            {
                trans.Rollback();
                LogToken token = Global.Log(ex);
                cbEnvioDeEmail.JSProperties["cpMensagemErro"] = "Não foi possivel enviar o e-mail. Erro:" + token;
            }
        }

        protected void odsEmailUsuario_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            try
            {
                e.InputParameters["idUsuario"] = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id;
            }
            catch (Exception)
            {
                e.Cancel = true;
                return;
            }
        }

        protected void tkbEmailDestinatario_Callback(object sender, CallbackEventArgsBase e)
        {
            tkbEmailDestinatario.DataBind();
        }

        protected void tkbCcEmail_Callback(object sender, CallbackEventArgsBase e)
        {
            tkbCcEmail.DataBind();
        }

        protected void tkbCcoEmail_Callback(object sender, CallbackEventArgsBase e)
        {
            tkbCcoEmail.DataBind();
        }
    }
}