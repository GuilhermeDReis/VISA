using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace Visa.Pages.Analise.UserControls
{

    public partial class UcDadosProcesso : System.Web.UI.UserControl
    {
        public ProcessoCDL processo { get; set; }
        public TipoProcessoCDL tipoProcesso { get; set; }
        public AlvaraSanitarioCDL AlvaraSanitario { get; set; }
        public LicencaTransporteCDL LicencaTransporte { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                MostrarMensagemProcessosFiscalizacao();
                MostrarMensagemIsencao();
            }
        }

        private void MostrarMensagemIsencao()
        {
            //var licenca = LicencaTransporte == null ? Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(processo.Id) : LicencaTransporte;
            if (LicencaTransporte != null)
                informacaoIsencao.Visible = Singleton<VsAlvaraLicencaIsencaoBLL>.Instance.LicencaIsento(LicencaTransporte);

            //var alvara = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(processo.Id);
            if (AlvaraSanitario != null)
                informacaoIsencao.Visible = Singleton<VsAlvaraLicencaIsencaoBLL>.Instance.AlvaraIsento(AlvaraSanitario);
        }

        private void MostrarMensagemProcessosFiscalizacao()
        {
            var processosEmFisc = Singleton<ProcessoBLL>.Instance.RetornaProcessosEmFiscalizacaoPorPessoa(processo.IdPessoa);
            if (processosEmFisc.Count > 1)
            {
                informacaoMensagem.Visible = true;
                string msg = "<p>Existem outros processos com fiscalização pendente para este requerente:</p>";

                foreach (var item in processosEmFisc)
                    msg += string.Format(@"<p>- {0}/{1}</p>", item.Numero, item.Exercicio);

                informacaoMensagem.InnerHtml = msg;
            }

            //var alvara = AlvaraSanitario == null ? Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(processo.Id) : AlvaraSanitario;
            //var alvara = AlvaraSanitario;
            if (AlvaraSanitario != null)
            {
                var baixas = Singleton<AlvaraSanitarioBLL>.Instance.RetornaBaixaAlvaraAtivo(AlvaraSanitario.Pessoa.Id);
                if(baixas != null && baixas.Count > 0)
                {
                    informacaoMensagem.Visible = true;
                    if (baixas.Count == 1)
                        informacaoMensagem.InnerHtml += "<br/><p>Existe um processo de baixa de alvará sanitário aberto para essa pessoa.</p><p> Processo: "+ baixas[0].Processo.ToString() +" </p>";
                    else
                    {
                        informacaoMensagem.InnerHtml += "<br/><p>Existe alguns processo de baixa de alvará sanitário aberto para essa pessoa.</p><p> Processos:</p>";
                        foreach (var item in baixas)
                            informacaoMensagem.InnerHtml += "<p> "+ item.Processo.ToString() +" </p>";
                    }
                }
            }
        }

        protected void cbpDadosProcesso_Load(object sender, EventArgs e)
        {
            var proc = tipoProcesso;//Singleton<TipoProcessoBLL>.Instance.RetornaTipoProcessoPorNumeroEExercicioDoProcesso(processo.Numero, processo.Exercicio);

            rdpProcesso.HeaderText = "Processo " + processo.Numero + "/" + processo.Exercicio + " - " + (proc != null ? proc.Nome : "");
            var pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(processo.IdPessoa);
            lbRequerente.Text = "Requerente: " + pessoa.Nome;
            lbEndereco.Text = Singleton<PessoaBLL>.Instance.MontaEndereco(pessoa);
            lbDataPeticao.Text = "Data de petição: " + string.Format("{0:dd/MM/yyyy}", processo.DataAbertura);
            lbContatoReq.Text = "Contato do requerente: " + retornaContato(pessoa.Id, pessoa);
            switch (pessoa.PessoaTipo)
            {
                case 3: var pesPfCon = Singleton<PessoaPfContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                    if (!String.IsNullOrEmpty(pesPfCon.CmcContador) && Convert.ToInt32(pesPfCon.CmcContador) > 0)
                    {
                        lbContatoContador.Text = "Contato do contador: " + retornaContato(Singleton<PessoaBLL>.Instance.RetornarPessoaPorCmcSession(Convert.ToInt32(pesPfCon.CmcContador)).Id);
                    }
                    break;
                case 4: var pesPjCont = Singleton<PessoaPjContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                    if (pesPjCont.IdPessoaContador != null && pesPjCont.IdPessoaContador > 0)
                    {
                        lbContatoContador.Text = "Contato do contador: " + retornaContato(Convert.ToInt32(pesPjCont.IdPessoaContador));
                    }
                    break;
            }
        }

        public string retornaContato(int idPessoa, PessoaCDL pessoaObj = null)
        {
            string contato;
            var pessoa = pessoaObj == null ? Singleton<PessoaBLL>.Instance.SelectByKey(idPessoa) : pessoaObj;

            switch (pessoa.PessoaTipo)
            {
                case 1:
                    var pessoaPfBLL = Singleton<PessoaPfBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                    contato = pessoaPfBLL.Telefone + "/" + pessoaPfBLL.Email;
                    break;
                case 2:
                    //contato = Singleton<PessoaPjBLL>.Instance.RetornarPessoaSession(pessoa.Id).Telefone + "/" + Singleton<PessoaPjBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                    var pessoaPjBLL = Singleton<PessoaPjBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                    contato = pessoaPjBLL.Telefone + "/" + pessoaPjBLL.Email;
                    break;
                case 3:                     
                    //contato = Singleton<PessoaPfContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id).Telefone + "/" + Singleton<PessoaPfContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                    var pessoaPfContribuinteBLL = Singleton<PessoaPfContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                    contato = pessoaPfContribuinteBLL.Telefone + "/" + pessoaPfContribuinteBLL.Email;
                    break;
                case 4:                     
                    //contato = Singleton<PessoaPjContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id).Telefone + "/" + Singleton<PessoaPjContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                    var pessoaPjContribuinteBLL = Singleton<PessoaPjContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                    contato = pessoaPjContribuinteBLL.Telefone + "/" + pessoaPjContribuinteBLL.Email;
                    break;
                default: 
                    //contato = Singleton<ViPessoaTodasBLL>.Instance.RetornarPessoaSession(pessoa.Id).Telefone + "/" + Singleton<ViPessoaTodasBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                    var viPessoaTodasBLL = Singleton<ViPessoaTodasBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                    contato = viPessoaTodasBLL.Telefone + "/" + viPessoaTodasBLL.Email;
                    break;
            }

            return pessoa.Nome + " - " + contato;
        }
    }
}