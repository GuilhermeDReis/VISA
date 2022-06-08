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
    public class AGENDA_MEDICO_CART_SAUDE : Aquarium.Data.IActionHandler, Aquarium.Data.IDataFilter
    {

        public void BeforeSqlAction(ActionArgs args, ActionResult result)
        {
            if (args.CommandName.Equals("Update") || args.CommandName.Equals("Insert"))
            {
                try
                {
                    /* ALTERADO PARA SALVAR SEMPRE A MESMA DATA PARA HAVER POSSIBILIDADE DE COMPARAÇAO COM A HORA*/
                    string dataHora = string.Concat("01/01/2010 ", args["HORA_INICIO"].Value.ToString());
                    if (args.CommandName.Equals("Update"))
                    {
                        result.Canceled = true;
                        AgendaMedicoCartSaudeCDL agMedico = Singleton<AgendaMedicoCartSaudeBLL>.Instance.SelectByKey(args["ID"].Value);
                        agMedico.MedicoCarteiraSaude = Singleton<MedicoCarteiraSaudeBLL>.Instance.SelectByKey(args["ID_MEDICO_CARTEIRA_SAUDE"].Value);
                        if (agMedico.MedicoCarteiraSaude.Ativo.Equals(true))
                        {
                            agMedico.NumAtendimentos = Int32.Parse(args["NUM_ATENDIMENTOS"].Value.ToString());
                            agMedico.DataAgenda = DateTime.Parse(args["DATA_AGENDA"].Value.ToString());
                            agMedico.HoraInicio = DateTime.Parse(dataHora);
                            Singleton<AgendaMedicoCartSaudeBLL>.Instance.Update(agMedico);
                        }
                        else
                        {
                            result.Errors.Add("Médico inativo");
                        }
                    }
                    if (args.CommandName.Equals("Insert"))
                    {
                        result.Canceled = true;
                        AgendaMedicoCartSaudeCDL agMedico = new AgendaMedicoCartSaudeCDL();
                        agMedico.MedicoCarteiraSaude = Singleton<MedicoCarteiraSaudeBLL>.Instance.SelectByKey(args["ID_MEDICO_CARTEIRA_SAUDE"].Value);
                        if (agMedico.MedicoCarteiraSaude.Ativo.Equals(true))
                        {
                            agMedico.NumAtendimentos = Int32.Parse(args["NUM_ATENDIMENTOS"].Value.ToString());
                            agMedico.DataAgenda = DateTime.Parse(args["DATA_AGENDA"].Value.ToString());
                            agMedico.HoraInicio = DateTime.Parse(dataHora);
                            Singleton<AgendaMedicoCartSaudeBLL>.Instance.Insert(agMedico);
                        }
                        else
                            result.Errors.Add("Médico inativo");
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

        public void AfterSqlAction(ActionArgs args, ActionResult result)
        {
            Singleton<FeescLogSistemasBLL>.Instance.GravaLog(args, result);
        }

        public void ExecuteAction(ActionArgs args, ActionResult result)
        {

        }

        #region IDataFilter Members


        public void Filter(SortedDictionary<string, object> filter)
        {
            if (HttpContext.Current.Session["DATA_AGENDA"] != null)
            {
                filter.Add("DATA_AGENDA", HttpContext.Current.Session["DATA_AGENDA"]);
                HttpContext.Current.Session.Remove("DATA_AGENDA");
            }
        }
        #endregion
    }

}
