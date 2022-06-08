using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using System.Text;
using FEESC.Model;
using FEESC.Framework.BLL;

namespace Visa.Pages
{
    public partial class EnviaEmailProcessos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void ASPxButton1_Click(object sender, EventArgs e)
        {
            string emailEmpresa = null;
            string emailContador = null;
            string tipo_processo = null;
            string RazaoSocial = null;
            string cpf_cnpj = null;
            int idpessocontador = 0;
            string AssuntoEmail = "DADOS PROCESSO";
            string telefone = null;
            IList<ProcessoCDL> proc = Singleton<ProcessoBLL>.Instance.SelectProcessoReenvioEmail();
            if (proc != null)
            {
                Singleton<EnviaEmailBLL>.Instance.EnviarEmailPK_FEESC(AssuntoEmail,
                    string.Concat("INICIO DE ENVIO DE E-MAIL: ", DateTime.Now.ToString()),
                                   "carloslucion@feesc.org.br");

                foreach (ProcessoCDL p in proc)
                {
                    emailContador = null;
                    emailEmpresa = null;
                    telefone = null;
                    RazaoSocial = null;
                    cpf_cnpj = null;
                    idpessocontador = 0;
                    tipo_processo = null;

                    IList<VsDocProcessoCDL> docprocesso = Singleton<VsDocProcessoBLL>.Instance.GetListaDocProcessoIndeferido(p.Id);
                    if (docprocesso != null)
                    {
                        if (docprocesso.Count > 0)
                        {
                            IList<AlvaraSanitarioCDL> alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByProcesso(p);
                            if (alvara.Count > 0)
                            {
                                tipo_processo = alvara[0].TipoProcesso.Nome.ToUpper().
                                     Replace("Ç", "&Ccedil;").Replace("Ã", "&Atilde;").
                                     Replace("Ô", "&Ocirc;").Replace("Ó", "&Oacute;").
                                     Replace("Á", "&Aacute;").Replace("É", "&Eacute;");

                                AssuntoEmail = string.Concat("Processo: ", p.ToString(), " - ", "PREFEITURA MUNICIPAL DE BLUMENAU");
                                RazaoSocial = alvara[0].RazaoSocial;
                                cpf_cnpj = alvara[0].Pessoa.CpfCnpjFormatado;
                                idpessocontador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(alvara[0].Pessoa.Id);
                                if (alvara[0].Pessoa.Email != null)
                                {
                                    emailEmpresa = alvara[0].Pessoa.Email;
                                    if (emailEmpresa.Contains(";"))
                                        emailEmpresa = emailEmpresa.Substring(0, emailEmpresa.IndexOf(";"));
                                }
                                else if (alvara[0].Pessoa.Telefone != null)
                                    telefone = alvara[0].Pessoa.Telefone;
                            }
                            else
                            {
                                IList<LicencaTransporteCDL> licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByProcesso(p);
                                tipo_processo = licenca[0].TipoProcesso.Nome.ToUpper().
                                     Replace("Ç", "&Ccedil;").Replace("Ã", "&Atilde;").
                                     Replace("Ô", "&Ocirc;").Replace("Ó", "&Oacute;").
                                     Replace("Á", "&Aacute;").Replace("É", "&Eacute;");

                                AssuntoEmail = string.Concat("Processo: ", p.ToString(), " - ", "PREFEITURA MUNICIPAL DE BLUMENAU");
                                RazaoSocial = licenca[0].RazaoSocial;
                                cpf_cnpj = licenca[0].Pessoa.CpfCnpjFormatado;

                                idpessocontador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(licenca[0].Pessoa.Id);
                                if (licenca[0].Pessoa.Email != null)
                                {
                                    emailEmpresa = licenca[0].Pessoa.Email;
                                    if (emailEmpresa.Contains(";"))
                                        emailEmpresa = emailEmpresa.Substring(0, emailEmpresa.IndexOf(";"));
                                }
                                else if (licenca[0].Pessoa.Telefone != null)
                                    telefone = licenca[0].Pessoa.Telefone;

                            }

                            ViPessoaTodasCDL pessoacontador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idpessocontador);
                            if (pessoacontador != null)
                            {
                                if (pessoacontador.Email != null)
                                {
                                    emailContador = pessoacontador.Email;
                                    if (emailContador.Contains(";"))
                                        emailContador = emailContador.Substring(0, emailEmpresa.IndexOf(";"));
                                }
                            }

                            StringBuilder s = new StringBuilder();
                            s.AppendLine(string.Concat("<b>", "Prezado(a):", "</b>"));
                            s.AppendLine(string.Concat("<b>", RazaoSocial, "</b>"));

                            s.AppendLine(string.Concat("<br /><br />", "A Prefeitura Municipal de Blumenau atrav&eacute;s da Vigil&acirc;ncia Sanit&aacute;ria a fim de sanar problemas t&eacute;cnicos ocorridos, vem solicitar novamente o envio dos documentos para o processo: <b>", p.ToString(), " - ", tipo_processo, ".</b><br />"));
                            s.AppendLine(string.Concat("<br />", "Para reenviar o(s) documento(s) basta seguir os seguintes passos:", "<br />"));
                            s.AppendLine(string.Concat("&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;", "1. Acessar o endereço http://www.blumenau.sc.gov.br/cidadao/", "<br />"));
                            s.AppendLine(string.Concat("&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;", "2. Efetuar o login.", "<br />"));
                            s.AppendLine(string.Concat("&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;", "3. J&aacute; logado no sistema, clique no menu esquerdo em Alvar&aacute; Sanit&aacute;rio ou Licença de Transporte conforme o processo;", "<br />"));
                            s.AppendLine(string.Concat("&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;", "4. Localize o processo nro. ", p.ToString(), " e selecione o mesmo para que o bot&atilde;o Enviar Arquivo seja habilitado;", "<br />"));
                            s.AppendLine(string.Concat("&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;", "5. Clique no bot&atilde;o Enviar Arquivo e localize e envie os seguintes documentos:", "<br />"));

                            s.AppendLine(string.Concat("<br />", "Documentos solicitados:", "<br />"));
                            int i = 1;
                            foreach (VsDocProcessoCDL docproc in docprocesso)
                            {
                                VsDocProcessoUploadCDL ultimoupload = Singleton<VsDocProcessoUploadBLL>.Instance.GetUltimoUploadDocumentoProcesso(docproc.Id);
                                DocumentoCDL doc = Singleton<DocumentoBLL>.Instance.SelectByKey(docproc.IdDocumento);
                                s.AppendLine(string.Concat("&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;", string.Concat(i.ToString(), " - ", doc.Descricao.ToUpper().
                                    Replace("Ç", "&Ccedil;").Replace("Ã", "&Atilde;"), "<br />").Replace("Ô", "&Ocirc;").Replace("Ó", "&Oacute;").
                                    Replace("Á", "&Aacute;").Replace("É", "&Eacute;").Replace("Õ", "&Otilde;")));
                                i++;
                            }
                            s.AppendLine(string.Concat("<br />", "Grato pela Aten&ccedil;&atilde;o.", "<br />"));
                            s.AppendLine(string.Concat("Equipe da Vigil&acirc;ncia Sanit&aacute;ria.", "<br />"));


                            if (emailContador != null)
                            {
                                Singleton<EnviaEmailBLL>.Instance.EnviarEmailPK_FEESC(AssuntoEmail, s.ToString(),
                                   emailContador.ToString());
                                Singleton<VSEmailProcessoBLL>.Instance.GravaEmail(p,
                                    Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado(),
                                    emailContador,
                                    AssuntoEmail,
                                    s.ToString());
                            }
                            else if (emailEmpresa != null)
                            {
                                if (!emailEmpresa.Equals("."))
                                {
                                    Singleton<EnviaEmailBLL>.Instance.EnviarEmailPK_FEESC(AssuntoEmail, s.ToString(),
                                        emailEmpresa.ToString());
                                    Singleton<VSEmailProcessoBLL>.Instance.GravaEmail(p,
                                        Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado(),
                                        emailEmpresa,
                                        AssuntoEmail,
                                        s.ToString());
                                }
                                else
                                {
                                    s.AppendLine(string.Concat("<b>", "Contribuinte sem e-mail cadastrado: ", telefone, "</b>", "<br />"));
                                    Singleton<EnviaEmailBLL>.Instance.EnviarEmailPK_FEESC(AssuntoEmail, s.ToString(),
                                        "celiaguber@blumenau.sc.gov.br");
                                    Singleton<VSEmailProcessoBLL>.Instance.GravaEmail(p,
                                      Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado(),
                                      "celiaguber@blumenau.sc.gov.br",
                                      AssuntoEmail,
                                      s.ToString());
                                }
                            }
                            else
                            {
                                s.AppendLine(string.Concat("<b>", "Contribuinte sem e-mail cadastrado: ", telefone, "</b>", "<br />"));
                                Singleton<EnviaEmailBLL>.Instance.EnviarEmailPK_FEESC(AssuntoEmail, s.ToString(),
                                    "celiaguber@blumenau.sc.gov.br");
                                Singleton<VSEmailProcessoBLL>.Instance.GravaEmail(p,
                                  Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado(),
                                  "celiaguber@blumenau.sc.gov.br",
                                  AssuntoEmail,
                                  s.ToString());
                            }
                        }
                    }
                }
                Singleton<EnviaEmailBLL>.Instance.EnviarEmailPK_FEESC(AssuntoEmail,
                   string.Concat("FIM DE ENVIO DE E-MAILS: ", DateTime.Now.ToString()),
                                  "carloslucion@feesc.org.br");
            }
        }
    }
}
