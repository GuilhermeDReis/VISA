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
using Coolite.Ext.Web;
using FEESC.Framework.CooliteTool.MessageFactory;
using FEESC.Framework;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using System.Collections.Generic;

namespace Visa.Pages
{
    public partial class ComplementaFiscalizacao : System.Web.UI.Page
    {
        private IList<AutoIntimacaoExigenciaCDL> listaIntimExig
        {
            get { return Session["ListaExigencias"] == null ? null : (List<AutoIntimacaoExigenciaCDL>)Session["ListaExigencias"]; }
            set { Session["ListaExigencias"] = value; }
        }

        private IList<AutoIntimacaoIrregularidadeCDL> listaIrregularidade
        {
            get { return Session["ListaIrregularidade"] == null ? null : (List<AutoIntimacaoIrregularidadeCDL>)Session["ListaIrregularidade"]; }
            set { Session["ListaIrregularidade"] = value; }
        }

        private List<int> AtosExcluidos
        {
            set { ViewState["vs_atos_excluidos"] = value; }
            get
            {
                if (ViewState["vs_atos_excluidos"] == null)
                    ViewState["vs_atos_excluidos"] = new List<int>();
                return (List<int>)ViewState["vs_atos_excluidos"];

            }
        }

        private List<int> AtosAdicionados
        {
            set { ViewState["vs_atos_adicionados"] = value; }
            get
            {
                if (ViewState["vs_atos_adicionados"] == null)
                    ViewState["vs_atos_adicionados"] = new List<int>();
                return (List<int>)ViewState["vs_atos_adicionados"];

            }
        }

        private ProcessoCDL processo;
        private FiscalizacaoOcorrenciaCDL ocorrencia;
        private AvisoVerbalCDL aviso;
        private AutoIntimacaoCDL intimacao;
        private AutoInfracaoCDL infracao;

        protected void Page_Load(object sender, EventArgs e)
        {
            int i = 5;

            if (HiddenFieldIdProcesso.Value != "")
            {
                carregaAtosProcesso();
            }

            UcLookupAto.MostrarLink = false;
            UcLookupAto.ListaEntrada = Singleton<AtoBLL>.Instance.Select();
            UcLookupAto.DelegateOnSelecionar = adicionarAto;
        }

        protected void adicionarAto()
        {
            if (UcLookupAto.Selecionado > 0)
            {
                if (!AtosAdicionados.Contains(UcLookupAto.Selecionado))
                    AtosAdicionados.Add(UcLookupAto.Selecionado);

                if (AtosExcluidos.Contains(UcLookupAto.Selecionado))
                    AtosExcluidos.Remove(UcLookupAto.Selecionado);
            }

            carregaAtosProcesso();
        }

        private void carregaAtosProcesso()
        {
            ProcessoCDL processo = Singleton<ProcessoBLL>.Instance.SelectByKey(int.Parse(HiddenFieldIdProcesso.Value));
            Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.CurrentSession.Clear();
            FEESC.Model.CDL.Visa.VsFiscalizacaoCDL fisc = Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.SelectByProcesso(processo);
            if (fisc.AlvaraSanitario != null)
            {
                UcSelecaoAto.ListaEntrada = fisc.AlvaraSanitario.Atos;

                foreach (var i in AtosAdicionados)
                {
                    UcSelecaoAto.ListaEntrada.Add(Singleton<AtoBLL>.Instance.SelectByKey(i));
                }

                foreach (var i in AtosExcluidos)
                {
                    AtoCDL ato = Singleton<AtoBLL>.Instance.SelectByKey(i);
                    if (UcSelecaoAto.ListaEntrada.Contains(ato))
                        UcSelecaoAto.ListaEntrada.Remove(ato);
                }

                UcSelecaoAto.Processamento();
            }
            else if (fisc.LicencaTransporte != null)
            {
                var list = Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtosAtivos(fisc.LicencaTransporte.Id);
                UcSelecaoAto.ListaEntrada = list;
                UcSelecaoAto.Processamento();
            }
            else
            {
                tabAtos.Visible = false;
            }
        }

        private void BuscaDadosProcessos()
        {
            //StoreProcessos.DataSource = Singleton<ProcessoVigilanciaSanitariaBLL>.Instance.GetProcessosComplementacao();
            StoreProcessos.DataBind();
        }

        protected void btProximo1_Click(object sender, EventArgs e)
        {
            RowSelectionModel smProcessos = this.GridPanelProcessos.SelectionModel.Primary as RowSelectionModel;
            if (smProcessos.SelectedRows.Count == 0)
                CooliteMsg.ShowMessageAviso("Selecione um Processo");
            else
            {
                HiddenFieldIdProcesso.Value = smProcessos.SelectedRows[0].RecordID;
                MultiView1.ActiveViewIndex = 1;
                carregaAtosProcesso();
            }
        }

        private void BuscaDadosFiscalizacao(bool inicializacao)
        {
            processo = Singleton<ProcessoBLL>.Instance.SelectByKey(int.Parse(HiddenFieldIdProcesso.Value)); //505433
            FEESC.Model.CDL.Visa.VsFiscalizacaoCDL fisc = Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.SelectByProcesso(processo);
            IList<FiscalizacaoOcorrenciaCDL> listaOcor = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.SelectOcorrenciasByFiscalizacao(fisc);
            ocorrencia = listaOcor[listaOcor.Count - 1];
            aviso = Singleton<AvisoVerbalBLL>.Instance.SelectByOcorrencia(ocorrencia);
            intimacao = Singleton<AutoIntimacaoBLL>.Instance.SelectByOcorrencia(ocorrencia);
            infracao = Singleton<AutoInfracaoBLL>.Instance.SelectByOcorrencia(ocorrencia);

            if (inicializacao)
            {
                listaIntimExig = Singleton<AutoIntimacaoExigenciaBLL>.Instance.SelectByIntimacao(intimacao);
                GridExigencias.DataSource = listaIntimExig;
                GridExigencias.DataBind();

                listaIrregularidade = Singleton<AutoIntimacaoIrregularidadeBLL>.Instance.SelectByIntimacao(intimacao);
                GridView1.DataSource = listaIrregularidade;
                GridView1.DataBind();
            }

            comboStatusFiscalizacao.SelectedItem = (comboStatusFiscalizacao.Items.FindByValue(fisc.StatusFiscalizacao.ToString()));
        }

        private void AtualizaControles()
        {
            TextFieldNumProcesso.Text = processo.Numero + "/" + processo.Exercicio.ToString();
            txtOcorObservacao.Text = ocorrencia.Observacao;
            DateFieldOcorDataFiscalizacao.Value = ocorrencia.DataFiscalizacao;

            TabAvisoVerbal.Visible = true;// (aviso != null);
            DateFieldAvisoDataRetorno.Value = null;
            txtAvisoObservacao.Text = "";
            if (aviso != null)
            {
                DateFieldAvisoDataRetorno.Value = aviso.DataRetorno;
                txtAvisoObservacao.Text = aviso.Observacao;
            }

            TabIntimacao.Visible = true;// (intimacao != null);
            NumberFieldIntimacaoNumero.Text = "";
            DateFieldIntimacaoDataIntimacao.Value = null;
            DateFieldIntimacaoDataRetorno.Value = null;
            txtIntimacaoObservacao.Text = "";
            if (intimacao != null)
            {
                NumberFieldIntimacaoNumero.Number = intimacao.NumeroIntimacao;
                DateFieldIntimacaoDataIntimacao.Value = intimacao.DataIntimacao;
                DateFieldIntimacaoDataRetorno.Value = intimacao.DataRetorno;
                txtIntimacaoObservacao.Text = intimacao.Observacao;
            }

            TabInfracao.Visible = true;// (infracao != null);
            NumberFieldInfracaoNumero.Text = "";
            DateFieldInfracaoDataInfracao.Value = null;
            txtInfracaoObservacao.Text = null;
            txtEnquadramento.Text = null;
            if (infracao != null)
            {
                NumberFieldInfracaoNumero.Number = infracao.NumeroInfracao;
                DateFieldInfracaoDataInfracao.Value = infracao.DataInfracao;
                txtInfracaoObservacao.Text = infracao.Observacao;
                txtEnquadramento.Text = infracao.Enquadramento;
            }
        }

        private void AtualizaCDL()
        {
            ocorrencia.Observacao = txtOcorObservacao.Text;

            if ((aviso == null) &&
                 (!DateFieldAvisoDataRetorno.IsNull || txtAvisoObservacao.Text != ""))
                aviso = new AvisoVerbalCDL();
            if (aviso != null)
            {
                if (DateFieldAvisoDataRetorno.IsNull)
                    aviso.DataRetorno = null;
                else
                    aviso.DataRetorno = (DateTime)DateFieldAvisoDataRetorno.Value;
                aviso.Observacao = txtAvisoObservacao.Text;
            }

            if ((intimacao == null) &&
                 (NumberFieldIntimacaoNumero.Text != "" || !DateFieldIntimacaoDataIntimacao.IsNull ||
                  !DateFieldIntimacaoDataRetorno.IsNull || txtIntimacaoObservacao.Text != ""))
                intimacao = new AutoIntimacaoCDL();
            if (intimacao != null)
            {
                if (String.IsNullOrEmpty(NumberFieldIntimacaoNumero.Text))
                    NumberFieldIntimacaoNumero.Text = (Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.GeraNumeroFiscalizacao(2)).ToString();
                intimacao.NumeroIntimacao = Convert.ToInt32(NumberFieldIntimacaoNumero.Number);
                intimacao.DataIntimacao = (DateTime)DateFieldIntimacaoDataIntimacao.Value;
                if (DateFieldIntimacaoDataRetorno.IsNull)
                    intimacao.DataRetorno = null;
                else
                    intimacao.DataRetorno = (DateTime)DateFieldIntimacaoDataRetorno.Value;
                intimacao.Observacao = txtIntimacaoObservacao.Text;
            }

            if ((infracao == null) &&
                 (NumberFieldInfracaoNumero.Text != "" || !DateFieldInfracaoDataInfracao.IsNull ||
                  txtInfracaoObservacao.Text != "" || txtEnquadramento.Text != ""))
                infracao = new AutoInfracaoCDL();
            if (infracao != null)
            {
                if (String.IsNullOrEmpty(NumberFieldInfracaoNumero.Text))
                    NumberFieldInfracaoNumero.Text = (Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.GeraNumeroFiscalizacao(1)).ToString();
                infracao.NumeroInfracao = Convert.ToInt32(NumberFieldInfracaoNumero.Number);
                infracao.DataInfracao = (DateTime)DateFieldInfracaoDataInfracao.Value;
                infracao.Observacao = txtInfracaoObservacao.Text;
                infracao.Enquadramento = txtEnquadramento.Text;
            }
        }

        protected void View2_Activate(object sender, EventArgs e)
        {
            CheckboxFiscalizado.Checked = false;
            TabPanel1.ActiveTabIndex = 0;

            BuscaDadosFiscalizacao(true);
            AtualizaControles();
        }

        private bool VerificaAvisoVerbal()
        {
            bool retorno = true;
            if (aviso != null ||
                (!DateFieldAvisoDataRetorno.IsNull || txtAvisoObservacao.Text != ""))
            {
                if (String.IsNullOrEmpty(txtAvisoObservacao.Text))
                {
                    retorno = false;
                    CooliteMsg.ShowMessageAviso("Informe a observação do Aviso Verbal");
                }
            }
            return retorno;
        }

        private bool VerificaIntimacao()
        {
            bool retorno = true;
            if (intimacao != null ||
                (NumberFieldIntimacaoNumero.Text != "" || !DateFieldIntimacaoDataIntimacao.IsNull ||
                DateFieldIntimacaoDataRetorno.IsNull || txtIntimacaoObservacao.Text != ""))
            {
                if (String.IsNullOrEmpty(NumberFieldIntimacaoNumero.Text))
                {
                    NumberFieldIntimacaoNumero.Text = (Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.GeraNumeroFiscalizacao(2)).ToString();
                    // retorno = false;
                    //CooliteMsg.ShowMessageAviso("Informe o Número da Intimação");
                }
                else if (DateFieldIntimacaoDataIntimacao.IsNull)
                {
                    retorno = false;
                    CooliteMsg.ShowMessageAviso("Informe a Data da Intimação");
                }
                else if (String.IsNullOrEmpty(txtIntimacaoObservacao.Text))
                {
                    retorno = false;
                    CooliteMsg.ShowMessageAviso("Informe a observação da Intimação");
                }
                else if (GridExigencias.EditIndex != -1)
                {
                    retorno = false;
                    CooliteMsg.ShowMessageAviso("Existe uma exigência de intimação em edição");
                }
            }
            return retorno;
        }

        private bool VerificaInfracao()
        {
            bool retorno = true;
            if (infracao != null ||
                (NumberFieldInfracaoNumero.Text != "" || !DateFieldInfracaoDataInfracao.IsNull ||
                 txtInfracaoObservacao.Text != "" || txtEnquadramento.Text != ""))
            {
                if (String.IsNullOrEmpty(NumberFieldInfracaoNumero.Text))
                {
                    NumberFieldInfracaoNumero.Text = (Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.GeraNumeroFiscalizacao(1)).ToString();
                    //  retorno = false;
                    //   CooliteMsg.ShowMessageAviso("Informe o Número da Infração");
                }
                else if (DateFieldInfracaoDataInfracao.IsNull)
                {
                    retorno = false;
                    CooliteMsg.ShowMessageAviso("Informe a Data da Infração");
                }
                else if (String.IsNullOrEmpty(txtInfracaoObservacao.Text))
                {
                    retorno = false;
                    CooliteMsg.ShowMessageAviso("Informe a observação da Infração");
                }
            }
            return retorno;
        }

        protected void btSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.CurrentSession.Clear();
                BuscaDadosFiscalizacao(false);
                if (VerificaAvisoVerbal() || VerificaIntimacao() || VerificaInfracao())
                {
                    AtualizaCDL();
                    bool retorno = Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.ComplementaFiscalizacao(
                                        int.Parse(comboStatusFiscalizacao.SelectedItem.Value.ToString()),
                                        CheckboxFiscalizado.Checked, ocorrencia, aviso, intimacao, listaIntimExig, infracao, listaIrregularidade,
                                        AtosAdicionados, AtosExcluidos);
                    if (retorno)
                    {
                        CooliteMsg.ShowMessageAviso("Complementação salva com sucesso");
                        BuscaDadosProcessos();
                        MultiView1.ActiveViewIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                CooliteMsg.ShowMessageException(ex);
            }
        }

        protected void btCancelar_Click(object sender, EventArgs e)
        {
            BuscaDadosProcessos();
            MultiView1.ActiveViewIndex = 0;
        }

        protected void GridExigencias_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                foreach (AutoIntimacaoExigenciaCDL res in listaIntimExig)
                {
                    System.Web.UI.WebControls.LinkButton lkbt1 = (System.Web.UI.WebControls.LinkButton)e.Row.FindControl("LinkButtonAlterar");
                    if (lkbt1 != null)
                        lkbt1.Visible = true;
                    System.Web.UI.WebControls.LinkButton lkbt2 = (System.Web.UI.WebControls.LinkButton)e.Row.FindControl("LinkButtonExcluir");
                    if (lkbt2 != null)
                        lkbt2.Visible = true;
                }
            }
        }

        protected void GridExigencias_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            TextBox txtDescricao2 = (TextBox)GridExigencias.Rows[e.RowIndex].FindControl("txtDescricao");
            DropDownList ddlImediato2 = (DropDownList)GridExigencias.Rows[e.RowIndex].FindControl("ddlImediato");
            TextBox txtPrazo2 = (TextBox)GridExigencias.Rows[e.RowIndex].FindControl("txtPrazo");
            if (txtDescricao2.Text.Trim() == "")
            {
                CooliteMsg.ShowMessageAviso("Informe a descrição da exigência.");
                e.Cancel = true;
            }
            else if (ddlImediato2.SelectedIndex < 0)
            {
                CooliteMsg.ShowMessageAviso("Informe se o prazo da exigência é imediato.");
                e.Cancel = true;
            }
            else if (ddlImediato2.SelectedIndex == 1 && txtPrazo2.Text.Trim() == "")
            {
                CooliteMsg.ShowMessageAviso("Informe o prazo da exigência.");
                e.Cancel = true;
            }
            else
            {
                try
                {
                    Convert.ToInt32(txtPrazo2.Text);
                }
                catch
                {
                    CooliteMsg.ShowMessageAviso("Prazo em dias inválido.");
                    e.Cancel = true;
                }
            }

            if (!e.Cancel)
            {
                if (listaIntimExig[e.RowIndex].Id == -999)
                    listaIntimExig[e.RowIndex].Id = -1;
                listaIntimExig[e.RowIndex].Descricao = txtDescricao2.Text;
                if (ddlImediato2.SelectedIndex == 1)
                {
                    listaIntimExig[e.RowIndex].PrazoImediato = false;
                    listaIntimExig[e.RowIndex].PrazoDias = Convert.ToInt32(txtPrazo2.Text);
                }
                else
                {
                    listaIntimExig[e.RowIndex].PrazoImediato = true;
                    listaIntimExig[e.RowIndex].PrazoDias = 0;
                }
                GridExigencias.EditIndex = -1;
                GridExigencias.DataSource = listaIntimExig;
                GridExigencias.DataBind();
            }
        }

        protected void GridExigencias_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            listaIntimExig.RemoveAt(e.RowIndex);
            GridExigencias.DataSource = listaIntimExig;
            GridExigencias.DataBind();
        }

        protected void GridExigencias_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridExigencias.EditIndex = e.NewEditIndex;
            GridExigencias.DataSource = listaIntimExig;
            GridExigencias.DataBind();
        }

        protected void btAdd_Click(object sender, EventArgs e)
        {
            GridExigencias.EditIndex = -1;
            AutoIntimacaoExigenciaCDL exigencia = new AutoIntimacaoExigenciaCDL();
            exigencia.Id = -999;
            listaIntimExig.Add(exigencia);
            GridExigencias.EditIndex = listaIntimExig.Count - 1;
            GridExigencias.DataSource = listaIntimExig;
            GridExigencias.DataBind();
        }

        protected void GridExigencias_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            if (listaIntimExig[e.RowIndex].Id == -999) // cancela inclusão
                listaIntimExig.RemoveAt(e.RowIndex);
            GridExigencias.EditIndex = -1;
            GridExigencias.DataSource = listaIntimExig;
            GridExigencias.DataBind();
        }

        protected string GetSimNao(bool value)
        {
            if (value == true)
                return "Sim";
            else
                return "Não";
        }

        protected void ddlImediato_DataBound(object sender, EventArgs e)
        {
            if (listaIntimExig[GridExigencias.EditIndex].PrazoImediato)
                ((DropDownList)sender).SelectedIndex = 0;
            else
                ((DropDownList)sender).SelectedIndex = 1;
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            if (listaIrregularidade[e.RowIndex].Id == -999) // cancela inclusão
                listaIrregularidade.RemoveAt(e.RowIndex);
            GridView1.EditIndex = -1;
            GridView1.DataSource = listaIrregularidade;
            GridView1.DataBind();
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            listaIrregularidade.RemoveAt(e.RowIndex);
            GridView1.DataSource = listaIrregularidade;
            GridView1.DataBind();
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            GridView1.DataSource = listaIrregularidade;
            GridView1.DataBind();
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                foreach (AutoIntimacaoIrregularidadeCDL res in listaIrregularidade)
                {
                    System.Web.UI.WebControls.LinkButton lkbt1 = (System.Web.UI.WebControls.LinkButton)e.Row.FindControl("LinkButtonAlterar2");
                    if (lkbt1 != null)
                        lkbt1.Visible = true;
                    System.Web.UI.WebControls.LinkButton lkbt2 = (System.Web.UI.WebControls.LinkButton)e.Row.FindControl("LinkButtonExcluir2");
                    if (lkbt2 != null)
                        lkbt2.Visible = true;
                }
            }
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            TextBox txtDescricao2 = (TextBox)GridView1.Rows[e.RowIndex].FindControl("txtDescricao2");
            if (txtDescricao2.Text.Trim() == "")
            {
                CooliteMsg.ShowMessageAviso("Informe a descrição da irregularidade.");
                e.Cancel = true;
            }

            if (!e.Cancel)
            {
                if (listaIrregularidade[e.RowIndex].Id == -999)
                    listaIrregularidade[e.RowIndex].Id = -1;
                listaIrregularidade[e.RowIndex].Descricao = txtDescricao2.Text;
                GridView1.EditIndex = -1;
                GridView1.DataSource = listaIrregularidade;
                GridView1.DataBind();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            GridView1.EditIndex = -1;
            AutoIntimacaoIrregularidadeCDL irregularidade = new AutoIntimacaoIrregularidadeCDL();
            irregularidade.Id = -999;
            listaIrregularidade.Add(irregularidade);
            GridView1.EditIndex = listaIrregularidade.Count - 1;
            GridView1.DataSource = listaIrregularidade;
            GridView1.DataBind();
        }

        protected void btAdicionarAto_Click(object sender, EventArgs e)
        {
            UcLookupAto.MostrarPopup();
        }

        protected void btRemoverAto_Click(object sender, EventArgs e)
        {
            if (UcSelecaoAto.Selecionado > 0)
            {
                if (AtosAdicionados.Contains(UcSelecaoAto.Selecionado))
                    AtosAdicionados.Remove(UcSelecaoAto.Selecionado);

                if (!AtosExcluidos.Contains(UcSelecaoAto.Selecionado))
                    AtosExcluidos.Add(UcSelecaoAto.Selecionado);

                carregaAtosProcesso();
            }
        }
    }
}
