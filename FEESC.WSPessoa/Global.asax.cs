using System;
using FEESC.Componentes.Log;
using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.DAL;
using FEESC.Framework.Util.AssinaturaDigital;
using FEESC.Model;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;

namespace FEESC.WSPessoa
{
    public class Global : System.Web.HttpApplication
    {
        private static FeescLog FeescLog { get { return FeescLog.Instance; } }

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
            ISessionFactory sessionFactory = ConnectionFactory.Instance().Session;
            if (!sessionFactory.IsClosed)
                sessionFactory.Close();
        }

        protected void Session_OnStart(object sender, EventArgs e)
        {
        }

        protected void Session_OnEnd(object sender, EventArgs e)
        {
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