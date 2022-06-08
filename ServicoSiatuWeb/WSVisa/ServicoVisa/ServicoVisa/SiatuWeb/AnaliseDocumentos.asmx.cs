using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace ServicoVisa.SiatuWeb
{
    /// <summary>
    /// Summary description for AnaliseDocumentos
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class AnaliseDocumentos : System.Web.Services.WebService
    {
        [WebMethod]
        public List<VsDocProcessoCDL> RetornaDocumentosProcesso(int idProcesso)
        {
            return (List<VsDocProcessoCDL>)Singleton<VsDocProcessoBLL>.Instance.GetListaDocProcesso(idProcesso);
        }

        [WebMethod]
        public DocumentoProcesso RetornaDocumentoProcessoPorId(int idDocProc)
        {
            return new DocumentoProcesso(idDocProc);
        }

        [WebMethod]
        public string AtualizaDocumentos(List<string> listaDocsSituacao)
        {
            var trans = Singleton<VsAnaliseDocumentacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                foreach (var item in listaDocsSituacao)
                {
                    string[] parametros = item.Split(';');
                    var doc = Singleton<VsDocProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(parametros[0]));
                    switch (Convert.ToInt32(parametros[1]))
                    {
                        case 4:
                        case 0:
                            break;
                        //deferido
                        case 1:
                            doc.Aprovado = true;
                            Singleton<VsDocProcessoBLL>.Instance.Update(doc);
                            AtualizarDocUpload(doc.Id, true);
                            break;
                        //indeferido
                        case 2:
                            doc.Aprovado = false;
                            Singleton<VsDocProcessoBLL>.Instance.Update(doc);
                            AtualizarDocUpload(doc.Id, false);
                            break;
                    };
                }
                trans.Commit();
                return "sucesso";
            }
            catch (Exception ex)
            {
                trans.Rollback();
                return ex.Message;
            }
        }

        private void AtualizarDocUpload(int docId, bool deferido)
        {
            var docUp = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaUltimoDocProcUploadPorIdDocProcesso(docId);
            if (docUp != null)
            {
                docUp.Deferido = deferido;
                docUp.Data_deferimento = DateTime.Now;
                Singleton<VsDocProcessoUploadBLL>.Instance.Update(docUp);
            }
        }

        [WebMethod]
        public string AdicionarObservacaoDocumentoProcesso(int idDocProc, string observacao, int idUsuarioSiatu)
        {
            var trans = Singleton<VsAnaliseDocumentacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var docProcUp = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaUltimoDocProcUploadPorIdDocProcesso(idDocProc);
                docProcUp.Descricao_deferido = observacao;
                docProcUp.Id_usuario_deferimento = idUsuarioSiatu;
                Singleton<VsDocProcessoUploadBLL>.Instance.Update(docProcUp);
                trans.Commit();
                return "sucesso";
            }
            catch (Exception ex)
            {
                trans.Rollback();
                return ex.Message;
            }
        }

        [WebMethod]
        public List<VsDocProcessoCDL> RetornaDocumentosProcessoPorSetor(int idProcesso, int idSetor)
        {
            return (List<VsDocProcessoCDL>)Singleton<VsDocProcessoBLL>.Instance.RetornaListaDocProcessoPorProcessoESetor(idProcesso, idSetor);
        }

        [WebMethod]
        public List<AtosUniversal> RetornaAtosDoProcesso(int idProcesso, int idTipoProcesso)
        {
            TipoProcessoCDL tpProc = Singleton<TipoProcessoBLL>.Instance.SelectByKey(idTipoProcesso);
            ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);
            return Singleton<AtoBLL>.Instance.RetornaAtorPorProcessoETipoProcesso(tpProc, proc);
        }

        [WebMethod]
        public List<AtosUniversal> RetornaAtosDoProcessoDeInclusaoAtividade(int idProcesso)
        {
            VsAlvaraInclusaoAtividadeCDL alvInc = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.RetornaInclusaoPorProcesso(idProcesso);
            return alvInc != null ? ConverteListaParaAtoUniversal((List<VsAlvaraInclusaoAtoCDL>)Singleton<VsAlvaraInclusaoAtoBLL>.Instance.RetornaItensPorInclusaoAtividade(alvInc.Id)) : null;
        }

        [WebMethod]
        public List<AtoGenerico> RetornaTodosAtos()
        {
            var lista = Singleton<AtoBLL>.Instance.GetAtoAtivo();
            List<AtoGenerico> listaRetorno = new List<AtoGenerico>();
            foreach (var item in lista)
            {
                AtoGenerico ato = new AtoGenerico();
                ato.Id = item.Id;
                ato.Descricao = item.Descricao;
                ato.Codigo = item.Codigo;
                ato.CodigoDesc = item.Codigo + " - " + item.Descricao;
                listaRetorno.Add(ato);
            }

            return listaRetorno;
        }

        public List<AtosUniversal> ConverteListaParaAtoUniversal(List<VsAlvaraInclusaoAtoCDL> listaParaConverter)
        {
            List<AtosUniversal> listaRetorno = new List<AtosUniversal>();

            foreach (var item in listaParaConverter)
            {
                AtosUniversal ato = new AtosUniversal();
                ato.Codigo = item.Ato.Codigo;
                ato.Descricao = item.Ato.Descricao;
                ato.Id = item.Ato.Id;
                ato.Quantidade = item.Quantidade;
                ato.Status = Convert.ToInt32(item.Status);
                ato.Valor = item.Ato.Valor;
                listaRetorno.Add(ato);
            }

            return listaRetorno;
        }

        [WebMethod]
        public List<ResponsavelTec> RetornaTecnicosDoAlvara(int idProcesso)
        {
            AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(idProcesso);
            return Singleton<AlvaraSanitarioTecnicoBLL>.Instance.RetornaRespTecPorAlvara(alvara.Id);
        }

        [WebMethod]
        public List<ResponsavelTec> RetornaTecnicosDaInclusaoDeRt(int idProcesso)
        {
            VsAlvaraSanitIncRtCDL inclusaoRt = Singleton<VsAlvaraSanitIncRtBLL>.Instance.RetornaInclusoesPeticaoAtivosPorProc(idProcesso);
            return Singleton<VsAlvsanRespTecIncBLL>.Instance.RetornaRespTecPorInclusao(inclusaoRt.Id);
        }

        [WebMethod]
        public List<ResponsavelTec> RetornaTecnicosDaBaixaDeRt(int idProcesso)
        {
            VsAlvaraSanitBaixaRtCDL baixaRt = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.RetornaAlvaraBaixaRT(idProcesso);
            return Singleton<VsAlvsanRespTecBaixaBLL>.Instance.RetornaRespTecPorBaixa(baixaRt.Id);
        }

        [WebMethod]
        public DadosProcesso RetornaDadosProcesso(int idProcesso)
        {
            DadosProcesso dadosProc = new DadosProcesso(idProcesso);
            return dadosProc;
        }

        [WebMethod]
        public string RetornaEnderecoPessoa(int idPessoa)
        {
            return Singleton<DadosProcesso>.Instance.RetornaEnderecoMontadoPessoa(idPessoa);
        }

        [WebMethod]
        public ContatoPessoa RetornaContatosPessoa(int idPessoa)
        {
            ContatoPessoa contatos = new ContatoPessoa(idPessoa);
            return contatos;
        }

        [WebMethod]
        public List<AnaliseDocumentacao> RetornaAnalisesPendentes()
        {
            return Singleton<AnaliseDocumentacao>.Instance.RetornaAnalises();
        }

        [WebMethod]
        public List<AnaliseDocumentacao> RetornaAnalisePendentesPorProcesso(string processo)
        {
            return Singleton<AnaliseDocumentacao>.Instance.RetornaAnalisesPendentesPorProcesso(processo);
        }

        [WebMethod]
        public bool VerificaSeProcessoEstaNaPracaDoEmpreendedor(string processo)
        {
            var result = RetornaProcessosComAnalises("", processo, false, null, null, null, null);

            return result != null && result.Count > 0;
        }

        [WebMethod]
        public List<AnaliseDocumentacao> RetornaProcessosComAnalises(string atos, string processo, bool concluida, DateTime? dtConclusaoInicio, DateTime? dtConclusaoFim, DateTime? dtPeticaoInicio, DateTime? dtPeticaoFim)
        {
            return Singleton<AnaliseDocumentacao>.Instance.RetornaAnalises(atos, processo, concluida, dtConclusaoInicio, dtConclusaoFim, dtPeticaoInicio, dtPeticaoFim);
        }

        [WebMethod]
        public bool VerificaAnaliseConcluida(int idAnalise)
        {
            return Singleton<VsAnaliseDocumentacaoBLL>.Instance.SelectByKey(idAnalise).DataConclusao != null;
        }

        [WebMethod]
        public List<AnaliseDocumentacao> RetornaAnalisePendentesPorAtos(string atos)
        {
            return Singleton<AnaliseDocumentacao>.Instance.RetornaAnalises(atos);
        }

        [WebMethod]
        public List<DocumentoProcesso> RetornaDocumentosProcessoPorIdProc(int idProcesso)
        {
            return Singleton<DocumentoProcesso>.Instance.RetornaDocumentosProcesso(idProcesso);
        }

        [WebMethod]
        public byte[] RetornaArquivo(int idArquivo)
        {
            ArquivoCDL arquivo = Singleton<ArquivoBLL>.Instance.SelectByKey(idArquivo);
            return arquivo != null ? arquivo.Arquivo : null;
        }

        [WebMethod]
        public List<byte[]> RetornaTodosArquivosProcesso(int idProcesso)
        {
            try
            {
                var listaDocs = RetornaDocumentosProcessoPorIdProc(idProcesso);
                List<byte[]> listaRetorno = new List<byte[]>();
                foreach (var item in listaDocs)
                {
                    if (item.IdArquivoCMSDK > 0)
                        continue;

                    ArquivoCDL arquivo = Singleton<ArquivoBLL>.Instance.SelectByKey(item.IdArquivo);
                    if (arquivo != null && arquivo.Arquivo != null)
                        listaRetorno.Add(arquivo.Arquivo);
                }

                if (listaDocs.Count > 0 && listaRetorno.Count == 0)
                    throw new Exception("Por se tratar de um processo antigo, os arquivos deste processo foram anexados no ERP de modo que o VISA não consegue recuperá-los. Solicite que o requerente envie novamente os arquivos.");

                return listaRetorno;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [WebMethod]
        public List<ArquivoDocumentoProcesso> RetornarTodosArquivosDocumentoProcesso(int idDocumentoProcesso)
        {
            return Singleton<ArquivoDocumentoProcesso>.Instance.BuscarArquivosPorDocumentoProcesso(idDocumentoProcesso);
        }

        [WebMethod]
        public string FinalizarAnalise(bool estado, int idUsuario, string observacao, int idAnaliseDoc)
        {
            var trans = Singleton<VsAnaliseDocumentacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                VsAnaliseDocumentacaoCDL analise = Singleton<VsAnaliseDocumentacaoBLL>.Instance.SelectByKey(idAnaliseDoc);
                analise.DataConclusao = DateTime.Now;
                analise.Aprovado = estado;
                analise.Observacao = observacao;
                Singleton<VsAnaliseDocumentacaoBLL>.Instance.Update(analise);
                var usuario = Singleton<SisUsuarioBLL>.Instance.SelectByKey(idUsuario);

                var analisesSetores = Singleton<VsAnaliseDocSetorBLL>.Instance.RetornaListaPorAnaliseDoc(idAnaliseDoc);
                foreach (var item in analisesSetores)
                {
                    item.Aprovada = estado;
                    item.DataConclusao = DateTime.Now;
                    Singleton<VsAnaliseDocSetorBLL>.Instance.Update(item);

                    var listaFiscais = Singleton<VsAnaliseDocFiscalBLL>.Instance.RetornaListaPorAnaliseSetor(item.Id);
                    foreach (var fisc in listaFiscais)
                        Singleton<VsAnaliseDocFiscalBLL>.Instance.Delete(fisc);

                    var fiscalUsuario = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(Convert.ToInt32(usuario.IdUsuarioSiatu));
                    if (fiscalUsuario != null)
                    {
                        VsAnaliseDocFiscalCDL fiscalNovo = new VsAnaliseDocFiscalCDL();
                        fiscalNovo.DataEnvio = DateTime.Now;
                        fiscalNovo.AnaliseDocSetor = item;
                        fiscalNovo.Fiscal = fiscalUsuario;
                        Singleton<VsAnaliseDocFiscalBLL>.Instance.Insert(fiscalNovo);
                    }
                }

                var solicitacoes = Singleton<VsSolicitacaoDocSetorBLL>.Instance.RetornaListaSolicitacaoDocSetorPorIdDocProcesso(analise.Processo.Id);
                FEESC.Model.CDL.Visa.VsSolicitacaoDocSetorCDL.EnumSituacaoSolicitacaoProcesso enumEstado = new VsSolicitacaoDocSetorCDL.EnumSituacaoSolicitacaoProcesso();
                enumEstado = estado ? FEESC.Model.CDL.Visa.VsSolicitacaoDocSetorCDL.EnumSituacaoSolicitacaoProcesso.Deferido : FEESC.Model.CDL.Visa.VsSolicitacaoDocSetorCDL.EnumSituacaoSolicitacaoProcesso.Indeferido;
                foreach (var solic in solicitacoes)
                {
                    solic.Situacao = enumEstado;
                    solic.Parecer = observacao;
                    Singleton<VsSolicitacaoDocSetorBLL>.Instance.Update(solic);
                }

                var dadosProc = new DadosProcesso(analise.Processo.Id);
                var requerente = new ContatoPessoa(dadosProc.IdPessoaRequerenteProcesso);
                var contador = new ContatoPessoa(dadosProc.IdPessoaContador);
                List<VsDocProcessoCDL> docsRep = new List<VsDocProcessoCDL>();
                var listaDocs = Singleton<DocumentoProcesso>.Instance.RetornaDocumentosProcesso(analise.Processo.Id);
                foreach (var item in listaDocs)
                {
                    if (item.Situacao == 2)
                    {
                        var doc = Singleton<VsDocProcessoBLL>.Instance.SelectByKey(item.IdDocumentoProcesso);
                        if (String.IsNullOrEmpty(doc.Descricao))
                        {
                            doc.Descricao = observacao;
                            Singleton<VsDocProcessoBLL>.Instance.Update(doc);
                        }

                        docsRep.Add(doc);

                        var docUpIndef = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaUltimoDocProcUploadPorIdDocProcesso(doc.Id);
                        if (docUpIndef != null)
                        {
                            docUpIndef.Descricao_deferido = doc.Descricao;
                            Singleton<VsDocProcessoUploadBLL>.Instance.Update(docUpIndef);
                        }
                    }
                }

                string[] email = new string[1];
                if (requerente != null && contador != null && !String.IsNullOrEmpty(requerente.email) && !String.IsNullOrEmpty(contador.email))
                {
                    email = new string[2];
                    email[0] = requerente.email;
                    email[1] = contador.email;
                }
                else if ((requerente != null && !String.IsNullOrEmpty(requerente.email)) || (contador != null && !String.IsNullOrEmpty(contador.email)))
                {
                    email = new string[1];
                    email[0] = requerente != null && !String.IsNullOrEmpty(requerente.email) ? requerente.email : contador.email;
                }

                if (!estado)
                    Singleton<RotinasEnvioEmail>.Instance.EnviaEmailAnaliseIndeferida(analise.Processo, analise.Observacao, docsRep, email);

                if (estado)
                {
                    ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(analise.Processo.ChaveErpProtocolo);
                    if (processoERP != null)
                        Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoERP(processoERP.Exercicio.ToString(),
                                         processoERP.Numero,
                                         18,
                                         int.Parse(processoERP.DepartamentoOrigem),
                                         int.Parse(processoERP.DepartamentoDestino),
                                         0, 0, 0, null, "14", 0, DateTime.Today, "Aguardando vistoria", DateTime.Today, int.Parse(usuario.IdUsuarioSiatu));

                    bool existeFiscalizacao = Singleton<VsFiscalizacaoBLL>.Instance.VerificaSeExisteFiscalizacaoPorProcessoSemDataConclusao(analise.Processo.Id);
                    if (existeFiscalizacao)
                    {
                        VsFiscalizacaoCDL fiscalizacao = Singleton<VsFiscalizacaoBLL>.Instance.RetornaFiscalizacoesPorProcesso(analise.Processo.Id);
                        IList<VsFiscalizacaoSetorCDL> listaFiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.RetornaFiscSetoresDaFiscalizacao(fiscalizacao.Id);

                        foreach (var analiseSetor in analisesSetores)
                        {
                            bool existeFiscSetorParaSetorAnalise = false;

                            foreach (var fiscSetor in listaFiscSetor)
                                if (fiscSetor.Setor == analiseSetor.Setor)
                                {
                                    existeFiscSetorParaSetorAnalise = true;
                                }


                            if (!existeFiscSetorParaSetorAnalise)
                                Singleton<VsFiscalizacaoSetorBLL>.Instance.CriaFiscalizacaoSetor(fiscalizacao, analiseSetor);
                        }
                    }
                    else
                    {
                        VsFiscalizacaoCDL novaFiscalizacao = Singleton<VsFiscalizacaoBLL>.Instance.CriaFiscalizacao(analise.Processo, Singleton<PessoaBLL>.Instance.SelectByKey(analise.Processo.IdPessoa));
                        foreach (var analiseSetor in analisesSetores)
                            Singleton<VsFiscalizacaoSetorBLL>.Instance.CriaFiscalizacaoSetorSemEnvioParaFiscaisAuto(novaFiscalizacao, analiseSetor, usuario);
                    }
                }

                trans.Commit();
                return "sucesso;" + (estado ? "true" : "false");
            }
            catch (Exception ex)
            {
                trans.Rollback();
                return ex.Message;
            }
        }

        public class AtoGenerico
        {
            public int Id { get; set; }
            public string Descricao { get; set; }
            public string Codigo { get; set; }
            public string CodigoDesc { get; set; }
        }
    }
}
