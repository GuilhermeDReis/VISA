using System;
using System.Collections.Generic;
using System.Text;
using Aquarium.Data;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using FEESC.Framework;
using FEESC.Framework.CooliteTool.MessageFactory;
using System.Web.UI;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.Siatu;
using System.Web;

namespace Visa
{
    public class ALVARA_SANITARIO_COORDENADOR_EDIT : BusinessRules, IActionHandler, IDataFilter
    {
        protected override void AfterSqlAction(ActionArgs args, ActionResult result)
        {
            Singleton<FeescLogSistemasBLL>.Instance.GravaLog(args, result);
        }
        /*
                [RowFilter("ALVARA_SANITARIO_COORD_EDIT", "grid", "CODIGO_DEPARTAMENTO")]
                [RowFilter("ALVARA_SANITARIO_COORD_EDIT", "grid1", "CODIGO_DEPARTAMENTO")]
                [RowFilter("ALVARA_SANITARIO_COORD_EDIT", "grid2", "CODIGO_DEPARTAMENTO")]
                [RowFilter("ALVARA_SANITARIO_COORD_EDIT", "grid3", "CODIGO_DEPARTAMENTO")]
                [RowFilter("ALVARA_SANITARIO_COORD_EDIT", "grid4", "CODIGO_DEPARTAMENTO")]
                public int CODIGO_DEPARTAMENTO
                {
                    get
                    {
                        if (Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id != null)
                            return (Singleton<UsuarioBLL>.Instance.GetDepartamentoCoordenador(int.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id.ToString())));

                        else return 0;
                    }
                }

                public int ID_ALVARA_SANITARIO
                {
                    get
                    {
                        if (Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id != null)
                            return (Singleton<UsuarioBLL>.Instance.GetDepartamentoCoordenador(int.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id.ToString())));

                        else return 0;
                    }
                }*/

        [ControllerAction("ALVARA_SANITARIO_COORD_EDIT", "grid", "Custom", ActionPhase.Execute)]
        [ControllerAction("ALVARA_SANITARIO_COORD_EDIT", "grid1", "Custom", ActionPhase.Execute)]
        [ControllerAction("ALVARA_SANITARIO_COORD_EDIT", "grid2", "Custom", ActionPhase.Execute)]
        [ControllerAction("ALVARA_SANITARIO_COORD_EDIT", "grid3", "Custom", ActionPhase.Execute)]
        [ControllerAction("ALVARA_SANITARIO_COORD_EDIT", "grid4", "Custom", ActionPhase.Execute)]
        protected void EmitirAlvara()
        {
            bool ok = true;
            try
            {
                if (Arguments.CommandArgument.Equals("CapaProcesso"))
                {
                    Result.NavigateUrl = string.Format("~/Pages/Relatorio/Alvara/CapaProcessoAlvara.aspx?ID={0}", int.Parse(Arguments["ID_ALVARA_SANITARIO"].Value.ToString()));
                    ActionResult result = new ActionResult();
                    Singleton<FeescLogSistemasBLL>.Instance.GravaLog(Arguments, result);
                }
                else
                    if (Arguments.CommandArgument.Equals("Encaminhar"))
                    {
                        if (Arguments["DOCUMENTACAO_ENTREGUE"].Value != null)
                            if (Arguments["DOCUMENTACAO_ENTREGUE"].Value.ToString() == "1")
                                Result.NavigateUrl = string.Format("~/Pages/CriaFiscalizacao2.aspx?ID_PROCESSO={0}", Arguments["ID_PROCESSO"].Value);
                            else
                                throw new Exception("Verifique a Documentação!");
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
