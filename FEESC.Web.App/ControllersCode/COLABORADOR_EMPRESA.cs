using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using Aquarium.Data;
using FEESC.Model.CDL.Visa;
using FEESC.Framework;
using NHibernate;
using FEESC.Framework.List;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;

namespace Visa
{
    public class COLABORADOR_EMPRESA : Aquarium.Data.IActionHandler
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
                //cancela a inserção
                result.Canceled = true;

                if (args["ID_PJ_SIATU"].Value == null)
                {
                    throw new Exception("Problema ao inserir Colaborador na palestra. CPF nulo.");
                }

                int idPJ = int.Parse(args["ID_PJ_SIATU"].Value.ToString());
                int idPF = 0;
                if (args["ID_PF_SIATU"].Value != null)
                {
                    idPF = int.Parse(args["ID_PF_SIATU"].Value.ToString());
                };
                string CPF = null;
                if (args["VPFS_IPS_CPF_CNPJ"].Value != null)
                {
                    CPF = args["VPFS_IPS_CPF_CNPJ"].Value.ToString();
                };
                DateTime dataInclusao = DateTime.Parse(args["DATA_INSCRICAO"].Value.ToString());

                try
                {
                    Singleton<ColaboradorEmpresaBLL>.Instance.InserirColaboradorEmpresa(idPJ, idPF, CPF, dataInclusao);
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
            if (args.CommandName.Equals("Update"))
            {
                result.Canceled = true;
                ColaboradorEmpresaCDL pess = Singleton<ColaboradorEmpresaBLL>.Instance.SelectByKey(args["ID"].Value);
                //pess.Id = int.Parse(args["ID"].Value.ToString());
                pess.PfSiatu = int.Parse(args["ID_PF_SIATU"].Value.ToString());
                pess.PjSiatu = int.Parse(args["ID_PJ_SIATU"].Value.ToString());
                pess.DataInscricao = DateTime.Parse(args["DATA_INSCRICAO"].Value.ToString());
                Singleton<ColaboradorEmpresaBLL>.Instance.Update(pess);
            }
        }


        public void ExecuteAction(ActionArgs args, ActionResult result)
        {

        }

        #endregion

    }
}
