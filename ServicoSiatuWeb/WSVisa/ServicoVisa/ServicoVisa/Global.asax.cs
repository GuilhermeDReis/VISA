using FEESC.Framework;
using FEESC.Framework.DAL;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;

namespace ServicoVisa
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {
            AppSettings.AppAssembly = Assembly.GetExecutingAssembly();
            //Adiciona assembly para ser carregado pelo nhibernate            
            ConnectionFactory.Instance().AddAssembly(typeof(FEESC.Model.ModelCDL).Assembly);
            //Carrega dados do nhibernate
            ConnectionFactory.Instance().BuildCDL();
            TimerCriaAndamento.Instance.Iniciar();
        }

        protected void Session_Start(object sender, EventArgs e)
        {

        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {
            ISessionFactory sessionFactory = ConnectionFactory.Instance().Session;
            if (!sessionFactory.IsClosed)
                sessionFactory.Close();
        }

        protected void Session_End(object sender, EventArgs e)
        {

        }

        protected void Application_End(object sender, EventArgs e)
        {

        }
    }
}