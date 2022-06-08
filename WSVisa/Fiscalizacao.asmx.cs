using System;
using System.Data;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;
using NHibernate.Mapping;
using FEESC.Model.CDL.Visa;
using System.Collections.Generic;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.VisaDevice;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Siatu;
using NHibernate;
using FEESC.Framework.DAL;
using FEESC.Model.BLL.ERP;
using FEESC.Model.BLL.Erp;
using FEESC.Framework.Util;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;

namespace Visa.Services
{
    /// <summary>
    /// Summary description for Fiscalizacao
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class Fiscalizacao : System.Web.Services.WebService
    {
        [WebMethod(EnableSession = true)]
        public bool Logon(string usuario, string pass)
        {
            SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuario(usuario);
            if (user != null && Singleton<UsuarioBLL>.Instance.ValidaUsuario(usuario, pass) && user.Ativo.Equals(true))
                // if (pass.Equals("teste"))
                return true;
            else
                return false;
        }

        [WebMethod(EnableSession = true)]
        public List<FiscalDCDL> GetFiscais()
        {
            IList<UsuarioCDL> list = Singleton<FiscalBLL>.Instance.SelectFiscaisVisa();
            List<FiscalDCDL> result = new List<FiscalDCDL>();
            FiscalDCDL fiscal;
            foreach (UsuarioCDL u in list)
            {
                fiscal = new FiscalDCDL();
                fiscal.IdUsuario = u.Id;
                fiscal.Login = u.Login;
                fiscal.Nome = u.Nome;
                result.Add(fiscal);
            }
            return result;
        }

        [WebMethod(EnableSession = true)]
        public List<AtoDCDL> GetAtos(string usuario, string pass)
        {
            /* if (Logon(usuario, pass))
             {*/
            double VlUfir = Singleton<UfirBLL>.Instance.GetUfirExercicio();
            //IList<AtoCDL> list = Singleton<AtoBLL>.Instance.Select("Descricao");
            IList<AtoCDL> list = Singleton<AtoBLL>.Instance.GetAtoAtivo();

            List<AtoDCDL> result = new List<AtoDCDL>();

            AtoDCDL ato;
            foreach (AtoCDL a in list)
            {
                ato = new AtoDCDL();
                ato.Id = a.Id;
                ato.Codigo = a.Codigo;
                ato.Descricao = a.Descricao;
                ato.Ativo = a.Ativo;
                ato.AtoPessoaFisica = a.AtoPessoaFisica;
                ato.AtoTransporte = a.AtoTransporte;
                ato.RequerAnalise = a.RequerAnalise;
                ato.RequerTecnico = a.RequerTecnico;
                ato.Valor = Math.Round((a.Valor * VlUfir), 2);
                if (a.Questionario != null)
                    ato.IdQuestionario = a.Questionario.Id;
                if (a.GrupoAto != null)
                    ato.IdGrupoAto = a.GrupoAto.Id;
                result.Add(ato);
            }
            return result;
            /* }
             else
                 return null;*/
        }

        [WebMethod(EnableSession = true)]
        public List<GrupoAtoDCDL> GetGruposAto(string usuario, string pass)
        {
            /* if (Logon(usuario, pass))
             {*/
            IList<GrupoAtoCDL> list = Singleton<GrupoAtoBLL>.Instance.Select("Descricao");
            List<GrupoAtoDCDL> result = new List<GrupoAtoDCDL>();

            GrupoAtoDCDL q;
            foreach (GrupoAtoCDL a in list)
            {
                q = new GrupoAtoDCDL();
                q.Id = a.Id;
                q.Descricao = a.Descricao;
                q.Codigo = a.Codigo;
                result.Add(q);
            }
            return result;
            /* }
             else
                 return null;*/
        }

        [WebMethod(EnableSession = true)]
        public List<QuestionarioDCDL> GetQuestionarios(string usuario, string pass)
        {
            /*  if (Logon(usuario, pass))
              {*/
            //                IList<QuestionarioCDL> list = Singleton<QuestionarioBLL>.Instance.Select("Id");
            IList<QuestionarioCDL> list = Singleton<QuestionarioBLL>.Instance.GetQuestionariosVisa();
            List<QuestionarioDCDL> result = new List<QuestionarioDCDL>();

            QuestionarioDCDL q;
            foreach (QuestionarioCDL a in list)
            {
                q = new QuestionarioDCDL();
                q.Id = a.Id;
                q.Descricao = a.Descricao;
                result.Add(q);
            }
            return result;
            /* }
             else
                 return null;*/
        }

        [WebMethod(EnableSession = true)]
        public List<QuestaoDCDL> GetQuestoes(string usuario, string pass)
        {
            /* if (Logon(usuario, pass))
             {*/
            //                IList<QuestaoCDL> list = Singleton<QuestaoBLL>.Instance.Select("Id");
            IList<QuestaoCDL> list = Singleton<QuestaoBLL>.Instance.GetQuestaoAtivaVisa();
            List<QuestaoDCDL> result = new List<QuestaoDCDL>();

            QuestaoDCDL q;
            foreach (QuestaoCDL a in list)
            {
                q = new QuestaoDCDL();
                q.Id = a.Id;
                q.Texto = a.Texto;
                q.Tipo = a.Tipo;
                q.Ativo = a.Ativo;
                q.IdQuestaoClassificacao = a.QuestaoClassificacao.Id;
                q.IdDispositivoLegal = a.DispositivoLegal.Id;
                result.Add(q);
            }
            return result;
            /* }
             else
                 return null;*/
        }

        [WebMethod(EnableSession = true)]
        public List<QuestionarioQuestaoDCDL> GetQuestionarioQuestao(string usuario, string pass)
        {
            /*   if (Logon(usuario, pass))
               {*/
            IList<QuestionarioQuestaoCDL> list = Singleton<QuestionarioQuestaoBLL>.Instance.Select("Id");
            List<QuestionarioQuestaoDCDL> result = new List<QuestionarioQuestaoDCDL>();

            QuestionarioQuestaoDCDL q;
            foreach (QuestionarioQuestaoCDL a in list)
            {
                q = new QuestionarioQuestaoDCDL();
                q.Id = a.Id;
                q.IdQuestao = a.Questao.Id;
                q.IdQuestionario = a.Questionario.Id;
                result.Add(q);
            }
            return result;
            /*  }
              else
                  return null;*/
        }

        [WebMethod(EnableSession = true)]
        public List<DispositivoLegalDCDL> GetDispositivosLegais(string usuario, string pass)
        {
            /*  if (Logon(usuario, pass))
              {*/
            IList<DispositivoLegalCDL> list = Singleton<DispositivoLegalBLL>.Instance.Select("Id");
            List<DispositivoLegalDCDL> result = new List<DispositivoLegalDCDL>();

            DispositivoLegalDCDL q;
            foreach (DispositivoLegalCDL a in list)
            {
                q = new DispositivoLegalDCDL();
                q.Id = a.Id;
                q.Descricao = a.Descricao;
                result.Add(q);
            }
            return result;
            /*   }
               else
                   return null;*/
        }

        [WebMethod(EnableSession = true)]
        public List<QuestaoClassificacaoDCDL> GetQuestoesClassificacao(string usuario, string pass)
        {
            /* if (Logon(usuario, pass))
             {*/
            IList<QuestaoClassificacaoCDL> list = Singleton<QuestaoClassificacaoBLL>.Instance.Select("Id");
            List<QuestaoClassificacaoDCDL> result = new List<QuestaoClassificacaoDCDL>();

            QuestaoClassificacaoDCDL q;
            foreach (QuestaoClassificacaoCDL a in list)
            {
                q = new QuestaoClassificacaoDCDL();
                q.Id = a.Id;
                q.Descricao = a.Descricao;
                result.Add(q);
            }
            return result;
            /*  }
              else
                  return null;*/
        }

        [WebMethod(EnableSession = true)]
        public List<QuestaoOpcaoDCDL> GetQuestoesOpcao(string usuario, string pass)
        {
            /* if (Logon(usuario, pass))
             {*/
            IList<QuestaoOpcaoCDL> list = Singleton<QuestaoOpcaoBLL>.Instance.Select("Id");
            List<QuestaoOpcaoDCDL> result = new List<QuestaoOpcaoDCDL>();

            QuestaoOpcaoDCDL q;
            foreach (QuestaoOpcaoCDL a in list)
            {
                q = new QuestaoOpcaoDCDL();
                q.Id = a.Id;
                q.Descricao = a.Descricao;
                q.IdQuestao = a.Questao.Id;
                result.Add(q);
            }
            return result;
            /*   }
               else
                   return null;*/
        }

        [WebMethod(EnableSession = true)]
        public List<FiscalizacaoDCDL> GetFiscalizacoes(string usuario, string pass)
        {
            if (Logon(usuario, pass))
            {
                IList<FEESC.Model.CDL.Visa.VsFiscalizacaoCDL> list = Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.SelectEmFiscalizacao();
                List<FiscalizacaoDCDL> result = new List<FiscalizacaoDCDL>();

                foreach (FEESC.Model.CDL.Visa.VsFiscalizacaoCDL f in list)
                {

                    FiscalizacaoDCDL fisc = new FiscalizacaoDCDL();
                    fisc.Id = f.Id;
                    fisc.DataCriacao = f.DataCriacao;
                    fisc.Status = f.Status;
                    fisc.Controle = f.Controle;

                    // Dados Processo
                    if (f.Processo != null)
                    {
                        fisc.Processo = f.Processo.Numero + "/" + f.Processo.Exercicio;
                        ViProcessoERPCDL procERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(f.Processo.ChaveErpProtocolo);
                        fisc.SinteseProcesso = procERP.Sintese;
                        fisc.DescricaoGrupo = procERP.DescricaoGrupo;
                        fisc.NomeAssunto = procERP.NomeAssunto;
                        fisc.EnderecoDemanda = procERP.Logradouro + " " + procERP.Numeroimovel + " " + procERP.Complementoimovel;

                        // Dados Requerente
                        if (procERP.Anonimo == "S")
                        {
                            fisc.NomeReq = "ANÔNIMO";
                            fisc.EnderecoReq = "";
                            fisc.TelefoneReq = "";
                        }
                        else
                        {
                            fisc.NomeReq = procERP.NomeReq;

                            fisc.EnderecoReq = procERP.EnderecoReq;
                            if (!String.IsNullOrEmpty(procERP.NumeroReq))
                                fisc.EnderecoReq += ", " + procERP.NumeroReq;
                            if (!String.IsNullOrEmpty(procERP.ComplementoReq))
                                fisc.EnderecoReq += ", " + procERP.ComplementoReq;
                            fisc.EnderecoReq += ", " + procERP.BairroReq;

                            fisc.TelefoneReq = procERP.TelefoneReq;
                        }
                    }

                    // Dados Alvara Sanitario 
                    if (f.AlvaraSanitario != null)
                    {
                        fisc.IdAlvaraSanitario = f.AlvaraSanitario.Id;
                        fisc.CpfCnpj = f.AlvaraSanitario.Pessoa.CpfCnpj;
                        fisc.Cmc = f.AlvaraSanitario.Pessoa.Cmc;
                        fisc.Nome = f.AlvaraSanitario.Pessoa.Nome;
                        fisc.NomeFantasia = f.AlvaraSanitario.Pessoa.NomeFantasia;
                        if (f.AlvaraSanitario.Pessoa.AtividadesCNAE.Count > 0)
                            fisc.Atividade = f.AlvaraSanitario.Pessoa.AtividadesCNAE[0].Descricao;
                    }

                    // Dados Imovel
                    if (f.ImovelUnidade != null)
                    {
                        fisc.NumeroCadastroImovel = f.ImovelUnidade.Imovel.NumeroCadastro;
                        fisc.InscricaoCadastralImovel = f.ImovelUnidade.Imovel.InscricaoCadastral;
                        fisc.NumeroUnidadeAvaliacao = f.ImovelUnidade.UnidadeAvaliacao;
                        fisc.AreaRealUnidadeAvaliacao = f.ImovelUnidade.AreaReal;

                        if (f.ImovelUnidade.EnderecoFisico != null)
                        {
                            fisc.EnderecoDemanda = f.ImovelUnidade.EnderecoFisico.Endereco + " " +
                                f.ImovelUnidade.EnderecoFisico.Numero + " " + f.ImovelUnidade.EnderecoFisico.Complemento;
                            if (f.ImovelUnidade.EnderecoFisico.Bairro != "")
                                fisc.EnderecoDemanda += ", " + f.ImovelUnidade.EnderecoFisico.Bairro;
                        }
                        else
                        {
                            fisc.EnderecoDemanda = f.ImovelUnidade.Imovel.LogradouroImovel + " " +
                                f.ImovelUnidade.Imovel.NumeroImovel + " " + f.ImovelUnidade.Imovel.ComplementoImovel;
                            if (f.ImovelUnidade.Imovel.BairroImovel != "")
                                fisc.EnderecoDemanda += ", " + f.ImovelUnidade.Imovel.BairroImovel;
                        }
                    }

                    // Dados Licenca Transporte 
                    if (f.LicencaTransporte != null)
                    {
                        fisc.IdLicencaTransporte = f.LicencaTransporte.Id;
                        fisc.Placa = f.LicencaTransporte.Placa;
                        fisc.Modelo = f.LicencaTransporte.Modelo;
                        fisc.Renavam = f.LicencaTransporte.Renavam;
                        fisc.NomeProprietario = f.LicencaTransporte.NomeProprietario;

                        fisc.CpfCnpj = f.LicencaTransporte.Pessoa.CpfCnpj;
                        fisc.Cmc = f.LicencaTransporte.Pessoa.Cmc;
                        fisc.Nome = f.LicencaTransporte.Pessoa.Nome;
                        fisc.NomeFantasia = f.LicencaTransporte.Pessoa.NomeFantasia;
                        if (f.LicencaTransporte.Pessoa.AtividadesCNAE.Count > 0)
                            fisc.Atividade = f.LicencaTransporte.Pessoa.AtividadesCNAE[0].Descricao;
                    }
                    result.Add(fisc);
                }
                return result;
            }
            else
                return null;
        }

        [WebMethod(EnableSession = true)]
        public List<FiscalizacaoOcorrenciaDCDL> GetFiscalizacoesOcorrencias(string usuario, string pass)
        {
            if (Logon(usuario, pass))
            {
                IList<FiscalizacaoOcorrenciaCDL> list = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.SelectOcorrenciasEmFiscalizacao();
                List<FiscalizacaoOcorrenciaDCDL> result = new List<FiscalizacaoOcorrenciaDCDL>();

                FiscalizacaoOcorrenciaDCDL fo;
                foreach (FiscalizacaoOcorrenciaCDL a in list)
                {
                    fo = new FiscalizacaoOcorrenciaDCDL();
                    fo.Id = a.Id;
                    fo.IdFiscalizacao = a.Fiscalizacao.Id;
                    fo.DataCriacao = a.DataCriacao;
                    fo.DataFiscalizacao = a.DataFiscalizacao;
                    fo.Observacao = a.Observacao;
                    result.Add(fo);
                }
                return result;
            }
            else
                return null;

        }

        [WebMethod(EnableSession = true)]
        public List<FiscalizacaoFiscalDCDL> GetFiscalizacoesFiscais(string usuario, string pass)
        {
            if (Logon(usuario, pass))
            {
                IList<FiscalizacaoFiscalCDL> list = Singleton<FiscalizacaoFiscalBLL>.Instance.SelectFiscaisEmFiscalizacao();
                List<FiscalizacaoFiscalDCDL> result = new List<FiscalizacaoFiscalDCDL>();

                FiscalizacaoFiscalDCDL ff;
                foreach (FiscalizacaoFiscalCDL a in list)
                {
                    ff = new FiscalizacaoFiscalDCDL();
                    ff.Id = a.Id;
                    ff.IdFiscalizacaoOcorrencia = a.FiscalizacaoOcorrencia.Id;
                    ff.IdUsuario = a.Usuario.Id;
                    result.Add(ff);
                }
                return result;
            }
            else
                return null;

        }

        [WebMethod(EnableSession = true)]
        public List<AlvaraSanitarioAtoDCDL> GetAlvarasSanitariosAtos(string usuario, string pass)
        {
            if (Logon(usuario, pass))
            {
                IList<AlvaraSanitarioAtoCDL> list = Singleton<AlvaraSanitarioAtoBLL>.Instance.SelectAlvarasSanitariosAtosEmFiscalizacao();
                List<AlvaraSanitarioAtoDCDL> result = new List<AlvaraSanitarioAtoDCDL>();

                AlvaraSanitarioAtoDCDL asa;
                foreach (AlvaraSanitarioAtoCDL a in list)
                {
                    asa = new AlvaraSanitarioAtoDCDL();
                    asa.Id = a.Id;
                    asa.IdAlvaraSanitario = a.AlvaraSanitario.Id;
                    asa.IdAto = a.Ato.Id;
                    asa.Status = a.Status;
                    result.Add(asa);
                }
                return result;
            }
            else
                return null;
        }

        [WebMethod(EnableSession = true)]
        public List<AlvaraSanitarioDCDL> GetAlvarasSanitarios(string usuario, string pass)
        {
            if (Logon(usuario, pass))
            {
                IList<AlvaraSanitarioCDL> list = Singleton<AlvaraSanitarioBLL>.Instance.SelectAlvarasSanitarioEmFiscalizacao();
                List<AlvaraSanitarioDCDL> result = new List<AlvaraSanitarioDCDL>();

                AlvaraSanitarioDCDL asa;
                foreach (AlvaraSanitarioCDL a in list)
                {
                    asa = new AlvaraSanitarioDCDL();
                    asa.Id = a.Id;
                    asa.NumeroAlvara = a.NumeroAlvara + "/" + a.Exercicio;
                    result.Add(asa);
                }
                return result;
            }
            else
                return null;
        }

        [WebMethod(EnableSession = true)]
        public List<LicencaTransporteAtoDCDL> GetLicencasTransporteAtos(string usuario, string pass)
        {
            if (Logon(usuario, pass))
            {
                IList<LicencaTransporteAtoCDL> list = Singleton<LicencaTransporteAtoBLL>.Instance.SelectLicencasTransporteAtosEmFiscalizacao();
                List<LicencaTransporteAtoDCDL> result = new List<LicencaTransporteAtoDCDL>();

                LicencaTransporteAtoDCDL lta;
                foreach (LicencaTransporteAtoCDL a in list)
                {
                    lta = new LicencaTransporteAtoDCDL();
                    lta.Id = a.Id;
                    lta.IdLicencaTransporte = a.LicencaTransporte.Id;
                    lta.IdAto = a.Ato.Id;
                    lta.Status = a.Status;
                    result.Add(lta);
                }
                return result;
            }
            else
                return null;

        }

        [WebMethod(EnableSession = true)]
        public List<AvisoVerbalDCDL> GetAvisosVerbaisEmFiscalizacao(string usuario, string pass)
        {
            if (Logon(usuario, pass))
            {
                IList<AvisoVerbalCDL> list = Singleton<AvisoVerbalBLL>.Instance.SelectaAvisosEmFiscalizacao();
                List<AvisoVerbalDCDL> result = new List<AvisoVerbalDCDL>();

                AvisoVerbalDCDL av;
                foreach (AvisoVerbalCDL a in list)
                {
                    av = new AvisoVerbalDCDL();
                    av.Id = a.Id;
                    av.IdFiscalizacaoOcorrencia = a.FiscalizacaoOcorrencia.Id;
                    av.DataRetorno = a.DataRetorno;
                    av.Observacao = a.Observacao;
                    result.Add(av);
                }
                return result;
            }
            else
                return null;

        }

        [WebMethod(EnableSession = true)]
        public List<AutoIntimacaoDCDL> GetAutosIntimacaoEmFiscalizacao(string usuario, string pass)
        {
            if (Logon(usuario, pass))
            {
                IList<AutoIntimacaoCDL> list = Singleton<AutoIntimacaoBLL>.Instance.SelectaAutosIntimacaoEmFiscalizacao();
                List<AutoIntimacaoDCDL> result = new List<AutoIntimacaoDCDL>();

                AutoIntimacaoDCDL ai;
                foreach (AutoIntimacaoCDL a in list)
                {
                    ai = new AutoIntimacaoDCDL();
                    ai.Id = a.Id;
                    ai.IdFiscalizacaoOcorrencia = a.FiscalizacaoOcorrencia.Id;
                    ai.DataRetorno = a.DataRetorno;
                    ai.Observacao = a.Observacao;
                    ai.DataIntimacao = a.DataIntimacao;
                    ai.NumeroIntimacao = a.NumeroIntimacao;
                    result.Add(ai);
                }
                return result;
            }
            else
                return null;

        }

        [WebMethod(EnableSession = true)]
        public List<AutoIntimacaoExigenciaDCDL> GetAutosIntimacaoExigenciaEmFiscalizacao(string usuario, string pass)
        {
            if (Logon(usuario, pass))
            {
                IList<AutoIntimacaoExigenciaCDL> list = Singleton<AutoIntimacaoExigenciaBLL>.Instance.SelectaAutoIntimacaoExigenciasEmFiscalizacao();
                List<AutoIntimacaoExigenciaDCDL> result = new List<AutoIntimacaoExigenciaDCDL>();

                AutoIntimacaoExigenciaDCDL aie;
                foreach (AutoIntimacaoExigenciaCDL a in list)
                {
                    aie = new AutoIntimacaoExigenciaDCDL();
                    aie.Id = a.Id;
                    aie.IdAutoIntimacao = a.AutoIntimacao.Id;
                    aie.Ordem = a.Ordem;
                    aie.Descricao = a.Descricao;
                    aie.PrazoImediato = a.PrazoImediato;
                    aie.PrazoDias = a.PrazoDias;
                    result.Add(aie);
                }
                return result;
            }
            else
                return null;
        }

        [WebMethod(EnableSession = true)]
        public List<AutoIntimacaoIrregularidadeDCDL> GetAutosIntimacaoIrregularidadeEmFiscalizacao(string usuario, string pass)
        {
            if (Logon(usuario, pass))
            {
                IList<AutoIntimacaoIrregularidadeCDL> list = Singleton<AutoIntimacaoIrregularidadeBLL>.Instance.SelectaAutoIntimacaoIrregularidadeEmFiscalizacao();
                List<AutoIntimacaoIrregularidadeDCDL> result = new List<AutoIntimacaoIrregularidadeDCDL>();

                AutoIntimacaoIrregularidadeDCDL aie;
                foreach (AutoIntimacaoIrregularidadeCDL a in list)
                {
                    aie = new AutoIntimacaoIrregularidadeDCDL();
                    aie.Id = a.Id;
                    aie.IdAutoIntimacao = a.AutoIntimacao.Id;
                    aie.Descricao = a.Descricao;
                    result.Add(aie);
                }
                return result;
            }
            else
                return null;
        }

        [WebMethod(EnableSession = true)]
        public List<AutoInfracaoDCDL> GetAutosInfracaoEmFiscalizacao(string usuario, string pass)
        {
            if (Logon(usuario, pass))
            {
                IList<AutoInfracaoCDL> list = Singleton<AutoInfracaoBLL>.Instance.SelectaAutosInfracaoEmFiscalizacao();
                List<AutoInfracaoDCDL> result = new List<AutoInfracaoDCDL>();

                AutoInfracaoDCDL ai;
                foreach (AutoInfracaoCDL a in list)
                {
                    ai = new AutoInfracaoDCDL();
                    ai.Id = a.Id;
                    ai.IdFiscalizacaoOcorrencia = a.FiscalizacaoOcorrencia.Id;
                    ai.Observacao = a.Observacao;
                    ai.DataInfracao = a.DataInfracao;
                    ai.NumeroInfracao = a.NumeroInfracao;
                    ai.Enquadramento = a.Enquadramento;
                    result.Add(ai);
                }
                return result;
            }
            else
                return null;

        }

        [WebMethod(EnableSession = true)]
        public List<FiscalizacaoRespostaDCDL> GetFiscalizacaoRespostas(string usuario, string pass, int IdFiscalizacaoOcorrencia)
        {
            if (Logon(usuario, pass))
            {
                FiscalizacaoOcorrenciaCDL fo = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.SelectByKey(IdFiscalizacaoOcorrencia);
                FiscalizacaoRespostaCDL aFilter = new FiscalizacaoRespostaCDL();
                aFilter.FiscalizacaoOcorrencia = fo;

                IList<FiscalizacaoRespostaCDL> list = Singleton<FiscalizacaoRespostaBLL>.Instance.SelectByFilter(aFilter);
                List<FiscalizacaoRespostaDCDL> result = new List<FiscalizacaoRespostaDCDL>();

                FiscalizacaoRespostaDCDL fr;
                foreach (FiscalizacaoRespostaCDL a in list)
                {
                    fr = new FiscalizacaoRespostaDCDL();
                    fr.Id = a.Id;
                    fr.IdFiscalizacaoOcorrencia = a.FiscalizacaoOcorrencia.Id;
                    fr.IdQuestao = a.Questao.Id;
                    fr.RespostaInt = a.RespostaInt;
                    fr.RespostaDecimal = a.RespostaDecimal;
                    fr.RespostaString = a.RespostaString;
                    fr.RespostaDate = a.RespostaDate;
                    result.Add(fr);
                }
                return result;
            }
            else
                return null;
        }

        [WebMethod(EnableSession = true)]
        public bool EnviaFiscalizacao(string usuario, string pass,
            FiscalizacaoDCDL fiscalizacao, FiscalizacaoOcorrenciaDCDL fiscalizacaoOcorrencia,
            AvisoVerbalDCDL aviso, AutoIntimacaoDCDL intimacao, List<AutoIntimacaoExigenciaDCDL> intimacaoExigencias,
            AutoInfracaoDCDL infracao, List<FiscalizacaoRespostaDCDL> listaResp,
            List<AlvaraSanitarioAtoDCDL> listaASAtos, List<LicencaTransporteAtoDCDL> listaLTAtos,
            out string msgRetorno, out FiscalizacaoDCDL fiscalizacaoRetorno, int idusuario, List<AutoIntimacaoIrregularidadeDCDL> intimacaoIrregularidade)
        {
            msgRetorno = "";
            fiscalizacaoRetorno = null;
            IList<AtoCDL> listaatoDepartamento = new List<AtoCDL>();
            if (Logon(usuario, pass))
            {
                ViPessoaTodasCDL pessoa = null;
                int ChaveErp = 0;
                if (fiscalizacaoOcorrencia.Id < 0) // Fiscalização criada no Palm (Blitz)
                {
                    if (fiscalizacao.CpfCnpj == "")
                        msgRetorno = "CPF/CNPJ da Fiscalização não informado";
                    else
                    {
                        int quantidade = 0;
                        pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByCPF(fiscalizacao.CpfCnpj, out quantidade);
                        if (quantidade == 0)
                            msgRetorno = "CPF/CNPJ não encontrado: " + FormatacaoUtil.FormataCpfCnpj(fiscalizacao.CpfCnpj);
                        else if (quantidade > 1)
                            msgRetorno = "CPF/CNPJ duplicado: " + FormatacaoUtil.FormataCpfCnpj(fiscalizacao.CpfCnpj);
                        else
                        {
                            ChaveErp = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(pessoa.Id);
                            if (ChaveErp == -1)//caso a chaveerp retorne -1 significa que a pessoa do alvará possui mais de uma chave de acesso ao erp
                                throw new Exception(string.Concat(pessoa.Nome, " possui duplicidade ERP"));
                            if (ChaveErp == 0)
                                msgRetorno = "CPF/CNPJ não encontrado no ERP: " + FormatacaoUtil.FormataCpfCnpj(fiscalizacao.CpfCnpj);
                        }
                    }
                }
                else if (fiscalizacaoOcorrencia.Id > 0) // Fiscalização existente
                {
                    FEESC.Model.CDL.Visa.VsFiscalizacaoCDL fisc = Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.SelectByKey(fiscalizacao.Id);
                    if (fisc.Status != FEESC.Model.CDL.Visa.VsFiscalizacaoCDL.status_em_fiscalizacao ||
                        fisc.Controle != fiscalizacao.Controle)
                        msgRetorno = "Fiscalização já realizada para esse Processo.";
                }

                if (msgRetorno != "")
                    return false;
                else
                {
                    ITransaction trans = ConnectionFactory.Instance().Session.GetCurrentSession().BeginTransaction();
                    try
                    {
                        bool IndRetorno = false;

                        if (aviso != null && aviso.DataRetorno != null)
                            IndRetorno = true;
                        else if (intimacao != null && intimacao.DataRetorno != null)
                            IndRetorno = true;


                        FEESC.Model.CDL.Visa.VsFiscalizacaoCDL fisc;
                        FiscalizacaoOcorrenciaCDL fo;
                        if (fiscalizacaoOcorrencia.Id > 0) // Fiscalização existente
                        {
                            fo = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.SelectByKey(fiscalizacaoOcorrencia.Id);
                            fisc = Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.SelectByKey(fo.Fiscalizacao.Id);
                        }
                        else
                        {
                            fisc = new FEESC.Model.CDL.Visa.VsFiscalizacaoCDL();
                            fisc.Pessoa = pessoa;
                            fisc.DataCriacao = fiscalizacao.DataCriacao;

                            fo = new FiscalizacaoOcorrenciaCDL();
                            fo.DataCriacao = fiscalizacaoOcorrencia.DataCriacao;
                        }
                        // ***** GRAVA FISCALIZAÇÃO *****
                        if (fiscalizacaoOcorrencia.Id < 0) // Fiscalização criada no Palm (Blitz)
                        {
                            if (listaASAtos.Count > 0)
                                foreach (AlvaraSanitarioAtoDCDL a in listaASAtos)
                                {
                                    if (a.Id > 0)
                                    {
                                    }
                                    else
                                    {
                                        if (a.IdAto > 0)
                                        {
                                            AtoCDL ato = Singleton<AtoBLL>.Instance.SelectByKey(a.IdAto);
                                            listaatoDepartamento.Add(ato);
                                        }
                                    }
                                }
                            // Inclusão/Alteração de Atos da Licenca Transporte
                            if (listaLTAtos.Count > 0)
                                foreach (LicencaTransporteAtoDCDL a in listaLTAtos)
                                {
                                    if (a.Id > 0)
                                    {
                                    }
                                    else
                                    {
                                        if (a.IdAto > 0)
                                        {
                                            AtoCDL ato = Singleton<AtoBLL>.Instance.SelectByKey(a.IdAto);
                                            listaatoDepartamento.Add(ato);
                                        }
                                    }
                                }

                            // Cria Processo Blitz
                            string departamento = "";
                            if (listaatoDepartamento.Count > 0)
                                departamento = Singleton<AtoBLL>.Instance.GetDepartamentoAto(listaatoDepartamento);
                            else
                                departamento = "1103";

                            string obs = "Processo aberto pelo PORTAL DO CIDADÃO";
                            var user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                            if (user != null)
                                obs += " - Aberto por " + user.Nome;
                            TipoProcessoCDL tipoProcesso = Singleton<TipoProcessoBLL>.Instance.SelectByKey(121); // Blitz
                            int idProcesso = Singleton<ProcessoErpBLL>.Instance.CriaProcessoVisa(
                                tipoProcesso.IdAssuntoErp, tipoProcesso.IdGrupoErp, ChaveErp, obs, departamento, departamento, trans);
                            ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);
                            // Processo Blitz da Fiscalização criada no Palm
                            fisc.Processo = proc;

                        }
                        // Atribui dados da Fiscalização realizada no Palm
                        fisc.DataFiscalizacao = fiscalizacaoOcorrencia.DataFiscalizacao;
                        fisc.IndRetorno = IndRetorno;
                        fisc.Controle += 1;
                        if (fiscalizacao.Status == FEESC.Model.CDL.Visa.VsFiscalizacaoCDL.status_fiscalizado_PALM)
                            fisc.Status = FEESC.Model.CDL.Visa.VsFiscalizacaoCDL.status_fiscalizado;
                        else if (fiscalizacao.Status == FEESC.Model.CDL.Visa.VsFiscalizacaoCDL.status_aguardar_complementacao_PALM)
                            fisc.Status = FEESC.Model.CDL.Visa.VsFiscalizacaoCDL.status_aguardando_complementacao;
                        if (fiscalizacaoOcorrencia.Id < 0) // Fiscalização criada no Palm (Blitz)
                        {
                            Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.Insert(fisc);
                            fiscalizacaoRetorno = new FiscalizacaoDCDL();
                            fiscalizacaoRetorno.Id = fisc.Id;
                            fiscalizacaoRetorno.Status = FEESC.Model.CDL.Visa.VsFiscalizacaoCDL.status_enviado_servidor_PALM;
                            fiscalizacaoRetorno.DataCriacao = fiscalizacao.DataCriacao;
                            fiscalizacaoRetorno.CpfCnpj = fiscalizacao.CpfCnpj;
                            fiscalizacaoRetorno.Nome = fisc.Pessoa.Nome;
                            fiscalizacaoRetorno.NomeFantasia = fisc.Pessoa.NomeFantasia;
                            fiscalizacaoRetorno.Processo = fisc.Processo.Numero + "/" + fisc.Processo.Exercicio.ToString();
                        }
                        else
                            Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.Update(fisc);

                        // ***** ATRIBUIÇÃO DATA DE EMISSÃO E VALIDADE DO ALVARÁ SANITÁRIO / LICENÇA DE TRANSPORTE 
                        //       SERÁ REALIZADA NA TELA DE DEFERIMENTO DA FISCALIZAÇÃO *****
                        /*
                        if (fisc.AlvaraSanitario != null && fisc.Status == FiscalizacaoCDL.status_fiscalizado && IndRetorno == false)
                        {
                            AlvaraSanitarioCDL alvara = fisc.AlvaraSanitario;
                            alvara.DataEmissao = DateTime.Now;
                            Singleton<AlvaraSanitarioBLL>.Instance.Update(alvara);
                        }
                        if (fisc.LicencaTransporte != null && fisc.Status == FiscalizacaoCDL.status_fiscalizado && IndRetorno == false)
                        {
                            LicencaTransporteCDL lictransp = fisc.LicencaTransporte;
                            lictransp.DataEmissao = DateTime.Now;
                            Singleton<LicencaTransporteBLL>.Instance.Update(lictransp);
                        }
                        */

                        // ***** GRAVA OCORRÊNCIA DA FISCALIZAÇÃO *****
                        if (fiscalizacaoOcorrencia.Id < 0) // Fiscalização criada no Palm (Blitz)
                            fo.Fiscalizacao = fisc;
                        fo.Observacao = fiscalizacaoOcorrencia.Observacao;
                        fo.DataFiscalizacao = fiscalizacaoOcorrencia.DataFiscalizacao;
                        if (fiscalizacaoOcorrencia.Id < 0)
                        {// Fiscalização criada no Palm (Blitz)
                            Singleton<FiscalizacaoOcorrenciaBLL>.Instance.Insert(fo);
                            FiscalizacaoFiscalCDL fiscfiscal = new FiscalizacaoFiscalCDL();
                            fiscfiscal.FiscalizacaoOcorrencia = fo;
                            UsuarioCDL usu = Singleton<UsuarioBLL>.Instance.SelectByKey(idusuario);
                            fiscfiscal.Usuario = usu;
                            Singleton<FiscalizacaoFiscalBLL>.Instance.Insert(fiscfiscal);
                        }
                        else
                        {
                            Singleton<FiscalizacaoOcorrenciaBLL>.Instance.Update(fo);
                            FiscalizacaoFiscalCDL fiscfiscal = new FiscalizacaoFiscalCDL();
                            fiscfiscal.FiscalizacaoOcorrencia = fo;
                            IList<FiscalizacaoFiscalCDL> fiscfiscalo = Singleton<FiscalizacaoFiscalBLL>.Instance.SelectByFilter(fiscfiscal);
                            UsuarioCDL usu = Singleton<UsuarioBLL>.Instance.SelectByKey(idusuario);
                            fiscfiscalo[0].Usuario = usu;
                            Singleton<FiscalizacaoFiscalBLL>.Instance.Update(fiscfiscalo[0]);
                        }

                        // ***** GRAVA AVISO VERBAL *****
                        if (aviso != null)
                        {
                            AvisoVerbalCDL aCDL = new AvisoVerbalCDL();
                            aCDL.FiscalizacaoOcorrencia = fo;
                            aCDL.Observacao = aviso.Observacao;
                            aCDL.DataRetorno = aviso.DataRetorno;
                            Singleton<AvisoVerbalBLL>.Instance.Insert(aCDL);
                        }

                        // ***** GRAVA AUTO DE INTIMAÇÃO *****
                        if (intimacao != null)
                        {
                            AutoIntimacaoCDL aCDL = new AutoIntimacaoCDL();
                            aCDL.FiscalizacaoOcorrencia = fo;
                            aCDL.Observacao = intimacao.Observacao;
                            aCDL.DataIntimacao = intimacao.DataIntimacao;
                            aCDL.DataRetorno = intimacao.DataRetorno;
                            if (intimacao.NumeroIntimacao > 0)
                                aCDL.NumeroIntimacao = intimacao.NumeroIntimacao;
                            else
                                aCDL.NumeroIntimacao = Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.GeraNumeroFiscalizacao(2);
                            aCDL.Origem = 1;
                            Singleton<AutoIntimacaoBLL>.Instance.Insert(aCDL);

                            foreach (AutoIntimacaoExigenciaDCDL aie in intimacaoExigencias)
                            {
                                AutoIntimacaoExigenciaCDL aieCDL = Singleton<AutoIntimacaoExigenciaBLL>.Instance.SelectByKey(aie.Id);
                                aieCDL.AutoIntimacao = aCDL;
                                aieCDL.Descricao = aie.Descricao;
                                aieCDL.PrazoImediato = aie.PrazoImediato;
                                aieCDL.PrazoDias = aie.PrazoDias;
                                Singleton<AutoIntimacaoExigenciaBLL>.Instance.Insert(aieCDL);
                            }

                            foreach (AutoIntimacaoIrregularidadeDCDL aii in intimacaoIrregularidade)
                            {
                                AutoIntimacaoIrregularidadeCDL aiiCDL = Singleton<AutoIntimacaoIrregularidadeBLL>.Instance.SelectByKey(aii.Id);
                                aiiCDL.AutoIntimacao = aCDL;
                                aiiCDL.Descricao = aii.Descricao;
                                Singleton<AutoIntimacaoIrregularidadeBLL>.Instance.Insert(aiiCDL);
                            }
                        }

                        // ***** GRAVA AUTO DE INFRAÇÃO *****
                        if (infracao != null)
                        {
                            AutoInfracaoCDL aCDL = new AutoInfracaoCDL();
                            aCDL.FiscalizacaoOcorrencia = fo;
                            aCDL.Observacao = infracao.Observacao;
                            aCDL.DataInfracao = infracao.DataInfracao;
                            if (infracao.NumeroInfracao > 0)
                                aCDL.NumeroInfracao = intimacao.NumeroIntimacao;
                            else
                                aCDL.NumeroInfracao = Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.GeraNumeroFiscalizacao(1);
                            aCDL.Enquadramento = infracao.Enquadramento;
                            aCDL.Origem = 1;
                            Singleton<AutoInfracaoBLL>.Instance.Insert(aCDL);
                        }

                        // ***** GRAVA ROTEIRO DE INSPEÇÃO *****
                        foreach (FiscalizacaoRespostaDCDL fr in listaResp)
                        {
                            FiscalizacaoRespostaCDL aCDL = new FiscalizacaoRespostaCDL();
                            aCDL.FiscalizacaoOcorrencia = fo;
                            aCDL.Questao = Singleton<QuestaoBLL>.Instance.SelectByKey(fr.IdQuestao);
                            // 1 - Sim/Não / 2 - Seleção / 3 - Valor numérico
                            if (aCDL.Questao.Tipo == 1 || aCDL.Questao.Tipo == 2 || aCDL.Questao.Tipo == 3)
                                aCDL.RespostaInt = fr.RespostaInt;
                            // 4 - Valor decimal
                            else if (aCDL.Questao.Tipo == 4)
                                aCDL.RespostaDecimal = fr.RespostaDecimal;
                            // 5 - Texto
                            else if (aCDL.Questao.Tipo == 5)
                                aCDL.RespostaString = fr.RespostaString;
                            // 6 - Date
                            else if (aCDL.Questao.Tipo == 6)
                                aCDL.RespostaDate = fr.RespostaDate;
                            Singleton<FiscalizacaoRespostaBLL>.Instance.Insert(aCDL);
                        }

                        // ***** GRAVA ALTERAÇÕES NOS ATOS DO ALVARÁ SANITÁRIO/LICENÇA TRANSPORTE *****
                        IList<AtoCDL> listaAtosGerarLancamento = new List<AtoCDL>();
                        // Inclusão/Alteração de Atos do Alvará Sanitário
                        foreach (AlvaraSanitarioAtoDCDL a in listaASAtos)
                        {
                            if (a.Id > 0)
                            {
                                AlvaraSanitarioAtoCDL aCDL = Singleton<AlvaraSanitarioAtoBLL>.Instance.SelectByKey(a.Id);
                                if (aCDL.Status != a.Status)
                                {
                                    aCDL.Status = a.Status;
                                    Singleton<AlvaraSanitarioAtoBLL>.Instance.Update(aCDL);
                                }
                            }
                            else
                            {
                                AtoCDL ato = Singleton<AtoBLL>.Instance.SelectByKey(a.IdAto);
                                listaAtosGerarLancamento.Add(ato);

                                AlvaraSanitarioAtoCDL aCDL = new AlvaraSanitarioAtoCDL();
                                aCDL.AlvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(a.IdAlvaraSanitario);
                                aCDL.Ato = ato;
                                aCDL.Status = a.Status;
                                Singleton<AlvaraSanitarioAtoBLL>.Instance.Insert(aCDL);
                            }
                        }

                        // Inclusão/Alteração de Atos da Licenca Transporte
                        foreach (LicencaTransporteAtoDCDL a in listaLTAtos)
                        {
                            if (a.Id > 0)
                            {
                                LicencaTransporteAtoCDL aCDL = Singleton<LicencaTransporteAtoBLL>.Instance.SelectByKey(a.Id);
                                if (aCDL.Status != a.Status)
                                {
                                    aCDL.Status = a.Status;
                                    Singleton<LicencaTransporteAtoBLL>.Instance.Update(aCDL);
                                }
                            }
                            else
                            {
                                AtoCDL ato = Singleton<AtoBLL>.Instance.SelectByKey(a.IdAto);
                                listaAtosGerarLancamento.Add(ato);

                                LicencaTransporteAtoCDL aCDL = new LicencaTransporteAtoCDL();
                                aCDL.LicencaTransporte = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(a.IdLicencaTransporte);
                                aCDL.Ato = ato;
                                aCDL.Status = a.Status;
                                Singleton<LicencaTransporteAtoBLL>.Instance.Insert(aCDL);
                            }
                        }

                        // ***** GERA LANÇAMENTO ADICIONAL PARA ATOS INCLUIDO PELO FISCAL *****
                        string msg;
                        // Geração de Lançamento adicional referente a Atos adicionados para o Alvará Sanitário
                        if (fisc.AlvaraSanitario != null && listaAtosGerarLancamento.Count > 0)
                            Singleton<LancamentoVisaBLL>.Instance.GeraLancamentoVisaVisa(
                                fisc.AlvaraSanitario.TipoProcesso, fisc.Processo.Id, listaAtosGerarLancamento,
                                fisc.AlvaraSanitario.Pessoa.Id, fisc.AlvaraSanitario, null, trans, out msg, 0, false);
                        // Geração de Lançamento adicional referente a Atos adicionados para a Licenca Transporte
                        if (fisc.LicencaTransporte != null && listaAtosGerarLancamento.Count > 0)
                            Singleton<LancamentoVisaBLL>.Instance.GeraLancamentoLicencaTranspVisa(
                                fisc.LicencaTransporte.TipoProcesso, fisc.Processo.Id, listaAtosGerarLancamento,
                                fisc.LicencaTransporte.Pessoa.Id, fisc.LicencaTransporte, null, trans, out msg, true);

                        trans.Commit();
                        return true;
                    }
                    catch (Exception e)
                    {
                        trans.Rollback();
                        if (e.InnerException != null)
                            msgRetorno = e.InnerException.Message.ToString();
                        else
                            msgRetorno = e.Message.ToString();
                        return false;
                    }
                }
            }
            else
                return false;
        }
    }
}
