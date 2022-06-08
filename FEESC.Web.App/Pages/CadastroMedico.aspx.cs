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
using FEESC.Model.CDL;
using FEESC.Framework;
using Aquarium.Data;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using System.Collections.Generic;

namespace Visa.Pages
{
    public partial class CadastroMedico : System.Web.UI.Page
    {

        private ViPessoaPfPjSiatuCDL PessoaSessao
        {
            get
            {
                if (Session["PESSOA_SESSAO"] != null)
                    return Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(int.Parse(Session["PESSOA_SESSAO"].ToString()));
                else
                    return null;
            }
            set { Session["PESSOA_SESSAO"] = value.Id; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            lblErro.ForeColor = System.Drawing.Color.CornflowerBlue;
            lblErro.Text = "Cadastro de Clinica, Médicos, Dentistas e Veterinários.";
            if (!IsPostBack)
            {
                rbTipoMedico.SelectedIndex = 0;
            }
        }

        protected void ValidaPessoaUnica()
        {

            if (GVPessoas.Rows.Count > 1)
            {
                lblErro.ForeColor = System.Drawing.Color.Red;
                lblErro.Text = string.Concat("ERRO: ", "O CPF/CNPJ encontra-se duplicado ou Inativo. Favor solicitar regularização junto a Prefeitura de Blumenau.");
                EnabledDisabledCampos(false);
            }
            else if (GVPessoas.Rows.Count == 0)
            {
                lblErro.ForeColor = System.Drawing.Color.Red;
                lblErro.Text = string.Concat("AVISO: ", "O CPF/CNPJ não retornou nunhum cadastro Ativo da base da Prefeitura.");
                EnabledDisabledCampos(false);
                txtCRM.Text = "";
                txtRG.Text = "";
                txtFoneConsultorio.Text = "";
                txtCelular.Text = "";
                txtEmail.Text = "";
                txtHomePage.Text = "";
                txtDataEmissao.Text = "";
                rgTipo.SelectedIndex = 0;
            }
            else
            {
                lblErro.ForeColor = System.Drawing.Color.CornflowerBlue;
                lblErro.Text = "";
                EnabledDisabledCampos(true);
            }
        }

        protected void btnPessoa_Click(object sender, EventArgs e)
        {
            if (rbTipoMedico.SelectedIndex == 0)
            {
                ObjectDataSource.SelectMethod = "SelectPessaoByCPFAtivoMedico";
                ObjectDataSource.DataBind();
                GVPessoas.SelectedIndex = -1;
            }
            else
            {
                ObjectDataSource.SelectMethod = "SelectByCPF";
                ObjectDataSource.DataBind();
                GVPessoas.SelectedIndex = -1;
            }
            CarregaPessoa();
        }

        private void CarregaPessoa()
        {
            if ((txtCPF.Text.Length == 11) || (txtCPF.Text.Length == 14))
            {
                if (txtCPF.Text.Trim().Length == 14)
                {
                    DataViewLookupMedDentista.Enabled = true;
                    VisibleInstructionPJ(true);
                }
                else
                {
                    DataViewLookupMedDentista.Enabled = false;
                    VisibleInstructionPJ(false);
                }
                ValidaPessoaUnica();

            }
            else
                lblErro.Text = "CPF inválido.";
        }

        private void VisibleInstructionPJ(bool value)
        {
            Label12.Visible = value;
            Label15.Visible = value;
            Label16.Visible = value;
            lblRespTecnico.Enabled = value;
            txtCRM.Enabled = !value;
            txtDataEmissao.Enabled = !value;
            txtRG.Enabled = !value;
            Label1.Enabled = !value;
            Label2.Enabled = !value;
            Label3.Enabled = !value;
        }

        public bool validaData(string data)
        {
            if (data.Length > 0)
            {
                try
                {
                    DateTime fData = DateTime.Parse(data);
                    return true;
                }
                catch
                {
                    return false;
                }
            }
            else
                return true;
        }

        private void EnabledDisabledCampos(bool value)
        {
            btnSalva.Enabled = value;
        }

        private void LimpaCamposTela()
        {
            lookupAtivMedica.Clear();
            txtCPF.Text = "";
            txtCRM.Text = "";
            txtRG.Text = "";
            txtFoneConsultorio.Text = "";
            txtCelular.Text = "";
            txtEmail.Text = "";
            txtHomePage.Text = "";
            txtDataEmissao.Text = "";
            rgTipo.SelectedIndex = 0;
            DataViewLookupMedDentista.Clear();
        }

        protected void btnSalva_Click(object sender, EventArgs e)
        {
            if (GVPessoas.SelectedValue != null)
            {
                IList<MedicoDentistaCDL> medico = Singleton<MedicoDentistaBLL>.Instance.SelectMedicoByidPessoa(int.Parse(GVPessoas.SelectedValue.ToString()));
                if (medico == null)
                {
                    if (lookupAtivMedica.SelectedValue.ToString().Length != 0)
                    {
                        if (validaData(txtDataEmissao.Text.Trim()))
                        {
                            DateTime? data1;
                            if (txtDataEmissao.Text.Trim().Length > 0)
                                data1 = DateTime.Parse(txtDataEmissao.Text.Trim());
                            else
                                data1 = null;
                            int? idRespTec;
                            if (DataViewLookupMedDentista.SelectedValue.ToString().Length > 0)
                                idRespTec = int.Parse(DataViewLookupMedDentista.SelectedValue.ToString());
                            else
                                idRespTec = null;
                            try
                            {
                                btnSalva.Text = "Aguarde";
                                btnSalva.Enabled = false;
                                Singleton<MedicoDentistaBLL>.Instance.InserirMedico(0,
                                                            int.Parse(GVPessoas.SelectedValue.ToString()),
                                                            int.Parse(lookupAtivMedica.SelectedValue.ToString()),
                                                            txtCRM.Text.Trim(),
                                                            txtRG.Text.Trim(),
                                                            txtFoneConsultorio.Text.Trim(),
                                                            txtCelular.Text.Trim(),
                                                            txtEmail.Text.Trim(),
                                                            txtHomePage.Text.Trim(),
                                                            data1,
                                                            rgTipo.SelectedIndex,
                                                            idRespTec,
                                                            true);
                                LimpaCamposTela();
                                btnSalva.Text = "Salvar";
                                btnSalva.Enabled = true;
                                lblErro.ForeColor = System.Drawing.Color.CornflowerBlue;
                                lblErro.Text = "Médico incluído com sucesso.";
                                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Atenção!", "alert('Médico salvo com sucesso.');", true);
                            }
                            catch (Exception ex)
                            {
                                btnSalva.Text = "Salvar";
                                btnSalva.Enabled = true;
                                lblErro.ForeColor = System.Drawing.Color.Red;
                                lblErro.Text = string.Concat("ERRO: ", ex.Message.ToString());
                            }
                        }
                    }
                    else
                    {
                        lblErro.ForeColor = System.Drawing.Color.Red;
                        lblErro.Text = string.Concat("ERRO: ", "Selecione uma atividade médica.");
                    }
                }
                else
                {
                    lblErro.ForeColor = System.Drawing.Color.Red;
                    lblErro.Text = string.Concat("ERRO: ", "Pessoa  já cadastrada como médico.");
                }
            }
            else
            {
                lblErro.ForeColor = System.Drawing.Color.Red;
                lblErro.Text = string.Concat("ERRO: ", "Selecione uma pessoa.");
            }
        }

        protected void btnCancela_Click(object sender, EventArgs e)
        {
            LimpaCamposTela();
        }

        protected void GVPessoas_DataBound(object sender, EventArgs e)
        {
            CarregaPessoa();
        }

        protected void btnCancela_Click1(object sender, EventArgs e)
        {
            LimpaCamposTela();
            EnabledDisabledCampos(true);
        }


        protected void GVPessoas_SelectedIndexChanged(object sender, EventArgs e)
        {
            VerificaPessoaMedico();
        }

        private void VerificaPessoaMedico()
        {
            IList<MedicoDentistaCDL> medico = Singleton<MedicoDentistaBLL>.Instance.SelectMedicoByidPessoa(int.Parse(GVPessoas.SelectedValue.ToString()));
            if (medico != null)
            {
                lblErro.ForeColor = System.Drawing.Color.Red;
                lblErro.Text = string.Concat("ERRO: ", "Pessoa  já cadastrada como médico.");
                btnSalva.Enabled = false;
            }
            else
                btnSalva.Enabled = true;
        }

        protected void GVPessoas_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {

        }

        protected void rbTipoMedico_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        protected void rbParticular_CheckedChanged(object sender, EventArgs e)
        {
            txtCPF.Text = "";
            txtCPF.MaxLength = 14;
        }

        protected void rbRede_CheckedChanged(object sender, EventArgs e)
        {
            txtCPF.Text = "";
            txtCPF.MaxLength = 11;
        }

        protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LimpaCamposTela();
        }

    }
}
