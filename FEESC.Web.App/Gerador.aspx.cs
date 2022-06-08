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
using FEESC.Framework.DAL;
using NHibernate.Metadata;
using FEESC.Framework.BLL;
using FEESC.Framework;
using System.Data.Common;
using System.Collections.Specialized;
using FEESC.Framework.CDL;
using System.Collections.Generic;
using FEESC.Framework.Util;
using FEESC.Framework.CooliteTool.MessageFactory;
using Coolite.Ext.Web;


namespace Visa {
    public partial class Gerador : System.Web.UI.Page {

        #region Propriedades da página

        private List<TabelaCDL> TabelasGeradas {
            get { return (List<TabelaCDL>)Session["TabelasGeradas"]; }
            set { Session["TabelasGeradas"] = value; }
        }

        private string TabelaEdicaNome {
            get { return Session["TabelaEdicaNome"].ToString(); }
            set { Session["TabelaEdicaNome"] = value; }
        }

        private List<String> TabelasSelecionadas {
            get { return (List<String>)Session["itens"]; }
            set { Session["itens"] = value; }
        }

        #endregion

        #region Métodos página
        protected void Page_Load(object sender, EventArgs e) {
            if (!IsPostBack) {
                TabelasSelecionadas = new List<string>();
            }

        }

        #endregion

        #region Métodos de seleção do owner

        protected void GridViewTabelas_PageIndexChanging(object sender, GridViewPageEventArgs e) {
            GravaTabelasSeleciondas();
            DbConnection con = (DbConnection)ConnectionFactory.Instance().Session.GetCurrentSession().Connection;
            GridViewTabelas.PageIndex = e.NewPageIndex;
            DataTable data = Singleton<TabelaBLL>.Instance.GetTabelasAplicacao(txtNomeOwner.Text);
            GridViewTabelas.DataSource = data;
            GridViewTabelas.DataBind();
            AtualizaPaginaGridView();
        }

        protected void btListarTabelas_Click(object sender, EventArgs e) {
            GravaTabelasSeleciondas();
            DbConnection connection = (DbConnection)ConnectionFactory.Instance().Session.GetCurrentSession().Connection;
            string[] restrictions = new string[] { txtNomeOwner.Text };
            DataTable data = connection.GetSchema("Tables", restrictions);
            //copy the schema of source table
            DataTable data2 = data.Clone();
            //get only the rows you want
            DataRow[] rows = data.Select(string.Format("TABLE_NAME LIKE '%{0}%'", txtNomeTabela.Text));
            //populate new destination table
            foreach (DataRow dr in rows)
                data2.ImportRow(dr);
            GridViewTabelas.DataSource = data2;
            GridViewTabelas.DataBind();
        }

        protected void LinkMostraMetadado_Click(object sender, EventArgs e) {
            if (chkboxGeraBLL.Checked || chkboxGeraCDL.Checked ||
                chkboxGeraControler.Checked || chkboxGerarRelatorios.Checked ||
                chkboxGeraXML.Checked) {
                GravaTabelasSeleciondas();
                NameValueCollection listaTabelas = GetGridViewSelectedValues(TabelasSelecionadas, 1, txtNomeOwner.Text);
                TabelasGeradas = Singleton<TabelaBLL>.Instance.GeraTabelasAplicacao(listaTabelas, chkboxGerarDependencias.Checked);
                CriaListBoxClassesGeradas(TabelasGeradas);
                GridViewCamposTabela.DataSource = null;
                GridViewCamposTabela.DataBind();
                MultiViewGeraCodigo.ActiveViewIndex = 1;
            } else {
                CooliteMsg mensagem = new CooliteMsg("Pelo menos um tipo de geração deve ser selecionado!", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Icon.Information);
                mensagem.AdicionaBotao("Ok", TipoBotao.Ok);
                mensagem.ShowMessage();
            }
        }

        /// <summary>
        /// Metodo que recupera valores selecionadas de um GridView que permita multiseleção
        /// O grid deverá conter um template com o componente CheckBox com id = "cbxSelecao".
        /// </summary>
        /// <param name="gridView">GridView que será recuperado os valores selecionados</param>
        /// <param name="indexName">Indice da coluna do GridView que irá preencher o campo Nome da lista</param>
        /// <param name="value">Valor que será atribuido a lista de par valor, no caso, o nome do owner</param>
        /// <returns>NameValueCollection contendo nome e valor do campo selecionado</returns>
        private NameValueCollection GetGridViewSelectedValues(List<String> listaTabelas, int indexName, string value) {
            NameValueCollection retorno = new NameValueCollection();
            foreach (String tabela in listaTabelas) {
                retorno.Add(tabela, value);
            }
            return retorno;
        }

        #endregion

        #region Métodos de configuração das classes

        protected void ListBoxClassesGeradas_SelectedIndexChanged(object sender, EventArgs e) {
            GravaAlteracoesClasse();
            TabelaCDL sisTabela = GetTableByName(ListBoxClassesGeradas.SelectedValue);
            //grava nome da tabela em edição
            TabelaEdicaNome = sisTabela.Nome;
            GridViewCamposTabela.DataSource = sisTabela.Campos;
            GridViewCamposTabela.DataBind();
        }

        protected void GridViewCamposTabela_RowDataBound(object sender, GridViewRowEventArgs e) {
            if (e.Row.RowType == DataControlRowType.DataRow) {

                //Popula o dropdownlist com os itens do enum CampoTipo
                DropDownList ddl = (DropDownList)e.Row.FindControl("ddlTipo");
                ddl.DataSource = Enum.GetNames(typeof(CampoCDL.CampoTipo));

                //Seleciona o tipo padrão do campo
                CampoCDL campoRow = (CampoCDL)e.Row.DataItem;
                ddl.SelectedValue = campoRow.Tipo.ToString();
                ddl.DataBind();

                //Verifica se é chave estrangeira                
                TextBox txTipo = (TextBox)e.Row.FindControl("txtClasse");
                txTipo.Visible = campoRow.ChaveEstrangeira;
                ddl.Visible = !txTipo.Visible;
                if (campoRow.TabelaLookup != null)
                    txTipo.Text = campoRow.TabelaLookup.GetNomeClasseCDL();
                else {
                    if (campoRow.ChaveEstrangeira)
                        txTipo.Text = campoRow.GetNomeClasseFK();
                }

                //Cria campo legenda
                TextBox txtLegenda = (TextBox)e.Row.FindControl("txtLegenda");
                if (string.IsNullOrEmpty(txtLegenda.Text))
                    txtLegenda.Text = StringUtil.GeraNomeLegenda(((TextBox)e.Row.FindControl("txtNome")).Text);

                //Verifica campo inteiro
                TextBox txtItens = (TextBox)e.Row.FindControl("txtItens");
                txtItens.Visible = (campoRow.TabelaLookup == null && (campoRow.Tipo == CampoCDL.CampoTipo.Int32 || campoRow.Tipo == CampoCDL.CampoTipo.Double));
            }
        }

        protected void LinkRetonaPassoOwner_Click(object sender, EventArgs e) {
            RetornaSelecaoOwner();
        }

        protected void LinkGerarClasses_Click(object sender, EventArgs e) {
            GravaAlteracoesClasse();
            String msg = string.Empty;
            foreach (TabelaCDL tabela in TabelasGeradas) {
                InsereLegendaTabela(tabela);
                if (chkboxGeraCDL.Checked) {
                    Singleton<TabelaBLL>.Instance.CriarClasseCDL(tabela, txtNamespace.Text.Trim());
                    if (!msg.Contains("CDL, "))
                        msg += "CDL, ";
                }
                if (chkboxGeraXML.Checked) {
                    Singleton<TabelaBLL>.Instance.CriarXmlORM(tabela, txtNamespace.Text.Trim());
                    if (!msg.Contains("XML, "))
                        msg += "XML, ";
                }
                if (chkboxGeraBLL.Checked) {
                    Singleton<TabelaBLL>.Instance.CriarClasseBLL(tabela, txtNamespace.Text.Trim());
                    if (!msg.Contains("BLL, "))
                        msg += "BLL, ";
                }
                if (chkboxGeraControler.Checked) {
                    Singleton<TabelaBLL>.Instance.CriarController(tabela);
                    if (!msg.Contains("Controler, "))
                        msg += "Controler, ";
                }
                if (chkboxGerarRelatorios.Checked) {
                    Singleton<TabelaBLL>.Instance.CriarRelatorio(tabela);
                    if (!msg.Contains("Relatório, "))
                        msg += "Relatório, ";
                }
            }
            msg = (msg.Remove(msg.Length - 2)) + " ";
            //System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "MsgSucesso", "alert('Geração do(s) arquivo(s) " + msg + "efetuado(s) com sucesso!');", true);
            this.Master.ScriptManagerMaster.RegisterClientScriptBlock("MsgSucesso", "alert('Geração do(s) arquivo(s) " + msg + "efetuado(s) com sucesso!');");
            RetornaSelecaoOwner();
        }
        #endregion

        #region Métodos auxiliares

        private TabelaCDL GetTableByName(String nomeTabela) {
            foreach (TabelaCDL tabela in TabelasGeradas) {
                if (tabela.Nome == nomeTabela) {
                    return tabela;
                }
            }
            return null;
        }

        private CampoCDL PesquisaCampo(string pNomeTabela, string pNomeCampo) {
            TabelaCDL tabela = GetTableByName(pNomeTabela);
            foreach (CampoCDL campo in tabela.Campos) {
                if (campo.Nome == pNomeCampo)
                    return campo;
            }
            return null;
        }

        private void CriaListBoxClassesGeradas(List<TabelaCDL> pClasses) {
            ListBoxClassesGeradas.DataSource = TabelasGeradas;
            ListBoxClassesGeradas.DataTextField = "Nome";
            ListBoxClassesGeradas.DataValueField = "Nome";
            ListBoxClassesGeradas.DataBind();
        }

        private void GravaTabelasSeleciondas() {
            for (int i = 0; i < GridViewTabelas.Rows.Count; i++) {
                string nomeTabela = HttpUtility.HtmlDecode(GridViewTabelas.Rows[i].Cells[1].Text);
                CheckBox c = (CheckBox)GridViewTabelas.Rows[i].Cells[0].FindControl("cbxSelecao");
                if (c.Checked) {
                    if (!TabelaJaSelecionada(nomeTabela))
                        TabelasSelecionadas.Add(nomeTabela);
                } else {
                    TabelasSelecionadas.Remove(nomeTabela);
                }
            }
        }

        private bool TabelaJaSelecionada(string nomeTabela) {
            Boolean retorno = false;
            foreach (String tabela in TabelasSelecionadas) {
                if (tabela == nomeTabela)
                    retorno = true;
            }
            return retorno;
        }

        private void AtualizaPaginaGridView() {
            foreach (String nomeTabela in TabelasSelecionadas) {
                foreach (GridViewRow row in GridViewTabelas.Rows) {
                    if (nomeTabela == HttpUtility.HtmlDecode(row.Cells[1].Text)) {
                        CheckBox c = (CheckBox)row.Cells[0].FindControl("cbxSelecao");
                        c.Checked = true;
                    }
                }
            }
        }

        private void InsereLegendaTabela(TabelaCDL tabela) {
            tabela.Legenda = StringUtil.GeraNomeLegenda(tabela.Nome);
        }

        private void RetornaSelecaoOwner() {
            TabelasGeradas.Clear();
            MultiViewGeraCodigo.ActiveViewIndex = 0;
        }

        #endregion

        #region Metodos de gravação

        public void GravaAlteracoesClasse() {
            //Percorre os rows do GridView
            foreach (GridViewRow row in GridViewCamposTabela.Rows) {
                if (row.RowType == DataControlRowType.DataRow) {
                    //Recupera o campo em alteração
                    CampoCDL campo = PesquisaCampo(TabelaEdicaNome, ((TextBox)row.FindControl("txtNome")).Text);
                    try {
                        //Grava no objeto os valores do grid
                        campo.ChavePrimaria = ((CheckBox)row.FindControl("chkPK")).Checked;
                        campo.Itens = ((TextBox)row.FindControl("txtItens")).Text;
                        campo.Legenda = ((TextBox)row.FindControl("txtLegenda")).Text;
                        campo.Nome = ((TextBox)row.FindControl("txtNome")).Text;
                        campo.Ordem = Convert.ToInt32(((TextBox)row.FindControl("txtOrdem")).Text);
                        campo.PermiteNulo = ((CheckBox)row.FindControl("chkNullable")).Checked;
                        if (campo.TabelaLookup == null)
                            campo.Tipo = (CampoCDL.CampoTipo)Enum.Parse(typeof(CampoCDL.CampoTipo), ((DropDownList)row.FindControl("ddlTipo")).Text);
                    } catch (Exception e) { }
                }
            }
        }
        #endregion
    }
}
