using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework.CooliteTool.MessageFactory;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;

namespace Visa.WebUserControls
{
    public partial class Fiscais : System.Web.UI.UserControl
    {

        #region Propriedades da página

        /// <summary>
        /// Armazena os usuário fiscais do controle
        /// </summary>
        public IList<FiscalCDL> UsuariosFiscais
        {
            get { return (IList<FiscalCDL>)Session[this.ID + "usuario"]; }
            set { Session[this.ID + "usuario"] = value; }
        }

        /// <summary>
        /// Id da aplicação na qual pertence o fiscal
        /// </summary>
        public Int32 IdAplicacao {
            get { return (Int32)Session[this.ID + "idapp"]; }
            set { Session[this.ID + "idapp"] = value; }
        }

        #endregion

        #region Inicialização da página

        /// <summary>
        /// Inicializa o controle para o uso 
        /// </summary>
        /// <param name="idAplicacao">Id da aplicação na qual pertence o fiscal</param>
        public void InicializaControle(Int32 idAplicacao)
        {
            UsuariosFiscais = new List<FiscalCDL>();
            IdAplicacao = idAplicacao;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            AtualizaGrid();
        }        

        private void AtualizaGrid()
        {
            gvFiscais.DataSource = UsuariosFiscais;
            gvFiscais.DataBind();
        }
        #endregion

        #region Adição/Remoção Fiscais

        protected void btAddFiscal_Click(object sender, EventArgs e)
        {
            FiscalCDL usuario = new FiscalCDL();
            usuario = Singleton<FiscalBLL>.Instance.SelectByKey(Convert.ToInt32(ddlFiscais.SelectedValue));
            int index = UsuariosFiscais.IndexOf(usuario);
            if (index < 0)
                UsuariosFiscais.Add(usuario);
            else
                CooliteMsg.ShowMessageErro("Fiscal já incluído.");
            gvFiscais.DataSource = UsuariosFiscais;
            gvFiscais.DataBind();
        }

        protected void gvFiscais_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            UsuariosFiscais.RemoveAt(e.RowIndex);
            gvFiscais.DataSource = UsuariosFiscais;
            gvFiscais.DataBind();

        }
        #endregion

        protected void odsFiscal_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["aplicacao"] = Singleton<SisAplicacaoBLL>.Instance.SelectByKey(IdAplicacao);
        }

        #region Configuração dos parâmetros do filtro



        #endregion

    }
}