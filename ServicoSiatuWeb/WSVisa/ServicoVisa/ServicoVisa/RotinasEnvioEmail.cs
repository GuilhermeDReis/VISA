using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ServicoVisa
{
    public class RotinasEnvioEmail
    {
        public void EnviaEmailAnaliseIndeferida(ProcessoCDL processo, string obsConclusaoAnalise, List<VsDocProcessoCDL> docsReprovados, string[] enderecoEmail)
        {
            if (processo == null)
                return;

            var pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(processo.IdPessoa);

            string htmlEmail = @"<html>
                                                <head>
                                                    <title>email</title>
                                                    <style type='text/css'>
                                                        span {
                                                            color: black;
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                        }

                                                        .nomeDocumento {
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                            text-decoration: underline;
                                                        }

                                                        .motivo {
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                        }

                                                       #dadosReqTd {
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                            font-weight: bold;
                                                            background-color: lightgray;
                                                        }

                                                        #dadosReq {
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                        }

                                                        .motivoTitulo {
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                            font-weight: bold;
                                                        }
                                                </style>
                                            </head>
                                            <body>";

            var text = @"<span>
                                                    Existem pendências na documentação enviada referente ao protocolo " + processo.ToString() + @". Confira abaixo o parecer da Vigilância Sanitária:
                                                </span><br />
                                                <span>
                                                    " + obsConclusaoAnalise + @"
                                                </span><br />";

            var spanDocsPend = "<br /><span>Os arquivos listados abaixo não foram aprovados, favor reenviar o(s) mesmo(s) ou entrar em contato com a vigilância sanitária para mais informações ou dúvidas.</span>";
            var ulDadosReq = @"<table id='dadosReq' style='min-width: 250;'>
                                            <tbody><tr>
                                              <td id='dadosReqTd'>Requerente:</td>
                                              <td style='background-color: snow;'>" + pessoa.Nome + @"</td> 
                                            </tr>
                                            <tr>
                                              <td id='dadosReqTd'>CPF/CNPJ:</td>
                                              <td style='background-color: snow;'>" + pessoa.CpfCnpj + @"</td> 
                                            </tr>
                                            <tr>
                                              <td id='dadosReqTd'>Protocolo:</td>
                                              <td style='background-color: snow;'>" + processo.ToString() + @"</td> 
                                            </tr>
                                            </tbody></table>
                                            <br/>";
            var ulDocs = "<ul style='list-style-type:none;padding: 0;' id='listaDoc'>";
            foreach (var item in docsReprovados)
            {
                var documento = Singleton<DocumentoBLL>.Instance.SelectByKey(item.IdDocumento);
                var desc = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaUltimoDocProcUploadPorIdDocProcesso(item.Id);
                ulDocs += "<li><span class='nomeDocumento'>" + documento.Descricao + "</span><br><span class='motivoTitulo'>Motivo:</span> <span class='motivo'> " + desc.Descricao_deferido + "</span></li>";
            }

            ulDocs += "</ul>";
            if (docsReprovados.Any())
                htmlEmail += ulDadosReq + text + spanDocsPend + ulDocs + "</body></html>";
            else
                htmlEmail += ulDadosReq + "</body></html>";

            var retorno = FEESC.Framework.BLL.EmailService.Enviar(new FEESC.Framework.BLL.WSEmail.ParametroEnvioEmail
            {
                Assunto = "Análise Indeferida",
                Mensagem = htmlEmail,
                Remetente = "egoverno@blumenau.sc.gov.br",
                Destinatarios = enderecoEmail,
                Anexos = null
            });

            Console.WriteLine(retorno.Token.Token);

            var retornoConsulta = FEESC.Framework.BLL.EmailService.ConsultarEnvioEmail(retorno.Token.Token);

            Console.Write(retornoConsulta.Situacao);
        }
    }
}