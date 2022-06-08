using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Framework.CooliteTool.MessageFactory;

namespace Visa.WebUserControls
{
    public partial class DispositivoLegal : System.Web.UI.UserControl
    {
        #region Propriedades da página

        /// <summary>
        /// ViewState responsável por manter os dados da página. Nome do ViewState possui também o nome do componente 
        /// para evitar conflito de dois controles de Dispositivos Legais na mesma página usarem a mesma ViewState.
        /// Portanto, sempre que for usado mais de um UserControl na mesma página (mesmo estando dentro de outro usercontrol)
        /// devem possuir nome diferentes.
        /// </summary>
        public IList<FiscalizDispositivoLegalCDL> DispositivosLegais
        {
            get { return (IList<FiscalizDispositivoLegalCDL>)Session[this.ID + "dispositivos"]; }
            set { Session[this.ID + "dispositivos"] = value; }
        }
        #endregion

        #region Inicialização da página

        public void InicializaControle()
        {
            DispositivosLegais = new List<FiscalizDispositivoLegalCDL>();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            AtualizaGrid();
        }

        private void AtualizaGrid()
        {
            gvDispLegal.DataSource = DispositivosLegais;
            gvDispLegal.DataBind();
        }
        #endregion

        #region Adição/Remoção Dispositivo Legal

        protected void bt_addDispLegal_Click(object sender, EventArgs e)
        {
            FiscalizDispositivoLegalCDL disp = new FiscalizDispositivoLegalCDL();
            disp = Singleton<FiscalizDispositivoLegalBLL>.Instance.SelectByKey(Convert.ToInt32(ddlDispositivoLegal.SelectedValue));
            if (DispositivosLegais == null)
                InicializaControle();
            int index = DispositivosLegais.IndexOf(disp);
            if (index < 0)
                DispositivosLegais.Add(disp);
            else
                CooliteMsg.ShowMessageErro("Dispositivo legal já incluído");
            gvDispLegal.DataSource = DispositivosLegais;
            gvDispLegal.DataBind();
        }

        protected void gvDispLegal_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            DispositivosLegais.RemoveAt(e.RowIndex);
            gvDispLegal.DataSource = DispositivosLegais;
            gvDispLegal.DataBind();
        }

        #endregion

    }
}