using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using Aquarium.Data;
using FEESC.Model.CDL.Visa;
using System.Web;
using NHibernate;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;

namespace Visa
{
    public class PALESTRA_AGENDA : IActionHandler, IDataFilter
    {
        #region IActionHandler Members

        public void AfterSqlAction(ActionArgs args, ActionResult result)
        {
            Singleton<FeescLogSistemasBLL>.Instance.GravaLog(args, result);
        }

        public void BeforeSqlAction(ActionArgs args, ActionResult result)
        {
            if (args.CommandName.Equals("Update") || args.CommandName.Equals("Insert"))
            {
                try
                {
                    /* ALTERADO PARA SALVAR SEMPRE A MESMA DATA PARA HAVER POSSIBILIDADE DE COMPARAÇAO COM A HORA*/
                    string dataHora = string.Concat("01/01/2009 ", args["HORA_PALESTRA"].Value.ToString());
                    result.Canceled = true;
                    if (args.CommandName.Equals("Update"))
                    {
                        PalestraAgendaCDL palestraAg = Singleton<PalestraAgendaBLL>.Instance.SelectByKey(args["ID"].Value);
                        palestraAg.Palestra = Singleton<PalestraBLL>.Instance.SelectByKey(args["ID_PALESTRA"].Value);
                        palestraAg.DataPalestra = DateTime.Parse(args["DATA_PALESTRA"].Value.ToString());
                        palestraAg.HoraPalestra = DateTime.Parse(dataHora);

                        if (Singleton<PalestraAgendaBLL>.Instance.ValidaPalestraAgByDataHora(
                            DateTime.Parse(args["DATA_PALESTRA"].Value.ToString()),
                            DateTime.Parse(args["HORA_PALESTRA"].Value.ToString()),
                            palestraAg.Palestra))
                            Singleton<PalestraAgendaBLL>.Instance.Update(palestraAg);
                        else
                            throw new Exception(result.Errors.ToString());

                    }
                    if (args.CommandName.Equals("Insert"))
                    {
                        PalestraAgendaCDL palestraAg = new PalestraAgendaCDL();
                        palestraAg.Palestra = Singleton<PalestraBLL>.Instance.SelectByKey(args["ID_PALESTRA"].Value);
                        palestraAg.DataPalestra = DateTime.Parse(args["DATA_PALESTRA"].Value.ToString());
                        palestraAg.HoraPalestra = DateTime.Parse(dataHora);

                        if (Singleton<PalestraAgendaBLL>.Instance.ValidaPalestraAgByDataHora(
                            DateTime.Parse(args["DATA_PALESTRA"].Value.ToString()),
                            DateTime.Parse(args["HORA_PALESTRA"].Value.ToString()),
                            palestraAg.Palestra))
                            Singleton<PalestraAgendaBLL>.Instance.Insert(palestraAg);
                        else
                            throw new Exception(result.Errors.ToString());
                    }
                }
                catch (Exception e)
                {
                    if (e.InnerException != null)
                    {
                        result.Errors.Add(e.InnerException.Message);
                    }
                    result.Errors.Add(e.Message);
                }
            }
        }

        #endregion

        #region IDataFilter Members

        public void Filter(SortedDictionary<string, object> filter)
        {
            if (HttpContext.Current.Session["DATA_PALESTRA"] != null)
            {
                filter.Add("DATA_PALESTRA", HttpContext.Current.Session["DATA_PALESTRA"]);
                HttpContext.Current.Session.Remove("DATA_PALESTRA");
            }
        }
        #endregion


        #region IActionHandler Members


        public void ExecuteAction(ActionArgs args, ActionResult result)
        {

        }

        #endregion
    }
}
