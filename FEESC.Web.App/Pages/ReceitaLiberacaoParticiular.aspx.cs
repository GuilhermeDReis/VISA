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
using FEESC.Framework.Web.Report;
using Microsoft.Reporting.WebForms;
using System.Collections.Generic;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using Coolite.Ext.Web;
using FEESC.Framework.CooliteTool.MessageFactory;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using NHibernate;

namespace Visa.Pages
{
    public partial class ReceitaLiberacaoParticiular : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            txtErroColor(false);
            lblErro.Text = "Liberação de receituário de medicações controladas.";
            if (!IsPostBack)
            {
                ListaReceitaTipo = new List<ReceitaLiberacaoTipoCDL>();
                LimparListaReceitaTipo();
            }
        }

        private List<ReceitaLiberacaoTipoCDL> ListaReceitaTipo
        {
            get { return Session["LISTA_RECEITA_LIBERADA"] == null ? null : (List<ReceitaLiberacaoTipoCDL>)Session["LISTA_RECEITA_LIBERADA"]; }
            set { Session["LISTA_RECEITA_LIBERADA"] = value; }
        }

        private ReceitaLiberacaoCDL ReceitaSessao
        {
            get
            {
                if (Session["receita_sessao"] != null)
                    return Singleton<ReceitaLiberacaoBLL>.Instance.SelectByKey(int.Parse(Session["receita_sessao"].ToString()));
                else
                    return null;
            }
            set { Session["receita_sessao"] = value.Id; }

        }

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

        protected void btnPessoa_Click(object sender, EventArgs e)
        {
            if ((txtCPF.Text.Length == 11) || (txtCPF.Text.Length == 14))
            {
                GVPessoas.DataBind();
            }
            else
            {
                txtErroColor(true);
                lblErro.Text = "CPF inválido.";
            }
        }

        private String ConfirmacaoLiberacaoExcedida
        {
            get { return (String)ViewState["Excedida"]; }
            set { ViewState["Excedida"] = value; }
        }



        protected void DDReceitaTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.Parse(DDReceitaTipo.SelectedValue.ToString()) > 0)
            {
                ReceitaTipoCDL RecTipo = Singleton<ReceitaTipoBLL>.Instance.SelectByKey(int.Parse(DDReceitaTipo.SelectedValue.ToString()));
                if (RecTipo != null)
                {
                    if (!RecTipo.Codigo.Equals("A"))
                    {
                        txtNumInicio.Text = Convert.ToString(Singleton<ReceitaLiberacaoTipoBLL>.Instance.UltimaReceitaTipo(int.Parse(DDReceitaTipo.SelectedValue)));
                        if (int.Parse(DDReceitaTipo.SelectedValue) > 0)
                            btnAdicionarReceitaTipo.Enabled = true;
                        else
                        {
                            btnAdicionarReceitaTipo.Enabled = false;
                            txtNumInicio.Text = "";
                        }
                    }
                    else
                    {
                        txtNumInicio.Text = "";
                        btnAdicionarReceitaTipo.Enabled = true;
                    }
                }
            }
            else
            {
                txtNumInicio.Text = "";
                txtNumFim.Text = "";
                btnAdicionarReceitaTipo.Enabled = false;
            }
        }

        protected void DDReceitaTipo_DataBound(object sender, EventArgs e)
        {
            DDReceitaTipo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Selecione", "0"));
        }

        protected void cbResponsavel_CheckedChanged(object sender, EventArgs e)
        {
            if (cbResponsavel.Checked == true)
                if (!DataViewLookupMedDentista.SelectedValue.Equals(""))
                    txtCPF.Text = Singleton<MedicoDentistaBLL>.Instance.SelectCPFPessoaByIDMedico(int.Parse(DataViewLookupMedDentista.SelectedValue));
                else
                {
                    txtErroColor(true);
                    lblErro.Text = "Selecione um médico.";
                }
            else
                txtCPF.Text = "";
        }

        private void txtErroColor(bool Erro)
        {
            if (Erro)
                lblErro.ForeColor = System.Drawing.Color.Red;
            else
                lblErro.ForeColor = System.Drawing.Color.CornflowerBlue;
        }

        private void Congelar(bool value)
        {
            DataViewLookupMedDentista.Enabled = value;
            HiddenField.EnableViewState = value;
            DDReceitaTipo.Enabled = value;
            cbResponsavel.Enabled = value;
            btnSalva.Enabled = value;
            btnPessoa.Enabled = value;
            GVPessoas.Enabled = value;
            GridViewTipoNot.Enabled = value;
            txtCPF.Enabled = value;
            txtNumFim.ReadOnly = !value;
            txtNumInicio.ReadOnly = !value;
            txtObs.Enabled = value;
        }

        protected void btnSalva_Click(object sender, EventArgs e)
        {
            btnSalva.Enabled = false;
            btnCancela.Text = "Novo";
            string msg = string.Empty;
            if (ValidaCampos())
            {
                ITransaction trans = Singleton<ReceitaLiberacaoBLL>.Instance.CurrentSession.BeginTransaction();

                try
                {
                    if (Singleton<ReceitaLiberacaoBLL>.Instance.HistoricoReceitas(int.Parse(DataViewLookupMedDentista.SelectedValue), ListaReceitaTipo, out msg))
                    {
                        ConfirmacaoLiberacaoExcedida = string.Empty;
                        ReceitaLiberacaoCDL pReceitaLiberada = new ReceitaLiberacaoCDL();
                        if (SalvaNotificacao(trans, out pReceitaLiberada))
                        {
                            ReceitaSessao = pReceitaLiberada;
                            CooliteMsg.ShowMessageAviso("Salvo com sucesso. Para impressão do Relatório, clique no botão Imprimir!");
                            Congelar(false);
                            ReceitaLiberacaoTipoCDL Receita = new ReceitaLiberacaoTipoCDL();
                        }
                    }
                    else
                    {
                        ConfirmacaoLiberacaoExcedida = "Confirmada a emissão  de receituários. " + msg + ". ";
                        txtObs.Text = ConfirmacaoLiberacaoExcedida + txtObs.Text;
                        CooliteMsg msgReceituario = new CooliteMsg(msg, "Aviso!", MessageBox.Button.YESNO, MessageBox.Icon.WARNING);
                        msgReceituario.AdicionaBotao("Emitir mesmo assim", "SalvaNotificacaoReceitaExcedida()", TipoBotao.Yes);
                        msgReceituario.AdicionaBotao("Não emitir", TipoBotao.No);
                        msgReceituario.ShowMessage();
                    }

                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();

                    txtErroColor(true);
                    lblErro.Text = ex.Message;
                }
            }
            else
            {
                btnSalva.Enabled = true;
            }
        }

        [AjaxMethod]
        public void SalvaNotificacaoReceitaExcedida(ITransaction trans)
        {
            try
            {
                ReceitaLiberacaoCDL pReceitaLiberada = new ReceitaLiberacaoCDL();
                if (SalvaNotificacao(trans, out pReceitaLiberada))
                {
                    ReceitaSessao = pReceitaLiberada;
                    CooliteMsg.ShowMessageAviso("Salvo com sucesso. Para impressão do Relatório, clique no botão Imprimir!");
                    Congelar(false);
                    ReceitaLiberacaoTipoCDL Receita = new ReceitaLiberacaoTipoCDL();
                    txtObs.Text = ConfirmacaoLiberacaoExcedida + txtObs.Text;
                }
            }
            finally
            {
                LimpaCampos();
            }
        }


        public bool ValidaCampos()
        {
            if (DataViewLookupMedDentista.SelectedValue.Equals(""))
            {
                txtErroColor(true);
                lblErro.Text = "Selecione um profissional de saúde.";
                return false;
            }
            else if (GVPessoas.SelectedDataKey == null)
            {
                txtErroColor(true);
                lblErro.Text = "Selecione uma pessoa que irá retirar a liberação.";
                return false;
            }
            else if (ListaReceitaTipo.Count == 0)
            {
                txtErroColor(true);
                lblErro.Text = "Adicione um tipo de receita a liberação.";
                return false;
            }

            if (rbtListEndereco.SelectedIndex == -1)
            {
                txtErroColor(true);
                lblErro.Text = "Selecione um endereço.";
                return false;
            }
            else if (Convert.ToChar(rbtListEndereco.SelectedValue).Equals('N') &&
                (String.IsNullOrEmpty(tbxComplemento.Text) || String.IsNullOrEmpty(tbxNumero.Text) || String.IsNullOrEmpty(tbxCep.Text)))
            {
                txtErroColor(true);
                lblErro.Text = "Preencha todos os dados do endereço.";
                return false;
            }

            return true;
        }

        public bool SalvaNotificacao(ITransaction trans, out ReceitaLiberacaoCDL pReceitaLiberada)
        {
            pReceitaLiberada = null;
            try
            {
                btnSalva.Text = "Aguarde..";
                btnSalva.Enabled = false;
                Singleton<ReceitaLiberacaoBLL>.Instance.InseriReceitaLiberacaoSemTransac(
                    int.Parse(DataViewLookupMedDentista.SelectedValue),
                    int.Parse(GVPessoas.SelectedDataKey.Value.ToString()),
                    ConfirmacaoLiberacaoExcedida + txtObs.Text.Trim(),
                    0,
                    ListaReceitaTipo,
                    out pReceitaLiberada);

                SalvaEndereco(trans);

                btnSalva.Text = "Salva";
                btnSalva.Enabled = true;
                txtErroColor(false);
                lblErro.Text = "Operação concluída com sucesso.";
                return true;
            }
            catch (Exception ex)
            {
                btnSalva.Text = "Salva";
                btnSalva.Enabled = true;
                txtErroColor(true);
                if (ex.InnerException != null)
                    lblErro.Text = ex.InnerException.Message.ToString();
                else
                    lblErro.Text = ex.Message.ToString();
                return false;
            }
        }

        private void SalvaEndereco(ITransaction trans)
        {
            if (Convert.ToChar(rbtListEndereco.SelectedValue).Equals('A'))
                return;

            var idMedico = Convert.ToInt32(DataViewLookupMedDentista.SelectedValue);
            var pessoa = Singleton<MedicoDentistaBLL>.Instance.RetornaPessoaPorIdMedico(idMedico);
            var medico = Singleton<MedicoDentistaBLL>.Instance.SelectByKey(idMedico);

            Singleton<VsEnderecoConsultorioMedicoBLL>.Instance.InativarEnderecosPorIdMedicoDentista(medico.Id, trans);

            EnderecoCDL endereco = null;

            if (Convert.ToChar(rbtListEndereco.SelectedValue).Equals('N'))
            {
                endereco = new EnderecoCDL();

                endereco.Complemento = tbxComplemento.Text;
                endereco.Cep = tbxCep.Text;
                endereco.Numero = tbxNumero.Text;
                endereco.Bairro = Singleton<BairroBLL>.Instance.SelectByKey(Convert.ToInt32(listBairros.SelectedValue));
                endereco.Logradouro = Singleton<LogradouroBLL>.Instance.SelectByKey(Convert.ToInt32(listLogradouros.SelectedValue));
                endereco.Municipio = Singleton<MunicipioBLL>.Instance.RetornaMunicipioPorCodigo(4202404);
                endereco.Estado = Singleton<EstadoBLL>.Instance.RetornaEstadoPorSigla("SC");
                endereco.DescBairro = endereco.Bairro.Descricao;
                endereco.DescLogradouro = endereco.Logradouro.Descricao;
                endereco.DescMunicipio = endereco.Municipio.Descricao;

                Singleton<EnderecoBLL>.Instance.Insert(endereco);
            }
            else if (Convert.ToChar(rbtListEndereco.SelectedValue).Equals('F'))
            {
                endereco = pessoa.EnderecoFisico;
            }

            var enderecoConsultorio = new VsEnderecoConsultorioMedicoCDL();

            enderecoConsultorio.Ativo = true;
            enderecoConsultorio.DataCadastro = DateTime.Now;
            enderecoConsultorio.Endereco = endereco.Id;
            enderecoConsultorio.MedicoDentista = medico.Id;

            Singleton<VsEnderecoConsultorioMedicoBLL>.Instance.Insert(enderecoConsultorio);
        }

        private bool validaNumeracao(string numInicio, string numFim)
        {
            bool fRetorno = true;
            try
            {
                int.Parse(numInicio);
            }
            catch
            {
                fRetorno = false;
                txtErroColor(true);
                lblErro.Text = "Número inicial inválido.";
            }
            try
            {
                int.Parse(numFim);
            }
            catch
            {
                fRetorno = false;
                txtErroColor(true);
                lblErro.Text = "Número final inválido.";
            }
            if (!fRetorno)
                System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Atenção", "alert('" + lblErro.Text.ToString() + "');", true);
            return fRetorno;
        }

        private void LimpaCampos()
        {
            DataViewLookupMedDentista.Clear();
            HiddenField.Value = "0";
            txtCPF.Text = "";
            DDReceitaTipo.SelectedIndex = 0;
            txtNumInicio.Text = "";
            txtNumFim.Text = "";
            txtObs.Text = "";
            lbDescricao.Text = "";
            cbResponsavel.Checked = false;
            tbxCep.Text = "";
            tbxComplemento.Text = "";
            tbxNumero.Text = "";
            listBairros.SelectedIndex = 0;
            listLogradouros.SelectedIndex = 0;
            LimparListaReceitaTipo();
        }

        private void LimparListaReceitaTipo()
        {
            ListaReceitaTipo.Clear();
            GridViewTipoNot.DataSource = ListaReceitaTipo;
            GridViewTipoNot.DataBind();
        }

        protected void btnCancela_Click(object sender, EventArgs e)
        {
            btnSalva.Enabled = true;
            btnCancela.Text = "Cancelar";
            if (DataViewLookupMedDentista.DataValueField != "")
            {
                Congelar(true);
            }
            LimpaCampos();
        }



        protected void DataViewLookupMedDentista_SelectedValueChanged(object sender, EventArgs e)
        {
            lbDescricao.Text = "";
            if (!DataViewLookupMedDentista.SelectedValue.Equals(""))
            {
                btnSalva.Enabled = true;
                MedicoDentistaCDL medico = Singleton<MedicoDentistaBLL>.Instance.SelectByKey(int.Parse(DataViewLookupMedDentista.SelectedValue.ToString()));

                //IList<AlvaraSanitarioCDL> alvaras = Singleton<ReceitaLiberacaoBLL>.Instance.VerificaSeRequerenteEhRTAlvaraSanitarioPF(medico.PfPjSiatu.CpfCnpj);
                //if (alvaras.Count > 0)
                //{
                //    foreach (AlvaraSanitarioCDL alvara in alvaras)
                //    {
                //        if (alvara.DataValidade < DateTime.Now)
                //        {
                //            CooliteMsg.ShowMessageAviso("O alvará está vencido. Favor solicitar regularização.");
                //        }
                //        else if (alvara.DataValidade == null)
                //        {
                //            CooliteMsg.ShowMessageAviso("O alvará está sem data de validade.");
                //        }
                //    }
                //    return;
                //}


                if ((medico.PfPjSiatu.CpfCnpj != null) && (medico.PfPjSiatu.Cmc != null))
                    lbDescricao.Text = "CPF/CNPJ: " + medico.PfPjSiatu.CpfCnpj.ToString() + "  CMC: " + medico.PfPjSiatu.Cmc.ToString();
                else if ((medico.PfPjSiatu.CpfCnpj != null) && (medico.PfPjSiatu.Cmc == null))
                    lbDescricao.Text = "CPF/CNPJ: " + medico.PfPjSiatu.CpfCnpj.ToString();
                else if ((medico.PfPjSiatu.CpfCnpj == null) && (medico.PfPjSiatu.Cmc != null))
                    lbDescricao.Text = "CMC: " + medico.PfPjSiatu.Cmc.ToString();


                /*if (medico.PfPjSiatu.SituacaoAlvara == "ATIVO/NORMAL")
                    HiddenField.Value = medico.PfPjSiatu.IdPessoa.ToString();
                else
                {
                    DataViewLookupMedDentista.SelectedValue = string.Empty;
                    HiddenField.Value = string.Empty;
                    btnSalva.Enabled = true;
                    if (String.IsNullOrEmpty(medico.PfPjSiatu.SituacaoAlvara))
                        CooliteMsg.ShowMessageAviso("Não foi possível localizar o alvará de localização. Favor, consultar a Praça do Cidadão");
                    else
                        CooliteMsg.ShowMessageAviso("O alvará de localização encontra-se na situação:" + medico.PfPjSiatu.SituacaoAlvara + ". Favor providenciar a regularização.");//Não será possível realizar a emissão do receituário.
                }*/

                HiddenField.Value = medico.PfPjSiatu.IdPessoa.ToString();

                gvAlvaraSanitario.DataBind();

                /*PROCEDIMENTO PARA IMPEDIR A LIBERAÇÃO DE RECEITAS SE O ALVARA SANITARIO
                 ESTIVER VENCIDO, NO INICIO NAO SERÁ REALIZADA ESSA VALIDAÇÃO
                */
                if (gvAlvaraSanitario.Rows.Count > 0)
                {
                    gvAlvaraSanitario.SelectedIndex = 0;
                    AlvaraSanitarioCDL alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(gvAlvaraSanitario.SelectedValue);
                    if ((alv.SituacaoAlvaraSanitario() != "EM PROCESSO") && (alv.SituacaoAlvaraSanitario() != "ALVARÁ NORMAL"))
                    {
                        txtErroColor(true);
                        lblErro.Text = alv.SituacaoAlvaraSanitario() + ". Favor providenciar a regularização.";
                        btnSalva.Enabled = true;
                    }
                    else
                        btnSalva.Enabled = true;
                }
                else if (medico.PfPjSiatu.CpfCnpj == "07.821.223/0001-69")
                {
                    //"ajuste fino" para fundo municipal de saúde
                    btnSalva.Enabled = true;
                }
                else
                {
                    txtErroColor(true);
                    lblErro.Text = "O requerente não possui alvará sanitário, favor solicitar regularização.";
                    btnSalva.Enabled = true;
                }
            }
        }


        protected void GridViewTipoNot_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            RemoveItensLista(e);
        }

        private void RemoveItensLista(GridViewDeleteEventArgs e)
        {
            ListaReceitaTipo.RemoveAt(e.RowIndex);
            GridViewTipoNot.DataSource = ListaReceitaTipo;
            GridViewTipoNot.DataBind();
        }

        protected void btnAdicionarReceitaTipo_Click(object sender, EventArgs e)
        {
            GetNumReceitaTipo();
        }

        private void GetNumReceitaTipo()
        {
            if (!DDReceitaTipo.SelectedValue.Equals(""))
            {
                bool continua = true;
                ReceitaLiberacaoTipoCDL receita = new ReceitaLiberacaoTipoCDL();
                receita.ReceitaTipo = Singleton<ReceitaTipoBLL>.Instance.SelectByKey(int.Parse(DDReceitaTipo.SelectedValue.ToString()));
                foreach (ReceitaLiberacaoTipoCDL Tipo in ListaReceitaTipo)
                {
                    if (Tipo.ReceitaTipo.Equals(receita.ReceitaTipo) && receita.ReceitaTipo.Codigo != "A")
                    {
                        lblErro.Text = "Receita já adicionada a lista.";
                        System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Atenção", "alert('Tipo de Receita já adicionada a lista');", true);
                        continua = false;
                        DDReceitaTipo.SelectedIndex = 0;
                        txtNumFim.Text = "";
                        txtNumInicio.Text = "";
                    }
                    else if (receita.ReceitaTipo.Codigo == "A")
                    {
                        if (ListaReceitaTipo != null)
                        {
                            int cont = 0;
                            foreach (ReceitaLiberacaoTipoCDL list in ListaReceitaTipo)
                            {
                                if (list.ReceitaTipo.Codigo == "A")
                                    cont++;
                            }
                            //LIBERADO PARA LIBERARA QTAS RECEITAS QUISEREM DO TIPO A
                            if (cont >= 999)
                            {
                                lblErro.Text = "Receita já foram adicionadas 3 Receitas do Tipo A";
                                System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Atenção", "alert('Excedeu a quantidade Tipo de Receita do Tipo A');", true);
                                continua = false;
                                DDReceitaTipo.SelectedIndex = 0;
                                txtNumFim.Text = "";
                                txtNumInicio.Text = "";
                            }
                        }
                    }
                }
                if (continua && validaNumeracao(txtNumInicio.Text, txtNumFim.Text))
                {
                    receita.NumInicio = int.Parse(txtNumInicio.Text.ToString());
                    receita.NumFinal = ((receita.NumInicio + int.Parse(txtNumFim.Text.ToString())) - 1);
                    ListaReceitaTipo.Add(receita);
                    GridViewTipoNot.DataSource = ListaReceitaTipo;
                    GridViewTipoNot.DataBind();
                    DDReceitaTipo.SelectedIndex = 0;
                    txtNumFim.Text = "";
                    txtNumInicio.Text = "";
                }
            }
        }

        protected void btnImprimir_Click(object sender, EventArgs e)
        {
            if (ReceitaSessao != null)
                Response.Redirect(string.Format("~/Pages/Relatorio/Receituarios/ReceitaLiberacaoSegundaVia.aspx?ID={0}", ReceitaSessao.Id));
        }

        protected void GVPessoas_SelectedIndexChanged(object sender, EventArgs e)
        {
            /* Não Há necessidade de validar o alvará desta pessoa.
            btnSalva.Enabled = true;
            if (GVPessoas.SelectedValue != null)
            {
                ViPessoaPfPjSiatuCDL pess = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(Convert.ToInt32(GVPessoas.SelectedValue));
                if (pess.SituacaoAlvara != "ATIVO/NORMAL")
                {
                    btnSalva.Enabled = false;
                    if (String.IsNullOrEmpty(pess.SituacaoAlvara))
                        CooliteMsg.ShowMessageAviso("Não foi possível localizar o alvará de localização. Favor, consultar a Praça do Cidadão");
                    else
                        CooliteMsg.ShowMessageAviso("O alvará de localização encontra-se na situação:" + pess.SituacaoAlvara + ". Não será possível realizar a emissão do receituário.");
                }
            }
            */

            rbtListEndereco.DataBind();
        }

        protected void rbtListEndereco_DataBound(object sender, EventArgs e)
        {
            if (DataViewLookupMedDentista.SelectedValue == null)
                return;

            var idMedico = Convert.ToInt32(DataViewLookupMedDentista.SelectedValue);
            var pessoa = Singleton<MedicoDentistaBLL>.Instance.RetornaPessoaPorIdMedico(idMedico);
            var medico = Singleton<MedicoDentistaBLL>.Instance.SelectByKey(idMedico);

            rbtListEndereco.Items.Clear();

            if (pessoa != null && medico != null)
            {
                if (pessoa.EnderecoFisico != null)//TEM QUE VERIFICAR SE TEM A POSSIBILIDADE DE O ENDERECO FISICO VIR NULO
                    rbtListEndereco.Items.Add(
                        new System.Web.UI.WebControls.ListItem()
                        {
                            Text = pessoa.EnderecoFisico.RetornaEnderecoCompleto(),
                            Value = "F"//Endereço físico
                        });

                var enderecoAtualConsultorioMedico = Singleton<VsEnderecoConsultorioMedicoBLL>.Instance.RetornaEnderecoPorIdMedicoDentista(medico.Id);

                if (enderecoAtualConsultorioMedico != null)
                    rbtListEndereco.Items.Add(
                        new System.Web.UI.WebControls.ListItem()
                        {
                            Text = enderecoAtualConsultorioMedico.RetornaEnderecoCompleto(),
                            Value = "A",//Endereço atual
                            Selected = true
                        });

                rbtListEndereco.Items.Add(
                        new System.Web.UI.WebControls.ListItem()
                        {
                            Text = "Cadastrar novo endereço para o consultório",
                            Value = "N"//Novo endereço
                        });

            }
        }

        protected void rbtListEndereco_SelectedIndexChanged(object sender, EventArgs e)
        {
            var valorItemSelecionado = Convert.ToChar(rbtListEndereco.SelectedValue);

            if (valorItemSelecionado.Equals('N'))
                Panel1.Style.Remove("display");
            else
                Panel1.Style.Add("display", "none");
        }
    }
}


