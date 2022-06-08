using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Componentes.Log.Token;
using FEESC.Model.CDL.Visa;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using UCrypt.vb.ClassUCrypt;

namespace Visa.Pages.Autos
{
    public partial class AvisoVerbal : System.Web.UI.Page
    {

        PessoaCDL pessoa;
        SisUsuarioCDL user;
        AvisoVerbalCDL avisoVerbal;

        protected void Page_Load(object sender, EventArgs e)
        {
            string idPessoa = Request.Params["idPessoa"];
            string idOcorrencia = Request.Params["idOcorrencia"];
            string idAvisoVerbal = Request.Params["idAuto"];
            string acao = Request.Params["acao"];

            if (!string.IsNullOrEmpty(idPessoa))
            {
                idPessoa = Singleton<ClassUCrypt>.Instance.Decrypt(idPessoa.ToString());
            }
            if (!string.IsNullOrEmpty(idOcorrencia))
            {
                idOcorrencia = Singleton<ClassUCrypt>.Instance.Decrypt(idOcorrencia.ToString());
            }
            if (!string.IsNullOrEmpty(idAvisoVerbal))
            {
                idAvisoVerbal = Singleton<ClassUCrypt>.Instance.Decrypt(idAvisoVerbal.ToString());
            }
            if (!string.IsNullOrEmpty(acao))
            {
                acao = Singleton<ClassUCrypt>.Instance.Decrypt(acao.ToString());
            }

            if (!string.IsNullOrEmpty(idPessoa) && !string.IsNullOrEmpty(idOcorrencia))
            {
                pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(Convert.ToInt32(idPessoa));
                tbPessoaSelecionada.Text = pessoa.Nome;
                tbCpfPessoa.Text = pessoa.CpfCnpj;
                tbCpfPessoa.Enabled = false;
                pesquisarPessoa.Enabled = false;
                FiscalizacaoOcorrenciaCDL ocorrencia = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.SelectByKey(Convert.ToInt32(idOcorrencia));
                avisoVerbal = Singleton<AvisoVerbalBLL>.Instance.SelectByOcorrencia(ocorrencia);
                if (avisoVerbal != null && !IsPostBack)
                {
                    DataRetorno.Date = avisoVerbal.DataRetorno.Value;
                    memoAvisoVerbal.Text = avisoVerbal.Observacao;
                }
                memoAvisoVerbal.Focus();
            }
            else if (!string.IsNullOrEmpty(idAvisoVerbal))
            {
                avisoVerbal = Singleton<AvisoVerbalBLL>.Instance.SelectByKey(Convert.ToInt32(idAvisoVerbal));
                pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(avisoVerbal.Pessoa.Id);
                tbCpfPessoa.Text = pessoa.CpfCnpj;
                tbPessoaSelecionada.Text = pessoa.Nome;
                DataRetorno.Date = avisoVerbal.DataRetorno.Value;
                memoAvisoVerbal.Text = avisoVerbal.Observacao;
            }

            if (string.Equals(acao, "visualizar", StringComparison.OrdinalIgnoreCase))
            {
                pesquisarPessoa.Enabled = false;
                btnGravarAviso.Enabled = false;
                DataRetorno.Enabled = false;
                tbCpfPessoa.Enabled = false;
                memoAvisoVerbal.Enabled = false;
            }
            else if (string.Equals(acao, "editar", StringComparison.OrdinalIgnoreCase))
            {
                pesquisarPessoa.ClientVisible = false;
                btnGravarAviso.ClientVisible = true;
                DataRetorno.Enabled = true;
                tbCpfPessoa.Enabled = false;
                memoAvisoVerbal.Enabled = true;
            }
            else
            {
                pesquisarPessoa.ClientVisible = true;
                btnGravarAviso.ClientVisible = true;
                DataRetorno.Enabled = true;
                tbCpfPessoa.Enabled = true;
                memoAvisoVerbal.Enabled = true;
                tbCpfPessoa.Focus();
            }
        }

        protected void tbUsuarioLogado_Load(object sender, EventArgs e)
        {
            string idFiscal = Request.Params["idFiscal"];
            if (!string.IsNullOrEmpty(idFiscal))
            {
                idFiscal = Singleton<ClassUCrypt>.Instance.Decrypt(idFiscal.ToString());
                FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.SelectByKey(Convert.ToInt32(idFiscal));
                user = Singleton<SisUsuarioBLL>.Instance.GetSisUsuario(fiscal.Usuario.Id);
                tbNomeFiscal.Text = user.Nome;
            }
            else
            {
                user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                tbNomeFiscal.Text = user.Nome;
            }
        }

        protected void cbpAvisoVerbal_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            if (pessoa == null)
            {
                string cpfCnpj;
                if (!string.IsNullOrEmpty(tbCpfPessoa.Text))
                {
                    cpfCnpj = tbCpfPessoa.Text;
                    cpfCnpj = cpfCnpj.Replace(".", "");
                    cpfCnpj = cpfCnpj.Replace("/", "");
                    cpfCnpj = cpfCnpj.Replace("-", "");
                    pessoa = Singleton<PessoaBLL>.Instance.RetornaPessoaCpf_Cnpj(cpfCnpj);
                }
                else
                {
                    cbpAvisoVerbal.JSProperties.Add("cpSucesso", "erro");
                    cbpAvisoVerbal.JSProperties.Add("cpMensagem", "Informe um CPF/CNPJ.");
                    return;
                }
            }
            if (e.Parameter.Equals("pesquisarPessoa"))
            {
                if (pessoa == null)
                {
                    cbpAvisoVerbal.JSProperties.Add("cpSucesso", "info");
                    cbpAvisoVerbal.JSProperties.Add("cpMensagem", "O CPF/CNPJ não está cadastrado.");
                    return;
                }
                else
                {
                    tbPessoaSelecionada.Text = pessoa.Nome;
                    cbpAvisoVerbal.JSProperties.Add("cpSucesso", "");
                }
                return;
            }
            ITransaction trans = Singleton<AvisoVerbalBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                if (avisoVerbal == null)
                {
                    avisoVerbal = new AvisoVerbalCDL();
                }
                avisoVerbal.Observacao = memoAvisoVerbal.Text;
                avisoVerbal.DataRetorno = DataRetorno.Date;
                avisoVerbal.Pessoa = Singleton<ViPessoaTodasBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                avisoVerbal.Fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));
                Singleton<AvisoVerbalBLL>.Instance.InsertOrUpdate(avisoVerbal);
                trans.Commit();
                cbpAvisoVerbal.JSProperties.Add("cpSucesso", "sucesso");
                cbpAvisoVerbal.JSProperties.Add("cpMensagem", "O Aviso Verbal foi salvo com sucesso!");
            }
            catch (Exception ex)
            {
                trans.Rollback();
                LogToken token = Global.Log(ex);
                cbpAvisoVerbal.JSProperties.Add("cpSucesso", "erro");
                cbpAvisoVerbal.JSProperties.Add("cpMensagem", "Ocorreu um erro ao salvar o Aviso Verbal! Erro: " + token.ToString());
            }
            tbCpfPessoa.Text = "";
            tbPessoaSelecionada.Text = "";
            DataRetorno.Text = "";
            memoAvisoVerbal.Text = "";
            tbCpfPessoa.Enabled = true;
            pesquisarPessoa.Enabled = true;
            tbCpfPessoa.Focus();
        }
    }
}