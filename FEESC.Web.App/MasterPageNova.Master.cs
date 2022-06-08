using DevExpress.Web;
using FEESC.Componentes.Generico;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa
{
    public partial class MasterPageNova : System.Web.UI.MasterPage
    {
        public FPopupAvisoBarra AvisoBarra { get { return FPopupAvisoBarra1; } }
        public FPopupMensagem PopupMensagem { get { return FPopupMensagem1; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            
            //var isAuthenticated = Page.User.Identity.IsAuthenticated;
            //ASPxLabel1.ClientVisible = isAuthenticated;
            //ASPxLabel2.ClientVisible = isAuthenticated;
            //ASPxLabel2.ClientVisible = isAuthenticated;
            //btAbrirPopupAlterarSenha.ClientVisible = isAuthenticated;

            //if (isAuthenticated)
            //{
            LimparMenus();
            CriarMenus();

            //    var nome = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(Global.UsuarioLogado.Nome.ToLower());
            //    LoginName1.FormatString = nome;
            //}

            menu.Visible = true; //!(Request.Params["menu"] != null && Request.Params["menu"] == "hide");

            //if (IsPostBack) return;

            //if (!PermiteAcessoUsuarioLogado())
            //    Page.Response.Redirect("~/AcessoNegado.html");
        }

        private bool PermiteAcessoUsuarioLogado()
        {
            //if (AutorizaUrl(
            //    "PageLogin.aspx",
            //    "Default.aspx",
            //    "Workflow/Sprint/Dashboard.aspx",
            //    "Workflow/ConsultaHoras.aspx",
            //    "Ocorrencia/PageRelOcSolic.aspx",
            //    "Ocorrencia/ConsultaPrazo.aspx",
            //    "Ocorrencia/Testes/UploadOneDrive.aspx"))
            //    return true;

            //var locations = WebConfigurationManager.OpenWebConfiguration("~").Locations;
            //if (locations.Cast<ConfigurationLocation>().Any(
            //    location => location.Path
            //        .Equals(Page.AppRelativeVirtualPath, StringComparison.InvariantCultureIgnoreCase)))
            //    return true;

            //if (Session["estruturas_usuario_oc"] == null)
            //{
            //    var grupos = new SisPapelBLL().RetornarPapeisUsuario(Global.IdAplicacao, Global.UsuarioLogado.Id);

            //    if (grupos != null && grupos.Count > 0)
            //    {
            //        IList<SisEstruturaCorpCDL> estruturas = new List<SisEstruturaCorpCDL>();
            //        estruturas = grupos.Aggregate(estruturas, (current, grupo) =>
            //            current.Union(new SisEstruturaCorpBLL()
            //                .RetornaEstruturaPorAplicacaoPapel(Global.IdAplicacao, grupo.Id)).ToList());
            //        Session["estruturas_usuario_oc"] = estruturas;
            //    }
            //}

            //if (Session["estruturas_usuario_oc"] != null)
            //{
            //    var estruturas =
            //        (IList<SisEstruturaCorpCDL>)Session["estruturas_usuario_oc"];

            //    if (estruturas != null && estruturas.Count > 0)
            //        if (estruturas.Where(estrutura => estrutura.Ativo && !string.IsNullOrEmpty(estrutura.Url))
            //            .Any(estrutura => Page.AppRelativeVirtualPath
            //                .ToLower().Trim().Contains(estrutura.Url.Trim().ToLower())))
            //            return true;
            //}

            return false;
        }

        private bool AutorizaUrl(params string[] url)
        {
            return url.Any(f => Page.AppRelativeVirtualPath.IndexOf(f, StringComparison.OrdinalIgnoreCase) > 0);
        }

        public void LimparMenus()
        {
            menuControl.Items.Clear();
        }

        public void CriarMenus()
        {
            //if (Global.NivelUsuario >= 10)
            //if (Global.NivelUsuario >= 30)
            //{
            menuControl.Items.Add(CriarMenuFiscalizacao());
            menuControl.Items.Add(CriarMenuControle());
            menuControl.Items.Add(CriarMenuCarteira());
            menuControl.Items.Add(CriarMenuConsulta());
            menuControl.Items.Add(CriarMenuLancamento());
            menuControl.Items.Add(CriarMenuConfiguracoes());
            //}
        }

        #region Menus

        private DevExpress.Web.MenuItem CriarMenuFiscalizacao()
        {
            var fiscalizacao = new DevExpress.Web.MenuItem();
            fiscalizacao.Text = "Fiscalização";
            fiscalizacao.ItemStyle.Height = Unit.Pixel(30);

            //var projetos = CriarMenuItem("Projetos", null, "programming_project_16x16office2013");
            //projetos.ItemStyle.Width = Unit.Pixel(147);
            //gerencia.Items.Add(projetos);

            //projetos.Items.Add(CriarMenuItem("Acompanhamento de projetos", "~/Workflow/RelatorioFPA/AcompanhamentoProj.aspx", "chart_stepline_16x16office2013"));

            //if (Global.NivelUsuario >= 40)
            //{
            //    var fpa = CriarMenuItem("FPA", null, "scheduling_timelineview_16x16office2013");
            //    gerencia.Items.Add(fpa);

            //    fpa.Items.Add(CriarMenuItem("Controle de Subfuncionalidades", "~/Workflow/Projeto/Subfuncionalidades.aspx", "scheduling_cellsautoheight_16x16office2013"));
            //    fpa.Items.Add(CriarMenuItem("Relatório de FPA", "~/Workflow/RelatorioFPA/RelatorioFpa.aspx", "export_exporttopdf_16x16office2013"));
            //    fpa.Items.Add(CriarMenuItem("Relatórios de FPA emitidos", "~/Workflow/RelatorioFPA/RelatoriosFpaEmitidos.aspx", "export_exporttopdf_16x16office2013"));
            //    fpa.Items.Add(CriarMenuItem("Relatório de FPA por Ocorrência", "~/Ocorrencia/Gerencia/Relatorios/PageRelatorioDesenvolvedor.aspx", "export_exporttopdf_16x16office2013"));

            //    var sprint = CriarMenuItem("Sprint", null, "actions_group_16x16office2013");
            //    gerencia.Items.Add(sprint);

            //    sprint.Items.Add(CriarMenuItem("Acompanhamento de Sprints", "~/Workflow/Sprint/GraficoSprint.aspx", "actions_group_16x16office2013"));

            //    var ocorrenciasGerencia = CriarMenuItem("Ocorrências", null, "alignment_contentarrangeinrows_16x16office2013");
            //    gerencia.Items.Add(ocorrenciasGerencia);

            //    ocorrenciasGerencia.Items.Add(CriarMenuItem("Notas x Usuário", "~/Ocorrencia/Gerencia/NotaXUsuario.aspx", "gauges_gaugestylehalfcircular_16x16office2013"));
            //    ocorrenciasGerencia.Items.Add(CriarMenuItem("Estatística Ocorrências", "~/Ocorrencia/Gerencia/EstatisticaOcorrencias.aspx", "chart_pie_16x16office2013"));
            //    ocorrenciasGerencia.Items.Add(CriarMenuItem("Prazo de Ocorrências x Desenvolvedor", "~/Ocorrencia/Gerencia/OcorrenciaXDesenvolvedor.aspx", "alignment_alignverticalleft2_16x16office2013"));

            //    projetos.Items.Add(CriarMenuItem("Gráficos de Gantt de todos os projetos", "~/Workflow/Sprint/SprintsTodosProjetos.aspx", "chart_rangebar_16x16office2013"));
            //}

            return fiscalizacao;
        }

        private DevExpress.Web.MenuItem CriarMenuControle()
        {
            var controle = new DevExpress.Web.MenuItem();
            controle.Text = "Controle";
            controle.ItemStyle.Height = Unit.Pixel(30);

            //ocorrencias.Items.Add(CriarMenuItem("Todas as ocorrências", "~/Ocorrencia/Ocorrencias.aspx", "alignment_contentarrangeinrows_16x16office2013"));
            //ocorrencias.Items.Add(CriarMenuItem("Abrir nova ocorrência", "~/Ocorrencia/AbrirOcorrencia.aspx", "actions_addfile_16x16office2013"));

            //if (Global.NivelUsuario >= 5)
            //{
            //    ocorrencias.Items.Add(CriarMenuItem("Localizar ocorrência", "~/LocalizarOcorrencia/LocalizarOcorrencia.aspx", "find_find_16x16office2013"));
            //    ocorrencias.Items.Add(CriarMenuItem("Relatório das ocorrências que sou solicitante", "~/Ocorrencia/PageRelOcSolic.aspx", "export_exporttopdf_16x16office2013", true));
            //}
            //if (Global.NivelUsuario >= 30)
            //{
            //    ocorrencias.Items.Add(CriarMenuItem("Consulta de prazo", "~/Ocorrencia/ConsultaPrazo.aspx", "scheduling_time_16x16office2013"));
            //    ocorrencias.Items.Add(CriarMenuItem("Importar ocorrências do SIATU", "~/Ocorrencia/ImportarOcSiatu.aspx", "actions_reverssort_16x16devav"));
            //    ocorrencias.Items.Add(CriarMenuItem("Teste Dropbox", "~/Ocorrencia/Testes/UploadOneDrive.aspx", "actions_reverssort_16x16devav"));
            //}

            return controle;
        }

        private DevExpress.Web.MenuItem CriarMenuConsulta()
        {
            var Consulta = new DevExpress.Web.MenuItem();
            Consulta.Text = "Workflow";
            Consulta.ItemStyle.Height = Unit.Pixel(30);

            //var controlesAnt = CriarMenuItem("Controles Antigos", null, "content_watermark_16x16office2013");

            //if (Global.NivelUsuario >= 30)
            //{
            //    workflow.Items.Add(CriarMenuItem("Projetos", "~/Workflow/Projeto/Projetos.aspx", "programming_project_16x16office2013"));
            //    controlesAnt.Items.Add(CriarMenuItem("Controle de Projetos (Antigo)", "~/Workflow/Projeto/CadastroDeProjeto.aspx", "programming_project_16x16office2013"));
            //}

            //if (Global.NivelUsuario >= 20)
            //    controlesAnt.Items.Add(CriarMenuItem("Controle de Funcionalidades", "~/Workflow/Projeto/Manutencao.aspx", "scheduling_cellsautoheight_16x16office2013"));

            //workflow.Items.Add(controlesAnt);
            //workflow.Items.Add(CriarMenuItem("Consulta de Horas", "~/Workflow/ConsultaHoras.aspx", "scheduling_time_16x16office2013"));
            //controlesAnt.Items.Add(CriarMenuItem("Controle de Atividades", "~/Workflow/Projeto/Atividades.aspx", "scheduling_cellsautoheight_16x16office2013"));

            return Consulta;
        }

        private DevExpress.Web.MenuItem CriarMenuConfiguracoes()
        {
            var config = new DevExpress.Web.MenuItem();
            config.Text = "Configurações";
            config.ItemStyle.Height = Unit.Pixel(30);

            //var nivel = Global.NivelUsuario;

            //if (nivel >= 40)
            //{
            //    var cadWorkflow = new DevExpress.Web.MenuItem();
            //    cadWorkflow.Text = "Workflow";
            //    cadWorkflow.Image.IconID = "support_packageproduct_16x16office2013";

            //    cadWorkflow.Items.Add(CriarMenuItem("Clientes", "~/Workflow/Clientes.aspx", "support_packageproduct_16x16office2013"));
            //    cadWorkflow.Items.Add(CriarMenuItem("Usuários Responsáveis", "~/Workflow/UsuariosResp.aspx", "support_packageproduct_16x16office2013"));
            //    cadWorkflow.Items.Add(CriarMenuItem("Usuários", "~/Workflow/UsuariosWorkflow.aspx", "support_packageproduct_16x16office2013"));
            //    cadWorkflow.Items.Add(CriarMenuItem("Funções de usuários", "~/Workflow/Cadastros/CadFuncaoUsuario.aspx", "support_packageproduct_16x16office2013"));
            //    cadWorkflow.Items.Add(CriarMenuItem("Status", "~/Workflow/Status.aspx", "support_packageproduct_16x16office2013"));
            //    cadWorkflow.Items.Add(CriarMenuItem("Tipos de Ocorrência", "~/Cadastros/TipoOcorrencia/TipoOcorrencia.aspx", "support_packageproduct_16x16office2013"));
            //    cadWorkflow.Items.Add(CriarMenuItem("Produtos", "~/Workflow/CadProduto.aspx", "support_packageproduct_16x16office2013"));
            //    cadWorkflow.Items.Add(CriarMenuItem("Cliente X Produto X Contrato", "~/Workflow/CadClienteProduto.aspx", "support_packageproduct_16x16office2013"));
            //    cadWorkflow.Items.Add(CriarMenuItem("Secretarias", "~/Workflow/CadSecretaria.aspx", "support_packageproduct_16x16office2013"));
            //    cadWorkflow.Items.Add(CriarMenuItem("Tipos de lógica de processamento", "~/Workflow/ControleDeFuncionalidades/CadTipoLogicaProcessamento.aspx", "support_packageproduct_16x16office2013"));

            //    cadastros.Items.Add(cadWorkflow);
            //}

            //cadastros.Items.Add(CriarMenuItem("Estágios", "~/Cadastros/Estagios/Estagios.aspx", "support_packageproduct_16x16office2013"));
            //cadastros.Items.Add(CriarMenuItem("Tipos", "~/Workflow/Tipo.aspx", "support_packageproduct_16x16office2013"));
            //cadastros.Items.Add(CriarMenuItem("Tipos de Log", "~/Cadastros/TipoLog/TipoLog.aspx", "support_packageproduct_16x16office2013"));
            //cadastros.Items.Add(CriarMenuItem("Usuário x Aplicação", "~/Cadastros/UsuarioAplicacao/UsuarioAplicacao.aspx", "support_packageproduct_16x16office2013"));
            //cadastros.Items.Add(CriarMenuItem("Versão", "~/Versao/Versao.aspx", "support_packageproduct_16x16office2013"));

            return config;
        }

        private DevExpress.Web.MenuItem CriarMenuCarteira()
        {
            var carteira = new DevExpress.Web.MenuItem();
            carteira.Text = "Carteira de saúde";
            carteira.ItemStyle.Height = Unit.Pixel(30);

            //sprints.Items.Add(CriarMenuItem("Sprints", "~/Workflow/Sprint/SprintsProjetos.aspx", "actions_group_16x16office2013"));
            //sprints.Items.Add(CriarMenuItem("Dashboard", "~/Workflow/Sprint/Dashboard.aspx", "grid_cards_16x16office2013"));
            ////sprints.Items.Add(CriarMenuItem("Cadastro de Sprint", "~/Workflow/Sprint/CadastroSprint.aspx", "alignment_alignverticalleft2_16x16office2013"));
            //sprints.Items.Add(CriarMenuItem("Consulta de Cards", "~/Workflow/Sprint/ControleCards.aspx", "pages_multiplepages_16x16office2013"));

            return carteira;
        }

        private DevExpress.Web.MenuItem CriarMenuLancamento()
        {
            var lancamentos = new DevExpress.Web.MenuItem();
            lancamentos.Text = "Lançamento de taxas";
            lancamentos.ItemStyle.Height = Unit.Pixel(30);

            //sprints.Items.Add(CriarMenuItem("Sprints", "~/Workflow/Sprint/SprintsProjetos.aspx", "actions_group_16x16office2013"));
            //sprints.Items.Add(CriarMenuItem("Dashboard", "~/Workflow/Sprint/Dashboard.aspx", "grid_cards_16x16office2013"));
            ////sprints.Items.Add(CriarMenuItem("Cadastro de Sprint", "~/Workflow/Sprint/CadastroSprint.aspx", "alignment_alignverticalleft2_16x16office2013"));
            //sprints.Items.Add(CriarMenuItem("Consulta de Cards", "~/Workflow/Sprint/ControleCards.aspx", "pages_multiplepages_16x16office2013"));

            return lancamentos;
        }

        private DevExpress.Web.MenuItem CriarMenuItem(string texto, string url, string iconID, bool beginGroup)
        {
            var menuItem = new DevExpress.Web.MenuItem
            {
                Text = texto,
                NavigateUrl = url,
                BeginGroup = beginGroup
            };
            menuItem.Image.IconID = iconID;
            return menuItem;
        }

        private DevExpress.Web.MenuItem CriarMenuItem(string texto, string url, string iconID)
        {
            return CriarMenuItem(texto, url, iconID, false);
        }

        #endregion

        protected void LoginStatus1_LoggedOut(object sender, EventArgs e)
        {
            LimparMenus();

            //Global.NivelUsuario = -1;
            //Global.UsuarioLogado = null;
            Session.Abandon();
        }
    }
}