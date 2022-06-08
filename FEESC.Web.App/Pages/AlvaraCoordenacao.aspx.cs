using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Visa;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Fluxo;
using FEESC.Framework.BLL;

namespace Visa.Pages
{
    public partial class AlvaraCoordenacao : System.Web.UI.Page
    {
        private IList<ViListaAlvaraSanitarioCDL> listaAlvara
        {
            get { return (List<ViListaAlvaraSanitarioCDL>)Session["listaAlvara"]; }
            set { Session["listaAlvara"] = value; }
        }

        public string DataInicio
        {
            get
            {
                if (Session["DataInicio"] == null)
                    return EditDataInicio.Text;
                else
                    return (string)Session["DataInicio"];
            }
            set { Session["DataInicio"] = value; }
        }

        public string DataFim
        {
            get
            {
                if (Session["DataFim"] == null)
                    return EditDataFim.Text;
                else
                    return (string)Session["DataFim"];
            }
            set { Session["DataFim"] = value; }
        }

        public string Codigos
        {
            get
            {
                if (Session["Codigos"] == null)
                    return "0";
                else
                    return (string)Session["Codigos"];
            }
            set { Session["Codigos"] = value; }
        }

        public int statusFiscalizacao
        {
            get
            {
                if (Session["statusFiscalizacao"] == null)
                    return 0;
                else
                    return int.Parse(Session["statusFiscalizacao"].ToString());
            }
            set { Session["statusFiscalizacao"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                EditDataInicio.Date = DateTime.Now;
                EditDataFim.Date = DateTime.Now;

                cbFiltroData.Checked = false;
                FiltradoData = false;

                listaAlvara = null;
                TipoAlvara = rbListaTipo.SelectedIndex;
                TipoData = rbListaData.SelectedIndex;
                BuscaSetor();
            }

            BuscaDados();

            //lbTitulo.Text = rbListaTipo.SelectedItem.Text;
            if (cbFiltroData.Checked)
            {
                lbTitulo.Text += " - " + rbListaData.SelectedItem.Text;
                if (rbListaData.SelectedIndex == 0 || rbListaData.SelectedIndex == 1)
                {
                    lbTitulo.Text += ": " + EditDataInicio.Text + " à " + EditDataFim.Text;
                }
            }

            string[] widgetNames = { "Situação do Alvará", "Data", "Status Fiscalização" };
            repeater.DataSource = widgetNames;
            repeater.DataBind();
        }

        private void BuscaSetor()
        {
            Codigos = "0";
            int count = 0;
            IList<SwFiscSetorCDL> listasetor = Singleton<SwFiscSetorBLL>.Instance.ListaSetorFiscalizacao(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id.ToString());
            foreach (SwFiscSetorCDL setor in listasetor)
            {
                if (count == 0)
                    Codigos = setor.CodigoERP.ToString();
                else
                    Codigos = Codigos + "," + setor.CodigoERP.ToString();
                count++;
            }
        }

        protected string GetClientButtonClickHandler(RepeaterItem container)
        {
            return string.Format("function(s, e) {{ ShowWidgetPanel('{0}') }}", container.DataItem);
        }

        private void BuscaDados()
        {
            if (rblSituacaoFiscalizacao.SelectedIndex > -1)
            {
                statusFiscalizacao = int.Parse(rblSituacaoFiscalizacao.SelectedItem.Value.ToString());
                listaAlvara = null;
            }

            if ((TipoAlvara != rbListaTipo.SelectedIndex)
                || (TipoData != rbListaData.SelectedIndex)
                || (DataInicio != EditDataInicio.Text)
                || (DataFim != EditDataFim.Text)
                || (FiltradoData != cbFiltroData.Checked))
            {
                listaAlvara = null;
                TipoAlvara = rbListaTipo.SelectedIndex;
                TipoData = rbListaData.SelectedIndex;
                FiltradoData = cbFiltroData.Checked;
                DataInicio = EditDataInicio.Text;
                DataFim = EditDataFim.Text;
            }

            if (listaAlvara == null)
            {
                if (Codigos == "0")
                    BuscaSetor();
                listaAlvara = Singleton<ViListaAlvaraSanitarioBLL>.Instance.SelectAlvarasSanitarioCoordenacao(statusFiscalizacao, rbListaTipo.SelectedIndex, Codigos,
                                                                                             DataInicio,
                                                                                             DataFim,
                                                                                             FiltradoData,
                                                                                             rbListaData.SelectedIndex);
            }
            grid.DataSource = listaAlvara;
            grid.DataBind();
        }

        public int TipoAlvara
        {
            get
            {
                if (Session["TipoAlvara"] == null)
                    return 0;
                else
                    return (int)Session["TipoAlvara"];
            }
            set { Session["TipoAlvara"] = value; }
        }

        public int TipoData
        {
            get
            {
                if (Session["TipoData"] == null)
                    return 0;
                else
                    return (int)Session["TipoData"];
            }
            set { Session["TipoData"] = value; }
        }

        public bool FiltradoData
        {
            get
            {
                if (Session["FiltradoData"] == null)
                    return false;
                else
                    return (bool)Session["FiltradoData"];
            }
            set { Session["FiltradoData"] = value; }
        }

        protected void cbFiltroData_CheckedChanged(object sender, EventArgs e)
        {
            rbListaData.Enabled = cbFiltroData.Checked;
            EditDataInicio.Enabled = (rbListaData.SelectedIndex == 0 || rbListaData.SelectedIndex == 1) && cbFiltroData.Checked;
            EditDataFim.Enabled = (rbListaData.SelectedIndex == 0 || rbListaData.SelectedIndex == 1) && cbFiltroData.Checked;
        }

        protected void rbListaData_SelectedIndexChanged(object sender, EventArgs e)
        {
            EditDataInicio.Enabled = rbListaData.SelectedIndex == 0 || rbListaData.SelectedIndex == 1;
            EditDataFim.Enabled = rbListaData.SelectedIndex == 0 || rbListaData.SelectedIndex == 1;
        }
    }
}
