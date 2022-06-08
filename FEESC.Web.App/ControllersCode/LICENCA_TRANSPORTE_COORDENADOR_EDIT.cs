using System;
using System.Collections.Generic;
using System.Text;
using Aquarium.Data;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.Siatu;

namespace Visa
{
    public class LICENCA_TRANSPORTE_COORDENADOR_EDIT : BusinessRules, IActionHandler, IDataFilter
    {
        protected override void AfterSqlAction(ActionArgs args, ActionResult result)
        {
            Singleton<FeescLogSistemasBLL>.Instance.GravaLog(args, result);
        }

        [RowFilter("LICENCA_TRANSPORTE_COORD_EDIT", "grid", "CODIGO_DEPARTAMENTO")]
        [RowFilter("LICENCA_TRANSPORTE_COORD_EDIT", "grid1", "CODIGO_DEPARTAMENTO")]
        [RowFilter("LICENCA_TRANSPORTE_COORD_EDIT", "grid2", "CODIGO_DEPARTAMENTO")]
        [RowFilter("LICENCA_TRANSPORTE_COORD_EDIT", "grid3", "CODIGO_DEPARTAMENTO")]
        [RowFilter("LICENCA_TRANSPORTE_COORD_EDIT", "grid4", "CODIGO_DEPARTAMENTO")]
        public int CODIGO_DEPARTAMENTO
        {
            get
            {
                if (Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id != null)
                    return (Singleton<UsuarioBLL>.Instance.GetDepartamentoCoordenador(int.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id.ToString())));

                else return 0;
            }
        }

        [ControllerAction("LICENCA_TRANSPORTE_COORD_EDIT", "grid", "Custom", ActionPhase.Execute)]
        [ControllerAction("LICENCA_TRANSPORTE_COORD_EDIT", "grid1", "Custom", ActionPhase.Execute)]
        [ControllerAction("LICENCA_TRANSPORTE_COORD_EDIT", "grid2", "Custom", ActionPhase.Execute)]
        [ControllerAction("LICENCA_TRANSPORTE_COORD_EDIT", "grid3", "Custom", ActionPhase.Execute)]
        [ControllerAction("LICENCA_TRANSPORTE_COORD_EDIT", "grid4", "Custom", ActionPhase.Execute)]
        protected void Emitir()
        {
            bool ok = true;
            try
            {
                if (Arguments.CommandArgument.Equals("CapaProcesso"))
                {
                    Result.NavigateUrl = string.Format("~/Pages/Relatorio/Licenca/CapaProcessoLicenca.aspx?ID={0}", int.Parse(Arguments["ID_LICENCA_TRANSPORTE"].Value.ToString()));
                    ActionResult result = new ActionResult();
                    Singleton<FeescLogSistemasBLL>.Instance.GravaLog(Arguments, result);
                }
                else
                    if (Arguments.CommandArgument.Equals("Encaminhar"))
                    {
                        Result.NavigateUrl = string.Format("~/Pages/CriaFiscalizacao2.aspx?ID_PROCESSO={0}", Arguments["ID_PROCESSO"].Value);
                    }
                if (ok)
                {
                    ActionResult result = new ActionResult();
                    Singleton<FeescLogSistemasBLL>.Instance.GravaLog(Arguments, result);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
