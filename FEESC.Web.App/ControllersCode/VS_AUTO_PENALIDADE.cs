using System;
using System.Collections.Generic;
using System.Web;
using Aquarium.Data;

namespace Visa.ControllersCode
{
    public class VS_AUTO_PENALIDADE : BusinessRules
    {
        [ControllerAction("VS_AUTO_PENALIDADE", "grid", "Custom", ActionPhase.Execute)]
        protected void EmiteAutoPenalidade()
        {
            if (Arguments.CommandArgument.Equals("ImprimePenalidade"))
            {
                if (Arguments["ID"] != null)
                {
                    Result.NavigateUrl = string.Format("~/Pages/Relatorio/Fiscalizacao/AutoPenalidade.aspx?id=" + Arguments["ID"].Value.ToString());
                }
            }
        }
    }
}
