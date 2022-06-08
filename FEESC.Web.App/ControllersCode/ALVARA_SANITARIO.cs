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
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL;

namespace Visa
{
    public class ALVARA_SANITARIO : BusinessRules, IActionHandler, IDataFilter
    {
        protected override void AfterSqlAction(ActionArgs args, ActionResult result)
        {
            Singleton<FeescLogSistemasBLL>.Instance.GravaLog(args, result);
        }

        [ControllerAction("ALVARA_SANITARIO", "grid", "Custom", ActionPhase.Execute)]//Lista de Alvará Sanitário
        [ControllerAction("ALVARA_SANITARIO", "grid1", "Custom", ActionPhase.Execute)]
        [ControllerAction("ALVARA_SANITARIO", "grid2", "Custom", ActionPhase.Execute)]
        [ControllerAction("ALVARA_SANITARIO", "grid3", "Custom", ActionPhase.Execute)]
        [ControllerAction("ALVARA_SANITARIO", "grid4", "Custom", ActionPhase.Execute)]
        protected void EmitirAlvara()
        {
            bool ok = false;
            try
            {
                if (Arguments.CommandArgument.Equals("Emitir"))
                {
                    if (Arguments["DATA_EMISSAO"].Value == null)
                        throw new Exception("O campo data emissão não foi preenchido.");
                    if (Arguments["DATA_VALIDADE"].Value == null)
                        throw new Exception("O campo data validade não foi preenchido.");
                    if (Arguments["ID_TIPO_PROCESSO"].Value.Equals(TipoProcessoCDL.proc_alvara_baixa) || Arguments["ID_TIPO_PROCESSO"].Value.Equals(TipoProcessoCDL.proc_licenca_transporte_baixa))
                        throw new Exception("O tipo de processo deve ser diferente de baixa de alvará.");

                    AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Arguments["ID_ALVARA_SANITARIO"].Value);

                    if ((alvara.EhCovs == "N") || (alvara.EhCovs == null))
                    {
                        if (alvara.Lancamentos.Count == 0)
                            throw new Exception("Não existe lançamentos associados a esse processo.");

                        VsSolicitacaoUsoSaldoCDL solicitacao = Singleton<VsSolicitacaoUsoSaldoBLL>.Instance.retornaSolicitacaoAlvara(alvara.Id);
                        if (solicitacao != null)
                        {
                            if (solicitacao.Status == EnumStatusSolicitacaoUsoSaldo.Pendente)
                            {
                                //mostar tela para aprovação
                                //Result.NavigateUrl = String.Format("~/Pages/UsoSaldo.aspx?id={0}", solicitacao.Id);
                                Result.NavigateUrl = String.Format("javascript:window.parent.CreateWindow('jjj', 'Solicitação de uso de saldo', '~/Pages/UsoSaldo.aspx?id={0}')", solicitacao.Id);
                                return;
                            }
                            else
                            {
                                LancamentosAbertos(alvara);
                                LancamentosPagos(alvara);
                            }
                        }
                        else
                        {
                            LancamentosAbertos(alvara);
                            LancamentosPagos(alvara);
                        }
                        //string perro = "";

                        //verifica documentação
                        /*  if (alvara.Processo != null)
                              if (!Singleton<VsDocProcessoBLL>.Instance.SituacaoDocumento(alvara.Processo.Id, out perro))
                              {
                                  throw new Exception(perro);
                              }*/
                    }

                    if (!alvara.AlvaraAprovado())
                        throw new Exception("A análise de projetos ainda não foi aprovada.");

                    if (alvara.Atos.Count == 0)
                        throw new Exception("Esse processo de alvará não possui atos associados.");

                    //VERIFICA SE EXISTE MAIS DE UM CADASTRO COM O MESMO CPF/CNPJ
                    ViPessoaPfPjSiatuCDL pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(Arguments["ID_PESSOA"].Value);
                    IList<ViPessoaPfPjSiatuCDL> listapessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByCPFAtivo(pessoa.CpfCnpjPesquisa);

                    if (listapessoa.Count > 1)//abre página para selecionar qual cadastro é o correto
                    {
                        Result.NavigateUrl = string.Format("~/Pages/ListaEmpresasAlvara.aspx?ID={0}_{1}_{2}_{3}", pessoa.CpfCnpjPesquisa, alvara.Id.ToString(), Arguments["ID_PESSOA"].Value.ToString(), 0);//0-emite alvará  ; 1-lançamento
                        ok = true;
                        ActionResult result = new ActionResult();
                        Singleton<FeescLogSistemasBLL>.Instance.GravaLog(Arguments, result);
                    }
                    else//emite direto o alvará
                    {
                        Result.NavigateUrl = string.Format("~/Pages/Relatorio/Alvara/Alvara.aspx?ID={0}", alvara.Id);
                        ok = true;
                        ActionResult result = new ActionResult();
                        Singleton<FeescLogSistemasBLL>.Instance.GravaLog(Arguments, result);
                    }
                }
                else
                    if (Arguments.CommandArgument.Equals("EmitirBaixa"))
                    {
                        if (Arguments["DATA_EMISSAO"].Value == null)
                            throw new Exception("O campo data emissão não foi preenchido.");
                        if (Arguments["DATA_VALIDADE"].Value == null)
                            throw new Exception("O campo data validade não foi preenchido.");
                        if (!Arguments["ID_TIPO_PROCESSO"].Value.Equals(TipoProcessoCDL.proc_alvara_baixa))
                            throw new Exception("O tipo de processo é diferente de baixa de alvará sanitário.");

                        AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Arguments["ID_ALVARA_SANITARIO"].Value);

                        if ((alvara.EhCovs == "N") || (alvara.EhCovs == ""))
                        {
                            if (alvara.Lancamentos.Count > 0)
                            {
                                LancamentosAbertos(alvara);
                                LancamentosPagos(alvara);
                            }
                        }

                        if (!alvara.AlvaraAprovado())
                            throw new Exception("A análise de projetos ainda não foi aprovada.");

                        LancamentosAbertos(alvara);
                        Result.NavigateUrl = string.Format("~/Pages/Relatorio/Alvara/BaixaDeAlvara.aspx?ID={0}", alvara.Id);
                        ok = true;
                        ActionResult result = new ActionResult();
                        Singleton<FeescLogSistemasBLL>.Instance.GravaLog(Arguments, result);
                    }
                    else
                        if (Arguments.CommandArgument.Equals("GeraLancamento"))
                        {
                            AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Arguments["ID_ALVARA_SANITARIO"].Value);

                            if (alvara.Atos.Count == 0)
                                throw new Exception("Esse processo de alvará não possui atos associados.");

                            if (!alvara.AlvaraAprovado())
                                throw new Exception("A análise de projetos ainda não foi aprovada.");

                            LancamentosAbertos(alvara);

                            if (alvara.TipoProcesso.Id == 125)
                                throw new Exception("Não pode gerar lançamento para processo LEGADO!");

                            //VERIFICA SE EXISTE MAIS DE UM CADASTRO COM O MESMO CPF/CNPJ
                            IList<ViPessoaPfPjSiatuCDL> listapessoa = new List<ViPessoaPfPjSiatuCDL>();
                            ViPessoaPfPjSiatuCDL pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(Arguments["ID_PESSOA"].Value);

                            if (pessoa != null)
                            {
                                listapessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByCPF(pessoa.CpfCnpjPesquisa);
                                if (listapessoa.Count > 1)//abre página para selecionar qual cadastro é o correto
                                {
                                    Result.NavigateUrl = string.Format("~/Pages/ListaEmpresasAlvara.aspx?ID={0}_{1}_{2}_{3}", pessoa.CpfCnpjPesquisa, alvara.Id.ToString(), Arguments["ID_PESSOA"].Value.ToString(), 1);//0-emite alvará  ; 1-lançamento
                                }
                                else //gera lançamento direto
                                {
                                    int idlancamento = 0;
                                    idlancamento = Singleton<AlvaraSanitarioBLL>.Instance.GeraLancVisa(alvara);

                                    if (idlancamento > 0)
                                    {
                                        ok = true;
                                        ActionResult result = new ActionResult();
                                        Singleton<FeescLogSistemasBLL>.Instance.GravaLog(Arguments, result);
                                        throw new Exception("Lançamento gerado com sucesso!");
                                    }
                                    else
                                        throw new Exception("Ocorreu um erro ao gerar o lançamento.");
                                }
                            }
                            else throw new Exception("Pessoa não encontrada.");
                        }
                        else
                            if (Arguments.CommandArgument.Equals("AlteraPessoa"))
                            {
                                //VERIFICA SE EXISTE MAIS DE UM CADASTRO COM O MESMO CPF/CNPJ
                                IList<ViPessoaPfPjSiatuCDL> listapessoa = new List<ViPessoaPfPjSiatuCDL>();
                                ViPessoaPfPjSiatuCDL pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(Arguments["ID_PESSOA"].Value);

                                if (pessoa != null)
                                {
                                    listapessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByCPFCNPJAtivos(pessoa.CpfCnpjPesquisa);
                                    int qtd = 0;
                                    if (listapessoa != null)
                                    {
                                        foreach (ViPessoaPfPjSiatuCDL p in listapessoa)
                                        {
                                            if (p.IdPessoa.ToString() != Arguments["ID_PESSOA"].Value.ToString())
                                            {
                                                qtd += 1;
                                            }
                                        }

                                        if (qtd > 0)//abre página para selecionar qual cadastro é o correto
                                        {
                                            Result.NavigateUrl = string.Format("~/Pages/AlteraEmpresaAlvara.aspx?ID={0}_{1}_{2}", pessoa.CpfCnpjPesquisa, Arguments["ID_ALVARA_SANITARIO"].Value, Arguments["ID_PESSOA"].Value.ToString());
                                        }
                                        else throw new Exception("Existe apenas uma pessoa com a situação ATIVO/NORMAL com o CPF/CNPJ: " + pessoa.CpfCnpj);
                                    }
                                    else
                                        throw new Exception("Não existem pessoas com a situação ATIVO/NORMAL com o CPF/CNPJ: " + pessoa.CpfCnpj);
                                }
                                else throw new Exception("Pessoa não encontrada.");
                            }
                            else if (Arguments.CommandArgument.Equals("AlteraEndereco"))
                            {
                                AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Arguments["ID_ALVARA_SANITARIO"].Value);
                                ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(alvara.Pessoa.Id);
                                Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
                                if (pessoa.EnderecoFisico != null)
                                {
                                    alvara.IdBairro = pessoa.EnderecoFisico.ObjBairro.Id;
                                    alvara.IdLogradouro = pessoa.EnderecoFisico.ObjLogradouro.Id;
                                    alvara.NumeroParede = pessoa.EnderecoFisico.Numero;
                                }
                                else if (pessoa.EnderecoCorrespondencia != null)
                                {
                                    alvara.IdBairro = pessoa.EnderecoCorrespondencia.ObjBairro.Id;
                                    alvara.IdLogradouro = pessoa.EnderecoCorrespondencia.ObjLogradouro.Id;
                                    alvara.NumeroParede = pessoa.EnderecoCorrespondencia.Numero;
                                }
                                Singleton<AlvaraSanitarioBLL>.Instance.Update(alvara);

                                ok = true;
                                ActionResult result = new ActionResult();
                                Singleton<FeescLogSistemasBLL>.Instance.GravaLog(Arguments, result);
                                throw new Exception("Processo Alterado com Sucesso!");
                            }
                            else if (Arguments.CommandArgument.Equals("CapaProcesso"))
                            {
                                Result.NavigateUrl = string.Format("~/Pages/Relatorio/Alvara/CapaProcessoAlvara.aspx?ID={0}", int.Parse(Arguments["ID_ALVARA_SANITARIO"].Value.ToString()));
                                ok = true;
                                ActionResult result = new ActionResult();
                                Singleton<FeescLogSistemasBLL>.Instance.GravaLog(Arguments, result);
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

        private static void LancamentosAbertos(AlvaraSanitarioCDL alvara)
        {
            if (Singleton<AlvaraSanitarioBLL>.Instance.LancamentosAlvaraAberto(alvara))
                if (alvara.TipoProcesso.Id != TipoProcessoCDL.proc_alvara_baixa)
                    throw new Exception("Existem lançamentos em aberto para esse processo.");

        }

        private static void LancamentosPagos(AlvaraSanitarioCDL alvara)
        {
            if (!Singleton<AlvaraSanitarioBLL>.Instance.LancamentosAlvaraPago(alvara))
                throw new Exception("Processo sem lançamento pago.");

        }
    }
}
