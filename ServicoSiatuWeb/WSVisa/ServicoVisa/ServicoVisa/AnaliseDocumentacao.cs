using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ServicoVisa
{
    [Serializable]
    public class AnaliseDocumentacao
    {
        public int IdAnalise { get; set; }
        public int IdProcesso { get; set; }
        public DateTime DataSolicitacao { get; set; }
        public int IdPessoa { get; set; }
        public string Processo { get; set; }
        public string NomeRequerente { get; set; }
        public string CpfCnpj { get; set; }
        public int IdTipoProcesso { get; set; }
        public string TipoProcesso { get; set; }
        public string SegundaAnalise { get; set; }
        public string Destacar { get; set; }
        public DateTime? DataConclusao { get; set; }

        public List<AnaliseDocumentacao> RetornaAnalises(string listaIdAtos)
        {
            string sql = @"select *
          from (select distinct pro.id_processo, vad.id id_analise,vad.data_solicitacao, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               tpProc.Id id_tipo_processo,
               tpProc.Nome tipo_processo,
               CASE 
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) > 1 THEN 'S'
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) <= 1 THEN 'N'
               END segunda_analise,
               CASE
                 WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) >= 1 THEN 'S'
                  WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) < 1 THEN 'N'
               END DESTACAR
                  from vs_analise_documentacao vad        
                 left join siatublu.lancamento lanc 
                    on lanc.id_processo = vad.id_processo
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_sanitario vas
                    on vas.id_processo = vad.id_processo
                 inner join vs_alvara_sanitario_ato alvAto
                       on alvAto.Id_Alvara_Sanitario = vas.id   
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join vs_tipo_processo tp
                    on tp.id = vas.id_tipo_processo
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                 inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                 inner join vs_tipo_processo tpProc on tpProc.Id = vas.Id_Tipo_Processo
                  where vads.data_conclusao is null
                  and alvAto.Id_Ato in (" + listaIdAtos + @")
                  and (lanc.id_lancamento is null or lanc.id_lancamento_situacao <> 1)
                  
                union
                --inclusão de RT
                select distinct pro.id_processo, vad.id id_analise,vad.data_solicitacao, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               10 id_tipo_processo,
               'Inclusão de responsável técnico' tipo_processo,
               CASE 
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) > 1 THEN 'S'
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) <= 1 THEN 'N'
               END segunda_analise,
               CASE
                 WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) >= 1 THEN 'S'
                  WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) < 1 THEN 'N'
               END DESTACAR
                  from vs_analise_documentacao vad        
                 left join siatublu.lancamento lanc 
                    on lanc.id_processo = vad.id_processo
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_sanit_inc_rt vai
                    on vai.id_processo = vad.id_processo
                 inner join vs_alvara_sanitario vas
                    on vas.id = vai.id_alvara_sanitario
                 inner join vs_alvara_sanitario_ato alvAto
                       on alvAto.Id_Alvara_Sanitario = vas.id     
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                 inner join siatublu.endereco endereco 
                    on endereco.id_endereco = p.id_endereco_fisico
                  where vads.data_conclusao is null
                  and alvAto.Id_Ato in (" + listaIdAtos + @")
                  and (lanc.id_lancamento is null or lanc.id_lancamento_situacao <> 1)
                  
                union
                --Inclusao atividade
                select distinct pro.id_processo, vad.id id_analise,vad.data_solicitacao, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               61 id_tipo_processo,
               'Inclusão de atividade' tipo_processo,
               CASE 
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) > 1 THEN 'S'
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) <= 1 THEN 'N'
               END segunda_analise,
               CASE
                 WHEN (select count(*) from vs_alvara_inclusao_ato where Id_Alvara_Inclusao_Atividade = inc.id  and id_ato in (2169,2170,2168,56,55,2176,57,54)) >= 1 THEN 'S'
                  WHEN (select count(*) from vs_alvara_inclusao_ato where Id_Alvara_Inclusao_Atividade = inc.id  and id_ato in (2169,2170,2168,56,55,2176,57,54)) < 1 THEN 'N'
               END DESTACAR
                  from vs_analise_documentacao vad        
                 left join siatublu.lancamento lanc 
                    on lanc.id_processo = vad.id_processo
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_inclusao_atividade inc
                    on inc.id_processo = vad.id_processo
                 inner join vs_alvara_inclusao_ato incAto
                    on incAto.Id_Alvara_Inclusao_Atividade = inc.id   
                 inner join vs_alvara_sanitario vas
                    on vas.id_processo = inc.id_processo_original
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                    inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                  where vads.data_conclusao is null
                  and incAto.Id_Ato in (" + listaIdAtos + @")
                  and (lanc.id_lancamento is null or lanc.id_lancamento_situacao <> 1)
                  
                union
                --baixa de RT
                select distinct pro.id_processo, vad.id id_analise,vad.data_solicitacao, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               42 id_tipo_processo,
               'Baixa de responsável técnico' tipo_processo,
               CASE 
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) > 1 THEN 'S'
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) <= 1 THEN 'N'
               END segunda_analise,
               CASE
                 WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) >= 1 THEN 'S'
                  WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) < 1 THEN 'N'
               END DESTACAR
                  from vs_analise_documentacao vad        
                 left join siatublu.lancamento lanc 
                    on lanc.id_processo = vad.id_processo
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_sanit_baixa_rt vab
                    on vab.id_processo = vad.id_processo
                 inner join vs_alvara_sanitario vas
                    on vas.id = vab.id_alvara_sanitario
                 inner join vs_alvara_sanitario_ato alvAto
                       on alvAto.Id_Alvara_Sanitario = vas.id
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                    inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                  where vads.data_conclusao is null
                  and alvAto.Id_Ato in (" + listaIdAtos + @")
                  and (lanc.id_lancamento is null or lanc.id_lancamento_situacao <> 1)
                          
                union
                --Licenças
                select distinct pro.id_processo, vad.id id_analise,vad.data_solicitacao, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               tpProc.Id id_tipo_processo,
               tpProc.Nome tipo_processo,
               CASE 
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) > 1 THEN 'S'
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) <= 1 THEN 'N'
               END segunda_analise,
               CASE
                 WHEN (select count(*) from vs_licenca_transporte_ato where Id_Licenca_Transporte = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) >= 1 THEN 'S'
                  WHEN (select count(*) from vs_licenca_transporte_ato where Id_Licenca_Transporte = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) < 1 THEN 'N'
               END DESTACAR
                  from vs_analise_documentacao vad        
                 left join siatublu.lancamento lanc 
                    on lanc.id_processo = vad.id_processo
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_licenca_transporte vas
                    on vas.id_processo = vad.id_processo
                 inner join vs_licenca_transporte_ato licAto
                    on licAto.Id_Licenca_Transporte = vas.id
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join vs_tipo_processo tp
                    on tp.id = vas.id_tipo_processo
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                    inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                 inner join vs_tipo_processo tpProc on tpProc.Id = vas.Id_Tipo_Processo
                  where vads.data_conclusao is null
                  and licAto.Id_Ato in (" + listaIdAtos + @")
                  and (lanc.id_lancamento is null or lanc.id_lancamento_situacao <> 1)) order by destacar desc";
            IList<Hashtable> hashLista = Singleton<VsAnaliseDocumentacaoBLL>.Instance.ExecutaSqlQueryAsHashtable(sql);//153);
            List<AnaliseDocumentacao> listaRetorno = new List<AnaliseDocumentacao>();
            if (hashLista == null)
                return listaRetorno;

            foreach (var item in hashLista)
            {
                AnaliseDocumentacao analise = new AnaliseDocumentacao();
                analise.IdAnalise = Convert.ToInt32(item["ID_ANALISE"]);
                analise.CpfCnpj = Convert.ToString(item["CPF_CNPJ"]);
                analise.DataSolicitacao = Convert.ToDateTime(item["DATA_SOLICITACAO"]);
                analise.IdPessoa = Convert.ToInt32(item["ID_PESSOA"]);
                analise.IdProcesso = Convert.ToInt32(item["ID_PROCESSO"]);
                analise.IdTipoProcesso = Convert.ToInt32(item["ID_TIPO_PROCESSO"]);
                analise.NomeRequerente = Convert.ToString(item["PESSOA_NOME"]);
                analise.Processo = Convert.ToString(item["PROCESSO"]);
                analise.TipoProcesso = Convert.ToString(item["TIPO_PROCESSO"]);
                analise.SegundaAnalise = Convert.ToString(item["SEGUNDA_ANALISE"]);
                analise.Destacar = Convert.ToString(item["DESTACAR"]);
                listaRetorno.Add(analise);
            }

            return listaRetorno;
        }

        public List<AnaliseDocumentacao> RetornaAnalisesPendentesPorProcesso(string processo)
        {
            string sql = @"select *
          from (select distinct pro.id_processo, vad.id id_analise,vad.data_solicitacao, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               tpProc.Id id_tipo_processo,
               tpProc.Nome tipo_processo,
               CASE 
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) > 1 THEN 'S'
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) <= 1 THEN 'N'
               END segunda_analise,
               CASE
                 WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) >= 1 THEN 'S'
                  WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) < 1 THEN 'N'
               END DESTACAR
                  from vs_analise_documentacao vad        
                 left join siatublu.lancamento lanc 
                    on lanc.id_processo = vad.id_processo
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_sanitario vas
                    on vas.id_processo = vad.id_processo
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join vs_tipo_processo tp
                    on tp.id = vas.id_tipo_processo
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                 inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                 inner join vs_tipo_processo tpProc on tpProc.Id = vas.Id_Tipo_Processo
                  where vads.data_conclusao is null
                  and (lanc.id_lancamento is null or lanc.id_lancamento_situacao <> 1)

                            union
                --inclusão de RT
                select distinct pro.id_processo, vad.id id_analise,vad.data_solicitacao, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               10 id_tipo_processo,
               'Inclusão de responsável técnico' tipo_processo,
               CASE 
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) > 1 THEN 'S'
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) <= 1 THEN 'N'
               END segunda_analise,
               CASE
                 WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) >= 1 THEN 'S'
                  WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) < 1 THEN 'N'
               END DESTACAR
                  from vs_analise_documentacao vad        
                 left join siatublu.lancamento lanc 
                    on lanc.id_processo = vad.id_processo
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_sanit_inc_rt vai
                    on vai.id_processo = vad.id_processo
                 inner join vs_alvara_sanitario vas
                    on vas.id = vai.id_alvara_sanitario
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                    inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                  where vads.data_conclusao is null
                  and (lanc.id_lancamento is null or lanc.id_lancamento_situacao <> 1)
        
                union
                --Inclusao atividade
                select distinct pro.id_processo, vad.id id_analise,vad.data_solicitacao, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               61 id_tipo_processo,
               'Inclusão de atividade' tipo_processo,
               CASE 
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) > 1 THEN 'S'
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) <= 1 THEN 'N'
               END segunda_analise,
               CASE
                 WHEN (select count(*) from vs_alvara_inclusao_ato where Id_Alvara_Inclusao_Atividade = inc.id  and id_ato in (2169,2170,2168,56,55,2176,57,54)) >= 1 THEN 'S'
                  WHEN (select count(*) from vs_alvara_inclusao_ato where Id_Alvara_Inclusao_Atividade = inc.id  and id_ato in (2169,2170,2168,56,55,2176,57,54)) < 1 THEN 'N'
               END DESTACAR
                  from vs_analise_documentacao vad        
                 left join siatublu.lancamento lanc 
                    on lanc.id_processo = vad.id_processo
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_inclusao_atividade inc
                    on inc.id_processo = vad.id_processo
                 inner join vs_alvara_sanitario vas
                    on vas.id_processo = inc.id_processo_original
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                    inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                  where vads.data_conclusao is null
                  and (lanc.id_lancamento is null or lanc.id_lancamento_situacao <> 1)
        
                union
                --baixa de RT
                select distinct pro.id_processo, vad.id id_analise,vad.data_solicitacao, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               42 id_tipo_processo,
               'Baixa de responsável técnico' tipo_processo,
               CASE 
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) > 1 THEN 'S'
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) <= 1 THEN 'N'
               END segunda_analise,
               CASE
                 WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) >= 1 THEN 'S'
                  WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) < 1 THEN 'N'
               END DESTACAR
                  from vs_analise_documentacao vad        
                 left join siatublu.lancamento lanc 
                    on lanc.id_processo = vad.id_processo
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_sanit_baixa_rt vab
                    on vab.id_processo = vad.id_processo
                 inner join vs_alvara_sanitario vas
                    on vas.id = vab.id_alvara_sanitario
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                    inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                  where vads.data_conclusao is null
                  and (lanc.id_lancamento is null or lanc.id_lancamento_situacao <> 1)
                          
                union
                --Licenças
                select distinct pro.id_processo, vad.id id_analise,vad.data_solicitacao, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               tpProc.Id id_tipo_processo,
               tpProc.Nome tipo_processo,
               CASE 
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) > 1 THEN 'S'
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) <= 1 THEN 'N'
               END segunda_analise,
               CASE
                 WHEN (select count(*) from vs_licenca_transporte_ato where Id_Licenca_Transporte = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) >= 1 THEN 'S'
                  WHEN (select count(*) from vs_licenca_transporte_ato where Id_Licenca_Transporte = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) < 1 THEN 'N'
               END DESTACAR
                  from vs_analise_documentacao vad        
                 left join siatublu.lancamento lanc 
                    on lanc.id_processo = vad.id_processo
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_licenca_transporte vas
                    on vas.id_processo = vad.id_processo
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join vs_tipo_processo tp
                    on tp.id = vas.id_tipo_processo
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                    inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                 inner join vs_tipo_processo tpProc on tpProc.Id = vas.Id_Tipo_Processo
                  where vads.data_conclusao is null 
                  and (lanc.id_lancamento is null or lanc.id_lancamento_situacao <> 1)) where processo = '" + processo + "' order by destacar desc";
            IList<Hashtable> hashLista = Singleton<VsAnaliseDocumentacaoBLL>.Instance.ExecutaSqlQueryAsHashtable(sql);//153);
            List<AnaliseDocumentacao> listaRetorno = new List<AnaliseDocumentacao>();
            if(hashLista == null)
                return listaRetorno;

            foreach (var item in hashLista)
            {
                AnaliseDocumentacao analise = new AnaliseDocumentacao();
                analise.IdAnalise = Convert.ToInt32(item["ID_ANALISE"]);
                analise.CpfCnpj = Convert.ToString(item["CPF_CNPJ"]);
                analise.DataSolicitacao = Convert.ToDateTime(item["DATA_SOLICITACAO"]);
                analise.IdPessoa = Convert.ToInt32(item["ID_PESSOA"]);
                analise.IdProcesso = Convert.ToInt32(item["ID_PROCESSO"]);
                analise.IdTipoProcesso = Convert.ToInt32(item["ID_TIPO_PROCESSO"]);
                analise.NomeRequerente = Convert.ToString(item["PESSOA_NOME"]);
                analise.Processo = Convert.ToString(item["PROCESSO"]);
                analise.TipoProcesso = Convert.ToString(item["TIPO_PROCESSO"]);
                analise.SegundaAnalise = Convert.ToString(item["SEGUNDA_ANALISE"]);
                analise.Destacar = Convert.ToString(item["DESTACAR"]);
                listaRetorno.Add(analise);
            }

            return listaRetorno;
        }

        public List<AnaliseDocumentacao> RetornaAnalises()
        {
            string sql = @"select *
          from (select distinct pro.id_processo, vad.id id_analise,vad.data_solicitacao, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               tpProc.Id id_tipo_processo,
               tpProc.Nome tipo_processo,
               CASE 
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) > 1 THEN 'S'
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) <= 1 THEN 'N'
               END segunda_analise,
               CASE
                 WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) >= 1 THEN 'S'
                  WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) < 1 THEN 'N'
               END DESTACAR
                  from vs_analise_documentacao vad        
                 left join siatublu.lancamento lanc 
                    on lanc.id_processo = vad.id_processo
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_sanitario vas
                    on vas.id_processo = vad.id_processo
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join vs_tipo_processo tp
                    on tp.id = vas.id_tipo_processo
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                 inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                 inner join vs_tipo_processo tpProc on tpProc.Id = vas.Id_Tipo_Processo
                  where vads.data_conclusao is null
                  and (lanc.id_lancamento is null or lanc.id_lancamento_situacao <> 1)

                            union
                --inclusão de RT
                select distinct pro.id_processo, vad.id id_analise,vad.data_solicitacao, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               10 id_tipo_processo,
               'Inclusão de responsável técnico' tipo_processo,
               CASE 
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) > 1 THEN 'S'
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) <= 1 THEN 'N'
               END segunda_analise,
               CASE
                 WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) >= 1 THEN 'S'
                  WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) < 1 THEN 'N'
               END DESTACAR
                  from vs_analise_documentacao vad        
                 left join siatublu.lancamento lanc 
                    on lanc.id_processo = vad.id_processo
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_sanit_inc_rt vai
                    on vai.id_processo = vad.id_processo
                 inner join vs_alvara_sanitario vas
                    on vas.id = vai.id_alvara_sanitario
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                    inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                  where vads.data_conclusao is null
                  and (lanc.id_lancamento is null or lanc.id_lancamento_situacao <> 1)
        
                union
                --Inclusao atividade
                select distinct pro.id_processo, vad.id id_analise,vad.data_solicitacao, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               61 id_tipo_processo,
               'Inclusão de atividade' tipo_processo,
               CASE 
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) > 1 THEN 'S'
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) <= 1 THEN 'N'
               END segunda_analise,
               CASE
                 WHEN (select count(*) from vs_alvara_inclusao_ato where Id_Alvara_Inclusao_Atividade = inc.id  and id_ato in (2169,2170,2168,56,55,2176,57,54)) >= 1 THEN 'S'
                  WHEN (select count(*) from vs_alvara_inclusao_ato where Id_Alvara_Inclusao_Atividade = inc.id  and id_ato in (2169,2170,2168,56,55,2176,57,54)) < 1 THEN 'N'
               END DESTACAR
                  from vs_analise_documentacao vad        
                 left join siatublu.lancamento lanc 
                    on lanc.id_processo = vad.id_processo
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_inclusao_atividade inc
                    on inc.id_processo = vad.id_processo
                 inner join vs_alvara_sanitario vas
                    on vas.id_processo = inc.id_processo_original
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                    inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                  where vads.data_conclusao is null
                  and (lanc.id_lancamento is null or lanc.id_lancamento_situacao <> 1)
        
                union
                --baixa de RT
                select distinct pro.id_processo, vad.id id_analise,vad.data_solicitacao, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               42 id_tipo_processo,
               'Baixa de responsável técnico' tipo_processo,
               CASE 
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) > 1 THEN 'S'
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) <= 1 THEN 'N'
               END segunda_analise,
               CASE
                 WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) >= 1 THEN 'S'
                  WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) < 1 THEN 'N'
               END DESTACAR
                  from vs_analise_documentacao vad        
                 left join siatublu.lancamento lanc 
                    on lanc.id_processo = vad.id_processo
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_sanit_baixa_rt vab
                    on vab.id_processo = vad.id_processo
                 inner join vs_alvara_sanitario vas
                    on vas.id = vab.id_alvara_sanitario
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                    inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                  where vads.data_conclusao is null
                  and (lanc.id_lancamento is null or lanc.id_lancamento_situacao <> 1)
                          
                union
                --Licenças
                select distinct pro.id_processo, vad.id id_analise,vad.data_solicitacao, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               tpProc.Id id_tipo_processo,
               tpProc.Nome tipo_processo,
               CASE 
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) > 1 THEN 'S'
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) <= 1 THEN 'N'
               END segunda_analise,
               CASE
                 WHEN (select count(*) from vs_licenca_transporte_ato where Id_Licenca_Transporte = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) >= 1 THEN 'S'
                  WHEN (select count(*) from vs_licenca_transporte_ato where Id_Licenca_Transporte = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) < 1 THEN 'N'
               END DESTACAR
                  from vs_analise_documentacao vad        
                 left join siatublu.lancamento lanc 
                    on lanc.id_processo = vad.id_processo
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_licenca_transporte vas
                    on vas.id_processo = vad.id_processo
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join vs_tipo_processo tp
                    on tp.id = vas.id_tipo_processo
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                    inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                 inner join vs_tipo_processo tpProc on tpProc.Id = vas.Id_Tipo_Processo
                  where vads.data_conclusao is null
                  and (lanc.id_lancamento is null or lanc.id_lancamento_situacao <> 1)) order by destacar desc";
            IList<Hashtable> hashLista = Singleton<VsAnaliseDocumentacaoBLL>.Instance.ExecutaSqlQueryAsHashtable(sql);//153);
            List<AnaliseDocumentacao> listaRetorno = new List<AnaliseDocumentacao>();
            if (hashLista == null)
                return listaRetorno;


            foreach(var item in hashLista)
            {
                AnaliseDocumentacao analise = new AnaliseDocumentacao();
                analise.IdAnalise = Convert.ToInt32(item["ID_ANALISE"]);
                analise.CpfCnpj = Convert.ToString(item["CPF_CNPJ"]);
                analise.DataSolicitacao = Convert.ToDateTime(item["DATA_SOLICITACAO"]);
                analise.IdPessoa = Convert.ToInt32(item["ID_PESSOA"]);
                analise.IdProcesso = Convert.ToInt32(item["ID_PROCESSO"]);
                analise.IdTipoProcesso = Convert.ToInt32(item["ID_TIPO_PROCESSO"]);
                analise.NomeRequerente = Convert.ToString(item["PESSOA_NOME"]);
                analise.Processo = Convert.ToString(item["PROCESSO"]);
                analise.TipoProcesso = Convert.ToString(item["TIPO_PROCESSO"]);
                analise.SegundaAnalise = Convert.ToString(item["SEGUNDA_ANALISE"]);
                analise.Destacar = Convert.ToString(item["DESTACAR"]);
                listaRetorno.Add(analise);
            }

            return listaRetorno;
        }

        public List<AnaliseDocumentacao> RetornaAnalises(string listaIdAtos, string processo, bool concluida, DateTime? dtConclusaoInicio, DateTime? dtConclusaoFim, DateTime? dtPeticaoInicio, DateTime? dtPeticaoFim)
        {
            if(dtConclusaoInicio != null && dtConclusaoFim != null && dtConclusaoInicio == dtConclusaoFim)
            {
                dtConclusaoFim = dtConclusaoFim.Value.AddHours(23);
                dtConclusaoFim = dtConclusaoFim.Value.AddMinutes(59);
                dtConclusaoFim = dtConclusaoFim.Value.AddSeconds(59);
                dtConclusaoFim = dtConclusaoFim.Value.AddMilliseconds(999);
            }

            string sql = @"select *
          from (select distinct pro.id_processo, vad.id id_analise,vad.data_solicitacao, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               tpProc.Id id_tipo_processo,
               tpProc.Nome tipo_processo,
               CASE 
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) > 1 THEN 'S'
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) <= 1 THEN 'N'
               END segunda_analise,
               CASE
                 WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) >= 1 THEN 'S'
                  WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) < 1 THEN 'N'
               END DESTACAR,
               vads.data_conclusao
                  from vs_analise_documentacao vad        
                 left join siatublu.lancamento lanc 
                    on lanc.id_processo = vad.id_processo
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_sanitario vas
                    on vas.id_processo = vad.id_processo
                 inner join vs_alvara_sanitario_ato alvAto
                       on alvAto.Id_Alvara_Sanitario = vas.id   
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join vs_tipo_processo tp
                    on tp.id = vas.id_tipo_processo
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                 inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                 inner join vs_tipo_processo tpProc on tpProc.Id = vas.Id_Tipo_Processo
                  where vads.data_conclusao is " + (concluida ? "not null" : "null") + @"
                  " + (String.IsNullOrEmpty(listaIdAtos) ? " " : "and alvAto.Id_Ato in (" + listaIdAtos + ")") + @" 
                  and (lanc.id_lancamento is null or lanc.id_lancamento_situacao <> 1)
                  and vas.ativo = 'S'
                  " + (dtConclusaoInicio != null && dtConclusaoFim != null ? @" and vads.data_conclusao BETWEEN '" + String.Format("{0:dd/MM/yyyy}", dtConclusaoInicio) + "' AND '" + String.Format("{0:dd/MM/yyyy}", dtConclusaoFim) + "'" : " ") + @"
                  " + (dtPeticaoInicio != null && dtPeticaoFim != null ? @" and pro.data_abertura BETWEEN '" + String.Format("{0:dd/MM/yyyy}", dtPeticaoInicio) + "' AND '" + String.Format("{0:dd/MM/yyyy}", dtPeticaoFim) + "'" : " ") + @"
                  
                union
                --inclusão de RT
                select distinct pro.id_processo, vad.id id_analise,vad.data_solicitacao, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               10 id_tipo_processo,
               'Inclusão de responsável técnico' tipo_processo,
               CASE 
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) > 1 THEN 'S'
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) <= 1 THEN 'N'
               END segunda_analise,
               CASE
                 WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) >= 1 THEN 'S'
                  WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) < 1 THEN 'N'
               END DESTACAR,
               vads.data_conclusao
                  from vs_analise_documentacao vad        
                 left join siatublu.lancamento lanc 
                    on lanc.id_processo = vad.id_processo
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_sanit_inc_rt vai
                    on vai.id_processo = vad.id_processo
                 inner join vs_alvara_sanitario vas
                    on vas.id = vai.id_alvara_sanitario
                 inner join vs_alvara_sanitario_ato alvAto
                       on alvAto.Id_Alvara_Sanitario = vas.id     
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                 inner join siatublu.endereco endereco 
                    on endereco.id_endereco = p.id_endereco_fisico
                  where vads.data_conclusao is " + (concluida ? "not null" : "null") + @"
                  " + (String.IsNullOrEmpty(listaIdAtos) ? " " : "and alvAto.Id_Ato in (" + listaIdAtos + ")") + @" 
                  and (lanc.id_lancamento is null or lanc.id_lancamento_situacao <> 1)
                  and vas.ativo = 'S'
                  " + (dtConclusaoInicio != null && dtConclusaoFim != null ? @" and vads.data_conclusao BETWEEN '" + String.Format("{0:dd/MM/yyyy}", dtConclusaoInicio) + "' AND '" + String.Format("{0:dd/MM/yyyy}", dtConclusaoFim) + "'" : " ") + @"
                  " + (dtPeticaoInicio != null && dtPeticaoFim != null ? @" and pro.data_abertura BETWEEN '" + String.Format("{0:dd/MM/yyyy}", dtPeticaoInicio) + "' AND '" + String.Format("{0:dd/MM/yyyy}", dtPeticaoFim) + "'" : " ") + @"

                union
                --Inclusao atividade
                select distinct pro.id_processo, vad.id id_analise,vad.data_solicitacao, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               61 id_tipo_processo,
               'Inclusão de atividade' tipo_processo,
               CASE 
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) > 1 THEN 'S'
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) <= 1 THEN 'N'
               END segunda_analise,
               CASE
                 WHEN (select count(*) from vs_alvara_inclusao_ato where Id_Alvara_Inclusao_Atividade = inc.id  and id_ato in (2169,2170,2168,56,55,2176,57,54)) >= 1 THEN 'S'
                  WHEN (select count(*) from vs_alvara_inclusao_ato where Id_Alvara_Inclusao_Atividade = inc.id  and id_ato in (2169,2170,2168,56,55,2176,57,54)) < 1 THEN 'N'
               END DESTACAR,
               vads.data_conclusao
                  from vs_analise_documentacao vad        
                 left join siatublu.lancamento lanc 
                    on lanc.id_processo = vad.id_processo
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_inclusao_atividade inc
                    on inc.id_processo = vad.id_processo
                 inner join vs_alvara_inclusao_ato incAto
                    on incAto.Id_Alvara_Inclusao_Atividade = inc.id   
                 inner join vs_alvara_sanitario vas
                    on vas.id_processo = inc.id_processo_original
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                    inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                  where vads.data_conclusao is " + (concluida ? "not null" : "null") + @"
                  " + (String.IsNullOrEmpty(listaIdAtos) ? " " : "and incAto.Id_Ato in (" + listaIdAtos + ")") + @" 
                  and (lanc.id_lancamento is null or lanc.id_lancamento_situacao <> 1)
                  and vas.ativo = 'S'
                  " + (dtConclusaoInicio != null && dtConclusaoFim != null ? @" and vads.data_conclusao BETWEEN '" + String.Format("{0:dd/MM/yyyy}", dtConclusaoInicio) + "' AND '" + String.Format("{0:dd/MM/yyyy}", dtConclusaoFim) + "'" : " ") + @"
                  " + (dtPeticaoInicio != null && dtPeticaoFim != null ? @" and pro.data_abertura BETWEEN '" + String.Format("{0:dd/MM/yyyy}", dtPeticaoInicio) + "' AND '" + String.Format("{0:dd/MM/yyyy}", dtPeticaoFim) + "'" : " ") + @"

                union
                --baixa de RT
                select distinct pro.id_processo, vad.id id_analise,vad.data_solicitacao, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               42 id_tipo_processo,
               'Baixa de responsável técnico' tipo_processo,
               CASE 
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) > 1 THEN 'S'
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) <= 1 THEN 'N'
               END segunda_analise,
               CASE
                 WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) >= 1 THEN 'S'
                  WHEN (select count(*) from Vs_Alvara_Sanitario_Ato where id_alvara_sanitario = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) < 1 THEN 'N'
               END DESTACAR,
               vads.data_conclusao
                  from vs_analise_documentacao vad        
                 left join siatublu.lancamento lanc 
                    on lanc.id_processo = vad.id_processo
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_sanit_baixa_rt vab
                    on vab.id_processo = vad.id_processo
                 inner join vs_alvara_sanitario vas
                    on vas.id = vab.id_alvara_sanitario
                 inner join vs_alvara_sanitario_ato alvAto
                       on alvAto.Id_Alvara_Sanitario = vas.id
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                    inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                  where vads.data_conclusao is " + (concluida ? "not null" : "null") + @"
                  " + (String.IsNullOrEmpty(listaIdAtos) ? " " : "and alvAto.Id_Ato in (" + listaIdAtos + ")") + @" 
                  and (lanc.id_lancamento is null or lanc.id_lancamento_situacao <> 1)
                  and vas.ativo = 'S'
                  " + (dtConclusaoInicio != null && dtConclusaoFim != null ? @" and vads.data_conclusao BETWEEN '" + String.Format("{0:dd/MM/yyyy}", dtConclusaoInicio) + "' AND '" + String.Format("{0:dd/MM/yyyy}", dtConclusaoFim) + "'" : " ") + @"
                  " + (dtPeticaoInicio != null && dtPeticaoFim != null ? @" and pro.data_abertura BETWEEN '" + String.Format("{0:dd/MM/yyyy}", dtPeticaoInicio) + "' AND '" + String.Format("{0:dd/MM/yyyy}", dtPeticaoFim) + "'" : " ") + @"

                union
                --Licenças
                select distinct pro.id_processo, vad.id id_analise,vad.data_solicitacao, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               tpProc.Id id_tipo_processo,
               tpProc.Nome tipo_processo,
               CASE 
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) > 1 THEN 'S'
                  WHEN (select count(*) from vs_analise_documentacao where id_processo = vad.id_processo) <= 1 THEN 'N'
               END segunda_analise,
               CASE
                 WHEN (select count(*) from vs_licenca_transporte_ato where Id_Licenca_Transporte = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) >= 1 THEN 'S'
                  WHEN (select count(*) from vs_licenca_transporte_ato where Id_Licenca_Transporte = vas.id and id_ato in (2169,2170,2168,56,55,2176,57,54)) < 1 THEN 'N'
               END DESTACAR,
               vads.data_conclusao
                  from vs_analise_documentacao vad        
                 left join siatublu.lancamento lanc 
                    on lanc.id_processo = vad.id_processo
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_licenca_transporte vas
                    on vas.id_processo = vad.id_processo
                 inner join vs_licenca_transporte_ato licAto
                    on licAto.Id_Licenca_Transporte = vas.id
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join vs_tipo_processo tp
                    on tp.id = vas.id_tipo_processo
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                    inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                 inner join vs_tipo_processo tpProc on tpProc.Id = vas.Id_Tipo_Processo
                  where vads.data_conclusao is " + (concluida ? "not null" : "null") + @"
                  " + (String.IsNullOrEmpty(listaIdAtos) ? " " : "and licAto.Id_Ato in (" + listaIdAtos + ")") + @" 
                  and (lanc.id_lancamento is null or lanc.id_lancamento_situacao <> 1)
                  and vas.ativo = 'S'
                  " + (dtConclusaoInicio != null && dtConclusaoFim != null ? @" and vads.data_conclusao BETWEEN '" + String.Format("{0:dd/MM/yyyy}", dtConclusaoInicio) + "' AND '" + String.Format("{0:dd/MM/yyyy}", dtConclusaoFim) + "'" : " ") +
                  (dtPeticaoInicio != null && dtPeticaoFim != null ? @" and pro.data_abertura BETWEEN '" + String.Format("{0:dd/MM/yyyy}", dtPeticaoInicio) + "' AND '" + String.Format("{0:dd/MM/yyyy}", dtPeticaoFim) + "'" : " ") + @"

                  ) " + (String.IsNullOrEmpty(processo) ? " " : "where processo = '" + processo + "'") + " order by destacar desc";
                  
            IList<Hashtable> hashLista = Singleton<VsAnaliseDocumentacaoBLL>.Instance.ExecutaSqlQueryAsHashtable(sql);
            List<AnaliseDocumentacao> listaRetorno = new List<AnaliseDocumentacao>();
            if (hashLista == null)
                return listaRetorno;

            foreach (var item in hashLista)
            {
                AnaliseDocumentacao analise = new AnaliseDocumentacao();
                analise.IdAnalise = Convert.ToInt32(item["ID_ANALISE"]);
                analise.CpfCnpj = Convert.ToString(item["CPF_CNPJ"]);
                analise.DataSolicitacao = Convert.ToDateTime(item["DATA_SOLICITACAO"]);
                analise.IdPessoa = Convert.ToInt32(item["ID_PESSOA"]);
                analise.IdProcesso = Convert.ToInt32(item["ID_PROCESSO"]);
                analise.IdTipoProcesso = Convert.ToInt32(item["ID_TIPO_PROCESSO"]);
                analise.NomeRequerente = Convert.ToString(item["PESSOA_NOME"]);
                analise.Processo = Convert.ToString(item["PROCESSO"]);
                analise.TipoProcesso = Convert.ToString(item["TIPO_PROCESSO"]);
                analise.SegundaAnalise = Convert.ToString(item["SEGUNDA_ANALISE"]);
                analise.Destacar = Convert.ToString(item["DESTACAR"]);
                analise.DataConclusao = !String.IsNullOrEmpty(Convert.ToString(item["DATA_CONCLUSAO"])) ? Convert.ToDateTime(item["DATA_CONCLUSAO"]) : (DateTime?)null;
                listaRetorno.Add(analise);
            }

            return listaRetorno;
        }

    }
}