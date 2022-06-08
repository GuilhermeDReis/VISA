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
using FEESC.Model;

namespace Visa
{
    public class DOCUMENTO_PROCESSO : BusinessRules, IActionHandler
    {
        protected override void AfterSqlAction(ActionArgs args, ActionResult result)
        {
            Singleton<FeescLogSistemasBLL>.Instance.GravaLog(args, result);
        }

        [ControllerAction("DOCUMENTO_PROCESSO", "grid", "Custom", ActionPhase.Execute)]
        protected void EnviaEmail()
        {
            if (Arguments.CommandArgument.Equals("Email"))
            {
                string emailEmpresa = null;
                string emailContador = null;
                string tipo_processo = null;
                string RazaoSocial = null;
                string cpf_cnpj = null;
                int idpessocontador = 0;
                if (Arguments["ID_PROCESSO"] != null)
                {
                    ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectByKey(Arguments["ID_PROCESSO"].Value);
                    IList<VsDocProcessoCDL> docprocesso = Singleton<VsDocProcessoBLL>.Instance.GetListaDocProcessoIndeferido(proc.Id);
                    if (docprocesso != null)
                    {
                        if (docprocesso.Count > 0)
                        {
                            Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
                            IList<AlvaraSanitarioCDL> alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByProcesso(proc);
                            if (alvara.Count > 0)
                            {
                                tipo_processo = alvara[0].TipoProcesso.Nome;
                                RazaoSocial = alvara[0].RazaoSocial;
                                cpf_cnpj = alvara[0].Pessoa.CpfCnpjFormatado;

                                idpessocontador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(alvara[0].Pessoa.Id);

                                if (alvara[0].Pessoa.Email != null)
                                {
                                    emailEmpresa = alvara[0].Pessoa.Email;
                                }
                            }
                            else
                            {
                                Singleton<LicencaTransporteBLL>.Instance.CurrentSession.Clear();
                                IList<LicencaTransporteCDL> licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByProcesso(proc);
                                tipo_processo = licenca[0].TipoProcesso.Nome;
                                RazaoSocial = licenca[0].RazaoSocial;
                                cpf_cnpj = licenca[0].Pessoa.CpfCnpjFormatado;

                                idpessocontador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(licenca[0].Pessoa.Id);

                                if (licenca[0].Pessoa.Email != null)
                                {
                                    emailEmpresa = licenca[0].Pessoa.Email;
                                }
                            }

                            Singleton<ViPessoaTodasBLL>.Instance.CurrentSession.Clear();
                            ViPessoaTodasCDL pessoacontador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idpessocontador);
                            if (pessoacontador != null)
                            {
                                if (pessoacontador.Email != null)
                                    emailContador = pessoacontador.Email;
                            }

                            var msg = new StringBuilder();
                            msg.AppendLine(string.Concat("<b>", "DOCUMENTAÇÃO INDEFERIDA E/OU NÃO RECEBIDA", "</b><br />"));
                            msg.AppendLine(string.Concat("<br /><br />", "Processo: ", proc.Numero.ToString() + "/" + proc.Exercicio.ToString(), " - ", RazaoSocial, " - ", cpf_cnpj, "<br />"));
                            msg.AppendLine(string.Concat("Tipo Procresso: ", tipo_processo, "<br />"));

                            msg.AppendLine(string.Concat("<br />", "Documenta&#231;&#227;o solicitada:", "<br />"));

                            int i = 1;
                            foreach (var docproc in docprocesso)
                            {
                                VsDocProcessoUploadCDL ultimoupload = Singleton<VsDocProcessoUploadBLL>.Instance.GetUltimoUploadDocumentoProcesso(docproc.Id);
                                DocumentoCDL doc = Singleton<DocumentoBLL>.Instance.SelectByKey(docproc.IdDocumento);
                                msg.AppendLine(string.Concat(i.ToString(), " - ", doc.Descricao, "<br />"));
                                if (ultimoupload != null)
                                {
                                    msg.AppendLine(string.Concat("&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;", "Parecer do Técnico: ", ultimoupload.Descricao_deferido, "<br />"));
                                    msg.AppendLine(string.Concat("&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;", "Data: ", ultimoupload.Data_deferimento.ToString("dd/MM/yyyy"), "<br />"));
                                }
                                else
                                {
                                    msg.AppendLine(string.Concat("&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;", "Documenta&#231;&#227;o não entregue.", "<br />"));
                                }
                                i++;
                            }
                            msg.AppendLine(string.Concat("<br />", "Técnico: ", Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Nome));

                            //emailEmpresa
                            if (emailEmpresa != null)
                                Singleton<EnviaEmailBLL>.Instance.EnviarEmail("Documento Indeferido", msg.ToString(), emailEmpresa.ToString());

                            //emailContador
                            if (emailContador != null)
                                Singleton<EnviaEmailBLL>.Instance.EnviarEmail("Documento Indeferido", msg.ToString(), emailContador.ToString());

                            ActionResult result = new ActionResult();
                            Singleton<FeescLogSistemasBLL>.Instance.GravaLog(Arguments, result);
                        }
                    }
                }
            }
        }
    }
}
