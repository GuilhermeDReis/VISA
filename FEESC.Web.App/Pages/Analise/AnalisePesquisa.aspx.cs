using DevExpress.Export;
using DevExpress.Web;
using DevExpress.XtraPrinting;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace Visa.Pages.Analise
{
    public partial class AnalisePesquisa : System.Web.UI.Page
    {
        public ASPxFormLayout FlFiltro { get; set; }

        private ASPxRadioButton RbNaoEnviados { get; set; }
        private ASPxRadioButton RbEnviados { get; set; }
        private ASPxRadioButton RbConcluidos { get; set; }
        private ASPxRadioButton RbTodos { get; set; }

        private ASPxCheckBox CbNovosProc { get; set; }
        private ASPxComboBox CbBairros { get; set; }
        private ASPxComboBox CbFiscais { get; set; }
        private ASPxComboBox CbSetor { get; set; }
        private ASPxDateEdit CbDataConcDe { get; set; }
        private ASPxDateEdit CbDataConcAte { get; set; }
        private ASPxTokenBox TkAtos { get; set; }
        //FILTRO POR PROCESSO
        //public ASPxTextBox TxtProcessoString { get; set; }
        private ASPxTextBox TxtCmc { get; set; }


        protected void Page_Load(object sender, EventArgs e)
        {
            DefineFiltros();

            CbSetor.DataBind();
            TkAtos.DataBind();
            CbBairros.DataBind();
            CbFiscais.DataBind();

            var callbackId = Page.Request.Params["__CALLBACKID"];
            bool isCallbackGrid = IsCallback && !string.IsNullOrEmpty(callbackId) && callbackId.Contains("$gvAnalises");

            if (isCallbackGrid || IsPostBack)
            {
                var atos = RetornaAtos();

                FsqlAnalises.SelectCommand = !RbNaoEnviados.Checked && !RbEnviados.Checked && !RbConcluidos.Checked && !RbTodos.Checked ? "" : MontaSql(atos);

                gvAnalises.DataBind();
            }
        }

        private List<AtoCDL> RetornaAtos()
        {
            List<AtoCDL> atos = new List<AtoCDL>();
            string[] a = TkAtos.Value.ToString().Split(';');

            foreach (var ato in a)
            {
                if (!String.IsNullOrEmpty(ato))
                    atos.Add(Singleton<AtoBLL>.Instance.SelectByKey(int.Parse(ato.ToString())));
            }
            return atos;
        }

        private void DefineFiltros()
        {
            this.FlFiltro = nvOpcoes.Groups[0].FindControl("flFiltro") as ASPxFormLayout;
            RbNaoEnviados = FlFiltro.FindControl("rbNaoEnviados") as ASPxRadioButton;
            RbEnviados = FlFiltro.FindControl("rbEnviados") as ASPxRadioButton;
            RbConcluidos = FlFiltro.FindControl("rbConcluidos") as ASPxRadioButton;
            RbTodos = FlFiltro.FindControl("rbTodos") as ASPxRadioButton;

            CbNovosProc = FlFiltro.FindControl("cbNovosProc") as ASPxCheckBox;
            CbBairros = FlFiltro.FindControl("cbBairros") as ASPxComboBox;
            TkAtos = FlFiltro.FindControl("tkAtos") as ASPxTokenBox;

            CbFiscais = FlFiltro.FindControl("cbFiscais") as ASPxComboBox;
            CbSetor = FlFiltro.FindControl("CbSetor") as ASPxComboBox;
            CbDataConcDe = FlFiltro.FindControl("cbDataConcDe") as ASPxDateEdit;
            CbDataConcAte = FlFiltro.FindControl("cbDataConcAte") as ASPxDateEdit;
            //FILTRO POR PROCESSO
            //TxtProcessoString = FlFiltro.FindControl("txtProcessoString") as ASPxTextBox;
            TxtCmc = FlFiltro.FindControl("txtCmc") as ASPxTextBox;
        }

        protected void odsSetoresUsuario_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));

            e.InputParameters["idUsuario"] = user.Id;
            e.InputParameters["idFiscal"] = fiscal.Id;
        }

        protected void odsFiscal_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            //var flFiltro = nvOpcoes.Groups[0].FindControl("flFiltro") as ASPxFormLayout;
            //var CbSetor = flFiltro.FindControl("CbSetor") as ASPxComboBox;

            DefineFiltros();

            if (CbSetor.Value != null)
                e.InputParameters["idSetor"] = CbSetor.Value;
            else
                e.Cancel = true;
        }

        protected void odsAtos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            //var flFiltro = nvOpcoes.Groups[0].FindControl("flFiltro") as ASPxFormLayout;
            //var CbSetor = flFiltro.FindControl("CbSetor") as ASPxComboBox;

            DefineFiltros();

            if (CbSetor.Value != null)
                e.InputParameters["idSetor"] = CbSetor.Value;
            else
                e.Cancel = true;
        }

        string MontaSql(List<AtoCDL> atos)
        {
            string where = string.Empty;
            string condicaoProcesso = string.Empty;
            string atoLicenca = "";
            string atoAlvara = "";

            if (atos != null && atos.Any())
            {
                string atosSql = @" and exists(select * from vs_alvara_sanitario_ato ats 
                               where ats.id_alvara_sanitario = vas.id
                               and (";
                foreach (var ato in atos)
                {
                    if (atosSql.ToCharArray()[atosSql.Length - 1] == '(')
                        atosSql += "ats.id_ato = " + ato.Id;
                    else
                        atosSql += "or ats.id_ato = " + ato.Id;
                }

                atosSql += "))";
                atoAlvara = atosSql;
            }

            if (atos != null && atos.Any())
            {
                string atosSql = @" and exists(select * from vs_licenca_transporte_ato ats 
                               where ats.id_licenca_transporte  = vas.id
                               and (";
                foreach (var ato in atos)
                {
                    if (atosSql.ToCharArray()[atosSql.Length - 1] == '(')
                        atosSql += "ats.id_ato = " + ato.Id;
                    else
                        atosSql += "or ats.id_ato = " + ato.Id;
                }

                atosSql += "))";
                atoLicenca = atosSql;
            }

            //Filtro todos
            var todos = RbTodos.Checked;
            var condicaoTipo = "AND";

            //processos Concluidos
            where = !RbConcluidos.Checked ? @" where vads.data_conclusao is null and vads.id_setor = " + CbSetor.Value :
                                            @" where vads.data_conclusao is not null and vads.id_setor = " + CbSetor.Value + " ";

            //Filtro nao enviados
            if (RbNaoEnviados.Checked)
                where += @"  and not exists (select vadf.*
                      from vs_analise_doc_fiscal vadf
                     where vadf.id_analise_doc_setor = vads.id)";
            else //Enviados 
                where += @"  and exists (select vadf.*
                      from vs_analise_doc_fiscal vadf
                     where vadf.id_analise_doc_setor = vads.id)";

            if (todos)
            {
                //where = " where vads.id_setor = " + CbSetor.Value;
                where = " ";
                condicaoTipo = DefineTipoCondicao(todos, condicaoTipo);// "WHERE";
            }

            //Filtro Data de Conclusao
            if (CbDataConcDe.Value != null && CbDataConcAte.Value != null && RbConcluidos.Checked)
            {
                where += DefineTipoCondicao(todos, condicaoTipo) + @" vad.data_conclusao BETWEEN '" + String.Format("{0:dd/MM/yyyy}", CbDataConcDe.Date) + "' AND '" + String.Format("{0:dd/MM/yyyy}", CbDataConcAte.Date) + "'";
            }

            // filtro Processos reenviados
            if (CbNovosProc.Checked)
            {
                where += DefineTipoCondicao(todos, condicaoTipo) + @" (select count(doc.ID) from vs_analise_documentacao doc where doc.id_processo = vad.id_processo) > 1 ";
            }

            //filtro comboBox Fiscais
            if (CbFiscais.SelectedIndex > -1)
            {
                where += DefineTipoCondicao(todos, condicaoTipo) + @" exists(
                              SELECT 1
                              FROM vs_analise_doc_fiscal fisc
                              WHERE fisc.id_analise_doc_setor = vads.id
                              AND fisc.id_fiscal = " + CbFiscais.Value + ") ";
            }

            //Filtro Bairros
            if (CbBairros.SelectedIndex != -1)
                where += DefineTipoCondicao(todos, condicaoTipo) + " endereco.id_bairro = " + Convert.ToInt32(CbBairros.Value);

            //Filtro CMC
            if (!string.IsNullOrEmpty(TxtCmc.Text))
                where += DefineTipoCondicao(todos, condicaoTipo) + @" p.cmc = '" + TxtCmc.Text.Trim() + "'";

            //filtro por processo
            //if (!string.IsNullOrEmpty(TxtProcessoString.Text))
            //    condicaoProcesso = "where processo='" + TxtProcessoString.Text.Trim() + "'";

            string sql = @"select *
          from (select vads.*, pro.id_processo, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               tpProc.Nome tipo_processo
                  from vs_analise_documentacao vad
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_sanitario vas
                    on vas.id_processo = vad.id_processo
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join vs_tipo_processo tp
                    on tp.id = vas.id_tipo_processo
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                 inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                 inner join vs_tipo_processo tpProc on tpProc.Id = vas.Id_Tipo_Processo
                 " + where + atoAlvara + @"
            
                union
                --inclusão de RT
                select vads.*, pro.id_processo, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               'Inclusão de responsável técnico' tipo_processo
                  from vs_analise_documentacao vad
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_sanit_inc_rt vai
                    on vai.id_processo = vad.id_processo
                 inner join vs_alvara_sanitario vas
                    on vas.id = vai.id_alvara_sanitario
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                    inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                 " + where + atoAlvara + @"
        
                union
                --Inclusao atividade
                select vads.*, pro.id_processo, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               'Inclusão de atividade' tipo_processo
                  from vs_analise_documentacao vad
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_inclusao_atividade inc
                    on inc.id_processo = vad.id_processo
                 inner join vs_alvara_sanitario vas
                    on vas.id_processo = inc.id_processo_original
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                    inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                 " + where + atoAlvara + @"
        
                union
                --baixa de RT
                select vads.*, pro.id_processo, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               'Baixa de responsável técnico' tipo_processo
                  from vs_analise_documentacao vad
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_sanit_baixa_rt vab
                    on vab.id_processo = vad.id_processo
                 inner join vs_alvara_sanitario vas
                    on vas.id = vab.id_alvara_sanitario
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                    inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                 " + where + atoAlvara + @"
        
                union
                --Licenças
                select vads.*, pro.id_processo, p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               tpProc.Nome tipo_processo
                  from vs_analise_documentacao vad
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_licenca_transporte vas
                    on vas.id_processo = vad.id_processo
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join vs_tipo_processo tp
                    on tp.id = vas.id_tipo_processo
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                    left join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                 inner join vs_tipo_processo tpProc on tpProc.Id = vas.Id_Tipo_Processo
                 " + where + atoLicenca + @")";

            return sql + condicaoProcesso;
        }

        private string DefineTipoCondicao(bool todos, string condicaoTipo)
        {
            condicaoTipo = "WHERE";

            if (!string.IsNullOrEmpty(condicaoTipo) || condicaoTipo == "WHERE")
            {
                condicaoTipo = "AND";
            }

            return condicaoTipo;
        }

        protected void cbpMenuLateral_Callback(object sender, CallbackEventArgsBase e)
        {
            //var flFiltro = nvOpcoes.Groups[0].FindControl("flFiltro") as ASPxFormLayout;
            //var tkAtos = flFiltro.FindControl("tkAtos") as ASPxTokenBox;
            //var cbFiscais = flFiltro.FindControl("cbFiscais") as ASPxComboBox;

            DefineFiltros();

            CbFiscais.DataBind();
            TkAtos.DataBind();
        }

        protected void gvAnalises_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            //var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(e.GetListSourceFieldValue(e.ListSourceRowIndex, "ID_PROCESSO")));
            //if (processo == null)
            //    return;
            //var pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(processo.IdPessoa);

            switch (e.Column.FieldName)
            {
                //case "ProcNum": e.Value = processo.Numero + "/" + processo.Exercicio;
                //    break;
                //case "TipoProc": string proc = e.GetListSourceFieldValue(e.ListSourceRowIndex, "PROCESSO").ToString();
                //    string[] numeroExercicio = proc.Split('/');
                //    e.Value = Singleton<TipoProcessoBLL>.Instance.RetornaTipoProcessoPorNumeroEExercicioDoProcesso(Convert.ToInt32(numeroExercicio[0]), Convert.ToInt32(numeroExercicio[1])).Nome;
                //    break;
                case "Concluido": e.Value = !String.IsNullOrEmpty(e.GetListSourceFieldValue(e.ListSourceRowIndex, "DATA_CONCLUSAO").ToString());
                    break;
            }
        }

        protected void gvAnalises_HtmlRowPrepared(object sender, ASPxGridViewTableRowEventArgs e)
        {
            var analises = Singleton<VsAnaliseDocumentacaoBLL>.Instance.RetornaAnalisePorProcessos(Convert.ToInt32(gvAnalises.GetRowValues(e.VisibleIndex, "ID_PROCESSO")));
            if (analises != null && analises.Count > 1)
            {
                e.Row.BackColor = System.Drawing.Color.IndianRed;
                e.Row.ForeColor = System.Drawing.Color.White;
            }
        }

        protected void pnGrid_Callback(object sender, CallbackEventArgsBase e)
        {
            //FsqlAnalises.SelectCommand = MontaSql();
            //gvAnalises.DataBind();
        }

        bool EhCoordenador()
        {
            var setor = Singleton<SwFiscSetorBLL>.Instance.RetornaSetoresVisa();
            SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            foreach (var item in setor)
            {
                var resps = Singleton<VsResponsavelSetorBLL>.Instance.RetornaResponsaveisPorSetor(item.Id);
                if (item.Responsavel == user)
                {
                    return true;
                }
                foreach (var resp in resps)
                    if (resp.Responsavel.IdUsuarioSiatu == user.IdUsuarioSiatu)
                    {
                        return true;
                    }
            }
            return false;
        }

        protected void cbFiscais_DataBound(object sender, EventArgs e)
        {
            //var flFiltro = nvOpcoes.Groups[0].FindControl("flFiltro") as ASPxFormLayout;
            //var cbFiscais = flFiltro.FindControl("cbFiscais") as ASPxComboBox;
            //var CbSetor = flFiltro.FindControl("CbSetor") as ASPxComboBox;
            //var cbEnviados = flFiltro.FindControl("rbEnviados") as ASPxCheckBox;

            DefineFiltros();

            CbFiscais.ClientEnabled = (EhCoordenador() && RbEnviados.Checked);

            if (!EhCoordenador())
            {
                SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));
                if (fiscal != null)
                    CbFiscais.Value = fiscal.Id.ToString();
            }
        }

        protected void cbFiscais_Callback(object sender, CallbackEventArgsBase e)
        {
            //var flFiltro = nvOpcoes.Groups[0].FindControl("flFiltro") as ASPxFormLayout;
            //var cbFiscais = flFiltro.FindControl("cbFiscais") as ASPxComboBox;
            DefineFiltros();

            CbFiscais.DataBind();
        }

        protected void rbNaoEnviados_Init(object sender, EventArgs e)
        {
            //    var flFiltro = nvOpcoes.Groups[0].FindControl("flFiltro") as ASPxFormLayout;
            //    var rbNaoEnviados = flFiltro.FindControl("rbNaoEnviados") as ASPxRadioButton;

            DefineFiltros();

            RbNaoEnviados.ClientEnabled = EhCoordenador();
            RbNaoEnviados.Checked = EhCoordenador();
        }

        protected void rbEnviados_Init(object sender, EventArgs e)
        {
            //var flFiltro = nvOpcoes.Groups[0].FindControl("flFiltro") as ASPxFormLayout;
            //var rbEnviados = flFiltro.FindControl("rbEnviados") as ASPxRadioButton;

            DefineFiltros();

            RbEnviados.Checked = !EhCoordenador();
        }

        protected void rbTodos_Init(object sender, EventArgs e)
        {
            //var flFiltro = nvOpcoes.Groups[0].FindControl("flFiltro") as ASPxFormLayout;
            //var rbEnviados = flFiltro.FindControl("rbTodos") as ASPxRadioButton;

            DefineFiltros();

            RbEnviados.Checked = !EhCoordenador();
        }

        protected void cbDataConcAte_Init(object sender, EventArgs e)
        {
            //var flFiltro = nvOpcoes.Groups[0].FindControl("flFiltro") as ASPxFormLayout;
            //var rbConcluidos = flFiltro.FindControl("rbConcluidos") as ASPxRadioButton;
            //var cbDataConcDe = flFiltro.FindControl("cbDataConcDe") as ASPxDateEdit;

            DefineFiltros();

            CbDataConcDe.ClientEnabled = RbConcluidos.Checked;
        }

        protected void cbDataConcDe_Init(object sender, EventArgs e)
        {
            //var flFiltro = nvOpcoes.Groups[0].FindControl("flFiltro") as ASPxFormLayout;
            //var rbConcluidos = flFiltro.FindControl("rbConcluidos") as ASPxRadioButton;
            //var cbDataConcAte = flFiltro.FindControl("cbDataConcAte") as ASPxDateEdit;

            DefineFiltros();

            CbDataConcAte.ClientEnabled = RbConcluidos.Checked;
        }

        protected void btnExportPdf_Click(object sender, EventArgs e)
        {
            gvAnalises.Columns["Ação"].Visible = false;
            gvAnalises.Columns["Concluido"].Visible = false;
            gvAnalises.Columns["CMC"].Visible = false;
            gdExporter.WritePdfToResponse("Analises_de_documentacao", true);
            gvAnalises.Columns["CMC"].Visible = true;
            gvAnalises.Columns["Ação"].Visible = true;
            gvAnalises.Columns["Concluido"].Visible = true;

        }

        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            gvAnalises.Columns["Ação"].Visible = false;
            gvAnalises.Columns["Concluido"].Visible = false;
            gvAnalises.Columns["CMC"].Visible = false;
            gdExporter.WriteXlsToResponse("Analises_de_documentacao", true, new XlsExportOptionsEx { ExportType = ExportType.WYSIWYG });
            gvAnalises.Columns["Ação"].Visible = true;
            gvAnalises.Columns["CMC"].Visible = true;
            gvAnalises.Columns["Concluido"].Visible = true;

        }

        protected void bntVisualizar_Init(object sender, EventArgs e)
        {
            var btnVisualizar = sender as ASPxButton;
            var container = btnVisualizar.NamingContainer as GridViewDataItemTemplateContainer;

            if (container.VisibleIndex == -1)
                return;

            string analise = gvAnalises.GetRowValues(container.VisibleIndex, "ID").ToString();
            if (String.IsNullOrEmpty(analise))
                return;

            string processoId = Singleton<ClassUCrypt>.Instance.Encrypt(gvAnalises.GetRowValues(container.VisibleIndex, "ID_PROCESSO").ToString());
            string analiseId = Singleton<ClassUCrypt>.Instance.Encrypt(analise);

            btnVisualizar.ClientSideEvents.Click = @"function(s, e) {javascript:window.parent.CreateWindow('win_detalhes','Detalhes da Análise','Pages/Analise/AnaliseDetalhes.aspx?idProcesso=" + processoId + "&idAnaliseSetor=" + analiseId + "');}";
        }
    }
}