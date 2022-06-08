using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using Aquarium.Data;
using FEESC.Framework;
using FEESC.Framework.List;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using System.Web;

namespace Visa
{
    public class PALESTRA_COLABORADOR : BusinessRules, Aquarium.Data.IActionHandler
    {
        #region IActionHandler Members

        public void AfterSqlAction(ActionArgs args, ActionResult result)
        {
            Singleton<FeescLogSistemasBLL>.Instance.GravaLog(args, result);
        }

        public void BeforeSqlAction(ActionArgs args, ActionResult result)
        {

            if (args.CommandName.Equals("Insert"))
            {
                result.Canceled = true;
                if (args["CPF"].Value == null)
                {
                    throw new Exception("Problema ao inserir Colaborador na palestra. CPF nulo.");
                }
                string cpf = args["CPF"].Value.ToString();
                int idPalestraAgenda = int.Parse(args["ID_PALESTRA_AGENDA"].Value.ToString());
                try
                {
                    Singleton<PalestraColaboradorBLL>.Instance.InserirPaletraColaborador(idPalestraAgenda, cpf);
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
            else
            {
                if (args.CommandName.Equals("Update"))
                {
                    try
                    {
                        /* REMOVIDA TEMPORARIAMENTE MARCAÇÃO AUTOMÁTICA DE CONSULTA */
                        Singleton<PalestraColaboradorBLL>.Instance.InseriConsultaColaborador(
                            (int)args["ID"].Value, 
                            Convert.ToBoolean(args["COMPARECEU"].NewValue),
                            Convert.ToBoolean(args["COMPARECEU"].OldValue),
                            (int)args["ID_PALESTRA_AGENDA"].Value);
                        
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
        }

        public void ExecuteAction(ActionArgs args, ActionResult result)
        {

        }

        [RowFilter("PALESTRA_COLABORADOR", "grid", "ID_PALESTRA_AGENDA")]
        public Int32 ID_PALESTRA_AGENDA
        {
            get
            {
                if (string.IsNullOrEmpty((string)HttpContext.Current.Session["ConfirmaComparecimentoPalestraID_PALESTRA_AGENDA"]))
                {
                    RowFilter.Canceled = true;
                    return 0;
                }
                else
                {
                    int id = Convert.ToInt32((string)HttpContext.Current.Session["ConfirmaComparecimentoPalestraID_PALESTRA_AGENDA"]);
                    HttpContext.Current.Session.Remove("ConfirmaComparecimentoPalestraID_PALESTRA_AGENDA");
                    return id;
                }
            }
        }

        #endregion
    }
}
