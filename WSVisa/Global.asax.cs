using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using FEESC.Framework.DAL;
using FEESC.Framework.BLL;
using FEESC.Framework;
using System.Reflection;
using FEESC.Model.CDL;
using FEESC.Framework.Util.AssinaturaDigital;
using FEESC.Model;

namespace Visa.Services
{
    public class Global : System.Web.HttpApplication
    {

        protected void Session_OnStart(object sender, EventArgs e)
        {
            ConnectionFactory.Instance().BuildCDL();

            ControleConexao.CreateConexaoWeb(HttpContext.Current.Session);
            //Para alterar a senha chamar DesCriptografa e alterar no web.config, 
            //apos chamar Criptografa e liberar o fonte e libarar com o aquivo criptografica feesc.zip 
            //Seguranca.DesCriptografa(Request, "nhibernate");
            //Seguranca.Criptografa(Request, "nhibernate");
            //log4net.Config.XmlConfigurator.Configure();
        }
        protected void Session_OnEnd(object sender, EventArgs e)
        {
            ControleConexao.RemoveConexaoWeb(HttpContext.Current.Session);
        }

        protected void Application_Start(object sender, EventArgs e)
        {
            AppSettings.AppAssembly = Assembly.GetExecutingAssembly();
            //Adiciona assembly para ser carregado pelo nhibernate
            ConnectionFactory.Instance().AddAssembly(typeof(ModelCDL).Assembly);
            //Carrega dados do nhibernate
            ConnectionFactory.Instance().BuildCDL();

            //Permite consumir o web servies que rodam no protocolo HTTPS
            System.Net.ServicePointManager.CertificatePolicy = new PermissaoParaCertificados();
        }

        protected void Application_End(object sender, EventArgs e)
        {

        }
    }
}