using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using FEESC.Framework;
using NHibernate;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.ERP;
using FEESC.Model.CDL;
using FEESC.Framework.List;
using NHibernate.Criterion;
using System.Data;
using FEESC.Framework.DAL;
using FEESC.Model.BLL.Visa;
using System.Drawing;


namespace FEESC.Model.BLL.Siatu
{

    public class LancamentoBLL : GenericBLL<LancamentoCDL>
    {
        public bool VerificaSeTemAlgumLancamentoPendentePorIdPessoa(int idPessoa)
        {
            var sql = @"SELECT count(t.id_lancamento) ""QUANT_LANC""
                          FROM (SELECT l.*,
                                       l.id_pessoa id_pessoa_pj_contrib,
                                       TO_NUMBER(NULL) AS numero_cadastro
                                  FROM siatublu.lancamento l
                                 WHERE l.id_pessoa = {0}
                                UNION
                                SELECT l.*,
                                       i.id_pessoa_propriet_fato id_pessoa_pj_contrib,
                                       i.numero_cadastro
                                  FROM siatublu.lancamento l, siatublu.imovel i
                                 WHERE l.id_imovel = i.id_imovel
                                   AND i.id_pessoa_propriet_fato = {0}
                                UNION
                                SELECT l.*,
                                       i.id_pessoa_propriet_direito id_pessoa_pj_contrib,
                                       i.numero_cadastro
                                  FROM siatublu.lancamento l, siatublu.imovel i
                                 WHERE l.id_imovel = i.id_imovel
                                   AND i.id_pessoa_propriet_direito = {0}
                                   AND i.id_pessoa_propriet_fato IS NULL) t,
                               siatublu.tributo trib,
                               siatublu.lancamento_situacao s,
                               siatublu.lancamento_situacao_motivo m
                         WHERE t.id_lancamento_situacao = s.id_lancamento_situacao
                           AND t.id_lancamento_situacao_motivo = m.id_lancamento_situacao_motivo(+)
                           AND t.id_tributo = trib.id_tributo
                           AND t.id_lancamento_situacao = 1";

            var list = ExecutaSqlQueryAsHashtable(String.Format(sql, idPessoa));

            if (list != null && list.Count > 0)
            {
                if (list[0]["QUANT_LANC"] != null)
                {
                    var quantLancamentos = Convert.ToInt32(list[0]["QUANT_LANC"]);

                    if (quantLancamentos > 0)
                        return true;

                }
            }

            return false;
        }

        public void PrCancelaClassContabil(int idLancamento, ITransaction transaction)
        {
            var command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transaction != null)
                transaction.Enlist(command);
            command.CommandText = "siatublu.PK_CLASS_CONTABIL.PR_CANCELA_CLASS_CONTABIL";
            command.CommandType = CommandType.StoredProcedure;

            var paramLancamento = command.CreateParameter();
            paramLancamento.ParameterName = "pidlancamento";
            paramLancamento.DbType = DbType.Int32;
            paramLancamento.Direction = ParameterDirection.Input;
            paramLancamento.Value = idLancamento;
            command.Parameters.Add(paramLancamento);

            var paramTipooper = command.CreateParameter();
            paramTipooper.ParameterName = "ptipooper";
            paramTipooper.DbType = DbType.Int32;
            paramTipooper.Direction = ParameterDirection.Input;
            paramTipooper.Value = 4;
            command.Parameters.Add(paramTipooper);

            command.ExecuteNonQuery();
        }

        public void PrCancelaLancClassContabil(int idLancamento, ITransaction transaction)
        {
            var command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transaction != null)
                transaction.Enlist(command);
            command.CommandText = "siatublu.PK_CLASS_CONTABIL.PR_CANCELA_LANC_CLASS_CONTABIL";
            command.CommandType = CommandType.StoredProcedure;

            var paramLancamento = command.CreateParameter();
            paramLancamento.ParameterName = "pidlancamento";
            paramLancamento.DbType = DbType.Int32;
            paramLancamento.Direction = ParameterDirection.Input;
            paramLancamento.Value = idLancamento;
            command.Parameters.Add(paramLancamento);

            var paramTipooper = command.CreateParameter();
            paramTipooper.ParameterName = "ptipooper";
            paramTipooper.DbType = DbType.Int32;
            paramTipooper.Direction = ParameterDirection.Input;
            paramTipooper.Value = 4;
            command.Parameters.Add(paramTipooper);

            var paramTagTela = command.CreateParameter();
            paramTagTela.ParameterName = "tag_tela";
            paramTagTela.DbType = DbType.String;
            paramTagTela.Value = "DividasDA.aspx";
            paramTagTela.Direction = ParameterDirection.Input;
            command.Parameters.Add(paramTagTela);

            command.ExecuteNonQuery();
        }

        public void CancelaLancamentoMeiSIATU(int idProcesso,
                  DateTime dataParecer,
                  string Observacao,
                  int situacaoMotivLanc,
                  int idUsuarioLogado,
                  ITransaction trans)
        {
            var lancamentos = RetornaLancamentosPorProcesso(idProcesso);
            foreach (var lanc in lancamentos)
            {
                if (lanc.LancamentoSituacao.Id == 1 && lanc.LancamentoSituacaoMotivo.Id == 1)
                    CancelaLancamentoSIATU(DateTime.Now,
                        null, null,
                        Observacao,
                        lanc.Id,
                        2, situacaoMotivLanc,//INATIVO/ISENÇÃO VISA
                        idProcesso,
                        idUsuarioLogado,
                        trans);
            }
        }


        public bool IsentarNovosLancamentosSeJaIsento(ProcessoCDL processo, ITransaction trans)
        {
            var isencaoList = Singleton<VsAlvaraLicencaIsencaoBLL>.Instance.RetornaItemPorProcesso(processo.Numero, processo.Exercicio);
            if (isencaoList != null && isencaoList.Count > 0)
            {
                var isencao = isencaoList[0];
                Singleton<LancamentoBLL>.Instance.CancelaLancamentoSIATU(processo.Id, isencao.DataParecer, isencao.Obs, 161, trans);
                return true;
            }

            return false;
        }

        public bool IsentarLancamentos(ViPessoaTodasCDL pessoa, ProcessoCDL processo, SisUsuarioCDL user, ITransaction trans)
        {
            if (pessoa.Tipo.Contains("PJ"))
            {
                var cont = Singleton<PessoaPjContribuinteBLL>.Instance.SelectByKey(pessoa.Id);
                if (cont != null)
                    if (cont.EhMei != null && cont.EhMei.ToUpper().Contains("S"))
                    {
                        Singleton<LancamentoBLL>.Instance.CancelaLancamentoMeiSIATU(processo.Id, DateTime.Now,
                    "Isenção sobe lei complementar 1.025/15 (MEI)", 481, Convert.ToInt32(user.IdUsuarioSiatu), trans);
                        Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(user, processo,
                            "Isenção sobe lei complementar 1.025/15 (MEI)", "Isenção sobe lei complementar 1.025/15 (MEI)");

                        return true;
                    }
            }
            else
            {
                var cont = Singleton<PessoaPfContribuinteBLL>.Instance.SelectByKey(pessoa.Id);
                if (cont != null)
                    if (cont.EhMei != null && cont.EhMei.ToUpper().Contains("S"))
                    {
                        Singleton<LancamentoBLL>.Instance.CancelaLancamentoMeiSIATU(processo.Id, DateTime.Now,
                    "Isenção sobe lei complementar 1.025/15 (MEI)", 481, Convert.ToInt32(user.IdUsuarioSiatu), trans);
                        Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(user, processo,
                            "Isenção sobe lei complementar 1.025/15 (MEI)", "Isenção sobe lei complementar 1.025/15 (MEI)");
                        return true;
                    }
            }

            return IsentarNovosLancamentosSeJaIsento(processo, trans);
        }

        public LancamentoCDL RetornaUltimoLancamentoEmitidoPorIdTributoIdPessoaIdOrigemLanc(int idTributo, int idPessoa, int idOrigemLancamento)
        {
            var sql = @"select *
                          from (select *
                                  from siatublu.vi_lancamento
                                 where id_tributo = {0}
                                   and id_pessoa = {1}
                                   and id_origem_lancamento = {2}
                                 order by 1 desc)
                         where rownum = 1";

            var list = ExecutaSqlQuery(String.Format(sql, idTributo, idPessoa, idOrigemLancamento));

            if (list != null && list.Count > 0)
                return list[0];
            else
                return null;
        }

        public LancamentoCDL RetornaLancamentoPorIdMulta(int idMulta)
        {
            var sql = @"select * from siatublu.vi_lancamento where id_multa = " + idMulta;

            IList<LancamentoCDL> list = ExecutaSqlQuery(sql);

            if (list != null && list.Count > 0)
                return list[0];
            else
                return null;
        }

        //Método que pode ser alterado para aceitar parâmetros
        public string GetQueryMultasParcelamentoFAEMA()
        {
            return @"select unique PESS.CPF_CNPJ, L.ID_LANCAMENTO, L.DATA_EMISSAO, M.NUMERO_MULTA, 
                           P.ID_PARCELA, P.DATA_VENCIMENTO, SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA,MP.DATA_GERACAO) VALOR_PARCELA,
                           to_date('01/'||to_char(P.DATA_VENCIMENTO, 'MM')||'/1') Mes, to_char(P.DATA_VENCIMENTO, 'YYYY') exercicio,
                            T.DESCRICAO TRIBUTO, P.DATA_VENCIMENTO DATA_VENC
                         from siatublu.LANCAMENTO L
                            INNER JOIN siatublu.MULTA M ON M.ID_MULTA = L.ID_MULTA
                            INNER JOIN siatublu.MULTA_PARC_LANC MPL ON MPL.ID_LANCAMENTO = L.ID_LANCAMENTO
                            INNER JOIN siatublu.MULTA_PARCELAMENTO MP ON 
                            MP.ID_MULTA_PARCELAMENTO = MPL.ID_MULTA_PARCELAMENTO
                            INNER JOIN siatublu.PARCELA P ON P.ID_MULTA_PARCELAMENTO = MP.ID_MULTA_PARCELAMENTO
                            INNER JOIN siatublu.PESSOA PESS ON PESS.ID_PESSOA=M.ID_PESSOA
                            INNER JOIN SIATUBLU.TRIBUTO T ON T.ID_TRIBUTO = L.ID_TRIBUTO
                     WHERE L.ID_TRIBUTO in (168,169,172)
                     AND L.ID_LANCAMENTO_SITUACAO_MOTIVO=8
                     AND MP.ID_MULTA_PARC_SITUACAO=1
                     AND P.DATA_PAGAMENTO is null
                     
                     UNION ALL
                     
                     select unique PESS.CPF_CNPJ, L.ID_LANCAMENTO, L.DATA_EMISSAO, 0 NUMERO_MULTA, 
                           P.ID_PARCELA, P.DATA_VENCIMENTO,SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA,DP.DATA_GERACAO) VALOR_PARCELA,
                           to_date('01/'||to_char(P.DATA_VENCIMENTO, 'MM')||'/1') Mes, to_char(P.DATA_VENCIMENTO, 'YYYY') exercicio,
                            T.DESCRICAO TRIBUTO, P.DATA_VENCIMENTO DATA_VENC
                         from siatublu.LANCAMENTO L
                              INNER JOIN siatublu.Da_Parc_Lanc dpl ON dpl.id_lancamento = L.ID_LANCAMENTO
                              INNER JOIN siatublu.Da_Parcelamento dp on dp.id_da_parcelamento = dpl.id_da_parcelamento
                            INNER JOIN siatublu.PARCELA P ON P.ID_DA_PARCELAMENTO = dp.id_da_parcelamento
                            INNER JOIN siatublu.PESSOA PESS ON PESS.ID_PESSOA= L.ID_PESSOA
                            INNER JOIN SIATUBLU.TRIBUTO T ON T.ID_TRIBUTO = L.ID_TRIBUTO
                     WHERE L.ID_TRIBUTO in (168,169,172)
                     AND L.ID_LANCAMENTO_SITUACAO_MOTIVO=8
                     AND DP.ID_DA_PARC_SITUACAO=1
                     AND P.DATA_PAGAMENTO is null
                     
                     ORDER BY DATA_VENC";
        }

        public IList<LancamentoCDL> RetornaLancamentosPorProcesso(int idProcesso)
        {
            string sql = "select * from siatublu.vi_lancamento where id_processo = " + idProcesso + "order by exercicio";

            return ExecutaSqlQuery(sql);
        }

        public string GetLancamentosByFiltro(int? exercicio, int? idSituacao, int? idMotivo, int? idTributo, DateTime? dataDe, DateTime? dataAte)
        {

            string sql = @"WITH LANCAMENTOS_FAEMA AS
                            (SELECT L.ID_LANCAMENTO ID,
                                     L.ID_TRIBUTO,
                                     L.DATA_ACEITE,
                                     L.EXERCICIO,
                                     L.VALOR_LANCADO,
                                     L.VALOR_ATUALIZADO,
                                     L.VALOR_SALDO,
                                     L.ID_LANCAMENTO_SITUACAO_MOTIVO,
                                     L.ID_LANCAMENTO_SITUACAO,
                                     (L.SITUACAO_LANCAMENTO ||'/'||
                                      L.SITUACAO_MOTIVO) LANC_SITUACAO,
                                     L.ID_PESSOA
                                FROM SIATUBLU.VI_LANCAMENTO L
                                LEFT JOIN FEESC.GN_LANCAMENTO_PROCESSO GL
                                  ON GL.ID_LANCAMENTO = L.ID_LANCAMENTO
                                LEFT JOIN FEESC.GN_PROCESSO G
                                  ON G.ID = GL.ID_GN_PROCESSO
                                LEFT JOIN FEESC.SW_FISC_TIPO_PROCESSO TP
                                  ON TP.ID = G.ID_TIPO_PROCESSO
                                LEFT JOIN FEESC.SW_VIEW_ASSUNTO_ERP ERP
                                  ON ERP.CODIGO_ASSUNTO = TP.ID_ASSUNTO_ERP
                                 AND ERP.CODIGO_GRUPO = TP.ID_GRUPO_PROT_ERP
                                LEFT JOIN SIATUBLU.PROCESSO P
                                  ON P.ID_PROCESSO = G.ID_PROCESSO                            
  
                               WHERE L.ID_TRIBUTO IN (168, 169, 172, 367)
  
                              UNION ALL
  
                              SELECT L.ID_LANCAMENTO ID,
                                     L.ID_TRIBUTO,
                                     L.DATA_ACEITE,
                                     L.EXERCICIO,
                                     L.VALOR_LANCADO,
                                     L.VALOR_ATUALIZADO,
                                     L.VALOR_SALDO,
                                     L.ID_LANCAMENTO_SITUACAO_MOTIVO,
                                     L.ID_LANCAMENTO_SITUACAO,
                                     (L.SITUACAO_LANCAMENTO ||'/'||
                                     L.SITUACAO_MOTIVO) LANC_SITUACAO,
                                     L.ID_PESSOA
                                FROM SIATUBLU.VI_LANCAMENTO L
                                LEFT JOIN SIATUBLU.FAEMA_TAXA FT
                                  ON FT.ID_FAEMA_TAXA = L.ID_FAEMA_TAXA
                                LEFT JOIN SIATUBLU.PROCESSO P
                                  ON P.ID_PROCESSO = FT.ID_PROCESSO
  
                                LEFT JOIN SIATUBLU.TAXA T
                                  ON T.ID_TAXA = L.ID_TAXA
                                LEFT JOIN SIATUBLU.PROCESSO P1
                                  ON P1.ID_PROCESSO = T.ID_PROCESSO
                               WHERE L.ID_TRIBUTO IN (168, 169, 172, 367))
 
                             SELECT UNIQUE LF.*, PESS.CPF_CNPJ,
                                          CASE
                                             WHEN LF.ID_TRIBUTO in(169,367) THEN
                                              siatublu.PK_JUROS_E_MULTA.getJuros(SYSDATE,
                                                                        LF.DATA_ACEITE,
                                                                        LF.VALOR_ATUALIZADO)
                                             ELSE
                                              0
                                          END JUROS
                              FROM LANCAMENTOS_FAEMA LF 
                              INNER JOIN SIATUBLU.PESSOA PESS ON PESS.ID_PESSOA = LF.ID_PESSOA ";
            if (idTributo.HasValue)
            {
                sql += " WHERE LF.ID_TRIBUTO = " + idTributo.Value;
            }
            else
            {
                sql += " WHERE LF.ID_TRIBUTO IN (168,169,172, 367) ";
            }
            if (idSituacao.HasValue)
            {
                sql += " AND LF.ID_LANCAMENTO_SITUACAO = " + idSituacao.Value;
            }
            if (idMotivo.HasValue)
            {
                sql += " AND LF.ID_LANCAMENTO_SITUACAO_MOTIVO = " + idMotivo.Value;
            }
            if (exercicio.HasValue)
            {
                sql += " AND LF.EXERCICIO = " + exercicio.Value;
            }
            if (dataDe.HasValue && dataAte.HasValue)
            {
                sql += string.Format(" AND trunc(LF.DATA_ACEITE) between '{0}' and '{1}'", dataDe.Value.ToShortDateString(), dataAte.Value.ToShortDateString());
            }
            else if (dataDe.HasValue)
            {
                sql += string.Format(" AND trunc(LF.DATA_ACEITE) between '{0}' and trunc(sysdate)", dataDe.Value.ToShortDateString());
            }
            else if (dataAte.HasValue)
            {
                sql += string.Format(" AND trunc(LF.DATA_ACEITE) between '01/01/1920' and {0}", dataAte.Value.ToShortDateString());
            }
            return sql;
        }

        public IList<LancamentoCDL> GetLancamentosByProcessoSiatu(int idProcessoSiatu)
        {
            string sql = @"select * from siatublu.vi_lancamento where id_processo =" + idProcessoSiatu;
            IQuery query = this.CurrentSession.
                 CreateSQLQuery(sql.ToString()).
                 AddEntity(typeof(LancamentoCDL));
            return query.List<LancamentoCDL>();
        }

        public LancamentoCDL GetLancamentoIdLancamento(int idLancamento)
        {
            string sql = @"SELECT L.*                         
                           FROM SIATUBLU.VI_LANCAMENTO L                             
                           WHERE L.ID_LANCAMENTO=" + idLancamento.ToString();
            IQuery query = this.CurrentSession.
                 CreateSQLQuery(sql.ToString()).
                 AddEntity(typeof(LancamentoCDL));
            return query.UniqueResult<LancamentoCDL>();
        }

        public LancamentoCDL GetLancamentoProcon(string numeroMulta, string cpfcnpj)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(@"SELECT LANC.*
                             FROM siatublu.VI_LANCAMENTO LANC
                             LEFT JOIN siatublu.PROCESSO PROC ON PROC.ID_PROCESSO=LANC.ID_PROCESSO
                             LEFT JOIN ERP.ERP$_PROTOCOLO_CONSULTA_V V on PROC.CHAVE_ERP_PROTOCOLO = V.chave_unica
                             INNER JOIN siatublu.LANCAMENTO_SITUACAO LS ON LS.ID_LANCAMENTO_SITUACAO = LANC.ID_LANCAMENTO_SITUACAO
                             INNER JOIN siatublu.LANCAMENTO_SITUACAO_MOTIVO LSM ON LSM.ID_LANCAMENTO_SITUACAO_MOTIVO = 
                                LANC.ID_LANCAMENTO_SITUACAO_MOTIVO
                             INNER JOIN siatublu.PESSOA PESS ON PESS.ID_PESSOA = LANC.ID_PESSOA
                             INNER JOIN SIATUBLU.MULTA M ON M.ID_MULTA = LANC.ID_MULTA
                             WHERE LANC.ID_TRIBUTO = 170 
                             AND LANC.ID_LANCAMENTO_SITUACAO_MOTIVO = 1 ");

            if (string.IsNullOrWhiteSpace(cpfcnpj))
            {
                throw new ArgumentNullException("O parâmetro 'cpfcnpj' não pode ser nulo!");
            }
            if (string.IsNullOrEmpty(numeroMulta))
            {
                throw new ArgumentNullException("O parâmetro 'numeroMulta' não pode ser nulo!");
            }
            sql.AppendLine(" AND PESS.CPF_CNPJ = '" + cpfcnpj + "'");
            sql.AppendLine(" AND M.NUMERO_MULTA = " + numeroMulta);
            sql.AppendLine(" ORDER BY LANC.ID_LANCAMENTO DESC");

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));

            IList<LancamentoCDL> lista = query.List<LancamentoCDL>();
            if (lista != null && lista.Count > 0)
            {
                return lista[0];
            }
            return null;
        }

        public IList<LancamentoCDL> GetLancamentoIdImovelLista(int idImovel) // osvaldo
        {
            string sql = @"select * from SIATUBLU.VI_LANCAMENTO l 
                              where l.ID_ITBI =" + idImovel.ToString();
            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));

            IList<LancamentoCDL> lista = query.List<LancamentoCDL>();
            if (lista.Count > 0)
                return lista;
            else return null;

        }

        public int RetornaQtdParPorLancamento(int idLancamento)
        {
            string sql = " SELECT COUNT(p.id_parcela) AS QTDPARCELAS " +
                         "   FROM siatublu.LANCAMENTO       L, " +
                         "        siatublu.CARNE_LANCAMENTO CL, " +
                         "        siatublu.CARNE            C, " +
                         "        siatublu.PARCELA          P " +
                         "  WHERE L.ID_LANCAMENTO = CL.ID_LANCAMENTO " +
                         "    AND CL.ID_CARNE = C.ID_CARNE " +
                         "    AND C.ID_CARNE = P.ID_CARNE " +
                         "    AND L.ID_LANCAMENTO = " + idLancamento;

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddScalar("QTDPARCELAS", NHibernateUtil.Int32);

            return (int)query.UniqueResult();
        }


        public int RetornaExeParcela(int idLancamento)
        {
            string sql = @" SELECT MAX(EXTRACT(YEAR FROM p.data_vencimento)) as exercicio
                            FROM siatublu.LANCAMENTO       L,
                                 siatublu.CARNE_LANCAMENTO CL,
                                 siatublu.CARNE            C,
                                 siatublu.PARCELA          P
                           WHERE L.ID_LANCAMENTO = CL.ID_LANCAMENTO
                             AND CL.ID_CARNE = C.ID_CARNE
                             AND C.ID_CARNE = P.ID_CARNE
                             AND L.ID_LANCAMENTO = " + idLancamento;

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddScalar("exercicio", NHibernateUtil.Int32);

            return (int)query.UniqueResult();
        }

        public String RetornaDataVenPrimeiraParcela(int idLancamento)
        {
            string sql = @" SELECT to_char(p.data_vencimento) as DATAVENCIMENTO 
                          FROM siatublu.LANCAMENTO       L, 
                               siatublu.CARNE_LANCAMENTO CL, 
                               siatublu.CARNE            C, 
                               siatublu.PARCELA          P 
                          WHERE L.ID_LANCAMENTO = CL.ID_LANCAMENTO 
                           AND CL.ID_CARNE = C.ID_CARNE 
                           AND C.ID_CARNE = P.ID_CARNE 
                           AND L.ID_LANCAMENTO = " + idLancamento +
                           " and p.nro_parcela = 1 ";

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddScalar("DATAVENCIMENTO", NHibernateUtil.String);

            return (String)query.UniqueResult();
        }

        public LancamentoCDL GetLancamentoITBI(int idItbi)
        {
            string sql = @"SELECT L.*                         
                           FROM SIATUBLU.VI_LANCAMENTO L
                             INNER JOIN SIATUBLU.ITBI I ON I.ID_ITBI = L.ID_ITBI AND L.ID_LANCAMENTO_SITUACAO = 1
                           WHERE L.ID_ITBI=" + idItbi.ToString() +
                          " and l.ID_LANCAMENTO_SITUACAO = 1";
            IQuery query = this.CurrentSession.
                 CreateSQLQuery(sql.ToString()).
                 AddEntity(typeof(LancamentoCDL));
            return query.UniqueResult<LancamentoCDL>();
        }
        public IList<LancamentoCDL> RetornaLancamentosProcon(int idPessoa)
        {
            string sql = @"SELECT L.*
                           FROM SIATUBLU.VI_LANCAMENTO L
                           WHERE L.ID_TRIBUTO = 170
                               AND L.ID_PESSOA = " + idPessoa.ToString() +
                           @" AND L.ID_LANCAMENTO_SITUACAO = 1";

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));

            IList<LancamentoCDL> lista = query.List<LancamentoCDL>();
            if (lista.Count > 0)
                return lista;
            else return null;

        }

        /// <summary>
        /// Retona os lanlamentos da pessoa e de todos os processos em que ela tem permissão
        /// </summary>
        /// <param name="idPessoa"> Pessoa Logada</param>
        /// <returns></returns>
        public IList<LancamentoCDL> RetornaLancProcessoFAEMA(int idPessoa)
        {
            string sql = @"SELECT L.*
                           FROM SIATUBLU.VI_LANCAMENTO L
                           WHERE L.ID_TRIBUTO IN (172, 170, 386)
                               AND L.ID_PESSOA = " + idPessoa.ToString() +
                           @" AND L.ID_LANCAMENTO_SITUACAO_MOTIVO = 1
                            UNION ALL
                            SELECT L.*
                              FROM SIATUBLU.VI_LANCAMENTO L
                             INNER JOIN FEESC.GN_LANCAMENTO_PROCESSO GLP
                                ON GLP.ID_LANCAMENTO = L.ID_LANCAMENTO
                             INNER JOIN FEESC.GN_PERMISSAO_VISUALIZACAO_PROC GPV
                                ON GPV.ID_GN_PROCESSO = GLP.ID_GN_PROCESSO
                               AND GPV.ID_PESSOA = " + idPessoa.ToString() +
                            @" WHERE L.ID_TRIBUTO IN (172, 170, 386)
                               AND L.ID_LANCAMENTO_SITUACAO_MOTIVO = 1";

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));

            IList<LancamentoCDL> lista = query.List<LancamentoCDL>();
            if (lista.Count > 0)
                return lista;
            else return null;

        }

        public LancamentoCDL RetornaLancamentoPorProcesso(int idProcesso)
        {
            string sql = "select * from siatublu.vi_lancamento where id_processo = " + idProcesso;

            return ExecutaSqlQueryUniqueResultEntity(sql);
        }

        public IList<LancamentoCDL> RetornaLancamentosPorIdProcesso(int idProcesso)
        {
            var sql = string.Format(@"select * from siatublu.vi_lancamento where id_processo = {0}", idProcesso);

            return ExecutaSqlQuery(sql);
        }

        public IList<LancamentoCDL> RetornaLancamentosPagosIsentosAtos(int idProcesso)
        {
            var sql = string.Format(@"select * from siatublu.vi_lancamento where id_processo = {0} 
                                        and id_lancamento_situacao in (1,2) 
                                        and id_lancamento_situacao_motivo in (1,2)
                                        and id_tributo in (89)", idProcesso);

            return ExecutaSqlQuery(sql);
        }

        public IList<LancamentoCDL> RetornaLancamentosAbertosProcesso(int idProcesso)
        {
            var sql = string.Format(@"select * from siatublu.vi_lancamento where id_processo = {0} 
                                        and id_lancamento_situacao = 1 
                                        and id_lancamento_situacao_motivo = 1", idProcesso);

            return ExecutaSqlQuery(sql);
        }

        public IList<LancamentoCDL> GetLancamentosMultaFAEMAMultaDA(int idPessoa)
        {
            string sql = String.Format(@"SELECT L.* 
                                         FROM SIATUBLU.VI_LANCAMENTO L 
                                         WHERE L.ID_TRIBUTO IN (168,169) 
                                         AND L.ID_LANCAMENTO_SITUACAO = 1
                                         AND L.ID_LANCAMENTO_SITUACAO_MOTIVO = 1
                                         AND L.ID_PESSOA= " + idPessoa.ToString());

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));

            IList<LancamentoCDL> lista = query.List<LancamentoCDL>();
            if (lista.Count > 0)
                return lista;
            else return null;

        }

        public IList<LancamentoCDL> GetLancamentosISSDAPessoa(int idPessoa)
        {
            //if (DateTime.Now.Date.Month <= 04)
            //{
            //verifica de pessoa esta em DA
            if (GetLancamentosISSDAExercicioAnterior(idPessoa) != null)
            {
                string sqlDa = String.Format(@"select l.*
                                                   from siatublu.vi_lancamento l
                                                   WHERE L.ID_TRIBUTO = 4                                           
                                                         AND L.ID_LANCAMENTO_SITUACAO = 1
                                                         AND L.ID_PESSOA = " + idPessoa.ToString() +
                                                     @" AND L.EXERCICIO >= (EXTRACT(YEAR FROM SYSDATE) - 1)
                                                   UNION 
                                                   select l.*
                                                   from siatublu.vi_lancamento l
                                                   WHERE L.ID_TRIBUTO = 4                                           
                                                         AND L.ID_LANCAMENTO_SITUACAO = 2
                                                         AND L.ID_LANCAMENTO_SITUACAO_MOTIVO = 2
                                                         AND L.ID_PESSOA =  " + idPessoa.ToString() +
                                                     @" AND L.EXERCICIO >= (EXTRACT(YEAR FROM SYSDATE) - 1)
                                                         ORDER BY 3 DESC ");

                IQuery query = this.CurrentSession.CreateSQLQuery(sqlDa.ToString()).AddEntity(typeof(LancamentoCDL));

                IList<LancamentoCDL> lista = query.List<LancamentoCDL>();

                if (lista.Count > 0)
                    return lista;
                else return null;
            }
            else return null;
            //}
            //else return null;

        }
        public IList<LancamentoCDL> GetLancamentosISSPessoa(int idPessoa)
        {
            IList<LancamentoCDL> lista = new List<LancamentoCDL>();
            string sql = String.Format(@"select l.*
                                         from siatublu.vi_lancamento l
                                         WHERE L.ID_TRIBUTO = 3
                                           AND L.ID_ORIGEM_LANCAMENTO = 1
                                           AND L.ID_LANCAMENTO_SITUACAO = 1
                                           AND L.ID_PESSOA = " + idPessoa.ToString() +
                                           @" AND L.EXERCICIO >= (EXTRACT(YEAR FROM SYSDATE) - 5)
                                         UNION 
                                         select l.*
                                          from siatublu.vi_lancamento l
                                         WHERE L.ID_TRIBUTO = 3
                                           AND L.ID_ORIGEM_LANCAMENTO = 1
                                           AND L.ID_LANCAMENTO_SITUACAO = 2
                                           AND L.ID_LANCAMENTO_SITUACAO_MOTIVO = 2
                                           AND L.ID_PESSOA =  " + idPessoa.ToString() +
                                           @" AND L.EXERCICIO >= (EXTRACT(YEAR FROM SYSDATE) - 5)
                                            ORDER BY 3 DESC ");

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));
            IList<LancamentoCDL> lista1 = query.List<LancamentoCDL>();
            if (lista1.Count > 0)
                lista.Add(lista1[0]);
            //verifica se no exercicio anterior esta em DA e pago
            IList<LancamentoCDL> listaAux = GetLancamentosISSDAPessoa(idPessoa);
            if (listaAux != null)
                lista.Add(listaAux[0]);
            else if (lista1.Count > 1)
                lista.Add(lista1[1]);

            if (lista.Count > 0)
                return lista;
            else return null;

        }

        public IList<LancamentoCDL> GetLancamentosISSDAExercicioAnterior(int idPessoa)
        {
            string sql = String.Format(@"select l.*
                                         from siatublu.vi_lancamento l
                                         WHERE L.ID_TRIBUTO = 3
                                           AND L.ID_ORIGEM_LANCAMENTO = 1
                                           AND L.ID_LANCAMENTO_SITUACAO = 2
                                           AND L.ID_LANCAMENTO_SITUACAO_MOTIVO = 11
                                           AND L.ID_PESSOA = " + idPessoa.ToString() +
                                           @" AND L.EXERCICIO >= (EXTRACT(YEAR FROM SYSDATE) - 1)
                                         ORDER BY 3 DESC");


            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));

            IList<LancamentoCDL> lista = query.List<LancamentoCDL>();
            if (lista.Count > 0)
                return lista;
            else return null;

        }

        public void CancelaLancamentoSIATU(int idProcesso,
                                   DateTime dataParecer,
                                   string Observacao,
                                   int situacaoMotivLanc,
                                   ITransaction trans)
        {
            var lancamentos = RetornaLancamentosPorProcesso(idProcesso);
            foreach (var lanc in lancamentos)
            {
                CancelaLancamentoSIATU(DateTime.Now,
                    null, null,
                    Observacao,
                    lanc.Id,
                    2, situacaoMotivLanc,//INATIVO/ISENÇÃO VISA
                    idProcesso,
                    int.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu.ToString()),
                    trans);
            }
        }

        public void CancelaLancamentoSIATU(int idAlvaraSanitario,
                                           int idLicencaTransporte,
                                           int idAutorizacaoVacinacao,
                                           DateTime dataParecer,
                                           string Observacao)
        {
            Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();
            ITransaction transc = CurrentSession.BeginTransaction();
            try
            {
                if (idAlvaraSanitario > 0)
                {
                    AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlvaraSanitario);
                    IList<AlvaraSanitarioLancamentoCDL> lancAlvara = Singleton<AlvaraSanitarioLancamentoBLL>.Instance.GetLancamentosAlvara(alvara);
                    if (lancAlvara.Count > 0)
                    {
                        Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();
                        foreach (AlvaraSanitarioLancamentoCDL lanc in lancAlvara)
                        {
                            CancelaLancamentoSIATU(DateTime.Now,
                                null, null,
                                Observacao,
                                lanc.Lancamento.Id,
                                2, 161,//INATIVO/ISENÇÃO VISA
                                alvara.Processo.Id,
                                int.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu.ToString()),
                                transc);
                        }
                    }
                }
                else
                    if (idLicencaTransporte > 0)
                    {
                        LicencaTransporteCDL licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(idLicencaTransporte);
                        IList<AlvaraSanitarioLancamentoCDL> lancLicenca = Singleton<AlvaraSanitarioLancamentoBLL>.Instance.GetLancamentosLicenca(licenca);
                        if (lancLicenca.Count > 0)
                        {
                            Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();
                            foreach (AlvaraSanitarioLancamentoCDL lanc in lancLicenca)
                            {
                                CancelaLancamentoSIATU(DateTime.Now,
                                null, null,
                                Observacao,
                                lanc.Lancamento.Id,
                                2, 161,//INATIVO/ISENÇÃO VISA
                                licenca.Processo.Id,
                                int.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu.ToString()),
                                transc);
                            }
                        }
                    }
                    else
                        if (idAutorizacaoVacinacao > 0)
                        {
                            VsAutorizacaoVacinacaoCDL autorizacao = Singleton<VsAutorizacaoVacinacaoBLL>.Instance.SelectByKey(idAutorizacaoVacinacao);
                            LancamentoCDL lanc = Singleton<LancamentoBLL>.Instance.RetornaLancamentoPorProcesso(autorizacao.Processo.Id);
                            if (lanc != null)
                            {
                                Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();
                                CancelaLancamentoSIATU(DateTime.Now,
                                null, null,
                                Observacao,
                                lanc.Id,
                                2, 161,//INATIVO/ISENÇÃO VISA
                                autorizacao.Processo.Id,
                                int.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu.ToString()),
                                transc);
                            }
                        }
                        else
                            throw new Exception("Nenhum Alvará ou Licença de transporete selecionada.");
                transc.Commit();
            }
            catch (Exception e)
            {
                transc.Rollback();
                if (e.InnerException != null)
                    throw new Exception(e.InnerException.Message.ToString());
                else
                    throw new Exception(e.Message.ToString());
            }
        }

        public bool CancelaLancamentoSIATU(DateTime pDataOcorrencia,
                                           DateTime? pDataInicio,
                                           DateTime? PDataFim,
                                           string pObservacao,
                                           int pIdLancamento,
                                           int pIdLancSituacao,
                                           int pIdLancSituacaoMotivo,
                                           int pIdProcesso,
                                           int pidUsuario,
                                           ITransaction transc)
        {

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transc != null)
                transc.Enlist(command);
            command.CommandText = "pk_feesc.CancelaLancamentoSIATU";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "pDataOcorrencia";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            param.Value = pDataOcorrencia;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pDataInicio";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            if (pDataInicio != null)
                param.Value = pDataInicio;
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PDataFim";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            if (PDataFim != null)
                param.Value = PDataFim;
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pObservacao";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = pObservacao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pIdLancamento";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdLancamento;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pIdLancSituacao";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdLancSituacao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pIdLancSituacaoMotivo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdLancSituacaoMotivo;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pIdProcesso";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdProcesso;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pidUsuario";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pidUsuario;
            command.Parameters.Add(param);

            IDbDataParameter paramErro = command.CreateParameter();
            paramErro.ParameterName = "pError";
            paramErro.DbType = DbType.String;
            paramErro.Size = 1000;
            paramErro.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramErro);

            command.ExecuteNonQuery();

            if (paramErro.Value != null && paramErro.Value.ToString().Trim() != "")
                throw new Exception(paramErro.Value.ToString());
            return true;
        }

        public void GeraLancamentoAlvara(int exercicio, DateTime dataVencimento, DateTime dataLancamento, int idPessoa, ITransaction trans)
        {
            var command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();

            if (trans != null)
                trans.Enlist(command);

            command.CommandText = "SIATUBLU.PK_ISS_TLL.LANCAMENTO_MOBILIARIO_PORTAL";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "PDATAVENCPRIM";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = dataVencimento.ToString("dd/MM/yyyy");
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PDATALANCAMENTO";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = dataLancamento.ToString("dd/MM/yyyy");
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PEXERCICIO";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = exercicio;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PIDPESSOA";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idPessoa;
            command.Parameters.Add(param);

            command.ExecuteNonQuery();
        }

        public int GeraLancamentoSiatu(DateTime dataEmissao, int exercicio, double valorLancamento,
                 int idPessoa, int idProcesso, int idTributo, ITransaction transc)
        {

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transc != null)
                transc.Enlist(command);
            command.CommandText = "pk_feesc.gera_lancamento_visa";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "v_data_emissao";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            param.Value = dataEmissao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_exercicio";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = exercicio;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_valor_lancamento";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = valorLancamento;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_pessoa";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idPessoa;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_processo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            if (idProcesso > 0)
            {
                param.Value = idProcesso;
            }
            else
            {
                param.Value = DBNull.Value;
            }
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_tributo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idTributo;
            command.Parameters.Add(param);

            IDbDataParameter paramRet = command.CreateParameter();
            paramRet.ParameterName = "r_id_lancamento";
            paramRet.DbType = DbType.Int32;
            paramRet.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramRet);

            param = command.CreateParameter();
            param.ParameterName = "v_id_multa";
            param.DbType = DbType.Int32;
            param.Value = DBNull.Value;
            param.Direction = ParameterDirection.Input;
            command.Parameters.Add(param);

            command.ExecuteNonQuery();

            return int.Parse(paramRet.Value.ToString());
        }

        /// <summary>
        /// Override do método de geração de lançamento, adicionado o parâmetro idMulta
        /// Autor: Diego Paulin
        /// </summary>
        /// <param name="dataEmissao"></param>
        /// <param name="exercicio"></param>
        /// <param name="valorLancamento"></param>
        /// <param name="idPessoa"></param>
        /// <param name="idProcesso"></param>
        /// <param name="idTributo"></param>
        /// <param name="idMulta"></param>
        /// <param name="transc"></param>
        /// <returns></returns>
        public int GeraLancamentoSiatu(DateTime dataEmissao, int exercicio, double valorLancamento,
                 int idPessoa, int idProcesso, int idTributo, int idMulta, ITransaction transc)
        {

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transc != null)
                transc.Enlist(command);
            command.CommandText = "pk_feesc.gera_lancamento_visa";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "v_data_emissao";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            param.Value = dataEmissao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_exercicio";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = exercicio;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_valor_lancamento";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = valorLancamento;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_pessoa";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idPessoa;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_processo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idProcesso;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_tributo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idTributo;
            command.Parameters.Add(param);

            IDbDataParameter paramRet = command.CreateParameter();
            paramRet.ParameterName = "r_id_lancamento";
            paramRet.DbType = DbType.Int32;
            paramRet.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramRet);

            param = command.CreateParameter();
            param.ParameterName = "v_id_multa";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idMulta;
            command.Parameters.Add(param);

            command.ExecuteNonQuery();

            return int.Parse(paramRet.Value.ToString());
        }
        /// <summary>
        /// Override do método de geração de lançamento, adicionado o parâmetro idTribTxDiversa
        /// Autor: Diego Paulin
        /// </summary>
        /// <param name="dataEmissao"></param>
        /// <param name="exercicio"></param>
        /// <param name="valorLancamento"></param>
        /// <param name="idPessoa"></param>
        /// <param name="idProcesso"></param>
        /// <param name="idTributo"></param>
        /// <param name="idMulta"></param>
        /// <param name="idTribTxDiversa"></param>
        /// <param name="transc"></param>
        /// <returns></returns>
        public int GeraLancamentoSiatu(DateTime dataEmissao, int exercicio, double valorLancamento,
                 int idPessoa, int idProcesso, int idTributo, int idMulta, int idTribTxDiversa, ITransaction transc)
        {

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transc != null)
                transc.Enlist(command);
            command.CommandText = "pk_feesc.gera_lancamento";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "v_data_emissao";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            param.Value = dataEmissao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_exercicio";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = exercicio;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_valor_lancamento";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = valorLancamento;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_pessoa";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idPessoa;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_processo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idProcesso;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_tributo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idTributo;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_trib_tx_diversa";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idTribTxDiversa;
            command.Parameters.Add(param);

            IDbDataParameter paramRet = command.CreateParameter();
            paramRet.ParameterName = "r_id_lancamento";
            paramRet.DbType = DbType.Int32;
            paramRet.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramRet);

            param = command.CreateParameter();
            param.ParameterName = "v_id_multa";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            if (idMulta == 0)
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            command.ExecuteNonQuery();

            return int.Parse(paramRet.Value.ToString());
        }


        public void GeraLancamentoComponenteVisa(int lancamento, double valor, double percentual,
                    string descricao, int idReceita, ITransaction transc)
        {
            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();

            if (transc != null)
                transc.Enlist(command);

            command.CommandText = "pk_feesc.gera_lancto_componente_visa";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "v_id_lancamento";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = lancamento;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_valor";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = valor;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_percentual";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = percentual;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_descricao";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            if (descricao.Length > 100)
                descricao = descricao.Substring(0, 99);
            param.Value = descricao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_receita_conta";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idReceita;
            command.Parameters.Add(param);

            command.ExecuteNonQuery();
        }


        public IList<LancamentoCDL> GetLancamentoImovel(int idImovel)
        {

            ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(idImovel.ToString());
            LancamentoSituacaoCDL lancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(1);//ATIVO

            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("Imovel", imovel));
            criteria.Add(Expression.Eq("LancamentoSituacao", lancamentoSituacao));
            criteria.AddOrder(Order.Desc("DataEmissao"));
            IList<LancamentoCDL> list = criteria.List<LancamentoCDL>();
            if (list.Count > 0)
                return list;
            else
                return null;

        }

        public LancamentoCDL GetLancamentoPorImovel(int idImovel)
        {

            string sql = @"select i.id_itbi
                              from siatublu.lancamento l, siatublu.itbi i
                             where l.id_itbi = i.id_itbi
                               and l.id_lancamento = " + idImovel;

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddEntity(typeof(LancamentoCDL));

            LancamentoCDL lista = query.UniqueResult<LancamentoCDL>();

            return lista;

        }

        public IList<LancamentoCDL> GetLancamentoPessoaVisa(int idPessoa)
        {

            ViPessoaPfPjSiatuCDL pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(idPessoa);
            LancamentoSituacaoCDL lancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(1);//ATIVO
            //TRIBUTO VIGILANCIA SANITARIA
            TributoCDL tributo = Singleton<TributoBLL>.Instance.SelectByKey(89);
            TributoCDL tributo1 = Singleton<TributoBLL>.Instance.SelectByKey(21);
            TributoCDL tributo2 = Singleton<TributoBLL>.Instance.SelectByKey(247);
            TributoCDL tributo3 = Singleton<TributoBLL>.Instance.SelectByKey(172);
            List<TributoCDL> trib = new List<TributoCDL>();
            trib.Add(tributo);
            trib.Add(tributo1);
            trib.Add(tributo2);
            trib.Add(tributo3);
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("Pessoa", pessoa));
            criteria.Add(Expression.In("Tributo", trib));
            criteria.Add(Expression.Eq("LancamentoSituacao", lancamentoSituacao));
            criteria.AddOrder(Order.Desc("Id"));

            IList<LancamentoCDL> list = criteria.List<LancamentoCDL>();
            if (list.Count > 0)
                return list;
            else
                return null;

        }

        public IList<LancamentoCDL> GetLancamentoPessoaFaema(int idPessoa)
        {

            ViPessoaPfPjSiatuCDL pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(idPessoa);
            LancamentoSituacaoCDL lancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(1);//ATIVO
            //TRIBUTO FAEMA
            TributoCDL tributo1 = Singleton<TributoBLL>.Instance.SelectByKey(21);
            TributoCDL tributo3 = Singleton<TributoBLL>.Instance.SelectByKey(172);
            List<TributoCDL> trib = new List<TributoCDL>();
            trib.Add(tributo3);
            trib.Add(tributo1);
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("Pessoa", pessoa));
            criteria.Add(Expression.In("Tributo", trib));
            criteria.Add(Expression.Eq("LancamentoSituacao", lancamentoSituacao));
            criteria.AddOrder(Order.Desc("Id"));

            IList<LancamentoCDL> list = criteria.List<LancamentoCDL>();
            if (list.Count > 0)
                return list;
            else
                return null;

        }


        public IList<LancamentoCDL> GetLancamentoPessoa(int idPessoa, int idTributo)
        {
            try
            {
                ViPessoaPfPjSiatuCDL pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(idPessoa);
                LancamentoSituacaoCDL lancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(1);//ATIVO            
                TributoCDL tributo = Singleton<TributoBLL>.Instance.SelectByKey(idTributo);
                ICriteria criteria = this.CreateCriteria();
                criteria.Add(Expression.Eq("Pessoa", pessoa));
                criteria.Add(Expression.Eq("Tributo", tributo));
                criteria.Add(Expression.Eq("LancamentoSituacao", lancamentoSituacao));
                criteria.AddOrder(Order.Desc("Id"));
                Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();
                IList<LancamentoCDL> list = criteria.List<LancamentoCDL>();
                if (list.Count > 0)
                    return list;
                else
                    return null;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }

        }


        public int GeraCarneLancamentoProdam(int idLancamento,
                                             DateTime dataVecimento,
                                             DateTime dataEmissao,
                                             String Observacao,
                                             double valor)
        {

            {

                ITransaction transacao = this.CurrentSession.BeginTransaction();
                try
                {
                    //Geração carne do lançamento

                    Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(idLancamento.ToString(),
                               dataVecimento.Date, dataEmissao, Observacao, 0, 100, Convert.ToDouble(valor), 0, 0, 0, 0,
                               Convert.ToDouble(valor), 0, idLancamento, transacao);

                    transacao.Commit();
                    return 1; //OK
                }
                catch (Exception ex)
                {
                    transacao.Rollback();
                    return 0; //Erro
                    throw new Exception(ex.Message, ex.InnerException);
                }
            }
        }


        public int GeraGuiaDoLancamento(int idLancamento,
                                          DateTime dataVecimento,
                                          DateTime dataEmissao,
                                          String Observacao,
                                          double valor)
        {

            {

                ITransaction transacao = this.CurrentSession.BeginTransaction();
                try
                {
                    //Geração 
                    Singleton<DocArrecadacaoBLL>.Instance.InseriGuiaAndGuiaLancamento(idLancamento.ToString(),
                              dataVecimento.Date, dataEmissao, Observacao, 0, 100, Convert.ToDouble(valor), 0, 0, 0, 0,
                              Convert.ToDouble(valor), 0, idLancamento, transacao);

                    transacao.Commit();
                    return 1; //OK
                }
                catch (Exception ex)
                {
                    transacao.Rollback();
                    return 0; //Erro
                    throw new Exception(ex.Message, ex.InnerException);
                }
            }
        }



        //Busca lancamento a partir do concurso público

        public LancamentoCDL RetornaLancamentoPorConPub(int idConcursoPublico)
        {
            string sql = @" SELECT lanc.* " +
                          "  FROM siatublu.VI_LANCAMENTO lanc " +
                          " WHERE lanc.ID_CONCURSO_PUBLICO = " + idConcursoPublico;
            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).
                AddEntity(typeof(LancamentoCDL));
            return query.UniqueResult<LancamentoCDL>();
        }


        public void GeraParclancRefis(int fidLancamento,
                               int fidTributo,
                               int fidDaParcelamento,
                               double fvjuros,
                               double fvmulta,
                               double fvalorSimples,
                               double fvtotal,
                               double fAbatimento,
                            ITransaction transc)
        {
            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                if (transc != null)
                    transc.Enlist(command);
                command.CommandText = "siatublu.pk_lanc_saldo.pr_GeraParclancRefis";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "fidLancamento";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = fidLancamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fidTributo";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = fidTributo;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fidDaParcelamento";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = fidDaParcelamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fvjuros";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fvjuros;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fvmulta";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fvmulta;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fvalorSimples";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fvalorSimples;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fvtotal";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fvtotal;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fAbatimento";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fAbatimento;
                command.Parameters.Add(param);

                command.ExecuteNonQuery();

            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                    throw new Exception(e.InnerException.Message.ToString());
                else
                    throw new Exception(e.Message.ToString());
            }
        }


        public int GeraRefisParcelamento(int fqtdParcela,
                            double fvalorTotal,
                            DateTime fdataVenc,
                            DateTime fdataparcelamento,
                            int fidPessoa,
                            int fidTributo,
                            int fidUsuario,
                            string fNomeUsuario,
                            double fdescontoJuros,
                            double fdescontoMulta,
                            double fVlrAbatimento,
                            int idCobranca,
                            ITransaction transc)
        {
            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                if (transc != null)
                    transc.Enlist(command);
                command.CommandText = "siatublu.pk_lanc_saldo.pr_GeraParcelamentoRefis";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "fqtdParcela";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = fqtdParcela;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fvalorTotal";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fvalorTotal;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fdataVenc";
                param.DbType = DbType.DateTime;
                param.Direction = ParameterDirection.Input;
                param.Value = fdataVenc;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fdataParcelamento";
                param.DbType = DbType.DateTime;
                param.Direction = ParameterDirection.Input;
                param.Value = fdataparcelamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fidPessoa";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = fidPessoa;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fidTributo";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = fidTributo;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fidUsuario";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                if (fidUsuario == 0)
                    param.Value = DBNull.Value;
                else
                    param.Value = fidUsuario;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fdescontoJuros";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fdescontoJuros;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fdescontoMulta";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fdescontoMulta;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fAbatimento";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fVlrAbatimento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fNomeUsuario";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                if (fNomeUsuario == null)
                    param.Value = DBNull.Value;
                else
                    param.Value = fNomeUsuario;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fidCobranca";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idCobranca;
                command.Parameters.Add(param);

                IDbDataParameter paramRet = command.CreateParameter();
                paramRet.ParameterName = "fidDaParcelamento";
                paramRet.DbType = DbType.Int32;
                paramRet.Direction = ParameterDirection.Output;
                command.Parameters.Add(paramRet);

                command.ExecuteNonQuery();

                return int.Parse(paramRet.Value.ToString());
            }
            catch (Exception e)
            {
                return 0;
                if (e.InnerException != null)
                    throw new Exception(e.InnerException.Message.ToString());
                else
                    throw new Exception(e.Message.ToString());
            }
        }

        public void AtualizaPercentualParcRefis(int idDaParcelamento, int idTributo, ITransaction transc)
        {
            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                if (transc != null)
                    transc.Enlist(command);
                command.CommandText = "siatublu.pk_lanc_saldo.pr_AtualizaPercentualParcRefis";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "idDaParcelamento";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idDaParcelamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "idTributo";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idTributo;
                command.Parameters.Add(param);

                command.ExecuteNonQuery();

            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                    throw new Exception(e.InnerException.Message.ToString());
                else
                    throw new Exception(e.Message.ToString());
            }
        }

        public void AtualizaParcelaComSelic(int idDaParcelamento, int idTributo)
        {
            ITransaction transc = this.CurrentSession.BeginTransaction();
            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                if (transc != null)
                    transc.Enlist(command);
                command.CommandText = "siatublu.pk_lanc_saldo.pr_atualiza_parcela_com_selic";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "pIdDaParcelamento";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idDaParcelamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "pIdTributo";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idTributo;
                command.Parameters.Add(param);

                command.ExecuteNonQuery();
                transc.Commit();
            }
            catch (Exception ex)
            {
                transc.Rollback();
                throw new Exception(ex.Message, ex.InnerException);
            }
        }

        public void ClassContabilProgem(int idLancamento, int IdReceitaConta, double pValor, ITransaction transc)
        {
            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                if (transc != null)
                    transc.Enlist(command);
                command.CommandText = "siatublu.pk_class_contabil.pr_ControleClassContabilProgem";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "pidlancamento";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idLancamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "pidReceitaConta";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = IdReceitaConta;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "pValor";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = pValor;
                command.Parameters.Add(param);

                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex.InnerException);
            }
        }

        public int LiberaCampoAbatimento(int idUsuario)
        {
            IQuery query = ConnectionFactory.Instance().Session.GetCurrentSession().
           CreateSQLQuery("SELECT siatublu.pk_lanc_saldo.LiberaAbatimentoRenovar(?) as ok from dual")
          .AddScalar("ok", NHibernateUtil.Int32)
          .SetInt32(0, idUsuario);
            object res = query.UniqueResult();
            if (res != null)
            {
                return (int)res;
            }
            else
            {
                return 0;
            }
        }

        public string SqlRetornaCadastrosDividasDA(int idTributo, int idPessoa)
        {
            var sql = @"
                select distinct 
                       i.numero_cadastro,
                       i.id_imovel 
                  from siatublu.lancamento l,
                       siatublu.lancamento_situacao ls,
                       siatublu.lancamento_situacao_motivo lsm,
                       siatublu.PESSOA P,
                       siatublu.imovel i,
                       siatublu.pessoa pi,
                       siatublu.multa m,
                       siatublu.LANC_CONTRIBUICAO_MELHORIA lcm,
                       table(siatublu.pk_lanc_saldo.fc_retorna_valores_da(l.id_lancamento,
                                                                           l.id_tributo,
                                                                           trunc(sysdate))) t
                 where l.id_lancamento_situacao = ls.id_lancamento_situacao
                   and l.id_lancamento_situacao_motivo = lsm.id_lancamento_situacao_motivo
                   and l.id_tributo = " + idTributo + @"
                   and l.id_pessoa = p.id_pessoa(+)
                   and l.id_imovel = i.id_imovel(+)
                   and i.id_pessoa_propriet_direito = pi.id_pessoa(+)
                   and p.id_pessoa = m.id_multa(+)
                   and LCM.ID_LANC_CONTRIBUICAO_MELHORIA(+) = L.ID_LANC_CONTRIBUICAO_MELHORIA
                   and ((p.id_pessoa = " + idPessoa + @") or (pi.id_pessoa = " + idPessoa + @"))
                   and l.ID_LANCAMENTO_SITUACAO = 1
                   and l.ID_LANCAMENTO_SITUACAO_MOTIVO = 1
                   and (((l.ID_LANCAMENTO_SITUACAO = 1) AND
                       (l.ID_LANCAMENTO_SITUACAO_MOTIVO = 1)) or
                       (l.id_lancamento in
                       (select distinct l.id_lancamento
                            from siatublu.lancamento l, siatublu.da_parc_lanc dl, siatublu.da_parcelamento p
                           where l.id_lancamento = dl.id_lancamento
                             and dl.id_da_parcelamento = p.id_da_parcelamento
                             and (p.id_tipo_parcelamento = 1)
                             and p.data_geracao < TO_DATE('28/03/2002', 'DD/MM/YYYY'))))
                   AND (NOT EXISTS
                        (SELECT 0
                           FROM siatublu.DA_PARCELAMENTO P, siatublu.DA_PARC_LANC DP
                          WHERE P.ID_DA_PARCELAMENTO = DP.ID_DA_PARCELAMENTO
                            AND L.ID_LANCAMENTO = DP.ID_LANCAMENTO
                            AND P.ID_DA_PARC_SITUACAO != 4
                            AND P.ID_TIPO_PARCELAMENTO NOT IN (3, 5)
                            AND p.DATA_GERACAO > TO_DATE('28/03/2002', 'DD/MM/YYYY')))";
            return sql;
        }


        public string SqlRetornaLancamentosCadastroDividasDA(int idTributo, int idPessoa, int idImovel)
        {
            var sql = @"
                    select i.numero_cadastro,
                           (m.numero_multa || '/' || m.exercicio) nro_multa,
                           (LCM.NUMERO_EDITAL || '/' || LCM.EXERCICIO_EDITAL) nro_edital,
                           t.notificacao,
                           l.id_lancamento,
                           l.exercicio,
                           t.principal,
                           t.principal_atualizado,
                           t.juros,
                           t.multa,
                           t.correcao,
                           t.desconto,
                           t.total,
                           t.subtotal,
                           t.data_emissao,
                           ls.descricao situacao,
                           lsm.descricao motivo,
                           i.id_imovel
                      from siatublu.lancamento l,
                           siatublu.lancamento_situacao ls,
                           siatublu.lancamento_situacao_motivo lsm,
                           siatublu.PESSOA P,
                           siatublu.imovel i,
                           siatublu.pessoa pi,
                           siatublu.multa m,
                           siatublu.LANC_CONTRIBUICAO_MELHORIA lcm,
                           table(siatublu.pk_lanc_saldo.fc_retorna_valores_da(l.id_lancamento,
                                                                               l.id_tributo,
                                                                               trunc(sysdate))) t
                     where l.id_lancamento_situacao = ls.id_lancamento_situacao
                       and l.id_lancamento_situacao_motivo = lsm.id_lancamento_situacao_motivo
                       and l.id_tributo = " + idTributo + @"
                       and l.id_pessoa = p.id_pessoa(+)
                       and l.id_imovel = i.id_imovel(+)
                       and i.id_pessoa_propriet_direito = pi.id_pessoa(+)
                       and p.id_pessoa = m.id_multa(+)
                       and LCM.ID_LANC_CONTRIBUICAO_MELHORIA(+) = L.ID_LANC_CONTRIBUICAO_MELHORIA
                       and ((p.id_pessoa = " + idPessoa + @") or (pi.id_pessoa = " + idPessoa + @"))
                       and l.ID_LANCAMENTO_SITUACAO = 1
                       and l.ID_LANCAMENTO_SITUACAO_MOTIVO = 1
                       and (((l.ID_LANCAMENTO_SITUACAO = 1) AND
                           (l.ID_LANCAMENTO_SITUACAO_MOTIVO = 1)) or
                           (l.id_lancamento in
                           (select distinct l.id_lancamento
                                from siatublu.lancamento l, siatublu.da_parc_lanc dl, siatublu.da_parcelamento p
                               where l.id_lancamento = dl.id_lancamento
                                 and dl.id_da_parcelamento = p.id_da_parcelamento
                                 and (p.id_tipo_parcelamento = 1)
                                 and p.data_geracao < TO_DATE('28/03/2002', 'DD/MM/YYYY'))))
                       AND (NOT EXISTS
                            (SELECT 0
                               FROM siatublu.DA_PARCELAMENTO P, siatublu.DA_PARC_LANC DP
                              WHERE P.ID_DA_PARCELAMENTO = DP.ID_DA_PARCELAMENTO
                                AND L.ID_LANCAMENTO = DP.ID_LANCAMENTO
                                AND P.ID_DA_PARC_SITUACAO != 4
                                AND P.ID_TIPO_PARCELAMENTO NOT IN (3, 5)
                                AND p.DATA_GERACAO > TO_DATE('28/03/2002', 'DD/MM/YYYY')))";
            if (idImovel > 0)
            {
                sql += " and i.id_imovel = " + idImovel;
            }
            sql += " order by l.exercicio";
            return sql;
        }



        public string SqlRetornaParcelamentoDividasDA(int idTributo, int idPessoa)
        {
            var sql = @"select * from siatublu.VI_PARC_DA_ABERTO_PESSOA v
                      where v.id_tipo_parcelamento <> 5 and v.id_pessoa = " + idPessoa + @"
                       and v.id_tributo = " + idTributo;
            return sql;
        }

        public string SqlRetornaParcelamentoDividasIssHomologado(int idTributo, int idPessoa)
        {
            var sql = @"select * from siatublu.VI_PARC_ISS_HOMOLOG_ABERTO v
                      where v.id_tipo_parcelamento <> 5 and v.id_pessoa = " + idPessoa + @"
                       and v.id_tributo = " + idTributo;
            return sql;
        }

        public LancamentoCDL RetornaLancamentosPorItbi(int idItbi)
        {
            string sql = @"select l.* from siatublu.itbi i, siatublu.vi_lancamento l
                           where i.id_itbi = l.id_itbi
                           and l.ID_LANCAMENTO_SITUACAO_MOTIVO = 1 
                           and  i.id_itbi =  " + idItbi;

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddEntity(typeof(LancamentoCDL));

            return query.UniqueResult<LancamentoCDL>();
        }

        public SituacaoMotivoLancamento GetSituacaoMotivoLancamentoByGnProcesso(int idGnProcesso)
        {
            string sql = @"select unique (case when 
                            l.id_lancamento_situacao = 1 
                            and l.id_lancamento_situacao_motivo = 1 then
                                0
                            when 
                            l.id_lancamento_situacao = 2 
                            and l.id_lancamento_situacao_motivo = 2 then
                                1
                             when
                             l.id_lancamento_situacao = 2 
                             and l.id_lancamento_situacao_motivo = 4 then
                                2
                            end) situacao_pagamento
                                from gn_processo gp
                                inner join siatublu.lancamento l 
                                on l.id_processo = gp.id_processo
                                where gp.id = " + idGnProcesso;
            IQuery consulta = CurrentSession.CreateSQLQuery(sql);
            object situacao = consulta.UniqueResult();
            if (situacao == null)
            {
                return SituacaoMotivoLancamento.NaoEncontrado;
            }
            return (SituacaoMotivoLancamento)int.Parse(situacao.ToString());
        }

        public bool ExisteLancamentoSituacaoMotivoPorProcesso(int idGnProcesso, int idSituacao, int idMotivo)
        {
            string sql = string.Format(@"select count(glp.id) From gn_lancamento_processo glp
                                inner join siatublu.lancamento l
                                on l.id_lancamento = glp.id_lancamento
                                where glp.id_gn_processo = {0}
                                and l.id_lancamento_situacao = {1}
                                and l.id_lancamento_situacao_motivo = {2}", idGnProcesso, idSituacao, idMotivo);
            return Convert.ToInt32(CurrentSession.CreateSQLQuery(sql).UniqueResult()) > 0;
        }

        /// <summary>
        /// Retona o primeiro lancamento para identificar o tributo e a pessoa.
        /// </summary>
        /// <param name="pidIMultaParcelamento"></param>
        /// <returns></returns>
        public LancamentoCDL GetLancamentoMultaParcelamento(int pidIMultaParcelamento)
        {
            LancamentoCDL lancamento = null;
            string sql = string.Format(@"select unique l.*
                                           from siatublu.vi_lancamento l
                                          inner join siatublu.MULTA_PARC_LANC mpl
                                             on mpl.ID_LANCAMENTO = l.ID_LANCAMENTO
                                          inner join siatublu.parcela p
                                             on p.ID_MULTA_PARCELAMENTO = mpl.ID_MULTA_PARCELAMENTO
                                          where mpl.id_multa_parcelamento = {0}", pidIMultaParcelamento);
            try
            {
                lancamento = ExecutaSqlQuery(sql)[0];
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
            return lancamento;
        }
        public LancamentoCDL RetornaConsultaLancamento(int idLancamento)
        {
            string sql = @"select *
  from siatublu.vi_lancamento lancamento
 inner join siatublu.lancamento_situacao situacao
    on (lancamento.id_lancamento_situacao = situacao.id_lancamento_situacao)
 inner join siatublu.lancamento_situacao_motivo motivo
    on (motivo.id_lancamento_situacao = situacao.id_lancamento_situacao)
 where id_lancamento = " + idLancamento;

            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(LancamentoCDL));
            IList<LancamentoCDL> lista = query.List<LancamentoCDL>();
            if (lista.Count > 0)
                return lista[0];
            else
                return null;
        }
    }

    public enum SituacaoMotivoLancamento
    {
        AtivoEmAberto = 0,
        InativoPaga = 1,
        InativoCancelada = 2,
        NaoEncontrado = 3
    }
}