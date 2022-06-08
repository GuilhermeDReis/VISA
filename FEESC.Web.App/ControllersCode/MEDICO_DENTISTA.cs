using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using Aquarium.Data;
using FEESC.Model.CDL.Visa;
using NHibernate;
using System.Data;
using FEESC.Framework.List;
using NHibernate.Mapping;
using FEESC.Framework;
using System.Collections;
using FEESC.Model.BLL.Visa;

namespace Visa
{

    public class MEDICO_DENTISTA : Aquarium.Data.IActionHandler
    {
        #region IActionHandler Members

        public void BeforeSqlAction(ActionArgs args, ActionResult result)
        {

            string crmcro;
            string rgmedico;
            string foneConsultorio;
            string celular;
            string email;
            string homePage;
            DateTime? dataEmissaoRg;
            int idMedRespTec;

            if (args.CommandName.Equals("Insert"))
            {
                result.Canceled = true;
                InicializaCampos(args, out crmcro, out rgmedico, out foneConsultorio, out celular, out email, out homePage, out dataEmissaoRg, out idMedRespTec);
                Singleton<MedicoDentistaBLL>.Instance.InserirMedico(
                                       int.Parse(args["ID"].Value.ToString()),
                                       int.Parse(args["ID_PESSOA"].Value.ToString()),
                                       int.Parse(args["ID_ATIVIDADE_MEDICA"].Value.ToString()),
                                       crmcro, rgmedico, foneConsultorio, celular, email, homePage,
                                       dataEmissaoRg,
                                       int.Parse(args["TIPO"].Value.ToString()),
                                       idMedRespTec,
                                       true);
            }

            if (args.CommandName.Equals("Update"))
            {
                result.Canceled = true;
                MedicoCarteiraSaudeCDL medicoDentista = new MedicoCarteiraSaudeCDL();
                InicializaCampos(args, out crmcro, out rgmedico, out foneConsultorio, out celular, out email, out homePage, out dataEmissaoRg, out idMedRespTec);
                Singleton<MedicoDentistaBLL>.Instance.InserirMedico(
                                       int.Parse(args["ID"].Value.ToString()),
                                       int.Parse(args["ID_PESSOA"].Value.ToString()),
                                       int.Parse(args["ID_ATIV_MEDICA_PRINC"].Value.ToString()),
                                       crmcro, rgmedico, foneConsultorio, celular, email, homePage,
                                       dataEmissaoRg,
                                       int.Parse(args["TIPO"].Value.ToString()),
                                       idMedRespTec,
                                       false);
            }
        }

        private static void InicializaCampos(ActionArgs args, out string crmcro, out string rgmedico, out string foneConsultorio, out string celular, out string email, out string homePage, out DateTime? dataEmissaoRG, out int idMedRespTec)
        {

            if (args["RG_MEDICO"].Value == null)
                rgmedico = "";
            else
                rgmedico = args["RG_MEDICO"].Value.ToString();

            if (args["CRM_CRO"].Value == null)
                crmcro = "";
            else
                crmcro = args["CRM_CRO"].Value.ToString();
            if (args["FONE_CONSULTORIO"].Value == null)
                foneConsultorio = "";
            else
                foneConsultorio = args["FONE_CONSULTORIO"].Value.ToString();
            if (args["CELULAR"].Value == null)
                celular = "";
            else
                celular = args["CELULAR"].Value.ToString();
            if (args["EMAIL"].Value == null)
                email = "";
            else
                email = args["EMAIL"].Value.ToString();

            if (args["HOME_PAGE"].Value == null)
                homePage = "";
            else
                homePage = args["HOME_PAGE"].Value.ToString();

            if (args["DATA_EMISSAO_RG"].Value == null)
                dataEmissaoRG = null;
            else
                dataEmissaoRG = DateTime.Parse(args["DATA_EMISSAO_RG"].Value.ToString());

            if (args["ID_MED_VISA_RESP_TECNICO"].Value == null)
                idMedRespTec = 0;
            else
                idMedRespTec = int.Parse(args["ID_MED_VISA_RESP_TECNICO"].Value.ToString());
        }

        public void AfterSqlAction(ActionArgs args, ActionResult result)
        {
            Singleton<FeescLogSistemasBLL>.Instance.GravaLog(args, result);
        }

        public void ExecuteAction(ActionArgs args, ActionResult result)
        {

        }

        #endregion

    }
}
