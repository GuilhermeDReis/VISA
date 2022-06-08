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
    [Serializable]
    public class DadosProcesso
    {
        public int NumeroProcesso { get; set; }
        public int ExercicioProcesso { get; set; }
        public int IdTipoProcesso { get; set; }
        public int IdPessoaRequerenteProcesso { get; set; }
        public string DataPeticao { get; set; }
        public int IdPessoaContador { get; set;}
        public string NomeTipoProcesso { get; set; }

        public DadosProcesso()
        {
         
        }

        public DadosProcesso(int idProcesso)
        {
            Carregar(idProcesso);
        }

        public void Carregar(int idProcesso)
        {           
            ProcessoCDL processo = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);
            this.NumeroProcesso = processo.Numero;
            this.ExercicioProcesso = processo.Exercicio;
            var tpProc = Singleton<TipoProcessoBLL>.Instance.RetornaTipoProcessoPorNumeroEExercicioDoProcesso(processo.Numero, processo.Exercicio);
            this.NomeTipoProcesso = tpProc.Nome;
            this.IdTipoProcesso = tpProc.Id;
            this.IdPessoaRequerenteProcesso = processo.IdPessoa;
            PessoaCDL requerente = Singleton<PessoaBLL>.Instance.SelectByKey(processo.IdPessoa);
            this.DataPeticao = string.Format("{0:dd/MM/yyyy}", processo.DataAbertura);

            switch (requerente.PessoaTipo)
            {
                case 3: var pesPfCon = Singleton<PessoaPfContribuinteBLL>.Instance.RetornarPessoaSession(requerente.Id);
                    if (!String.IsNullOrEmpty(pesPfCon.CmcContador) && Convert.ToInt32(pesPfCon.CmcContador) > 0)
                    {
                        this.IdPessoaContador = Singleton<PessoaBLL>.Instance.RetornarPessoaPorCmcSession(Convert.ToInt32(pesPfCon.CmcContador)).Id;
                    }
                    break;
                case 4: var pesPjCont = Singleton<PessoaPjContribuinteBLL>.Instance.RetornarPessoaSession(requerente.Id);
                    if (pesPjCont.IdPessoaContador != null && pesPjCont.IdPessoaContador > 0)
                    {
                        this.IdPessoaContador = Singleton<PessoaBLL>.Instance.SelectByKey(Convert.ToInt32(pesPjCont.IdPessoaContador)).Id;
                    }
                    break;
            }
        }

        public string RetornaEnderecoMontadoPessoa(int idPessoa)
        {
            var pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(idPessoa);
            return Singleton<PessoaBLL>.Instance.MontaEndereco(pessoa);
        }

    }

    [Serializable]
    public class ContatoPessoa
    {
        public string telefone;
        public string email;
        public string nome;

        public ContatoPessoa()
        {
         
        }

        public ContatoPessoa(int idPessoa)
        {
            Carregar(idPessoa);
        }

        public void Carregar(int idPessoa)
        {
            var pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(idPessoa);
            if (pessoa == null)
                return;

            this.nome = pessoa.Nome;
            switch (pessoa.PessoaTipo)
            {
                case 1: this.telefone = Singleton<PessoaPfBLL>.Instance.RetornarPessoaSession(pessoa.Id).Telefone;
                    this.email = Singleton<PessoaPfBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                    break;
                case 2: this.telefone = Singleton<PessoaPjBLL>.Instance.RetornarPessoaSession(pessoa.Id).Telefone;
                    this.email = Singleton<PessoaPjBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                    break;
                case 3: this.telefone = Singleton<PessoaPfContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id).Telefone;
                    this.email = Singleton<PessoaPfContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                    break;
                case 4: this.telefone = Singleton<PessoaPjContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id).Telefone;
                    this.email = Singleton<PessoaPjContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                    break;
                default: this.telefone = Singleton<ViPessoaTodasBLL>.Instance.RetornarPessoaSession(pessoa.Id).Telefone;
                    this.email = Singleton<ViPessoaTodasBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                    break;
            }
        }
    }
}