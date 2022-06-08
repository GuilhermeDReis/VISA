using CodigoDeBarras;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Framework.DAL;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.Services;
using DevExpress.Data;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using System.ComponentModel;
using System.Data;


namespace FEESC.WSPessoa
{
    /// <summary>
    /// Summary description for Service1
    /// </summary>
    [WebService(Namespace = "feesc.org.br")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class PessoaService : System.Web.Services.WebService
    {

        public class RetornaPessoa
        {
            public int IdPessoa { get; set; }
            public int PessoaTipo { get; set; }
            public string Cpf_cnpj { get; set; }
            public string Nome { get; set; }
            public string DataNascimento { get; set; }
            public string Rg { get; set; }
            public string NomeMae { get; set; }
            public string NomeFantasia { get; set; }
            public string OrgaoExpedidor { get; set; }
            public string Telefone { get; set; }
            public string Email { get; set; }
            public string Cep { get; set; }
            public string Numero { get; set; }
            public string Complemento { get; set; }
            public string Logradouro { get; set; }
            public string Bairro { get; set; }
            public string Estado { get; set; }
            public string Cidade { get; set; }
        }

        public class InformacaoCEP
        {
            public string Retorno_tipologradouro { get; set; }
            public string Retorno_logradouro { get; set; }
            public string Retorno_endereco { get; set; }
            public long Retorno_inicio { get; set; }
            public long Retorno_final { get; set; }
            public string Retorno_lado { get; set; }
            public string Retorno_bairro { get; set; }
            public string Retorno_cidade { get; set; }
            public string Retorno_estadonome { get; set; }
            public string Retorno_estado { get; set; }
            public string Retorno_pais { get; set; }
            public string Retorno_infoadicional { get; set; }
            public string Retorno_nomelocal { get; set; }
            public int Retorno_codibge_municipio { get; set; }
            public string Msgvarchar { get; set; }
        }


        public InformacaoCEP CarregaCEP(string cep)
        {
            InformacaoCEP informacao = new InformacaoCEP();

            string Retorno_tipologradouro;
            string Retorno_logradouro;
            string Retorno_endereco;
            long Retorno_inicio;
            long Retorno_final;
            string Retorno_lado;
            string Retorno_bairro;
            string Retorno_cidade;
            string Retorno_estadonome;
            string Retorno_estado;
            string Retorno_pais;
            string Retorno_infoadicional;
            string Retorno_nomelocal;
            int Retorno_codibge_municipio;
            string Msgvarchar;


            BuscaCep.WSBuscaCEP buscaCEP = new BuscaCep.WSBuscaCEP();
            buscaCEP.Execute("SIATU",
                             "SIATU.ECT.2018.",
                             cep,
                             "",
                             "",
                             0,
                             "",
                             "",
                             "",
                             "",
                             out Retorno_tipologradouro,
                             out Retorno_logradouro,
                             out Retorno_endereco,
                             out Retorno_inicio,
                             out Retorno_final,
                             out Retorno_lado,
                             out Retorno_bairro,
                             out Retorno_cidade,
                             out Retorno_estadonome,
                             out Retorno_estado,
                             out Retorno_pais,
                             out Retorno_infoadicional,
                             out Retorno_nomelocal,
                             out Retorno_codibge_municipio,
                             out Msgvarchar);

            informacao.Retorno_tipologradouro = Retorno_tipologradouro;
            informacao.Retorno_logradouro = Retorno_logradouro;
            informacao.Retorno_endereco = Retorno_endereco;
            informacao.Retorno_inicio = Retorno_inicio;
            informacao.Retorno_final = Retorno_final;
            informacao.Retorno_lado = Retorno_lado;
            informacao.Retorno_bairro = Retorno_bairro;
            informacao.Retorno_cidade = Retorno_cidade;
            informacao.Retorno_estadonome = Retorno_estadonome;
            informacao.Retorno_estado = Retorno_estado;
            informacao.Retorno_pais = Retorno_pais;
            informacao.Retorno_infoadicional = Retorno_infoadicional;
            informacao.Retorno_nomelocal = Retorno_nomelocal;
            informacao.Retorno_codibge_municipio = Retorno_codibge_municipio;
            informacao.Msgvarchar = Msgvarchar;

            return informacao;
        }

        [WebMethod]
        public RetornaPessoa InserePessoa(int pessoaTipo,
                               string cpfCnpj,
                               string nome,
                               string dataNascimento,
                               string rg,
                               string nomeMae,
                               string nomeFantasia,
                               string orgaoExpedidor,
                               string telefone,
                               string email,
                               string cep,
                               string numero,
                               string complemento)
        {

            InformacaoCEP infocep = CarregaCEP(cep);


            int id_pessoa = GravaPessoa(pessoaTipo,
                                cpfCnpj,
                                nome,
                                dataNascimento,
                                rg,
                                nomeMae,
                                nomeFantasia,
                                orgaoExpedidor,
                                telefone,
                                email,
                                cep,
                                numero,
                                complemento,
                                infocep.Retorno_bairro,
                                infocep.Retorno_logradouro,
                                infocep.Retorno_cidade,
                                infocep.Retorno_estado);


            RetornaPessoa pessoa = new RetornaPessoa();
            pessoa.IdPessoa = id_pessoa;
            pessoa.PessoaTipo = pessoaTipo;
            pessoa.Cpf_cnpj = cpfCnpj;
            pessoa.Nome = nome;
            pessoa.DataNascimento = dataNascimento;
            pessoa.Rg = rg;
            pessoa.NomeMae = nomeMae;
            pessoa.NomeFantasia = nomeFantasia;
            pessoa.OrgaoExpedidor = orgaoExpedidor;
            pessoa.Telefone = telefone;
            pessoa.Email = email;
            pessoa.Logradouro = infocep.Retorno_logradouro;
            pessoa.Bairro = infocep.Retorno_bairro;
            pessoa.Cidade = infocep.Retorno_cidade;
            pessoa.Estado = infocep.Retorno_estado;
            pessoa.Cep = cep;
            pessoa.Numero = numero;
            pessoa.Complemento = complemento;

            return pessoa;
        }

        public int GravaPessoa(int pessoaTipo,
                               string cpfCnpj,
                               string nome,
                               string dataNascimento,
                               string rg,
                               string nomeMae,
                               string nomeFantasia,
                               string orgaoExpedidor,
                               string telefone,
                               string email,
                               string cep,
                               string numero,
                               string complemento,
                               string bairro,
                               string logradouro,
                               string cidade,
                               string estado)
        {

            Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();
            ITransaction transc = ConnectionFactory.Instance().Session.GetCurrentSession().BeginTransaction();

            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                if (transc != null)
                    transc.Enlist(command);

                command.CommandText = "SIATUBLU.INSERIR_PESSOAS_SERVICE";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;

                param = command.CreateParameter();
                param.ParameterName = "P_NOME";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = nome;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "P_PESSOA_TIPO";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = pessoaTipo;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "P_EMAIL";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                if (email.Length > 0)
                    param.Value = email;
                else
                    param.Value = DBNull.Value;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "P_TELEFONE";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                if (telefone.Length > 0)
                    param.Value = telefone;
                else
                    param.Value = DBNull.Value;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "P_DATA_NASCIMENTO";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                if (dataNascimento.ToString().Length > 0)
                    param.Value = dataNascimento;
                else
                    param.Value = DBNull.Value;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "P_CPF_CNPJ";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = cpfCnpj;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "P_RG";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                if (rg.Length > 0)
                    param.Value = rg;
                else
                    param.Value = DBNull.Value;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "P_NOME_MAE";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                if (nomeMae.Length > 0)
                    param.Value = nomeMae;
                else
                    param.Value = DBNull.Value;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "P_NOME_FANTASIA";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                if (nomeFantasia.Length > 0)
                    param.Value = nomeFantasia;
                else
                    param.Value = DBNull.Value;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "P_ORGAO_EXPEDIDOR";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                if (orgaoExpedidor.Length > 0)
                    param.Value = orgaoExpedidor;
                else
                    param.Value = DBNull.Value;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "P_NUMERO";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                if (numero.Length > 0)
                    param.Value = numero;
                else
                    param.Value = DBNull.Value;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "P_COMPLEMENTO";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                if (complemento.Length > 0)
                    param.Value = complemento;
                else
                    param.Value = DBNull.Value;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "P_DESC_LOGRADOURO";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                if (logradouro.Length > 0)
                    param.Value = logradouro;
                else
                    param.Value = DBNull.Value;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "P_DESC_ESTADO";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                if (estado.Length > 0)
                    param.Value = estado;
                else
                    param.Value = DBNull.Value;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "P_DESC_MUNICIPIO";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                if (cidade.Length > 0)
                    param.Value = cidade;
                else
                    param.Value = DBNull.Value;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "P_DESC_BAIRRO";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                if (bairro.Length > 0)
                    param.Value = bairro;
                else
                    param.Value = DBNull.Value;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "P_CEP";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                if (cep.Length > 0)
                    param.Value = cep;
                else
                    param.Value = DBNull.Value;
                command.Parameters.Add(param);

                IDbDataParameter paramRet = command.CreateParameter();
                paramRet.ParameterName = "P_IDPessoa";
                paramRet.DbType = DbType.Int32;
                paramRet.Direction = ParameterDirection.Output;
                command.Parameters.Add(paramRet);

                command.ExecuteNonQuery();

                transc.Commit();

                return int.Parse(paramRet.Value.ToString());
            }
            catch (Exception ex)
            {
                transc.Rollback();
                throw;
            }
        }
    }
}