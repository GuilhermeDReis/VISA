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
    public class LICENCA_TRANSPORTE_ATO : BusinessRules, IActionHandler
    {
        protected override void AfterSqlAction(ActionArgs args, ActionResult result)
        {
            Singleton<FeescLogSistemasBLL>.Instance.GravaLog(args, result);
        }

        [ControllerAction("LICENCA_TRANSPORTE_ATO", "grid", "Custom", ActionPhase.Execute)]//Lista de Alvará Sanitário
        protected void Lancamento()
        {
            bool ok = false;
            try
            {
                if (Arguments.CommandArgument.Equals("GeraLancamento"))
                {
                    LicencaTransporteCDL licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(Arguments["ID_LICENCA_TRANSPORTE"].Value);
                    LicencaTransporteAtoCDL ato = Singleton<LicencaTransporteAtoBLL>.Instance.SelectByKey(Arguments["ID"].Value);

                    if (ato.Status == 2)
                    {
                        ViPessoaPfPjSiatuCDL pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(licenca.Pessoa.Id);

                        if (pessoa != null)
                        {

                            int idlancamento = 0;
                            idlancamento = Singleton<LicencaTransporteBLL>.Instance.GeraLancAto(licenca, ato);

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
