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
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Framework;
using System.Collections.Generic;
using System.IO;
using UCrypt.vb.ClassUCrypt;
using FEESC.Model.BLL.Visa;


namespace Visa
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //var alvaras = Singleton<AlvaraSanitarioBLL>.Instance.ExecutaSqlQuery("select * from vs_alvara_sanitario where data_emissao is not null and status != 2");

            //foreach (var alvara in alvaras)
            //    Singleton<AlvaraSanitarioBLL>.Instance.AtribuirHashParaAlvaraSanitario(alvara.Id);
            SisAplicacaoCDL appCDL = new SisAplicacaoCDL();
            string idAplicacao = ConfigurationSettings.AppSettings["Aplicacao"];
            if (String.IsNullOrEmpty(idAplicacao) || idAplicacao.Equals("0"))
            {
                throw new ApplicationException("Aplicação não está configurada! Certique-se de que o valor do registro \"Aplicacao\" na tag AppSettings do web.config está preenchido e diferente de zero. Este registro indica qual a aplicação que está sendo acessada.");
            }
            else
                appCDL = Singleton<SisAplicacaoBLL>.Instance.SelectByKey(Convert.ToInt32(idAplicacao));

            if (Page.User.Identity.IsAuthenticated)
            {
                SisUsuarioCDL usuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                lblLogin.Text = "Usuário: " + usuario.Login;

                if (!this.IsPostBack)
                {
                    lblUsuOnLine.Text = "Usuários on-line: " + Application["UsuariosOnline"].ToString();
                    TreeViewMenu.Nodes.Clear();

                    //COMENTADO POIS NÃO É USADO E GERA UM PROCESSAMENTO 
                    //DESNECESSÁRIO NO BANCO DE DADOS E NO SISTEMA

                    //TreeViewMenu.Nodes.Add(GetMenuItemAcessarOcorrencia());
                    //Singleton<SisEstruturaBLL>.Instance.CarregaEstruturaUsuario(TreeViewMenu, "javascript:CreateWindow('menu-{0}','{1}','{2}');", appCDL);

                    var itens = Singleton<SisEstruturaBLL>.Instance.CarregaEstruturaUsuario(appCDL);
                    Menu1.ListaEntrada = itens;
                    Menu1.Processamento();

                    if (ddlThemes.Items.Count == 0)
                    {
                        foreach (string t in GetThemes())
                            ddlThemes.Items.Add(t);

                        foreach (ListItem i in ddlThemes.Items)
                        {
                            if (Page.Theme.Equals(i.Text))
                                i.Selected = true;
                        }
                    }
                }
            }
            else
                TreeViewMenu.Nodes.Clear();
        }

        private TreeNode GetMenuItemAcessarOcorrencia()
        {
            return new TreeNode("Sistema de Ocorrências da FEESC", null, "~/App_Themes/Padrao/Imagens/page.gif", "http://feesc-bnu.ddns.net/", "_blank");
        }

        protected override void OnPreInit(EventArgs e)
        {
            base.OnPreInit(e);
            SisUsuarioCDL usuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            if (string.IsNullOrEmpty(usuario.Tema))
            {
                usuario.Tema = Page.Theme;
                Singleton<SisUsuarioBLL>.Instance.Update(usuario);
            }
            else
                Page.Theme = usuario.Tema;
        }

        public static List<string> GetThemes()
        {
            DirectoryInfo dInfo = new DirectoryInfo(
              System.Web.HttpContext.Current.Server.MapPath("App_Themes"));
            DirectoryInfo[] dArrInfo = dInfo.GetDirectories();
            List<string> list = new List<string>();
            foreach (DirectoryInfo sDirectory in dArrInfo)
            {
                if (!sDirectory.Name.Equals(".svn"))
                    list.Add(sDirectory.Name);
            }
            return list;
        }

        protected void ddlThemes_SelectedIndexChanged(object sender, EventArgs e)
        {
            SisUsuarioCDL usuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            usuario.Tema = ddlThemes.SelectedValue;
            Singleton<SisUsuarioBLL>.Instance.Update(usuario);
            Server.Transfer(Request.FilePath);
        }

        protected void LoginStatus1_LoggedOut(object sender, EventArgs e)
        {
            Session.Abandon();
        }
    }
}
