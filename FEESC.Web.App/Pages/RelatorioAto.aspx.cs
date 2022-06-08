using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using Coolite.Ext.Web;

namespace Visa.Pages
{
    public partial class RelatorioAto : System.Web.UI.Page
    {
        private IList<ViRelatorioAtoCDL> ListaAto
        {
            get { return Session["ListaAto"] == null ? null : (IList<ViRelatorioAtoCDL>)Session["ListaAto"]; }
            set { Session["ListaAto"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        public bool ValidaCampos()
        {
            lblErro.Visible = false;
            /* if (DataViewLookupAto.SelectedValue.Equals(""))
             {
                 lblErro.Text = "Selecione um Ato";
                 return false;
             }
             else*/
            if (txtmes.Text.Trim() == "")
            {
                lblErro.Text = "Informe o Mês.";
                lblErro.Visible = true;
                return false;

            }
            else if (txtano.Text.Trim() == "")
            {
                lblErro.Text = "Informe o Ano.";
                lblErro.Visible = true;
                return false;
            }
            else
                return true;
        }

        protected void btnPesquisa_Click1(object sender, EventArgs e)
        {
            Session.Remove("ListaAto");
            if (ValidaCampos())
            {
                if (DataViewLookupAto.SelectedValue.Equals(""))
                    hf.Value = "0";
                else
                    hf.Value = DataViewLookupAto.SelectedValue.Split(',')[0];
                Singleton<ViRelatorioAtoBLL>.Instance.CurrentSession.Clear();
                ListaAto = Singleton<ViRelatorioAtoBLL>.Instance.ListaAtoFiltro(txtano.Text.Trim(), txtmes.Text.Trim(), hf.Value);

                GridView1.DataSource = ListaAto;
                GridView1.DataBind();
            }
        }

        protected void DataViewLookupAto_SelectedValueChanged(object sender, EventArgs e)
        {
            /* lbDescricao.Text = "";
             if (!DataViewLookupAto.SelectedValue.Equals(""))
             {
                 AtoCDL ato = Singleton<AtoBLL>.Instance.SelectByKey(int.Parse(DataViewLookupAto.SelectedValue.Split(',')[0]));
                 lbDescricao.Text = "Descrição: " + ato.Descricao;
             }*/
        }

        protected void ObjectDataSource1_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {

        }

        protected void GridView1_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {

        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            GridView1.DataSource = ListaAto;
            GridView1.DataBind();
        }

        protected void btnsalvar_Click(object sender, EventArgs e)
        {
            if (GridView1.Rows.Count > 0)
                Response.Redirect("~/Pages/Relatorio/Alvara/Ato.aspx");
        }
    }
}
