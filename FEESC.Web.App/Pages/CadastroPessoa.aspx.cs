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
using FEESC.Model.BLL.Visa;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework.Util;
using FEESC.Model.CDL.Visa;
using System.Collections.Generic;


namespace Visa.Pages
{
    public partial class CadastroPessoa : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // DropDownListDescLograd.AppendDataBoundItems = true;
            txtErroColor(false);
        }
        protected bool CamposObrigatorios()
        {
            try
            {
                if (txtCPF.Text.Length.Equals(0))
                    throw new Exception("CPF não informado.");
                /* if (txtRG.Text.Length.Equals(0))
                     throw new Exception("RG não informado.");*/
                if (txtNome.Text.Length.Equals(0))
                    throw new Exception("Nome não informado.");
                if (DataViewLookupEstado.SelectedValue.Equals(""))
                    throw new Exception("Estado não informado.");
                if (DataViewLookupMunicipio.SelectedValue.Equals(""))
                    throw new Exception("Município não informado.");
                if ((DataViewLookupMunicipio.SelectedValue.Equals("4345")) & (DropDownListDescBairro.SelectedIndex.Equals("")))//BLUMENAU
                    throw new Exception("Bairro não informado.");
                if ((!(DataViewLookupMunicipio.SelectedValue.Equals("4345"))) & (txtDescBairro.Text.Length.Equals(0)))
                    throw new Exception("Descrição do Bairro não informada.");
                if ((DataViewLookupMunicipio.SelectedValue.Equals("4345")) & (DataViewLookupLogradouro.SelectedValue.Equals(0)))//BLUMENAU
                    throw new Exception("Logradouro não informado.");
                if ((!(DataViewLookupMunicipio.SelectedValue.Equals("4345"))) & (txtDescLogradouro.Text.Length.Equals(0)))
                    throw new Exception("Descrição do Logradouro não informada.");
                if (txtNumero.Text.Length.Equals(0))
                    throw new Exception("Número da redidência não informado.");
                if (txtCep.Text.Length.Equals(0))
                    throw new Exception("CEP não informado.");
                if (txtDataNasc.Text.Length.Equals(0))
                    throw new Exception("Data de nascimento não informada.");
                /*if (txtNomeMae.Text.Length.Equals(0))
                    throw new Exception("Nome da mãe não informado.");*/
                return true;
            }
            catch (Exception ex)
            {
                txtErroColor(true);
                lblErro.Text = ex.Message.ToString();
                return false;
            }
        }

        protected void btnSalva_Click(object sender, EventArgs e)
        {
            if (CamposObrigatorios())
            {
                try
                {
                    string Fretorno = null;
                    if (DataViewLookupMunicipio.SelectedValue != "4345")
                    {
                        DataViewLookupLogradouro.SelectedValue = "0";
                        DropDownListDescBairro.SelectedIndex = -1;
                    }
                    Singleton<ViPessoaFisicaSiatuBLL>.Instance.InseriPessoaSiatuPagina(
                        true,
                        0,
                        txtCPF.Text.ToString().Trim(),
                        txtNome.Text.ToString().Trim().ToUpper(),
                        int.Parse(DataViewLookupLogradouro.SelectedValue.ToString()),
                        txtDescLogradouro.Text.ToString().Trim().ToUpper(),
                        int.Parse(txtNumero.Text.ToString().Trim()),
                        txtComplemento.Text.ToString().Trim().ToUpper(),
                        int.Parse(DropDownListDescBairro.SelectedValue.ToString().ToUpper()),
                        int.Parse(DataViewLookupEstado.SelectedValue.ToString().ToUpper()),
                        int.Parse(DataViewLookupMunicipio.SelectedValue.ToString().ToUpper()),
                        txtFone.Text.ToString().Trim(),
                        txtEmail.Text.ToString().Trim(),
                        int.Parse(txtCep.Text.ToString().Trim()),
                        Convert.ToDateTime(txtDataNasc.Text.ToString().Trim()),
                        txtRG.Text.ToString().Trim(),
                        txtNomeMae.Text.ToString().Trim().ToUpper(),
                        txtDescBairro.Text.ToString().Trim().ToUpper(),
                        Fretorno);

                    txtErroColor(false);
                    LimpaCampos();
                    lblErro.Text = "Pessoa incluída com sucesso.";
                }
                catch (Exception ex)
                {
                    txtErroColor(true);
                    lblErro.Text = ex.Message.ToString();
                }
            }
        }

        private void txtErroColor(bool Erro)
        {
            if (Erro)
                lblErro.ForeColor = System.Drawing.Color.Red;
            else
                lblErro.ForeColor = System.Drawing.Color.CornflowerBlue;
        }

        protected void btnCancela_Click(object sender, EventArgs e)
        {
            LimpaCampos();
        }

        protected void RadioButtonList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (RadioButtonList.SelectedValue.ToString().Equals("0"))
            {
                DropDownListDescBairro.Visible = false;
                txtDescBairro.Text = "";
                txtDescBairro.Visible = true;
                lblDescBairro.Text = "Denominação do Bairro:*";
                DataViewLookupLogradouro.Visible = false;
                lblDescLogradouro.Text = "Denominação do logradouro*:";
                txtDescLogradouro.Text = "";
                txtDescLogradouro.Visible = true;
                DataViewLookupEstado.Clear();
                DataViewLookupEstado.SelectedValue = Convert.ToString(18);//SC                
                DataViewLookupMunicipio.Clear();
            }
            else
            {
                DataViewLookupEstado.Clear();
                DataViewLookupEstado.SelectedValue = Convert.ToString(18);//SC
                DataViewLookupMunicipio.SelectedValue = Convert.ToString(4345);/*BLUMENAU*/
                DropDownListDescBairro.Visible = true;
                txtDescBairro.Visible = false;
                lblDescBairro.Text = "Selecione o Bairro*:";
                DataViewLookupLogradouro.Visible = true;
                lblDescLogradouro.Text = "Selecione o logradouro*:";
                txtDescLogradouro.Visible = false;
            }
        }

        protected void DataViewLookupEstado_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        protected void DataViewLookupMunicipio_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        protected void DataViewLookupBairro_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            ValidaCPF();
        }

        protected void ValidaCPF()
        {
            if (FeescUtil.ValidaCPF(txtCPF.Text.ToString().Trim()))
                try
                {
                    IList<ViPessoaPfPjSiatuCDL> Pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByCPF(txtCPF.Text.ToString().Trim());
                    if (Pessoa != null)
                    {
                        string nomePess = "";
                        foreach (ViPessoaPfPjSiatuCDL pess in Pessoa)
                        {
                            if (nomePess.Length > 0)
                            {
                                nomePess = nomePess + "<br/>" + "*" + pess.Nome;
                            }
                            else
                                nomePess = " * " + pess.Nome;
                        }
                        txtErroColor(true);
                        btnSalva.Enabled = false;
                        lblErro.Text = string.Concat("CPF já cadastrado em nome de: ", nomePess);
                        txtCPF.Focus();
                    }
                    else
                    {
                        lblErro.Text = "";
                        btnSalva.Enabled = true;
                        txtRG.Focus();
                    }
                }
                catch (Exception ex)
                {
                    txtErroColor(true);
                    lblErro.Text = ex.Message.ToString();
                }
            else
            {
                txtErroColor(true);
                lblErro.Text = "CPF inválido";
            }
        }

        protected void txtCPF_TextChanged(object sender, EventArgs e)
        {
            ValidaCPF();
        }

        protected void LimpaCampos()
        {
            txtCPF.Text = "";
            txtNome.Text = "";
            RadioButtonList.ClearSelection();
            DropDownListDescBairro.ClearSelection();
            txtDescLogradouro.Text = "";
            txtNumero.Text = "";
            txtComplemento.Text = "";
            DataViewLookupLogradouro.Clear();
            DataViewLookupEstado.Clear();
            DataViewLookupMunicipio.Clear();
            txtFone.Text = "";
            txtEmail.Text = "";
            txtCep.Text = "";
            txtDataNasc.Text = "";
            txtRG.Text = "";
            txtNomeMae.Text = "";
            txtDescBairro.Text = "";
            lblErro.Text = "";
            txtCep.Text = "";
            lbCeps.Text = "";
        }

        protected void txtDescBairro_TextChanged(object sender, EventArgs e)
        {

        }

        protected void DropDownListDescBairro_DataBound(object sender, EventArgs e)
        {
            DropDownListDescBairro.Items.Insert(0, new ListItem("Selecione", "0"));
            BuscaCEP();
        }

        public void BuscaCEP()
        {
            string cep_lista = null;
            txtCep.Text = "";
            lbCeps.Text = "";
            int idLogradouro = 0;
            int idbairro = 0;

            if ((DataViewLookupLogradouro.SelectedValue != null) & (DataViewLookupLogradouro.SelectedValue != ""))
                idLogradouro = int.Parse(DataViewLookupLogradouro.SelectedValue);

            if ((DropDownListDescBairro.SelectedValue != null) & (DropDownListDescBairro.SelectedValue != ""))
                idbairro = int.Parse(DropDownListDescBairro.SelectedValue);

            IList ListaCep = Singleton<BairroBLL>.Instance.ListaCepLogradouro(idLogradouro, idbairro);
            if (ListaCep.Count > 0)
            {
                if (ListaCep.Count > 1)
                {
                    foreach (string cep in ListaCep)
                    {
                        cep_lista += cep.ToString() + ";";
                    }
                    lbCeps.Text = "Encontrado os seguintes CEPs: " + cep_lista;
                }
                else
                    txtCep.Text = ListaCep[0].ToString();
            }
        }

        protected void DropDownListDescBairro_SelectedIndexChanged(object sender, EventArgs e)
        {
            BuscaCEP();
        }
    }
}
