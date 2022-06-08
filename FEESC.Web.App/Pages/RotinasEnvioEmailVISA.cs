using FEESC.Framework;
using FEESC.Framework.BLL.WSEmail;
using FEESC.Model;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Report.Visa;
using FEESC.Report.Visa.GuiaRecolhimento;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace Visa.Pages
{
    public sealed class RotinasEnvioEmailVISA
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
                var desc = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaDocProcUploadPorIdDocProcesso(item.Id);
                ulDocs += "<li><span class='nomeDocumento'>" + documento.Descricao + "</span><br><span class='motivoTitulo'>Motivo:</span> <span class='motivo'> " + desc.Descricao_deferido + "</span></li>";
            }

            ulDocs += "</ul>";
            if (docsReprovados.Any())
                htmlEmail += ulDadosReq + text + spanDocsPend + ulDocs + "</body></html>";
            else
                htmlEmail += ulDadosReq + "</body></html>";

            var parametroEmail = new FEESC.Framework.BLL.WSEmail.ParametroEnvioEmail
            {
                Assunto = "Análise Indeferida",
                Mensagem = htmlEmail,
                Remetente = "egoverno@blumenau.sc.gov.br",
                Destinatarios = enderecoEmail,
                Anexos = null
            };

            var retorno = FEESC.Framework.BLL.EmailService.Enviar(parametroEmail);
            GravarHistorioEnvioEmail(parametroEmail, processo.Id, null);


            Console.WriteLine(retorno.Token.Token);

            var retornoConsulta = FEESC.Framework.BLL.EmailService.ConsultarEnvioEmail(retorno.Token.Token);

            Console.Write(retornoConsulta.Situacao);
        }
        public void EnviaEmailIndeferimentoFiscalizacao(VsFiscalizacaoCDL fiscalizacao)
        {
            try
            {
                string[] destinoComCont = new string[2];
                string[] destinoSemCont = new string[1];
                var pessoa = Singleton<PessoaBLL>.Instance.RetornarPessoaSession(fiscalizacao.Processo.IdPessoa);
                destinoComCont[0] = retornaEmail(pessoa.Id);
                destinoSemCont[0] = retornaEmail(pessoa.Id);
                var tpProc = Singleton<TipoProcessoBLL>.Instance.RetornarTipoProcessoSession(fiscalizacao.Processo.Numero, fiscalizacao.Processo.Exercicio);
                if (tpProc == null)
                    return;
                string[] semanaTeste = new string[1];
                semanaTeste[0] = "tuane@feesc.org.br";
                switch (pessoa.PessoaTipo)
                {
                    case 3: var pesPfCon = Singleton<PessoaPfContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                        if (!String.IsNullOrEmpty(pesPfCon.CmcContador))
                        {
                            destinoComCont[1] = retornaEmail(Singleton<PessoaBLL>.Instance.RetornarPessoaPorCmcSession(Convert.ToInt32(pesPfCon.CmcContador)).Id);
                        }
                        break;
                    case 4: var pesPjCont = Singleton<PessoaPjContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                        if (pesPjCont.IdPessoaContador != null && pesPjCont.IdPessoaContador > 0)
                        {
                            destinoComCont[1] = retornaEmail(Convert.ToInt32(pesPjCont.IdPessoaContador));
                        }
                        break;
                }
                if (String.IsNullOrEmpty(destinoComCont[0]) && String.IsNullOrEmpty(destinoComCont[1]))
                {
                    return;
                }
                else if (String.IsNullOrEmpty(destinoComCont[0]) && !String.IsNullOrEmpty(destinoComCont[1]))
                {
                    destinoComCont[0] = destinoComCont[1];
                }

                var parametroEmail = new FEESC.Framework.BLL.WSEmail.ParametroEnvioEmail
                {
                    Assunto = "O processo de " + tpProc.Nome + " " + fiscalizacao.Processo.Numero + "/" + fiscalizacao.Processo.Exercicio + " - " + pessoa.Nome + " foi indeferido.",
                    Mensagem = @"
	                            <div style='font-family:Arial'>
		                            <p>Abaixo estão as informações sobre o processo.</p>
                                    <table align='center' border='1' style='text-align: justify;border-color: black;border-spacing: 0;'>
			                            <tr>
				                            <td width='170px'>
					                            <a>Número: </a>
				                            </td>
				                            <td width='350px'>
					                            <strong> " + fiscalizacao.Processo.Numero + "/" + fiscalizacao.Processo.Exercicio + @"</strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Requerente: </a>
				                            </td>
				                            <td>
					                            <strong> " + pessoa.Nome + @"</strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Assunto: </a>
				                            </td>
				                            <td>
					                            <strong> " + tpProc.Nome + @" </strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Data de abertura: </a>
				                            </td>
				                            <td>
					                            <strong> " + string.Format("{0:dd/MM/yyyy}", fiscalizacao.Processo.DataAbertura) + @" </strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>CPF/CNPJ: </a>
				                            </td>
				                            <td>
					                            <strong> " + Util.FormataCpfCnpj(pessoa.CpfCnpj) + @" </strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>CMC: </a>
				                            </td>
				                            <td>
					                            <strong> " + pessoa.Cmc + @" </strong>
				                            </td>
			                            </tr>
		                            </table>
                                    <br />
		                            <strong>O processo de " + tpProc.Nome + " " + fiscalizacao.Processo.Numero + "/" + fiscalizacao.Processo.Exercicio + " - " + pessoa.Nome + @" foi indeferido pela Vigilância Sanitária. Confira abaixo o parecer do processo: </strong>
                                    <p>" + fiscalizacao.Deferimento + @"</p>
		                            <br/>
		                            <p>Este é um e­-mail automático, por favor não responda.</p>
		                            <br/>
		                          	<a>Atenciosamente,</a>
		                            <br/>
		                            <strong>Vigilância Sanitária</strong>
	                            </div>",
                    Remetente = "egoverno@blumenau.sc.gov.br",
#if DEBUG
                    Destinatarios = semanaTeste,
#else

                    Destinatarios = string.IsNullOrEmpty(destinoComCont[1]) ? destinoSemCont : destinoComCont,
#endif
                    Anexos = null,
                    DestinatariosCCO = semanaTeste
                };

                var retorno = FEESC.Framework.BLL.EmailService.Enviar(parametroEmail);
                GravarHistorioEnvioEmail(parametroEmail, fiscalizacao.Processo.Id, null);

                Console.WriteLine(retorno.Token.Token);

                var retornoConsulta = FEESC.Framework.BLL.EmailService.ConsultarEnvioEmail(retorno.Token.Token);
            }
            catch (Exception ex)
            {
                var token = Global.Log("Erro no envio automático de email do portal.", ex);
            }
        }
        public string RetornaEmailPorPessoa(PessoaCDL pessoa)
        {
            if (pessoa == null)
                return "";

            switch (pessoa.PessoaTipo)
            {
                case 1:
                    return Singleton<PessoaPfBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                case 2:
                    return Singleton<PessoaPjBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                case 3:
                    return Singleton<PessoaPfContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                case 4:
                    return Singleton<PessoaPjContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                default:
                    return Singleton<ViPessoaTodasBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
            }
        }

        public string retornaEmail(int idPessoa)
        {
            if (idPessoa == 0)
                return "";

            string email;
            var pessoa = Singleton<PessoaBLL>.Instance.RetornarPessoaSession(idPessoa);
            switch (pessoa.PessoaTipo)
            {
                case 1: email = Singleton<PessoaPfBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                    break;
                case 2: email = Singleton<PessoaPjBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                    break;
                case 3: email = Singleton<PessoaPfContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                    break;
                case 4: email = Singleton<PessoaPjContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                    break;
                default: email = Singleton<ViPessoaTodasBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                    break;
            }

            return email;
        }
        public byte[] PreparaProcessoParaEnvio(MultItensImpressao listaMult)
        {
            FEESC.Report.Visa.AlvaraSanitario.MultItemImpressao Relatorio =
              new FEESC.Report.Visa.AlvaraSanitario.MultItemImpressao();
            var parametro = listaMult;

            List<LicencaTransporteCDL> listLicen = new List<LicencaTransporteCDL>();
            List<AlvaraSanitarioCDL> listAlvBaixa = new List<AlvaraSanitarioCDL>();
            List<AlvaraSanitarioCDL> listAlvIncRt = new List<AlvaraSanitarioCDL>();
            List<AlvaraSanitarioCDL> listAlv = new List<AlvaraSanitarioCDL>();
            List<VsAlvsanRespTecBaixaCDL> listAlvBaixaRt = new List<VsAlvsanRespTecBaixaCDL>();
            List<AlvaraSanitarioCDL> listBaixaRtAntiga = new List<AlvaraSanitarioCDL>();

            if (parametro.ListaLicen.Count > 0)
                listLicen = (List<LicencaTransporteCDL>)Singleton<LicencaTransporteBLL>.Instance.InstanciaListaPorId(parametro.ListaLicen);
            if (parametro.ListaAlvaraBaixa.Count > 0)
                listAlvBaixa = (List<AlvaraSanitarioCDL>)Singleton<AlvaraSanitarioBLL>.Instance.InstanciaListaPorId(parametro.ListaAlvaraBaixa);
            if (parametro.ListaAlvaraIncRt.Count > 0)
                listAlvIncRt = (List<AlvaraSanitarioCDL>)Singleton<AlvaraSanitarioBLL>.Instance.InstanciaListaPorId(parametro.ListaAlvaraIncRt);
            if (parametro.ListaAlvara.Count > 0)
                listAlv = (List<AlvaraSanitarioCDL>)Singleton<AlvaraSanitarioBLL>.Instance.InstanciaListaPorId(parametro.ListaAlvara);
            if (parametro.ListaBaixaRt.Count > 0)
            {
                List<int> rts = new List<int>();
                foreach (var item in parametro.ListaBaixaRt)
                {
                    var list = Singleton<VsAlvsanRespTecBaixaBLL>.Instance.RetornaTecnicosBaixa(item);
                    foreach (var tec in list)
                        rts.Add(tec.Id);
                }
                listAlvBaixaRt = (List<VsAlvsanRespTecBaixaCDL>)Singleton<VsAlvsanRespTecBaixaBLL>.Instance.InstanciaListaPorId(rts);
            }
            if (parametro.ListaAlvaraBaixaRtAntiga.Count > 0)
            {
                listBaixaRtAntiga = (List<AlvaraSanitarioCDL>)Singleton<AlvaraSanitarioBLL>.Instance.InstanciaListaPorId(parametro.ListaAlvaraBaixaRtAntiga);
            }

            Relatorio.ListaLicen = listLicen;
            Relatorio.ListaAlvaraBaixa = listAlvBaixa;
            Relatorio.ListaAlvaraIncRt = listAlvIncRt;
            Relatorio.ListaAlvara = listAlv;
            Relatorio.ListaBaixaRt = listAlvBaixaRt;
            Relatorio.ListaAlvaraBaixaRtAntiga = listBaixaRtAntiga;

            MemoryStream mem = new MemoryStream();
            Relatorio.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            return rel;
        }
        public void EnviaEmailEntregaProcesso(ProcessoCDL processo, byte[] arquivo)
        {
            try
            {
                string[] destinoComCont = new string[2];
                string[] destinoSemCont = new string[1];
                var pessoa = Singleton<PessoaBLL>.Instance.RetornarPessoaSession(processo.IdPessoa);
                destinoComCont[0] = retornaEmail(pessoa.Id);
                destinoSemCont[0] = retornaEmail(pessoa.Id);
                var tpProc = Singleton<TipoProcessoBLL>.Instance.RetornarTipoProcessoSession(processo.Numero, processo.Exercicio);
                if (tpProc == null)
                    return;
                string[] semanaTeste = new string[1];
                semanaTeste[0] = "tuane@feesc.org.br";
                switch (pessoa.PessoaTipo)
                {
                    case 3: var pesPfCon = Singleton<PessoaPfContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                        if (!String.IsNullOrEmpty(pesPfCon.CmcContador))
                        {
                            destinoComCont[1] = retornaEmail(Singleton<PessoaBLL>.Instance.RetornarPessoaPorCmcSession(Convert.ToInt32(pesPfCon.CmcContador)).Id);
                        }
                        break;
                    case 4: var pesPjCont = Singleton<PessoaPjContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                        if (pesPjCont.IdPessoaContador != null && pesPjCont.IdPessoaContador > 0)
                        {
                            destinoComCont[1] = retornaEmail(Convert.ToInt32(pesPjCont.IdPessoaContador));
                        }
                        break;
                }
                if (String.IsNullOrEmpty(destinoComCont[0]) && String.IsNullOrEmpty(destinoComCont[1]))
                {
                    return;
                }
                else if (String.IsNullOrEmpty(destinoComCont[0]) && !String.IsNullOrEmpty(destinoComCont[1]))
                {
                    destinoComCont[0] = destinoComCont[1];
                }

                var anexos = new List<Anexo>();
                anexos.Add(new Anexo
                {
                    Nome = "Processo" + processo.Numero + "/" + processo.Exercicio + ".pdf",
                    Arquivo = arquivo
                });

                var parametroEmail = new FEESC.Framework.BLL.WSEmail.ParametroEnvioEmail
                {
                    Assunto = "O processo de " + tpProc.Nome + " " + processo.Numero + "/" + processo.Exercicio + " - " + pessoa.Nome + " foi deferido e segue em anexo.",
                    Mensagem = @"
	                            <div style='font-family:Arial'>
		                            <p>Abaixo estão as informações sobre o processo.</p>
                                    <table align='center' border='1' style='text-align: justify;border-color: black;border-spacing: 0;'>
			                            <tr>
				                            <td width='170px'>
					                            <a>Número: </a>
				                            </td>
				                            <td width='350px'>
					                            <strong> " + processo.Numero + "/" + processo.Exercicio + @"</strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Requerente: </a>
				                            </td>
				                            <td>
					                            <strong> " + pessoa.Nome + @"</strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Assunto: </a>
				                            </td>
				                            <td>
					                            <strong> " + tpProc.Nome + @" </strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Data de abertura: </a>
				                            </td>
				                            <td>
					                            <strong> " + string.Format("{0:dd/MM/yyyy}", processo.DataAbertura) + @" </strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>CPF/CNPJ: </a>
				                            </td>
				                            <td>
					                            <strong> " + Util.FormataCpfCnpj(pessoa.CpfCnpj) + @" </strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>CMC: </a>
				                            </td>
				                            <td>
					                            <strong> " + pessoa.Cmc + @" </strong>
				                            </td>
			                            </tr>
		                            </table>
                                    <br />
		                            <br/>
		                            <p>Este é um e­-mail automático, por favor não responda.</p>
		                            <br/>
		                          	<a>Atenciosamente,</a>
		                            <br/>
		                            <strong>Vigilância Sanitária</strong>
	                            </div>",
                    Remetente = "egoverno@blumenau.sc.gov.br",
#if DEBUG
                    Destinatarios = semanaTeste,
#else

                    Destinatarios = string.IsNullOrEmpty(destinoComCont[1]) ? destinoSemCont : destinoComCont,
#endif
                    Anexos = anexos.ToArray(),
                    DestinatariosCCO = semanaTeste
                };


                var retorno = FEESC.Framework.BLL.EmailService.Enviar(parametroEmail);
                GravarHistorioEnvioEmail(parametroEmail, processo.Id, null);

                Console.WriteLine(retorno.Token.Token);

                var retornoConsulta = FEESC.Framework.BLL.EmailService.ConsultarEnvioEmail(retorno.Token.Token);
            }
            catch (Exception ex)
            {
                var token = Global.Log("Erro no envio de entrega online de alvará e licença no processo " + processo.Numero + "/" + processo.Exercicio + ".", ex);
            }
        }

        public void EnviaEmailLancamentosPendentesProcesso(ProcessoCDL processo, string emailRequerente, string emailSolicitante, string nomeTipoProcesso, int? idUsuarioLogado, NHibernate.ITransaction trans)
        {
            try
            {
                string[] destinoComCont = new string[2];
                string[] destinoSemCont = new string[1];
                var pessoa = Singleton<PessoaBLL>.Instance.RetornarPessoaSession(processo.IdPessoa);
                destinoComCont[0] = !String.IsNullOrEmpty(emailRequerente) ? emailRequerente : RetornaEmailPorPessoa(pessoa);
                destinoSemCont[0] = destinoComCont[0];
                /*var tpProc = Singleton<TipoProcessoBLL>.Instance.RetornarTipoProcessoSession(processo.Numero, processo.Exercicio);
                if (tpProc == null)
                    return;*/

                string[] semanaTeste = new string[2];
                //semanaTeste[0] = "denisson@feesc.org.br";
                //semanaTeste[1] = "programador05bnu@feesc.org.br";

                switch (pessoa.PessoaTipo)
                {
                    case 3: var pesPfCon = Singleton<PessoaPfContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                        if (!String.IsNullOrEmpty(pesPfCon.CmcContador))
                        {
                            destinoComCont[1] = !String.IsNullOrEmpty(emailSolicitante) ?
                                emailSolicitante :
                                RetornaEmailPorPessoa(Singleton<PessoaBLL>.Instance.RetornarPessoaPorCmcSession(Convert.ToInt32(pesPfCon.CmcContador)));
                        }
                        break;
                    case 4: var pesPjCont = Singleton<PessoaPjContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                        if (pesPjCont.IdPessoaContador != null && pesPjCont.IdPessoaContador > 0)
                        {
                            destinoComCont[1] = !String.IsNullOrEmpty(emailSolicitante) ?
                                emailSolicitante :
                                retornaEmail(Convert.ToInt32(pesPjCont.IdPessoaContador));
                        }
                        break;
                }
                if (String.IsNullOrEmpty(destinoComCont[0]) && String.IsNullOrEmpty(destinoComCont[1]))
                {
                    return;
                }
                else if (String.IsNullOrEmpty(destinoComCont[0]) && !String.IsNullOrEmpty(destinoComCont[1]))
                {
                    destinoComCont[0] = destinoComCont[1];
                }

                var email = new FEESC.Framework.BLL.WSEmail.ParametroEnvioEmail
                {
                    Assunto = "O processo de " + nomeTipoProcesso + " " + processo.Numero + "/" + processo.Exercicio + " - " + pessoa.Nome + " possui lançamentos pendentes.",
                    Mensagem = @"
	                            <div style='font-family:Arial'>
		                            <p>Abaixo estão as informações sobre o processo.</p>
                                    <table align='center' border='1' style='text-align: justify;border-color: black;border-spacing: 0;'>
			                            <tr>
				                            <td width='170px'>
					                            <a>Número: </a>
				                            </td>
				                            <td width='350px'>
					                            <strong> " + processo.Numero + "/" + processo.Exercicio + @"</strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Requerente: </a>
				                            </td>
				                            <td>
					                            <strong> " + pessoa.Nome + @"</strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Assunto: </a>
				                            </td>
				                            <td>
					                            <strong> " + nomeTipoProcesso + @" </strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Data de abertura: </a>
				                            </td>
				                            <td>
					                            <strong> " + string.Format("{0:dd/MM/yyyy}", processo.DataAbertura) + @" </strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>CPF/CNPJ: </a>
				                            </td>
				                            <td>
					                            <strong> " + Util.FormataCpfCnpj(pessoa.CpfCnpj) + @" </strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>CMC: </a>
				                            </td>
				                            <td>
					                            <strong> " + pessoa.Cmc + @" </strong>
				                            </td>
			                            </tr>
		                            </table>
                                    <br />
		                            <br/>
		                            <p>Este é um e­-mail automático, por favor não responda.</p>
		                            <br/>
		                          	<a>Atenciosamente,</a>
		                            <br/>
		                            <strong>Vigilância Sanitária</strong>
	                            </div>",
                    Remetente = "egoverno@blumenau.sc.gov.br",
#if DEBUG
                    Destinatarios = semanaTeste,
#else

                    Destinatarios = string.IsNullOrEmpty(destinoComCont[1]) ? destinoSemCont : destinoComCont,
#endif
                    Anexos = GerarBoletosVISA(processo.Id, trans).ToArray(),
                    DestinatariosCCO = semanaTeste
                };

                var retorno = FEESC.Framework.BLL.EmailService.Enviar(email);

                Console.WriteLine(retorno.Token.Token);

                var retornoConsulta = FEESC.Framework.BLL.EmailService.ConsultarEnvioEmail(retorno.Token.Token);

                GravarHistorioEnvioEmail(email, processo.Id, idUsuarioLogado);

            }
            catch (Exception ex)
            {
                var token = Global.Log("Erro no envio de entrega online de alvará e licença no processo " + processo.Numero + "/" + processo.Exercicio + ".", ex);
                throw ex;
            }
        }

        public void EnviaEmailLancamentosPendentesProcesso(ProcessoCDL processo, NHibernate.ITransaction trans)
        {
            try
            {
                string[] destinoComCont = new string[2];
                string[] destinoSemCont = new string[1];
                var pessoa = Singleton<PessoaBLL>.Instance.RetornarPessoaSession(processo.IdPessoa);
                destinoComCont[0] = retornaEmail(pessoa.Id);
                destinoSemCont[0] = retornaEmail(pessoa.Id);
                var tpProc = Singleton<TipoProcessoBLL>.Instance.RetornarTipoProcessoSession(processo.Numero, processo.Exercicio);
                if (tpProc == null)
                    return;
                string[] semanaTeste = new string[1];
                semanaTeste[0] = "tuane@feesc.org.br";

                switch (pessoa.PessoaTipo)
                {
                    case 3: var pesPfCon = Singleton<PessoaPfContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                        if (!String.IsNullOrEmpty(pesPfCon.CmcContador))
                        {
                            destinoComCont[1] = retornaEmail(Singleton<PessoaBLL>.Instance.RetornarPessoaPorCmcSession(Convert.ToInt32(pesPfCon.CmcContador)).Id);
                        }
                        break;
                    case 4: var pesPjCont = Singleton<PessoaPjContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                        if (pesPjCont.IdPessoaContador != null && pesPjCont.IdPessoaContador > 0)
                        {
                            destinoComCont[1] = retornaEmail(Convert.ToInt32(pesPjCont.IdPessoaContador));
                        }
                        break;
                }
                if (String.IsNullOrEmpty(destinoComCont[0]) && String.IsNullOrEmpty(destinoComCont[1]))
                {
                    return;
                }
                else if (String.IsNullOrEmpty(destinoComCont[0]) && !String.IsNullOrEmpty(destinoComCont[1]))
                {
                    destinoComCont[0] = destinoComCont[1];
                }

                var parametroEmail = new FEESC.Framework.BLL.WSEmail.ParametroEnvioEmail
                {
                    Assunto = "O processo de " + tpProc.Nome + " " + processo.Numero + "/" + processo.Exercicio + " - " + pessoa.Nome + " possui lançamentos pendentes.",
                    Mensagem = @"
	                            <div style='font-family:Arial'>
		                            <p>Abaixo estão as informações sobre o processo.</p>
                                    <table align='center' border='1' style='text-align: justify;border-color: black;border-spacing: 0;'>
			                            <tr>
				                            <td width='170px'>
					                            <a>Número: </a>
				                            </td>
				                            <td width='350px'>
					                            <strong> " + processo.Numero + "/" + processo.Exercicio + @"</strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Requerente: </a>
				                            </td>
				                            <td>
					                            <strong> " + pessoa.Nome + @"</strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Assunto: </a>
				                            </td>
				                            <td>
					                            <strong> " + tpProc.Nome + @" </strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Data de abertura: </a>
				                            </td>
				                            <td>
					                            <strong> " + string.Format("{0:dd/MM/yyyy}", processo.DataAbertura) + @" </strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>CPF/CNPJ: </a>
				                            </td>
				                            <td>
					                            <strong> " + Util.FormataCpfCnpj(pessoa.CpfCnpj) + @" </strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>CMC: </a>
				                            </td>
				                            <td>
					                            <strong> " + pessoa.Cmc + @" </strong>
				                            </td>
			                            </tr>
		                            </table>
                                    <br />
		                            <br/>
		                            <p>Este é um e­-mail automático, por favor não responda.</p>
		                            <br/>
		                          	<a>Atenciosamente,</a>
		                            <br/>
		                            <strong>Vigilância Sanitária</strong>
	                            </div>",
                    Remetente = "egoverno@blumenau.sc.gov.br",
#if DEBUG
                    Destinatarios = semanaTeste,
#else
                    Destinatarios = string.IsNullOrEmpty(destinoComCont[1]) ? destinoSemCont : destinoComCont,
#endif
                    Anexos = GerarBoletosVISA(processo.Id, trans).ToArray(),
                    DestinatariosCCO = semanaTeste
                };

                var retorno = FEESC.Framework.BLL.EmailService.Enviar(parametroEmail);
                GravarHistorioEnvioEmail(parametroEmail, processo.Id, null);

                Console.WriteLine(retorno.Token.Token);

                var retornoConsulta = FEESC.Framework.BLL.EmailService.ConsultarEnvioEmail(retorno.Token.Token);
            }
            catch (Exception ex)
            {
                var token = Global.Log("Erro no envio de entrega online de alvará e licença no processo " + processo.Numero + "/" + processo.Exercicio + ".", ex);
            }
        }

        public string EntregaProcesso(ProcessoCDL processo, TipoProcessoCDL tipoProcesso)
        {
            MultItensImpressao listItens = new MultItensImpressao();
            listItens.ListaBaixaRt = new List<int>();
            listItens.ListaAlvaraIncRt = new List<int>();
            listItens.ListaAlvaraBaixa = new List<int>();
            listItens.ListaAlvara = new List<int>();
            listItens.ListaLicen = new List<int>();
            listItens.ListaAlvaraBaixaRtAntiga = new List<int>();

            int idTipoProc = tipoProcesso.Id;
            int idProcesso = processo.Id;

            var taxas = Singleton<LancamentoSiatuBLL>.Instance.RetornaLancamentosPorProcesso(idProcesso);
            foreach (var taxa in taxas)
            {
                if (taxa.LancamentoSituacao.Id == 1)
                    return "O processo " + processo.ToString() + " possui lançamentos em aberto.";
            }

            switch (idTipoProc)
            {
                case 2:
                case 3:
                case 7: var alv = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(idProcesso);
                    if (idTipoProc.Equals(7))
                        listItens.ListaAlvaraBaixa.Add(alv.Id);
                    else
                        listItens.ListaAlvara.Add(alv.Id);
                    break;
                case 10: var inclusao = Singleton<VsAlvaraSanitIncRtBLL>.Instance.RetornaAlvaraInclusaoRT(idProcesso);
                    if (inclusao != null)
                    {
                        if (inclusao.AlvaraSanitario.DataEmissao == null)
                            listItens.ListaAlvaraIncRt.Add(inclusao.AlvaraSanitario.AlvaraSanitarioAnterior.Id);
                        else
                            listItens.ListaAlvaraIncRt.Add(inclusao.AlvaraSanitario.Id);
                    }
                    else
                    {
                        var alvaraIncRt = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(idProcesso);
                        listItens.ListaAlvara.Add(alvaraIncRt.Id);
                    }
                    break;
                case 12:
                case 21:
                case 29:
                    var lic = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(idProcesso);
                    listItens.ListaLicen.Add(lic.Id);
                    break;
                case 42: var baixa = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.RetornaAlvaraBaixaRT(idProcesso);
                    if (baixa != null)
                        listItens.ListaBaixaRt.Add(baixa.Id);
                    else
                    {
                        var alvaraBaixaRt = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(idProcesso);
                        listItens.ListaAlvaraBaixaRtAntiga.Add(alvaraBaixaRt.Id);
                    }
                    break;
                case 61: var inclusaoAtiv = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.RetornaInclusaoPorProcesso(idProcesso);
                    if (inclusaoAtiv != null)
                    {
                        var alvaraIncAtiv = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(inclusaoAtiv.ProcessoOriginal.Id);
                        listItens.ListaAlvara.Add(alvaraIncAtiv.Id);
                    }
                    else
                    {
                        var alvIncAtiv = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(idProcesso);
                        listItens.ListaAlvara.Add(alvIncAtiv.Id);
                    }
                    break;
                case 123:
                    var solicitacao = Singleton<VsSolicitacaoSegundaViaBLL>.Instance.RetornaItemPorIdProcesso(idProcesso);
                    var alva = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(solicitacao.ProcessoOriginal.Id);
                    if (idTipoProc.Equals(7))
                        listItens.ListaAlvaraBaixa.Add(alva.Id);
                    else
                        listItens.ListaAlvara.Add(alva.Id);
                    break;

            }
            var arquivo = PreparaProcessoParaEnvio(listItens);
            EnviaEmailEntregaProcesso(processo, arquivo);
            return "Enviado com sucesso";
        }

        private IEnumerable<Anexo> GerarBoletosVISA(int idProcesso, NHibernate.ITransaction trans)
        {
            var anexos = new List<Anexo>();
            var lancamentos = Singleton<LancamentoBLL>.Instance.RetornaLancamentosAbertosProcesso(idProcesso);

            foreach (var item in lancamentos)
            {
                int idDocArrecadacaoGerado = ObterIdArrecadacaoGuia(item, trans);
                var docArrecadacao = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(idDocArrecadacaoGerado);
                ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(item.Tributo, DateTime.Now.Year);
                string nomeLogoBanco = paransBanco.Banco.Sigla + ".JPG";
                string caminhoLogoBanco = AppDomain.CurrentDomain.BaseDirectory + "\\Images\\" + nomeLogoBanco;

                System.IO.FileStream fsLogoBanco = new System.IO.FileStream(caminhoLogoBanco, FileMode.Open, FileAccess.Read);
                BinaryReader binaryReader = new BinaryReader(fsLogoBanco);
                byte[] bytesLogoBanco = binaryReader.ReadBytes(int.Parse(fsLogoBanco.Length.ToString()));

                var lanc = new DaParcelamentoCDL.Lancamento();
                lanc.IdLancamento = Convert.ToInt32(item.Id);
                lanc.Exercicio = Convert.ToInt32(item.Exercicio);
                lanc.PrincAtualizado = Convert.ToDecimal(item.ValorLancamento);
                lanc.Data = item.DataEmissao;
                lanc.Total = Convert.ToDecimal(item.ValorLancamento);

                var listaLancamentos = new List<DaParcelamentoCDL.Lancamento>();
                listaLancamentos.Add(lanc);

                var grf = new GuiaRecolhimentoVISA();
                grf.IdTributo = item.Tributo.Id;
                grf.Boleto_CadastrosParcelamento = null;
                grf.Boleto_DocArrecadacao = docArrecadacao;
                grf.Boleto_Imagem = bytesLogoBanco;
                grf.Boleto_Lancamento = item;
                grf.Boleto_Parcelas = null;
                grf.Titulo = string.Format(@"Lançamento {0} - {1}", item.Id, item.Processo.ToString());
                grf.ListaLancamentos = listaLancamentos;

                grf.GerarRelatorio();

                MemoryStream mem = new MemoryStream();
                grf.ExportToPdf(mem);
                byte[] rel = mem.ToArray();

                anexos.Add(new Anexo
                {
                    Arquivo = rel,
                    Nome = string.Format(@"Lançamento {0} - {1}.pdf", item.Id, item.Processo.ToString()),
                });

            }
            return anexos;
        }

        private static int ObterIdArrecadacaoGuia(LancamentoCDL lancamento, NHibernate.ITransaction trans)
        {
            var idGuia = Singleton<DocArrecadacaoBLL>.Instance.InseriGuiaAndGuiaLancamento(
                lancamento.Id.ToString(),
                DateTime.Now.AddDays(30),
                DateTime.Now.Date,
                "EMISSÃO DE " + lancamento.Tributo.Sigla,
                0,
                100,
                lancamento.ValorLancamentoUfir,
                0,
                0,
                0,
                0,
                lancamento.ValorLancamentoUfir,
                0,
                lancamento.Id,
                trans);

            var idDocArrecadacaoGerado = Convert.ToInt32(
                    Singleton<DocArrecadacaoBLL>.Instance.GeraDocArrecadacaoGuia(
                                           "",
                                           DateTime.Now.AddDays(30),
                                           idGuia,
                                           lancamento.Tributo.Id,
                                           null,
                                           null,
                                           1,//modalidade
                                           "N",
                                           true,
                                           Convert.ToInt32(Singleton<SisUsuarioSiatuBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu),
                                           DocArrecadacaoOrigemCDL.ORIGEM_VISA,
                                           0,
                                           trans));
            return idDocArrecadacaoGerado;
        }

        public void GravarHistorioEnvioEmail(ParametroEnvioEmail email, int idProcesso, int? idUsuarioLogado)
        {

            if (email.Destinatarios == null)
                email.Destinatarios = new string[0];

            if (email.DestinatariosCC == null)
                email.DestinatariosCC = new string[0];

            if (email.DestinatariosCCO == null)
                email.DestinatariosCCO = new string[0];

            var historicoEnvioEmail = new VsHistoricoEnvioEmailCDL()
            {
                Assunto = email.Assunto,
                DataEnvio = DateTime.Now,
                Destinatarios = String.Join(";", email.Destinatarios),
                DestinatariosCc = String.Join(";", email.DestinatariosCC),
                DestinatariosCco = String.Join(";", email.DestinatariosCCO),
                IdProcesso = idProcesso,
                IdUsuario = idUsuarioLogado,
                Mensagem = email.Mensagem,
                Remetente = email.Remetente
            };

            Singleton<VsHistoricoEnvioEmailBLL>.Instance.Insert(historicoEnvioEmail);

            foreach (var anexo in email.Anexos)
            {
                Singleton<VsHistoricoEnvioEmailAnexoBLL>.Instance.Insert(
                    new VsHistoricoEnvioEmailAnexoCDL()
                    {
                        Arquivo = anexo.Arquivo,
                        Nome = anexo.Nome,
                        IdHistoricoEnvioEmail = historicoEnvioEmail.Id
                    });
            }

        }

        //private void EmitirBoletoMulta(Model.CDL.Visa.VsAutoImposicaoPenalidadeCDL auto,
        //    LancamentoCDL lancamento,
        //    DocArrecadacaoCDL docArrecadacao,
        //    decimal descontoBoleto = 0,
        //    decimal jurosBoleto = 0,
        //    decimal multaBoleto = 0)
        //{
        //    var lanc = new DaParcelamentoCDL.Lancamento();
        //    lanc.IdLancamento = Convert.ToInt32(lancamento.Id);
        //    lanc.Exercicio = Convert.ToInt32(lancamento.Exercicio);
        //    lanc.PrincAtualizado = Convert.ToDecimal(lancamento.ValorLancamento);
        //    lanc.Juros = jurosBoleto;
        //    lanc.Multa = multaBoleto;
        //    lanc.Desconto = descontoBoleto;
        //    lanc.Data = lancamento.DataEmissao;
        //    lanc.Total = Convert.ToDecimal(lancamento.ValorLancamento);

        //    var ListaLancamentos = new List<DaParcelamentoCDL.Lancamento>();
        //    ListaLancamentos.Add(lanc);

        //    ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(lancamento.Tributo, DateTime.Now.Year);
        //    string nomeLogoBanco = paransBanco.Banco.Sigla + ".JPG";
        //    string caminhoLogoBanco = Server.MapPath("~\\Images\\" + nomeLogoBanco);

        //    System.IO.FileStream fsLogoBanco = new System.IO.FileStream(caminhoLogoBanco, FileMode.Open, FileAccess.Read);
        //    BinaryReader binaryReader = new BinaryReader(fsLogoBanco);
        //    byte[] bytesLogoBanco = binaryReader.ReadBytes(int.Parse(fsLogoBanco.Length.ToString()));

        //    Session["ImagemBoleto"] = bytesLogoBanco;
        //    Session["LancamentoBoleto"] = Singleton<LancamentoBLL>.Instance.SelectByKey(lancamento.Id);
        //    Session["LancamentosGuia"] = ListaLancamentos;
        //    Session["TributoBoleto"] = lancamento.Tributo;
        //    Session["DocBoleto"] = docArrecadacao;
        //    Session["ParcelamentoBoleto"] = null;
        //    Session["ParcelaSelecionada"] = "1";
        //    Session["tipoDocumento"] = "boleto_visa_pas";
        //    Session["TituloGuia"] = "GUIA DE RECOLHIMENTO";
        //    Session["IdPessoa"] = auto.Pessoa.Id;
        //    Session["NumeroInfracao"] = auto.NumeroAutoInfracao.ToString();
        //    Session["IdAutoPenalidade"] = auto.Id.ToString();

        //    ASPxWebControl.RedirectOnCallback("~/Pages/Administrativo/EmissaoBoleto.aspx");
        //}

        //var grf = new GuiaRecolhimentoVISA();
        //LancamentoCDL lancamento = Session["LancamentoBoleto"] as LancamentoCDL;
        //grf.IdTributo = (Session["TributoBoleto"] as TributoCDL).Id;

        //grf.Boleto_CadastrosParcelamento = (Session["Cadastros"] as string);
        //grf.Boleto_DocArrecadacao = (DocArrecadacaoCDL)Session["DocBoleto"];
        //grf.Boleto_Imagem = (Session["ImagemBoleto"] as byte[]);
        //grf.Boleto_Lancamento = (Session["LancamentoBoleto"] as LancamentoCDL);
        //grf.Boleto_Parcelas = (Session["ParcelaSelecionada"] as string);
        //grf.Titulo = (Session["TituloGuia"] as string);
        //grf.ListaLancamentos = Session["LancamentosGuia"] as List<DaParcelamentoCDL.Lancamento>;

        //grf.GerarRelatorio();

        //MemoryStream mem = new MemoryStream();
        //grf.ExportToPdf(mem);
        //byte[] rel = mem.ToArray();
        //mem.Flush();
        //mem.Close();
        //Response.Clear();
        //Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");
        //Response.ContentType = "application/pdf";
        //Response.BinaryWrite(rel);
        //Response.Flush();
    }
}