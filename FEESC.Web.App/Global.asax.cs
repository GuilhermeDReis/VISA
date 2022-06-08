using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using FEESC.Framework.BLL;
using FEESC.Framework.DAL;
using FEESC.Framework;
using System.Reflection;
using FEESC.Model.CDL.Visa;
using System.Net.Mail;
using System.Net;
using System.Text;
using FEESC.Model;
using NHibernate;
using FEESC.Componentes.Log;
using FEESC.Componentes.Log.Token;

namespace Visa
{
    public class Global : System.Web.HttpApplication
    {
        private static FeescLog FeescLog { get { return FeescLog.Instance; } }

        protected void Session_OnStart(object sender, EventArgs e)
        {
        }
        protected void Session_OnEnd(object sender, EventArgs e)
        {
        }

        protected void Application_Start(object sender, EventArgs e)
        {
            FeescLog.AdicionarHandler(
                new FeescLogDatabase(ConfigurationManager.ConnectionStrings["Aquarium"].ConnectionString, "VISA")
                );

            AppSettings.AppAssembly = Assembly.GetExecutingAssembly();
            //Adiciona assembly para ser carregado pelo nhibernate            
            ConnectionFactory.Instance().AddAssembly(typeof(FEESC.Model.ModelCDL).Assembly);
            //Carrega dados do nhibernate
            ConnectionFactory.Instance().BuildCDL();
        }

        protected void Application_End(object sender, EventArgs e)
        {
            Application["UsuariosOnline"] = (Application["UsuariosOnline"] == null ? 0 : int.Parse(Application["UsuariosOnline"].ToString())) - 1;

            ISessionFactory sessionFactory = ConnectionFactory.Instance().Session;
            if (!sessionFactory.IsClosed)
                sessionFactory.Close();
        }

        void Application_Error(object sender, EventArgs e)
        {
            try
            {
                Exception ex = Server.GetLastError();
                Log(ex);
                //EmailException(ex);
            }
            catch { }
        }

        void Session_Start(object sender, EventArgs e)
        {
            Application["UsuariosOnline"] = (Application["UsuariosOnline"] == null ? 0 : int.Parse(Application["UsuariosOnline"].ToString())) + 1;

        }

        void Session_End(object sender, EventArgs e)
        {
            Application["UsuariosOnline"] = (Application["UsuariosOnline"] == null ? 0 : int.Parse(Application["UsuariosOnline"].ToString())) - 1;

        }

        private void EmailException(Exception ex)
        {
            string Sistema = "";
            StringBuilder sb = new StringBuilder();
            StringBuilder sbTxtErro = new StringBuilder();
            sb.Append("<html><style>TABLE {font-size: 8pt; font-family: Arial, Verdana;}</style><body><table>");

            sb.Append(FormatHeader("Page Error"));
            sb.Append(FormatError("Path", Request.Path));
            sb.Append(FormatError("URL", Request.RawUrl));
            sb.Append(FormatError("Last Error Message", Server.GetLastError().Message));
            sb.Append(FormatError("Last Error Source", Server.GetLastError().Source));
            sb.Append(FormatError("Error Time", Convert.ToString(DateTime.Now)));

            sb.Append(FormatHeader("Exception"));
            Exception ErrorInfo = Server.GetLastError().GetBaseException();
            sb.Append(FormatError("Error Message", ErrorInfo.Message));
            sb.Append(FormatError("Error Source", ErrorInfo.Source));
            sb.Append(FormatError("Error Target Site", ErrorInfo.TargetSite.ToString()));

            if (Context.Session != null)
            {
                sb.Append(FormatHeader("Session"));
                for (int i = 0; i < Context.Session.Count; i++)
                {
                    sb.Append(FormatError(Context.Session.Keys[i], Context.Session[i].ToString()));
                    if (Context.Session.Keys[i].ToString().ToLower() == "sistema")
                    {
                        Sistema = Context.Session[i].ToString();
                    }
                }
            }
            if (Context.Request.QueryString != null)
            {
                sb.Append(FormatHeader("Query String"));
                for (int i = 0; i < Context.Request.QueryString.Count; i++)
                {
                    sb.Append(FormatError(Context.Request.QueryString.Keys[i], Context.Request.QueryString[i]));
                    sbTxtErro.Append(Context.Request.QueryString.Keys[i] + ": " + Context.Request.QueryString[i] + "  ");
                }
            }
            if (Context.Request.Form != null)
            {
                sb.Append(FormatHeader("Post Form"));
                for (int i = 0; i < Context.Request.Form.Count; i++)
                {
                    if (Context.Request.Form.Keys[i].ToString().ToUpper() != "__LASTFOCUS" &&
                        Context.Request.Form.Keys[i].ToString().ToUpper() != "__EVENTTARGET" &&
                        Context.Request.Form.Keys[i].ToString().ToUpper() != "__EVENTARGUMENT" &&
                        Context.Request.Form.Keys[i].ToString().ToUpper() != "__VIEWSTATE" &&
                        Context.Request.Form.Keys[i].ToString().ToUpper() != "__EVENTVALIDATION")
                    {
                        sbTxtErro.Append(Context.Request.Form.Keys[i] + ": " + Context.Request.Form[i] + "  ");
                    }

                    sb.Append(FormatError(Context.Request.Form.Keys[i], Context.Request.Form[i]));
                }
            }
            sb.Append(FormatHeader("Others"));
            if (User.Identity.IsAuthenticated)
            {
                sb.Append(FormatError("User", User.Identity.Name));
            }
            sb.Append(FormatError("Exception Stack Trace", Server.GetLastError().StackTrace));

            if (Context.Request.ServerVariables != null)
            {
                sb.Append(FormatHeader("Server Variables"));
                for (int i = 0; i < Context.Request.ServerVariables.Count; i++)
                {
                    sb.Append(FormatError(Context.Request.ServerVariables.Keys[i], Context.Request.ServerVariables[i]));
                }
            }
            sb.Append("</table></body></html>");

            string from = "egoverno@blumenau.sc.gov.br";
            string password = "L@urindo2010";
            //cria objeto com dados do e-mail
            MailMessage objEmail = new MailMessage();
            //remetente do e-mail
            objEmail.From = new System.Net.Mail.MailAddress(from.ToString());
            objEmail.To.Add("carloslucion@feesc.org.br");
            objEmail.Priority = System.Net.Mail.MailPriority.Normal;
            objEmail.IsBodyHtml = true;
            objEmail.Subject = "Erro VISA";
            objEmail.Body = sb.ToString();
            //Para evitar problemas de caracteres "estranhos", configuramos o charset para "ISO-8859-1"
            objEmail.SubjectEncoding = System.Text.Encoding.GetEncoding("ISO-8859-1");
            objEmail.BodyEncoding = System.Text.Encoding.GetEncoding("ISO-8859-1");
            //cria objeto com os dados do SMTP
            SmtpClient objSmtp = new SmtpClient("correio.blumenau.sc.gov.br", 25);
            //Definimos o host -- Endereço do smtp                        
            objSmtp.Host = "correio.blumenau.sc.gov.br";
            objSmtp.EnableSsl = false;
            objSmtp.Credentials = new NetworkCredential(from, password);
            objSmtp.UseDefaultCredentials = true;
            objSmtp.Send(objEmail);
        }

        protected string FormatHeader(string var)
        {
            return "<tr bgcolor=red><td colspan=2 align=center><font color=white><strong>" + var + "</strong></font></td></tr>";
        }

        protected string FormatError(string key, string value)
        {
            return "<tr><td align=right><strong>" + key + ":</strong></td><td>" + value + "</td></tr>";
        }

        public static LogToken Log(Exception ex)
        {
           return FeescLog.Log(ex);
        }

        public static LogToken Log(string msg, Exception ex)
        {
            return FeescLog.Log(msg, ex);
        }
    }
}