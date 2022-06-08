using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using FEESC.Model.BLL;
using FEESC.Framework;
using FEESC.Model.CDL;
using System.Collections.Generic;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.BLL.Siatu;

namespace Visa.Pages
{
    public partial class MarcaConsultaPessoa : System.Web.UI.Page
    {

        private ViPessoaFisicaSiatuCDL PessoaSessao
        {
            get
            {
                if (Session["PESSOA_SESSAO"] != null)
                    return Singleton<ViPessoaFisicaSiatuBLL>.Instance.SelectByKey(int.Parse(Session["PESSOA_SESSAO"].ToString()));
                else
                    return null;
            }
            set { Session["PESSOA_SESSAO"] = value.Id; }

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            lblErro.Text = "Selecione a pessoa e uma data para a consulta médica.";
        }

        protected void btnComfirma_Click(object sender, EventArgs e)
        {
            if (PessoaSessao != null)
            {
                if (VerificaParamentros(PessoaSessao.Id.ToString(), lookupAgConsulta.SelectedValue))
                {
                    try
                    {
                        Singleton<ConsultaMedColaboradorBLL>.Instance.InseriConsultaPessoa(int.Parse(PessoaSessao.Id.ToString()), int.Parse(lookupAgConsulta.SelectedValue));
                        lblErro.Text = "Consulta incluída com sucesso.";
                        txtCPF.Text = "";
                    }
                    catch (Exception ex)
                    {
                        lblErro.Text = ex.Message.ToString();
                    }
                }
                else
                    lblErro.Text = "SELECIONE UMA PESSOA E UMA CONSULTA MÉDICA.";
            }
            else
                lblErro.Text = "Nenhuma pessoa selecionada.";
        }

        public bool VerificaParamentros(string idPessoa, string idConsulta)
        {

            bool Retorno = true;
            try
            {
                Convert.ToInt32(idPessoa);
            }
            catch
            {
                lblErro.Text = "Selecione uma pessoa";
                Retorno = false;
            }
            try
            {
                Convert.ToInt32(idConsulta);
            }
            catch
            {
                lblErro.Text = "Selecione uma consulta";
                Retorno = false;
            }
            return Retorno;
        }

        protected void btnPessoa_Click(object sender, EventArgs e)
        {
            if (txtCPF.Text.Length == 11)
            {
                PessoaSessao = Singleton<ViPessoaFisicaSiatuBLL>.Instance.SelectByCPF(txtCPF.Text);
                if (PessoaSessao != null)
                    lblDescPessoa.Text = PessoaSessao.RazaoSocial;
            }
            else
                lblErro.Text = "CPF inválido.";
        }
    }
}
