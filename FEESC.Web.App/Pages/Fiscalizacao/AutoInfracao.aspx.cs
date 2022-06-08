using DevExpress.Web;
using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace Visa.Pages.Fiscalizacao
{
    public partial class AutoInfracao : System.Web.UI.Page
    {

        PessoaCDL pessoa;
        AutoInfracaoCDL autoInfracao;
        protected void Page_Load(object sender, EventArgs e)
        {
            string idPessoa = Request.Params["idPessoa"];
            string idOcorrencia = Request.Params["idOcorrencia"];
            string idAutoInfracao = Request.Params["idAuto"];
            string acao = Request.Params["acao"];

            if (!string.IsNullOrEmpty(idPessoa))
            {
                idPessoa = Singleton<ClassUCrypt>.Instance.Decrypt(idPessoa.ToString());
            }
            if (!string.IsNullOrEmpty(idOcorrencia))
            {
                idOcorrencia = Singleton<ClassUCrypt>.Instance.Decrypt(idOcorrencia.ToString());
            }
            if (!string.IsNullOrEmpty(idAutoInfracao))
            {
                idAutoInfracao = Singleton<ClassUCrypt>.Instance.Decrypt(idAutoInfracao.ToString());
            }
            if (!string.IsNullOrEmpty(acao))
            {
                acao = Singleton<ClassUCrypt>.Instance.Decrypt(acao.ToString());
            }

            if (string.IsNullOrEmpty(idAutoInfracao))
            {
                if (hiddenField.Contains("idAutoInfracao"))
                {
                    idAutoInfracao = Convert.ToString(hiddenField.Get("idAutoInfracao"));
                }
            }

            if (!string.IsNullOrEmpty(idPessoa) && !string.IsNullOrEmpty(idOcorrencia))
            {
                pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(Convert.ToInt32(idPessoa));
                txtNomePessoaPesquisada.Text = pessoa.Nome;
                txtCpfCnpj.Text = pessoa.CpfCnpj;
                txtCpfCnpj.Enabled = false;
                btnPesquisarCpfCnpj.Enabled = false;
                autoInfracao = Singleton<AutoInfracaoBLL>.Instance.RetornaAuntoInfraPorOcorren(Convert.ToInt32(idOcorrencia));
                if (autoInfracao != null && !IsPostBack)
                {
                    CarregaDadosAutoInfracao(autoInfracao);
                }
                memoObsInfra.Focus();
            }
            else if (!string.IsNullOrEmpty(idAutoInfracao))
            {
                autoInfracao = Singleton<AutoInfracaoBLL>.Instance.SelectByKey(Convert.ToInt32(idAutoInfracao));
                pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(autoInfracao.Pessoa.Id);
                txtCpfCnpj.Text = pessoa.CpfCnpj;
                txtNomePessoaPesquisada.Text = pessoa.Nome;
                if (autoInfracao != null && !IsPostBack)
                {
                    CarregaDadosAutoInfracao(autoInfracao);
                }
            }
            if (!string.IsNullOrEmpty(acao))
            {
                if (string.Equals(acao, "visualizar", StringComparison.OrdinalIgnoreCase))
                {
                    txtCpfCnpj.Enabled = false;
                    btnPesquisarCpfCnpj.Enabled = false;
                    dtInfra.Enabled = false;
                    memoEnquadramento.Enabled = false;
                    memoObsInfra.Enabled = false;
                    txtNumInfra.Enabled = false;
                    btnGravarInfra.Enabled = false;
                }
                else if (string.Equals(acao, "editar", StringComparison.OrdinalIgnoreCase))
                {
                    txtCpfCnpj.Enabled = false;
                    btnPesquisarCpfCnpj.Enabled = false;
                    dtInfra.Enabled = true;
                    memoEnquadramento.Enabled = true;
                    memoObsInfra.Enabled = true;
                    txtNumInfra.Enabled = true;
                    btnGravarInfra.Enabled = true;
                }
            }


            if (!IsPostBack)
            {
                if (autoInfracao == null)
                {
                    dtInfra.Date = DateTime.Today;
                }
                SisUsuarioCDL usuario;

                string idFiscal = Request.Params["idFiscal"];
                if (!string.IsNullOrEmpty(idFiscal))
                {
                    idFiscal = Singleton<ClassUCrypt>.Instance.Decrypt(idFiscal.ToString());
                    FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.SelectByKey(Convert.ToInt32(idFiscal));
                    usuario = Singleton<SisUsuarioBLL>.Instance.GetSisUsuario(fiscal.Usuario.Id);
                    txtNomeFiscal.Text = usuario.Nome;
                }
                else
                {
                    usuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                    bool usuarioEhFiscal = Singleton<FiscalBLL>.Instance.RetornarExisteFiscalPorIdUsuario(int.Parse(usuario.IdUsuarioSiatu));
                    if ((formLayoutInfracao.Enabled = usuarioEhFiscal))
                    {
                        txtNomeFiscal.Text = usuario.Nome;
                        string cpfCnpj = Request.Params.Get("cpfcnpj");
                        if (!string.IsNullOrWhiteSpace(cpfCnpj))
                        {
                            txtCpfCnpj.Text = cpfCnpj;
                            txtNomePessoaPesquisada.Text = BuscarPessoaPorCpfCnpjPesquisado().Nome;
                        }
                    }
                    else
                    {
                        Master.ApresentarAvisoPostback("É necessário ser um Fiscal para acessar essa tela");
                    }
                }
            }

        }

        private void CarregaDadosAutoInfracao(AutoInfracaoCDL autoInfracao)
        {
            txtNumInfra.Text = autoInfracao.NumeroInfracao.ToString();
            dtInfra.Date = autoInfracao.DataInfracao;
            memoEnquadramento.Text = autoInfracao.Enquadramento;
            memoObsInfra.Text = autoInfracao.Observacao;
        }

        protected void cbAutoInfra_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (memoObsInfra.Text.Length > 1000)
            {
                AddPropertyMsgError(cbAutoInfra, "O campo observação tem mais de 1000 caracteres.");
                e.Result = "error";
                return;
            }
            else if (memoEnquadramento.Text.Length > 1000)
            {
                AddPropertyMsgError(cbAutoInfra, "O campo enquadramento legal tem mais de 1000 caracteres.");
                e.Result = "error";
                return;
            }

            //a tela não possibilita mais a edição do auto de infração - Eduardo(09/11/2015)
            //AutoInfracaoCDL infra;
            //if (hfAutoInfra.Contains("idInfracao") && hfAutoInfra.Get("idInfracao") != null)
            //    infra = Singleton<AutoInfracaoBLL>.Instance.SelectByKey(int.Parse(hfAutoInfra.Get("idInfracao").ToString()));
            //else
            //    infra = new AutoInfracaoCDL();
            //PopularAutoInfracao(infra);

            //if (hiddenField.Contains("idAutoInfracao"))
            //{
            //    autoInfracao = Singleton<AutoInfracaoBLL>.Instance.SelectByKey(Convert.ToInt32(hiddenField.Get("idAutoInfracao")));
            //}

            autoInfracao = PopularAutoInfracao();

            ITransaction trans = Singleton<AutoInfracaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                Singleton<AutoInfracaoBLL>.Instance.InsertOrUpdate(autoInfracao);

                trans.Commit();
                e.Result = autoInfracao.Id.ToString();
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.ApresentarAvisoCallback("Ocorreu um problema ao gravar o auto de infração. Erro: " + tk.Token + ".", cbAutoInfra);
            }
        }

        private AutoInfracaoCDL PopularAutoInfracao()
        {
            //AutoInfracaoCDL infra = new AutoInfracaoCDL();
            if (autoInfracao == null)
            {
                autoInfracao = new AutoInfracaoCDL();
            }

            autoInfracao.DataInfracao = dtInfra.Date;
            autoInfracao.Enquadramento = memoEnquadramento.Text;
            autoInfracao.Pessoa = BuscarPessoaPorCpfCnpjPesquisado();

            int numeroInfracao;
            if (int.TryParse(txtNumInfra.Text, out numeroInfracao))
            {
                autoInfracao.NumeroInfracao = numeroInfracao;
            }
            else
            {
                numeroInfracao = Singleton<AutoInfracaoBLL>.Instance.RetornaProximoNumero();
                autoInfracao.Numero = numeroInfracao;
                autoInfracao.NumeroInfracao = numeroInfracao;
                autoInfracao.Exercicio = DateTime.Now.Year;
            }

            autoInfracao.Observacao = memoObsInfra.Text;
            autoInfracao.Origem = 0;
            int idUsuarioSiatu = int.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu);
            autoInfracao.Fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(idUsuarioSiatu);
            return autoInfracao;
        }

        protected void cbPesquisarPessoa_Callback(object source, CallbackEventArgs e)
        {
            ViPessoaTodasCDL pessoa = BuscarPessoaPorCpfCnpjPesquisado();
            if (pessoa == null)
            {
                AddPropertyMsgError(cbPesquisarPessoa, "Não existe uma pessoa cadastrada com esse CPF/CNPJ.");
                e.Result = "error";
            }
            else
            {
                e.Result = pessoa.Nome;
            }
        }

        private ViPessoaTodasCDL BuscarPessoaPorCpfCnpjPesquisado()
        {
            string cpfCnpj = txtCpfCnpj.Text.Replace(".", "").Replace("-", "").Replace("/", "").Replace(" ", "");
            int qtde = 0;
            return Singleton<ViPessoaTodasBLL>.Instance.SelectByCPF(cpfCnpj, out qtde);
        }

        private void AddPropertyMsgError(ASPxCallback control, string msg)
        {
            string nomeProp = "cpMensagemErro";
            if (control.JSProperties.ContainsKey(nomeProp))
            {
                control.JSProperties[nomeProp] = msg;
            }
            else
            {
                control.JSProperties.Add(nomeProp, msg);
            }
        }

    }
}