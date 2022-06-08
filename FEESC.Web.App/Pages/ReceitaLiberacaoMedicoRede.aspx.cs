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

namespace Visa.Pages
{
    public partial class ReceitaLiberacaoMedicoRede : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            txtErroColor(false);
            lblErro.Text = "Liberação de receituário de medicações controladas.";
            if (!IsPostBack)
                LimparListaReceitaTipo();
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

        private List<ReceitaLiberacaoTipoCDL> ListaReceitaTipo
        {
            get
            {
                if (Session["LISTA_RECEITA_LIBERADA"] == null)
                    Session["LISTA_RECEITA_LIBERADA"] = new List<ReceitaLiberacaoTipoCDL>();
                return (List<ReceitaLiberacaoTipoCDL>)Session["LISTA_RECEITA_LIBERADA"];
            }
            set { Session["LISTA_RECEITA_LIBERADA"] = value; }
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

        protected void DDReceitaTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            /* PARA REDE PUBLICA DEVE-SE INFORMAR NUM INICIO E NUM FIM
             * txtNumInicio.Text = Convert.ToString(Singleton<ReceitaLiberacaoBLL>.Instance.UltimaReceitaTipoRede(int.Parse(DDReceitaTipo.SelectedValue)));
             */
            if (int.Parse(DDReceitaTipo.SelectedValue) > 0)
                btnAdicionarReceitaTipo.Enabled = true;
            else
            {
                btnAdicionarReceitaTipo.Enabled = false;
                txtNumInicio.Text = "";
            }
        }

        protected void DDReceitaTipo_DataBound(object sender, EventArgs e)
        {
            DDReceitaTipo.Items.Insert(0, new ListItem("Selecione", "0"));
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

        protected void btnSalva_Click(object sender, EventArgs e)
        {
            if (ValidaCampos())
            {
                ReceitaLiberacaoCDL pReceitaLiberada = new ReceitaLiberacaoCDL();
                if (SalvaNotificacao(out pReceitaLiberada))
                {
                    ReceitaSessao = pReceitaLiberada;
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Atenção!", "alert('Salvo com sucesso. Para impressão do Relatório, clique no botão Imprimir!');", true);
                    Congelar(false);
                    ReceitaLiberacaoTipoCDL Receita = new ReceitaLiberacaoTipoCDL();
                }
            }

        }

        private void Congelar(bool value)
        {
            DataViewLookupMedDentista.Enabled = value;
            dvlPostoSaude.Enabled = value;
            DDReceitaTipo.Enabled = value;
            cbResponsavel.Enabled = value;
            btnSalva.Enabled = value;
            btnPessoa.Enabled = value;
            btnAdicionarReceitaTipo.Enabled = value;
            GVPessoas.Enabled = value;
            GridViewTipoNot.Enabled = value;
            txtCPF.Enabled = value;
            txtNumFim.ReadOnly = !value;
            txtNumInicio.ReadOnly = !value;
            txtObs.Enabled = value;
        }

        public bool HitoricoLiberacoes()
        {
            string msgRetorno = string.Empty;
            if (validaNumeracao(txtNumInicio.Text, txtNumFim.Text))
            {
                try
                {
                    if (Singleton<ReceitaLiberacaoBLL>.Instance.HistoricoReceitas(
                        int.Parse(DataViewLookupMedDentista.SelectedValue),
                        ListaReceitaTipo, out msgRetorno))
                        return true;
                    else
                        return false;
                }
                catch (Exception ex)
                {
                    string erro = ex.Message;
                    txtErroColor(true);
                    lblErro.Text = erro;
                    return false;
                }
            }
            else
                return false;
        }

        public bool ValidaCampos()
        {
            if (dvlPostoSaude.SelectedValue.Equals(""))
            {
                txtErroColor(true);
                lblErro.Text = "Selecione um posto de saúde.";
                return false;
            }
            else if (DataViewLookupMedDentista.SelectedValue.Equals(""))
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
            else
                return true;
        }

        public bool SalvaNotificacao(out ReceitaLiberacaoCDL pReceitaLiberada)
        {
            pReceitaLiberada = null;
            try
            {
                btnSalva.Text = "Aguarde..";
                btnSalva.Enabled = false;
                Singleton<ReceitaLiberacaoBLL>.Instance.InseriReceitaLiberacao(
                    int.Parse(DataViewLookupMedDentista.SelectedValue),
                    int.Parse(GVPessoas.SelectedDataKey.Value.ToString()),
                    txtObs.Text.Trim(),
                    int.Parse(dvlPostoSaude.SelectedValue.ToString()),
                    ListaReceitaTipo,
                    out pReceitaLiberada);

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

        private void CriaRelatorio(ReceitaLiberacaoCDL ReceitaLiberada)
        {
            ResponseReport Relatorio = CriaRelatorio("~/Reports/LIBERACAO_NOTIFICACAO_REDE.rdlc");
            ReportParameter[] RptParameters = SetParameters();
            SetDataSouce(ReceitaLiberada, Relatorio);
            Relatorio.Render(ResponseReport.ReportFormat.PDF, RptParameters);
            LimpaCampos();
        }

        private void LimpaCampos()
        {
            DataViewLookupMedDentista.Clear();
            txtCPF.Text = "";
            DDReceitaTipo.SelectedIndex = 0;
            txtNumInicio.Text = "";
            txtNumFim.Text = "";
            txtObs.Text = "";
            cbResponsavel.Checked = false;
            dvlPostoSaude.Clear();
            LimparListaReceitaTipo();
        }

        private static void SetDataSouce(ReceitaLiberacaoCDL ReceitaLiberada, ResponseReport Relatorio)
        {
            Relatorio.Report.DataSources.Clear();
            ReportDataSource ds = new ReportDataSource();
            ReportDataSource dsTipo = new ReportDataSource();
            List<ReceitaLiberacaoCDL> listaReceita = new List<ReceitaLiberacaoCDL>();
            listaReceita.Add(ReceitaLiberada);
            ds.Name = "ReceitaLiberacaoCDL";
            ds.Value = listaReceita;
            dsTipo.Name = "ReceitaLiberacaoTipoCDL";
            List<ReceitaLiberacaoTipoCDL> receita = new List<ReceitaLiberacaoTipoCDL>();
            int i = 0;
            foreach (ReceitaLiberacaoTipoCDL receitaTipo in listaReceita[0].LiberacaoTipo)
            {
                if (receitaTipo.ReceitaTipo.Codigo == "A" && listaReceita[0].LiberacaoTipo.Count == 1)
                {
                    receita.Add(listaReceita[0].LiberacaoTipo[i]);
                    i++;
                }
                else if (receitaTipo.ReceitaTipo.Codigo != "A")
                {
                    receita.Add(listaReceita[0].LiberacaoTipo[i]);
                    i++;
                }
                else
                    i++;
            }
            dsTipo.Value = receita;
            Relatorio.Report.DataSources.Add(ds);
            Relatorio.Report.DataSources.Add(dsTipo);
        }

        protected ReportParameter[] SetParameters()
        {
            ReceitaLiberacaoCDL ReceitaLiberada = Singleton<ReceitaLiberacaoBLL>.Instance.SelectByKey(ReceitaSessao.Id);
            string nomePosto, Especialidade, rotuloPosto = "";

            if (ReceitaLiberada.PessoaPostoSaude == null)
            {
                nomePosto = "";
                rotuloPosto = "";
            }
            else
            {
                nomePosto = ReceitaLiberada.PessoaPostoSaude.Nome;
                rotuloPosto = "Posto:";
            }

            if (ReceitaLiberada.MedicoDentista.AtivMedica == null)
                Especialidade = "";
            else
                Especialidade = ReceitaLiberada.MedicoDentista.AtivMedica.Descricao;


            ReportParameter[] RptParameters = new ReportParameter[4];
            SisUsuarioCDL usuariologado = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            RptParameters[0] = new ReportParameter("USUARIO_LOGADO", usuariologado.Nome);
            RptParameters[1] = new ReportParameter("NOMEPOSTO", nomePosto);
            RptParameters[2] = new ReportParameter("ROTULOPOSTO", rotuloPosto);
            RptParameters[3] = new ReportParameter("ESPECIALIDADE", Especialidade);
            return RptParameters;
        }

        private static ResponseReport CriaRelatorio(string pRelatorio)
        {
            ResponseReport Relatorio = new ResponseReport(pRelatorio);
            return Relatorio;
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
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Atenção", "alert('" + lblErro.Text.ToString() + "');", true);
            return fRetorno;
        }

        private void LimparListaReceitaTipo()
        {
            ListaReceitaTipo.Clear();
            GridViewTipoNot.DataSource = new List<ReceitaLiberacaoTipoCDL>();
            GridViewTipoNot.DataBind();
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
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Atenção", "alert('Tipo de Receita já adicionada a lista');", true);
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
                                lblErro.Text = "Receita já foaram adicionadas 3 Receitas do Tipo A";
                                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Atenção", "alert('Excedeu a quantidade Tipo de Receita do Tipo A');", true);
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
            {
                Response.Redirect(string.Format("~/Pages/Relatorio/Receituarios/ReceitaLiberacaoSegundaVia.aspx?ID={0}", ReceitaSessao.Id));
                //CriaRelatorio(ReceitaSessao);
            }
        }

        protected void btnCancela_Click(object sender, EventArgs e)
        {
            if (dvlPostoSaude.DataValueField != "" || DataViewLookupMedDentista.DataValueField != "")
            {
                Congelar(true);
            }
            LimpaCampos();
        }
    }
}


