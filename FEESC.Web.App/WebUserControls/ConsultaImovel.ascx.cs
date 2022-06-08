using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Framework.CooliteTool.MessageFactory;
using Coolite.Ext.Web;

namespace Visa.WebUserControls
{
    public partial class ConsultaImovel : System.Web.UI.UserControl
    {
        /// <summary>
        /// Armazena a última consulta realizada para popular o grid após um postback
        /// </summary>
        public bool ArmazenarConsultaCache {
            get { return ViewState["cache"] == null ? false : (Boolean)ViewState["cache"]; }
            set { ViewState["cache"] = value; }
        }

        protected ViImovelCDL Imovel
        {
            get { return (ViImovelCDL)ViewState["OBJ_IMOVEL"]; }
            set { ViewState["OBJ_IMOVEL"] = value; }
        }

        protected ViLoteCDL Lote
        {
            get
            {
                if (Session["OBJ_LOTE"] != null)
                    return Singleton<ViLoteBLL>.Instance.SelectByKey(int.Parse(Session["OBJ_LOTE"].ToString()));
                else
                    return null;
            }
            set { Session["OBJ_LOTE"] = value.Id; }
        }

        protected IList<ViImovelCDL> cacheImovel
        {
            get { return (IList<ViImovelCDL>)ViewState["lista"]; }
            set { ViewState["lista"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Imovel = null;
                IList<BairroCDL> listaBairro = Singleton<BairroBLL>.Instance.SelectDropDownList();
                BairroCDL bairro = new BairroCDL();
                bairro.Id = -1;
                bairro.Descricao = "";
                listaBairro.Insert(0, bairro);
                DropDownListBairro.DataSource = listaBairro;
                DropDownListBairro.DataBind();
            }

            if ((cacheImovel != null) && (ArmazenarConsultaCache))
            {
                if (cacheImovel.Count > 0)
                {
                    GridPanelImovel.Visible = true;
                    btnSelecionar.Visible = true;
                    StoreImoveis.DataSource = cacheImovel;
                    StoreImoveis.DataBind();
                    GridPanelImovel.DataBind();
                }
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string descBairro = string.Empty;
            string descLogr = string.Empty;

            GridPanelImovel.Visible = false;
            btnSelecionar.Visible = false;

            if (DropDownListBairro.SelectedIndex != 0)
                descBairro = DropDownListBairro.SelectedItem.Text;
            if (DropDownListDescLograd.SelectedItem != null)
                descLogr = DropDownListDescLograd.SelectedItem.Text;
            if ((txtNumeroCadastro.Text == string.Empty) &&
                (txtInscricaoCadastral.Text == string.Empty || txtInscricaoCadastral.Text == "_._.__.____.____.___") &&
                (descBairro == string.Empty) && (descLogr == string.Empty) &&
                (txtNumeroInicial.Text == string.Empty) && (txtNumeroFinal.Text == string.Empty) &&
                (txtCep.Text == string.Empty || txtCep.Text == "_____-___"))
                CooliteMsg.ShowMessageAviso("Informe ao menos um critério de pesquisa");
            else if ((txtNumeroCadastro.Text == string.Empty) &&
                     (txtInscricaoCadastral.Text == string.Empty || txtInscricaoCadastral.Text == "_._.__.____.____.___") &&
                     (descBairro == string.Empty) && (descLogr == string.Empty) &&
                     (txtCep.Text == string.Empty || txtCep.Text == "_____-___") &&
                     (txtNumeroInicial.Text != string.Empty || txtNumeroFinal.Text != string.Empty))
                CooliteMsg.ShowMessageAviso("Informe outro critério de pesquisa junto ao número");
            else
            {
                IList<ViImovelCDL> imoveis = Singleton<ViImovelBLL>.Instance.PesquisaImovel(
                    "", txtNumeroCadastro.Text, txtInscricaoCadastral.Text, descBairro, descLogr, txtNumeroInicial.Text, txtNumeroFinal.Text, txtCep.Text);
                cacheImovel = imoveis;//Armazena a consulta.
                if (imoveis.Count == 0)
                    CooliteMsg.ShowMessageAviso("Nenhum imóvel encontrado com os dados informados");
                else
                {
                    GridPanelImovel.Visible = true;
                    btnSelecionar.Visible = true;
                    StoreImoveis.DataSource = imoveis;
                    StoreImoveis.DataBind();
                }
            }
        }

        protected void DropDownListBairro_SelectedIndexChanged(object sender, EventArgs e)
        {
            IList<ViLogradouroBairroCDL> listaLogr = Singleton<ViLogradouroBairroBLL>.Instance.SelectLogradourosBairro(int.Parse(DropDownListBairro.SelectedValue));
            /*ViLogradouroBairroCDL logr = new ViLogradouroBairroCDL();
            logr.Id = -1;
            logr.DescricaoLogradouro = "";
            listaLogr.Insert(0, logr);*/
            DropDownListDescLograd.DataSource = listaLogr;
            DropDownListDescLograd.DataBind();
        }

        protected void btnSelecionar_Click(object sender, EventArgs e)
        {
            GridPanelImovel.Visible = false;
            btnSelecionar.Visible = false;
            Label4.Visible = false;
            lbImovelSelecionado.Text = string.Empty;
            RowSelectionModel rsm = this.GridPanelImovel.SelectionModel.Primary as RowSelectionModel;
            if (rsm.SelectedRows.Count == 0)
                CooliteMsg.ShowMessageAviso("Nenhum imóvel selecionado");
            else
            {
                Imovel = Singleton<ViImovelBLL>.Instance.SelectByKey(int.Parse(rsm.SelectedRows[0].RecordID));
                lbImovelSelecionado.Text = Imovel.BairroImovel + ", " + Imovel.LogradouroImovel + ", " + Imovel.NumeroImovel;
                Label4.Visible = (!String.IsNullOrEmpty(lbImovelSelecionado.Text));
                if (Imovel == null)
                    CooliteMsg.ShowMessageErro("Erro ao buscar dados do Imóvel");
                else
                {
                    Lote = Singleton<ViLoteBLL>.Instance.SelectByKey(Imovel.IdLote);
                }
            }
            cacheImovel = null;//Limpa o cache quando a consulta for concluída
        }

        public ViImovelCDL RetornaImovelConsulta()
        {
            if (Imovel != null)
                return Imovel;
            else
                return null;
        }

        public ViLoteCDL RetornaLoteConsulta()
        {
            if (Lote != null)
                return Lote;
            else
                return null;
        }
    }
}