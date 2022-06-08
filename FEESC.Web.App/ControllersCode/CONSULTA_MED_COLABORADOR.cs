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

namespace Visa
{
    public class CONSULTA_MED_COLABORADOR : Aquarium.Data.IActionHandler
    {
        #region IActionHandler Members

        public void BeforeSqlAction(ActionArgs args, ActionResult result)
        {
            if (args.CommandName.Equals("Insert"))
            {
                //PalestraAgendaCDL palestraAgenda = Singleton<PalestraAgendaBLL>.Instance.SelectByKey(args["ID_PALESTRA_AGENDA"].Value);                
                Singleton<ConsultaMedColaboradorBLL>.Instance.InseriConsultaMedica(
                    (int)args["ID_AG_MED_CART_SAUDE"].Value, 
                    (int)args["ID_PALESTRA_COLABORADOR"].Value);
            }
            else
            {
                if (args.CommandName.Equals("Update"))
                {
                    /*SE A AGENDA MEDICA FOR # ENTAO ESTA SENDO FEITO UM REAGENDAMENTO*/
                    if (args["ID_AG_MED_CART_SAUDE"].Value != args["ID_AG_MED_CART_SAUDE"].OldValue)
                    {
                        result.Canceled = true;
                        AgendaMedicoCartSaudeCDL agendaMedico = Singleton<AgendaMedicoCartSaudeBLL>.Instance.SelectByKey(args["ID_AG_MED_CART_SAUDE"].Value);
                        if (agendaMedico.NumAtendimentos > 0)
                        {
                            if (agendaMedico.DataAgenda.Date > DateTime.Now)
                            {
                                /* VERIFICA SE O NUMERO DE ATENDIMENTOS JA AGENDADOS É INFERIOR AO TOTAL DA AGENDA NO MEDICO*/
                                if (agendaMedico.ConsultaMedica.Count < agendaMedico.NumAtendimentos)
                                {
                                    try
                                    {
                                        ConsultaMedColaboradorCDL consultaAgMedico = new ConsultaMedColaboradorCDL();
                                        consultaAgMedico.AgMedCartSaude = agendaMedico;
                                        PalestraColaboradorCDL PalColaborador = Singleton<PalestraColaboradorBLL>.Instance.SelectByKey(args["ID_PALESTRA_COLABORADOR"].Value);
                                        consultaAgMedico.PalestraColaborador = PalColaborador;
                                        Singleton<ConsultaMedColaboradorBLL>.Instance.Insert(consultaAgMedico);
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
                                else
                                    throw new Exception("Problema ao inserir. Número de Consultas do dia preenchidas.");
                            }
                            else
                                throw new Exception("Problema ao inserir. Selecione uma data superior do que a do dia atual.");
                        }
                        else
                            throw new Exception("Problema ao inserir. Número de Consultas insuficientes para efetuar a agenda.");
                    }
                    else
                    {
                        if (args["DEFERIDO"].Value.Equals(1) & (args["DEFERIDO"].OldValue.Equals(0)))
                        {
                            ConsultaMedColaboradorCDL consultaAgMedico = Singleton<ConsultaMedColaboradorBLL>.Instance.SelectByKey(args["ID"].Value);
                            CarteiraSaudePessoaCDL PessoaCarteira = Singleton<CarteiraSaudePessoaBLL>.Instance.SelectCartSaudeByIdPessoa(consultaAgMedico.PalestraColaborador.IdPessoaPf);
                            if (PessoaCarteira == null)
                                PessoaCarteira = Singleton<ConsultaMedColaboradorBLL>.Instance.InseriCarteiraSaudePessoa(consultaAgMedico);
                            if (PessoaCarteira != null)
                            {
                                try
                                {
                                    ValidacaoCarteiraSaudeCDL ValidacaoCartSaude = new ValidacaoCarteiraSaudeCDL();
                                    ValidacaoCartSaude.CateiraSaudePessoa = PessoaCarteira;
                                    ValidacaoCartSaude.ConsMedColaborador = consultaAgMedico;
                                    ValidacaoCartSaude.DataEmissao = DateTime.Now.Date;
                                    ValidacaoCartSaude.DataValidade = DateTime.Now.AddDays(365);
                                    ValidacaoCartSaude.AnoReferencia = DateTime.Now.Date.Year;
                                    Singleton<ValidacaoCarteiraSaudeBLL>.Instance.Insert(ValidacaoCartSaude);
                                }
                                catch (Exception ex)
                                {
                                    if (ex.InnerException != null)
                                        result.Errors.Add(ex.InnerException.Message);
                                    else
                                        result.Errors.Add(ex.Message);
                                }
                            }
                        }
                    }
                }
            }
        }
        public void AfterSqlAction(ActionArgs args, ActionResult result)
        {
            Singleton<FeescLogSistemasBLL>.Instance.GravaLog(args, result);
        }

        public void ExecuteAction(ActionArgs args, ActionResult result)
        {
        }

        #endregion
    }
}
