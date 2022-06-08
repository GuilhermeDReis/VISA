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
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.CDL.Siatu;
using System.Configuration;
using System.Collections;

namespace Visa
{
    public class SW_FISC_SETOR_BAIRRO : Aquarium.Data.BusinessRules//.IActionHandler
    {
        /*   public void BeforeSqlAction(ActionArgs args, ActionResult result)
           {
               if (args.CommandName.Equals("Update") || args.CommandName.Equals("Insert"))
               {
                   try
                   {
                       bool existe = Singleton<SwFiscSetorBairroBLL>.Instance.VerificaBairroSetor(int.Parse(ConfigurationSettings.AppSettings["Aplicacao"]),int.Parse(args["ID_BAIRRO"].NewValue.ToString()));
                       result.Canceled = true;
                       if (args.CommandName.Equals("Update"))
                       {
                           if (args["ID_BAIRRO"].NewValue.ToString() != args["ID_BAIRRO"].OldValue.ToString())
                           {
                               if (!existe)
                               {
                                   SwFiscSetorBairroCDL s = Singleton<SwFiscSetorBairroBLL>.Instance.SelectByKey(args["ID"].Value);
                                   BairroCDL bairro = new BairroCDL();
                                   bairro.Id = Int32.Parse(args["ID_BAIRRO"].Value.ToString());
                                   SwFiscSetorCDL fiscsetor = new SwFiscSetorCDL();
                                   fiscsetor.Id = Int32.Parse(args["ID_SETOR"].Value.ToString());
                                   s.Bairro = bairro;
                                   s.Setor = fiscsetor;
                                   Singleton<SwFiscSetorBairroBLL>.Instance.Update(s);
                               }
                               else
                                   result.Errors.Add("Bairro já existe para esse setor");
                           }
                       }
                       if (args.CommandName.Equals("Insert"))
                       {
                           if (!existe)
                           {
                               SwFiscSetorBairroCDL s = new SwFiscSetorBairroCDL();
                               BairroCDL bairro = new BairroCDL();
                               bairro.Id = Int32.Parse(args["ID_BAIRRO"].Value.ToString());
                               SwFiscSetorCDL fiscsetor = new SwFiscSetorCDL();
                               fiscsetor.Id = Int32.Parse(args["ID_SETOR"].Value.ToString());
                               s.Bairro = bairro;                            
                               s.Setor = fiscsetor;
                               Singleton<SwFiscSetorBairroBLL>.Instance.Insert(s);
                           }
                           else
                               result.Errors.Add("Bairro já existe para esse setor");                    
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

           }

           public void ExecuteAction(ActionArgs args, ActionResult result)
           {

           }

           #region IDataFilter Members

           #endregion
       */
    }
}
