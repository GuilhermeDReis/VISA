using System;
using System.Collections.Generic;
using System.Text;
using Aquarium.Data;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using FEESC.Framework;
using FEESC.Framework.BLL;

namespace Visa
{
    class RESPONSAVEL_TECNICO : BusinessRules, IActionHandler
    {
        protected override void AfterSqlAction(ActionArgs args, ActionResult result)
        {
            Singleton<FeescLogSistemasBLL>.Instance.GravaLog(args, result);
        }

        [ControllerAction("RESPONSAVEL_TECNICO", "grid", "Custom", ActionPhase.Execute)]
        protected void EmitirAlvara() {
            if (Arguments.CommandArgument.Equals("Emitir Baixa")) {
                ResponsavelTecnicoCDL responsavelTecnico = Singleton<ResponsavelTecnicoBLL>.Instance.SelectByKey(Arguments["ID"].Value);
                Result.NavigateUrl = string.Format("~/Pages/Relatorio/ResponsavelTecnico/CertidaoDeBaixa.aspx?ID={0}", responsavelTecnico.Id);
            }
        }
    }
}
