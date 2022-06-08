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
using FEESC.Framework.List;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.BLL;

namespace Visa
{
    public class DOCUMENTO_PROCESSO_UPLOAD : BusinessRules, IActionHandler
    {
        #region IActionHandler Members

        protected override void AfterSqlAction(ActionArgs args, ActionResult result)
        {
            Singleton<FeescLogSistemasBLL>.Instance.GravaLog(args, result);
        }
        
        public void BeforeSqlAction(ActionArgs args, ActionResult result)
        {
            if (args.CommandName.Equals("Update"))
            {
                VsDocProcessoUploadCDL docprocesso = Singleton<VsDocProcessoUploadBLL>.Instance.SelectByKey(args["ID"].Value);
                if ((args["DEFERIDO"].OldValue.ToString() == "0") && (args["DEFERIDO"].NewValue.ToString() == "1"))
                {
                    args["DEFERIDO"].Modified = true;
                    args["DEFERIDO"].NewValue = 1;
                }
                else
                    if ((args["DEFERIDO"].Value.ToString() == "0") && (args["DESCRICAO_DEFERIDO"].Value == null))
                    {
                        throw new Exception("Informe o campo descrição deferimento");
                    }
                    else
                        if ((args["DEFERIDO"].Value.ToString() == "0") && (args["DESCRICAO_DEFERIDO"].Value != null))
                        {
                            args["DATA_DEFERIMENTO"].Modified = true;
                            args["DATA_DEFERIMENTO"].NewValue = DateTime.Today;
                        }
                        else
                            if ((args["DEFERIDO"].OldValue.ToString() == "0") && (args["DEFERIDO"].NewValue.ToString() == "1") && (args["DESCRICAO_DEFERIDO"] != null))
                            {
                                args["DESCRICAO_DEFERIDO"].Modified = true;
                                args["DESCRICAO_DEFERIDO"].NewValue = "";

                                args["DATA_DEFERIMENTO"].Modified = true;
                                args["DATA_DEFERIMENTO"].NewValue = "";
                            }
                docprocesso.Id_usuario_deferimento = int.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu);
                Singleton<VsDocProcessoUploadBLL>.Instance.Update(docprocesso);
            }
        }

        public void ExecuteAction(ActionArgs args, ActionResult result)
        {
        }

        #endregion
    }
}
