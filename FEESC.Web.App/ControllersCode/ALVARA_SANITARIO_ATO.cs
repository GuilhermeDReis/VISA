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

namespace Visa
{
    public class ALVARA_SANITARIO_ATO : BusinessRules, IActionHandler
    {
        protected override void AfterSqlAction(ActionArgs args, ActionResult result)
        {
            Singleton<FeescLogSistemasBLL>.Instance.GravaLog(args, result);
        }

        [ControllerAction("ALVARA_SANITARIO_ATO", "grid", "Custom", ActionPhase.Execute)]//Lista de Alvará Sanitário
        protected void Lancamento()
        {
            bool ok = false;
            try
            {
                if (Arguments.CommandArgument.Equals("GeraLancamento"))
                {
                    AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Arguments["ID_ALVARA_SANITARIO"].Value);
                    AlvaraSanitarioAtoCDL ato = Singleton<AlvaraSanitarioAtoBLL>.Instance.SelectByKey(Arguments["ID"].Value);

                    if (ato.Status == 2)
                    {
                        ViPessoaPfPjSiatuCDL pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(alvara.Pessoa.Id);

                        if (pessoa != null)
                        {

                            int idlancamento = 0;
                            idlancamento = Singleton<AlvaraSanitarioBLL>.Instance.GeraLancAto(alvara, ato);

                            if (idlancamento > 0)
                            {
                                ok = true;
                                throw new Exception("Lançamento gerado com sucesso!");
                            }
                            else
                                throw new Exception("Ocorreu um erro ao gerar o lançamento.");
                        }
                    }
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
