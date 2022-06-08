using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using FEESC.Framework;
using FEESC.Framework.CooliteTool.MessageFactory;
using System.IO;
using System.Web.UI.HtmlControls;

namespace Visa.Pages
{
    public partial class ConfirmaComparecimentoPalestra : System.Web.UI.Page
    {
        private IList<PalestraAgendaCDL> listaAgenda;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BuscaDados();
            }
        }

        private void BuscaDados()
        {
            if (!string.IsNullOrEmpty(ddlAgenda.SelectedValue))
            {
                Int32 idPalestra = Convert.ToInt32(ddlAgenda.SelectedValue);
                listaAgenda = Singleton<PalestraAgendaBLL>.Instance.SelectByPalestraAPartirHoje(idPalestra);

                GridViewAgenda.DataSource = listaAgenda;
                GridViewAgenda.DataBind();
                GridViewAgenda.SelectedIndex = -1;
            }
        }

        protected void ddlAgenda_DataBound(object sender, EventArgs e)
        {
            System.Web.UI.WebControls.ListItem li = new System.Web.UI.WebControls.ListItem("Selecione", "0");
            ddlAgenda.Items.Insert(0, li);
        }

        protected void ddlAgenda_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbAgendaPalestra.Visible = true;
            BuscaDados();

            gvPalestraColaborador.DataSourceID = "";
            ControllerDataSourcePalestraColaborador.DataBind();
            lbPessoasAgendadas.Visible = false;
        }

        private void BuscaAgendaPalestra()
        {
            gvPalestraColaborador.DataSourceID = "ControllerDataSourcePalestraColaborador";
            Session["ConfirmaComparecimentoPalestraID_PALESTRA_AGENDA"] = GridViewAgenda.SelectedValue.ToString();
            ControllerDataSourcePalestraColaborador.DataBind();
            lbPessoasAgendadas.Visible = true;
        }

        protected void GridViewAgenda_SelectedIndexChanged(object sender, EventArgs e)
        {
            BuscaAgendaPalestra();
        }

        protected void gvPalestraColaborador_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                PalestraColaboradorCDL pc = Singleton<PalestraColaboradorBLL>.Instance.SelectByKey(
                    Convert.ToInt32(gvPalestraColaborador.SelectedValue));

                /* REMOVIDA TEMPORARIAMENTE MARCAÇÃO AUTOMÁTICA DE CONSULTA */
                Singleton<PalestraColaboradorBLL>.Instance.InseriConsultaColaborador(pc.Id, true, pc.Compareceu, pc.IdPalestraAgenda);                

                pc.Compareceu = true;
                Singleton<PalestraColaboradorBLL>.Instance.Update(pc);

                BuscaAgendaPalestra();
            }
            catch (Exception ex)
            {
                CooliteMsg.ShowMessageException(ex);
            }
        }

        protected void gvPalestraColaborador_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.DataItem != null)
                {
                    Label lbCompareceu2 = (Label)e.Row.FindControl("lbCompareceu");
                    object[] aColunas = ((System.Data.DataRowView)e.Row.DataItem).Row.ItemArray;
                    if (aColunas[1].ToString() == "1")
                        lbCompareceu2.Text = "Sim";
                    else if (aColunas[1].ToString() == "0")
                        lbCompareceu2.Text = "Não";
                    else lbCompareceu2.Text = "";

                    LinkButton lb = (LinkButton)e.Row.FindControl("LinkButtonCertificado"); 
                    lb.Enabled = (aColunas[1].ToString() == "1");
                    
                    HiddenField hfId2 = (HiddenField)e.Row.FindControl("hfId");
                    hfId2.Value = aColunas[8].ToString();
                }
            }
        }

        protected void LinkButtonCertificado_Click(object sender, EventArgs e)
        {
            System.Web.UI.WebControls.LinkButton c = ((System.Web.UI.WebControls.LinkButton)sender);
            System.Web.UI.WebControls.DataControlFieldCell cel = (System.Web.UI.WebControls.DataControlFieldCell)c.Parent;
            GridViewRow row = (GridViewRow)cel.Parent;
            HiddenField hf = (HiddenField)row.FindControl("hfId");

            PalestraColaboradorCDL pc = Singleton<PalestraColaboradorBLL>.Instance.SelectByKey(Convert.ToInt32(hf.Value));
            PalestraAgendaCDL pa = Singleton<PalestraAgendaBLL>.Instance.SelectByKey(pc.IdPalestraAgenda);
            ConsultaMedColaboradorCDL cmd = Singleton<ConsultaMedColaboradorBLL>.Instance.SelectByPalestraColaborador(pc);
            Session["RelCertificadoParticipacaoPalestra_PalestraColaboradorCDL"] = pc;
            Session["RelCertificadoParticipacaoPalestra_PalestraAgendaCDL"] = pa;
            Session["RelCertificadoParticipacaoPalestra_ConsultaMedColaboradorCDL"] = cmd;

            //ScriptManager.RegisterClientScriptBlock(this.Page, this.Page.GetType(), "XXXXX", "window.open('Relatorio/Palestra/RelCertificadoParticipacaoPalestra.aspx','_blank','width=600, height=500');", true);
            Response.Redirect("~/Pages/Relatorio/Palestra/RelCertificadoParticipacaoPalestra.aspx");
        }

        protected void GridViewAgenda_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            Int32 idPalestra = Convert.ToInt32(ddlAgenda.SelectedValue);
            listaAgenda = Singleton<PalestraAgendaBLL>.Instance.SelectByPalestraAPartirHoje(idPalestra);
            GridViewAgenda.PageIndex = e.NewPageIndex;
            GridViewAgenda.DataSource = listaAgenda;
            GridViewAgenda.DataBind();
        }
    }
}
