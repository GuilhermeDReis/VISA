using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.BLL.PracaEmpreendedor
{
    public class BcBoletimInformacaoBLL : GenericBLL<BcBoletimInformacaoCDL>
    {

        public void DeletarBoletim(int idBoletim, ITransaction trans)
        {
            var sql = @"delete from bc_socio where id_boletim_informacao = " + idBoletim;

            ExecutaNaoQuery(sql, trans);

            sql = @"delete from bc_boletim_informacao_cnae where id_boletim_informacao = " + idBoletim;

            ExecutaNaoQuery(sql, trans);

            sql = @"delete from bc_boletim_documento where id_boletim_informacao = " + idBoletim;

            ExecutaNaoQuery(sql, trans);

            sql = @"delete from bc_boletim_informacao where id = " + idBoletim;

            ExecutaNaoQuery(sql, trans);
        }

        public int RetornaQuantBoletinsDeRascunhoPorIdPessoaCadastro(int idPessoa)
        {
            var sql = @"select count(*)
                          from bc_boletim_informacao
                         where id_pessoa_cadastro = {0}
                           and status = 6";

            return Convert.ToInt32(ExecutaSqlQueryUniqueResult(String.Format(sql, idPessoa)));
        }

        public IList<BcBoletimInformacaoCDL> RetornaBoletinsSalvosComoRascunhoPorIdPessoaCadastro(int idPessoa)
        {
            var sql = @"select *
                          from bc_boletim_informacao
                         where id_pessoa_cadastro = {0}
                           and status = 6";

            return ExecutaSqlQuery(String.Format(sql, idPessoa));
        }

        public IList<BcBoletimInformacaoCDL> RetornaBoletinsConcluidosPorFiltros(string cnpj, int cmc, string razaoSocial, string numeroConsulta)
        {
            var sql = @"select *
                          from bc_boletim_informacao b
                         where b.status = 4";

            if (!cnpj.Equals(""))
                sql += " and b.cpf_cnpj = '" + cnpj.Replace(".", "").Replace("/", "").Replace("-", "") + "'";

            if (cmc != 0)
                sql += " and b.cmc = '" + cmc + "'";

            if (!razaoSocial.Equals(""))
                sql += " and upper(b.razao_social) like '%" + razaoSocial.ToUpper() + "%'";

            if (!numeroConsulta.Equals(""))
                sql += " and b.id_consulta = (select csn.id from ca_consulta csn where csn.numero_consulta = '" + numeroConsulta + "')";

            return ExecutaSqlQuery(sql);
        }

        public IList<BcBoletimInformacaoCDL> RetornaBoletinsNaoConcluidosPorIdPessoaCadastro(int idPessoa)
        {
            var sql = string.Format(@"select * from (select * from bc_boletim_informacao
                                      where id_pessoa_cadastro = {0} and status = 3 --aguard retifica documentacao
                                      order by id)
        
                                      union all
                                      
                                      select * from (select * from bc_boletim_informacao
                                      where id_pessoa_cadastro = {0} and status = 1 --aguard envio de documentos
                                      order by id)
                                      
                                      union all
                                      
                                      select * from (select * from bc_boletim_informacao
                                      where id_pessoa_cadastro = {0} and status not in (1, 3, 4, 8, 5)
                                      order by id)
                                      
                                      union all
                                      
                                      select * from (select * from bc_boletim_informacao
                                      where id_pessoa_cadastro = {0} and status = 5
                                      order by id) ", idPessoa);

            return ExecutaSqlQuery(sql);
        }

        public IList<BcBoletimInformacaoCDL> RetornarBoletins()
        {
            var sql = @"
                    select  *
                    from    bc_boletim_informacao
                    order by id desc";
            return ExecutaSqlQuery(sql);
        }

        /// <summary>
        /// Este método grava um boletim de informação recebido da página da praça do empreendedor.
        /// As consistências estão na página.
        /// Insere primeiro o boletim, depois os cnaes, em seguida os sócios e por fim gera os documentos necessários.
        /// </summary>
        /// <param name="boletimParam"></param>
        public int GravarBoletim(GravarBoletimParam boletimParam, ITransaction transaction, bool gravarComoRascunho)
        {
            var boletim = new BcBoletimInformacaoCDL();
            boletim.Consulta = Singleton<CaConsultaBLL>.Instance.RetornarConsultaComRestricoes(boletimParam.NumeroConsulta);

            if (gravarComoRascunho)
                boletim.Status = EnumBcBoletimStatus.SalvoComoRascunho;
            else if (boletimParam.TipoServico == 7)//Se o tipo de serviço for 7 (baixa normal), o status vai para aguard. análise, por que neste caso não precisa enviar documentos
                boletim.Status = EnumBcBoletimStatus.AguardandoAnalise;
            else
                boletim.Status = EnumBcBoletimStatus.AguardandoEnvioDocumentos;

            boletim.TipoServico = boletimParam.EnumTipoServico;
            boletim.RazaoSocial = boletimParam.NomeRazaoSocial;
            boletim.NomeFantasia = boletimParam.NomeFantasia;
            boletim.RazaoSocialAnterior = boletimParam.NomeRazaoSocialAnterior;
            boletim.CpfCnpj = boletimParam.CpfCnpj;
            boletim.DataAbertura = boletimParam.DataAbertura;
            boletim.IdNaturezaJuridica = boletimParam.IdNaturezaJuridica;
            boletim.EhMei = boletimParam.EhMei;

            if (boletimParam.DataEncerramento.HasValue)
                boletim.DataEncerramento = boletimParam.DataEncerramento.Value;

            boletim.Tipo = boletimParam.EnumTipoEmpresa;
            boletim.Observacao = boletimParam.Observacao;
            boletim.NumeroEmpregados = boletimParam.NrEmpregado;
            boletim.Telefone = boletimParam.TelefoneComercial;
            boletim.Email = boletimParam.Email;
            boletim.DataCadastro = DateTime.Now;
            boletim.Cmc = boletimParam.Cmc;
            boletim.IdPessoaCadastro = boletimParam.IdPessoaCadastro;
            boletim.AreaUtilizada = boletimParam.AreaUtilizada;
            boletim.TotalPessoasEnvolvidas = boletimParam.TotalPessoasEnvolvidas;

            if (boletimParam.IdLogradouro.HasValue)
                boletim.IdLogradouro = boletimParam.IdLogradouro.Value;

            if (boletimParam.IdBairro.HasValue)
                boletim.IdBairro = boletimParam.IdBairro.Value;

            boletim.Numero = boletimParam.Numero;
            boletim.Complemento = boletimParam.Complemento;
            boletim.Cep = boletimParam.Cep;

            if (boletimParam.EnderecoCorrespondencia != null)
            {
                boletim.CepCorrespondencia = boletimParam.EnderecoCorrespondencia.Cep;
                boletim.ComplementoCorrespondencia = boletimParam.EnderecoCorrespondencia.Complemento;
                boletim.NumeroCorrespondencia = boletimParam.EnderecoCorrespondencia.Numero;
                boletim.IdBairroCorrespondencia = boletimParam.EnderecoCorrespondencia.IdBairro;
                boletim.IdLogradouroCorrespondencia = boletimParam.EnderecoCorrespondencia.IdLogradouro;
                boletim.LogradouroCorrespondencia = boletimParam.EnderecoCorrespondencia.Logradouro;
                boletim.BairroCorrespondencia = boletimParam.EnderecoCorrespondencia.Bairro;
                boletim.IdEstadoCorrespondencia = boletimParam.EnderecoCorrespondencia.IdEstado;
                boletim.IdMunicipioCorrespondencia = boletimParam.EnderecoCorrespondencia.IdMunicipio;
            }

            if (boletimParam.Contador != null)
            {
                boletim.NomeContador = boletimParam.Contador.Nome;
                boletim.EmailContador = boletimParam.Contador.Email;
                boletim.TelefoneContador = boletimParam.Contador.Telefones;
                boletim.CpfCnpjContador = boletimParam.Contador.CnpjCpf;
                if (boletimParam.Contador.IdContadorPessoa.HasValue)
                    boletim.IdPessoaContador = boletimParam.Contador.IdContadorPessoa.Value;
            }

            Insert(boletim);

            if (boletimParam.CNAEs != null)
            {
                foreach (var cdlCnae in boletimParam.CNAEs.Select(cnae => new BcBoletimInformacaoCnaeCDL
                {
                    BoletimInformacao = boletim,
                    Cnae = cnae.CNAE,
                    CnaePrincipal = cnae.Principal
                }))
                {
                    Singleton<BcBoletimInformacaoCnaeBLL>.Instance.Insert(cdlCnae);
                }
            }

            if (boletimParam.Socios != null)
            {
                foreach (var cdlSocio in boletimParam.Socios.Select(socio => new BcSocioCDL
                {
                    BoletimInformacao = boletim,
                    Nome = socio.Nome,
                    NomeMae = socio.NomeMae,
                    DataNascimento = socio.DataNascimento,
                    Cpf = socio.CPF,
                    Rg = socio.RG,
                    OrgaoExpedidor = socio.Expedidor,
                    Telefone = socio.TelResidencial,
                    IdLogradouro = socio.IdLogradouro,
                    IdBairro = socio.IdBairro,
                    IdMunicipio = socio.IdMunicipio,
                    IdEstado = socio.IdEstado,
                    DescBairro = socio.DescBairro,
                    DescLogradouro = socio.DescLogradouro,
                    Numero = socio.Numero,
                    Complemento = socio.Complemento,
                    Cep = socio.CEP,
                    Participacao = socio.Participacao,
                    SocioAdministrador = socio.SocioAdministrador,
                    Email = socio.Email,
                    IdQualificacao = socio.IdPessoaQualificacao,
                    ApenasAdministrador = socio.ApenasAdministrador
                }))
                {
                    Singleton<BcSocioBLL>.Instance.Insert(cdlSocio);
                }
            }

            if (boletimParam.TipoServico != 7 && boletimParam.TipoServico != 8)
                GravarDocumentosBoletimInformacao(boletim, transaction);
            else if (boletimParam.TipoServico == 8)
                GravaDocumentoParaBoletimDeBaixa(boletim);

            return boletim.Id;
        }

        private void GravaDocumentoParaBoletimDeBaixa(BcBoletimInformacaoCDL boletim)
        {
            Singleton<BcBoletimDocumentoBLL>.Instance.GravaDocumentosParaBoletimDeBaixa(boletim);
        }

        private void GravarDocumentosBoletimInformacao(BcBoletimInformacaoCDL boletim, ITransaction transaction)
        {
            Singleton<BcBoletimDocumentoBLL>.Instance.GravarDocumentosBoletim(boletim, transaction);
        }

        public class GravarBoletimParam
        {
            public int TipoServico { get; set; }
            public string NumeroConsulta { get; set; }
            public string NomeRazaoSocial { get; set; }
            public string NomeFantasia { get; set; }
            public string NomeRazaoSocialAnterior { get; set; }
            public string CpfCnpj { get; set; }
            public DateTime DataAbertura { get; set; }
            public DateTime? DataEncerramento { get; set; }
            public int? TipoEmpresa { get; set; }
            public string Observacao { get; set; }
            public int? NrEmpregado { get; set; }
            public string TelefoneComercial { get; set; }
            public string Email { get; set; }
            public int? IdLogradouro { get; set; }
            public int? IdBairro { get; set; }
            public string Numero { get; set; }
            public string Complemento { get; set; }
            public string Cep { get; set; }
            public string Cmc { get; set; }
            public int? IdPessoaCadastro { get; set; }
            public double AreaUtilizada { get; set; }
            public int? TotalPessoasEnvolvidas { get; set; }
            public int? IdNaturezaJuridica { get; set; }
            public bool? EhMei { get; set; }

            public EnderecoCorrespondenciaGravarBoletim EnderecoCorrespondencia { get; set; }
            public ContadorGravarBoletim Contador { get; set; }
            public List<CnaesGravarBoletim> CNAEs { get; set; }
            public List<SocioGravarBoletim> Socios { get; set; }

            public BcBoletimTipoEmpresa EnumTipoEmpresa
            {
                get
                {
                    switch (TipoEmpresa)
                    {
                        case 1: return BcBoletimTipoEmpresa.Matriz;
                        case 2: return BcBoletimTipoEmpresa.Filial;
                        case 3: return BcBoletimTipoEmpresa.UnidadeAuxiliar;
                    }
                    return BcBoletimTipoEmpresa.Matriz;
                }
            }

            public BcBoletimTipoServico EnumTipoServico
            {
                get
                {
                    switch (TipoServico)
                    {
                        case 1: return BcBoletimTipoServico.Inclusao;
                        case 2: return BcBoletimTipoServico.Alteracao;
                        case 3: return BcBoletimTipoServico.Exclusao;
                        case 4: return BcBoletimTipoServico.AlterEnderecoEAtividade;
                        case 5: return BcBoletimTipoServico.AlterRazaoSocialESocio;
                        case 6: return BcBoletimTipoServico.Reativacao;
                        case 7: return BcBoletimTipoServico.BaixaNormal;
                        case 8: return BcBoletimTipoServico.BaixaRetroativa;
                    }
                    return BcBoletimTipoServico.Inclusao;
                }
            }
        }

        public class EnderecoCorrespondenciaGravarBoletim
        {
            public int? IdLogradouro { get; set; }
            public int? IdBairro { get; set; }
            public string Numero { get; set; }
            public string Complemento { get; set; }
            public string Cep { get; set; }
            public string Logradouro { get; set; }
            public string Bairro { get; set; }
            public int? IdMunicipio { get; set; }
            public int? IdEstado { get; set; }
        }

        public class ContadorGravarBoletim
        {
            public string Nome { get; set; }
            public string CnpjCpf { get; set; }
            public string Email { get; set; }
            public string Telefones { get; set; }
            public int? IdContadorPessoa { get; set; }
        }

        public class CnaesGravarBoletim
        {
            public AtividadeEconomicaCNAECDL CNAE { get; set; }
            public bool Principal { get; set; }
        }

        public class SocioGravarBoletim
        {
            public string Nome { get; set; }
            public string NomeMae { get; set; }
            public DateTime DataNascimento { get; set; }
            public string CPF { get; set; }
            public string RG { get; set; }
            public string Expedidor { get; set; }
            public string Email { get; set; }
            public string TelResidencial { get; set; }
            public string Celular { get; set; }
            public double Participacao { get; set; }
            public bool SocioAdministrador { get; set; }
            public int? IdPessoaQualificacao { get; set; }
            public bool ApenasAdministrador { get; set; }

            public int? IdLogradouro { get; set; }
            public string DescLogradouro { get; set; }
            public int? IdBairro { get; set; }
            public string DescBairro { get; set; }
            public string Numero { get; set; }
            public string Complemento { get; set; }
            public int? IdMunicipio { get; set; }
            public int? IdEstado { get; set; }
            public string CEP { get; set; }
        }
    }
}
