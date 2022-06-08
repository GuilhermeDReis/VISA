using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using Aquarium.Data;
using FEESC.Model.CDL.Visa;
using NHibernate;
using System.Data;
using FEESC.Framework.List;
using NHibernate.Mapping;
using FEESC.Framework;
using System.Collections;
using FEESC.Model.BLL.Visa;
using FEESC.Framework.Web.Report;
using Microsoft.Reporting.WebForms;

namespace Visa
{

    public class RECEITA_LIBERACAO : BusinessRules
    {
        [ControllerAction("RECEITA_LIBERACAO_EDICAO", "grid", "Custom", ActionPhase.Execute)]
        protected void SegundaViaReceitaLiberao()
        {
            if (Arguments.CommandArgument.Equals("Imprimir"))
            {
                ReceitaLiberacaoCDL receita = Singleton<ReceitaLiberacaoBLL>.Instance.SelectByKey(Arguments["ID"].Value);
                List<ReceitaLiberacaoCDL> listaReceita = new List<ReceitaLiberacaoCDL>();
                listaReceita.Add(receita);
                List<ReceitaLiberacaoTipoCDL> receitaTp = new List<ReceitaLiberacaoTipoCDL>();
                int i = 0;
                foreach (ReceitaLiberacaoTipoCDL receitaTipo in listaReceita[0].LiberacaoTipo)
                {
                    if (receitaTipo.ReceitaTipo.Codigo == "A" && listaReceita[0].LiberacaoTipo.Count == 1)
                    {
                        receitaTp.Add(listaReceita[0].LiberacaoTipo[i]);
                        i++;
                    }
                    else if (receitaTipo.ReceitaTipo.Codigo != "A")
                    {
                        receitaTp.Add(listaReceita[0].LiberacaoTipo[i]);
                        i++;
                    }
                    else
                        i++;
                }
                
                if(receita.PessoaPostoSaude == null)
                    Result.NavigateUrl = string.Format("~/Pages/Relatorio/Receituarios/ReceitaLiberacaoSegundaViaNova.aspx?idReceituario=" + receita.Id + "&idReceituarioTipo="+ receitaTp[0].Id);
                else
                    Result.NavigateUrl = string.Format("~/Pages/Relatorio/Receituarios/ReceitaLiberacaoSegundaViaRedePublica.aspx?id={0}", receita.Id);
            }
        }

        #region IActionHandler Members

        public void BeforeSqlAction(ActionArgs args, ActionResult result)
        {
            if (args.CommandName.Equals("Insert"))
            {
                result.Canceled = true;
                ReceitaLiberacaoCDL ReceitaLiberada = new ReceitaLiberacaoCDL();
                /*Singleton<ReceitaLiberacaoBLL>.Instance.InseriReceitaLiberacao(int.Parse(args["ID_MEDICO_DENTISTA"].Value.ToString()),
                                       int.Parse(args["ID_PESSOA"].Value.ToString()),
                                       int.Parse(args["ID_RECEITA_TIPO"].Value.ToString()),
                                       int.Parse(args["NUM_INICIAL"].Value.ToString()),
                                       int.Parse(args["NUM_FINAL"].Value.ToString()),
                                       args["OBSERVACAO"].Value.ToString(),
                                       int.Parse(args["ID_POSTO_SAUDE"].Value.ToString()),                                       
                                       out ReceitaLiberada);
                 */
            }
            else
            {
                args["DATA_HORA_LIBERACAO"].Modified = true;
                args["DATA_HORA_LIBERACAO"].NewValue = DateTime.Now;
                args["ID_USUARIO"].Modified = true;
                SisUsuarioCDL usuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                args["ID_USUARIO"].NewValue = usuario.Id;
            }
        }

        public void AfterSqlAction(ActionArgs args, ActionResult result)
        {

        }

        public void ExecuteAction(ActionArgs args, ActionResult result)
        {

        }

        #endregion
    }
}
