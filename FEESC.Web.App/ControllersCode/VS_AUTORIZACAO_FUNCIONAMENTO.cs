using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aquarium.Data;
using FEESC.Framework.BLL;
using FEESC.Framework;

namespace Visa
{
    public class VS_AUTORIZACAO_FUNCIONAMENTO : BusinessRules
    {       

        [ControllerAction("VS_AUTORIZACAO_FUNCIONAMENTO", "Custom", ActionPhase.Execute)]
        private void AfterSqlAction(ActionArgs args, ActionResult result)
        {
            Singleton<FeescLogSistemasBLL>.Instance.GravaLog(args, result);

            if (args.CommandArgument == "imprimir")
            {
                result.NavigateUrl = "~/Pages/Afe/ImprimirAutorizacaoFuncionamento.aspx?ID=" + args["ID"].Value.ToString();
            }
        }
        
    }
}
