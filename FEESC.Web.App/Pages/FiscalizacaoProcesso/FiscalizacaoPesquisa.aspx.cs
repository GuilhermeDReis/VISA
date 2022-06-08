using DevExpress.Export;
using DevExpress.Web;
using DevExpress.XtraPrinting;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Report.Visa.AlvaraSanitario;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace Visa.Pages.FiscalizacaoProcesso
{
    public partial class FiscalizacaoPesquisa : System.Web.UI.Page
    {
        public ASPxFormLayout FlFiltro { get; set; }

        private ASPxRadioButton RbNaoEnviados { get; set; }
        private ASPxRadioButton RbEnviados { get; set; }
        private ASPxRadioButton RbConcluidos { get; set; }
        private ASPxRadioButton RbTodos { get; set; }

        private ASPxCheckBox CbSomenteProcReenviados { get; set; }
        private ASPxComboBox CbBairros { get; set; }
        private ASPxComboBox CbFiscais { get; set; }
        private ASPxComboBox CbSetor { get; set; }
        private ASPxDateEdit CbDataConcDe { get; set; }
        private ASPxDateEdit CbDataConcAte { get; set; }
        private ASPxTokenBox TkAtos { get; set; }
        //FILTRO POR PROCESSO
        private ASPxTextBox TxtProcessoString { get; set; }
        private ASPxTextBox TxtCmc { get; set; }
        private ASPxRadioButtonList RblSituacao { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            DefineFiltros();

            CbSetor.DataBind();
            TkAtos.DataBind();
            CbBairros.DataBind();
            CbFiscais.DataBind();

            var callbackId = Page.Request.Params["__CALLBACKID"];
            bool isCallbackGrid = IsCallback && !string.IsNullOrEmpty(callbackId) && callbackId.Contains("$gvFiscalizacao");

            if (isCallbackGrid && IsPostBack)
            {
                var atos = RetornaAtos();

                FsqlAnalises.SelectCommand = MontaSql(atos);

                gvFiscalizacao.DataBind();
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

            RblSituacao = FlFiltro.FindControl("rblSituacao") as ASPxRadioButtonList;

            CbSomenteProcReenviados = FlFiltro.FindControl("cbSomenteProcReenviados") as ASPxCheckBox;
            CbBairros = FlFiltro.FindControl("cbBairros") as ASPxComboBox;
            TkAtos = FlFiltro.FindControl("tkAtos") as ASPxTokenBox;

            CbFiscais = FlFiltro.FindControl("cbFiscais") as ASPxComboBox;
            CbSetor = FlFiltro.FindControl("CbSetor") as ASPxComboBox;
            CbDataConcDe = FlFiltro.FindControl("cbDataConcDe") as ASPxDateEdit;
            CbDataConcAte = FlFiltro.FindControl("cbDataConcAte") as ASPxDateEdit;
            TxtProcessoString = FlFiltro.FindControl("txtProcessoString") as ASPxTextBox;
            TxtCmc = FlFiltro.FindControl("txtCmc") as ASPxTextBox;

        }

        protected void cbpMenuLateral_Callback(object sender, CallbackEventArgsBase e)
        {
            DefineFiltros();
            CbFiscais.DataBind();
            TkAtos.DataBind();
        }

        string MontaSql(List<AtoCDL> atos)
        {
            DefineFiltros();

            string atoLicenca = "";
            string atoAlvara = "";
            
            string somenteReenviados = CbSomenteProcReenviados.Checked ? " and (vfiscst.origem = 2 or vfiscst.origem = 1) " : "";
            string somenteAtivos = "'S'";
            string innerJoinEndereco = string.Empty;
            string where = string.Empty;
            string condicaoProcesso = string.Empty;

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

            //where = @" where vfiscst.data_conclusao is null and vfiscst.analise_atual = 1 ";
            where = @" where vfiscst.data_conclusao is null ";

            //se valor for 99 é filtrado para todos os processos
            if (RblSituacao.Value.ToString() != "99")
            {
                //chamado 990 >> se for status 6 nao pode ser analise atual para aparecer no grid.
                where += RblSituacao.Value.ToString() == "6"? " " : @" and vfiscst.analise_atual = 1 ";

                //filtro setor
                where += @" and vfiscst.id_setor = " + CbSetor.Value;

                //status situação 
                where += @" and vfiscst.status = " + RblSituacao.Value;
                               
            }

            //Filtro CMC
            if (!string.IsNullOrEmpty(TxtCmc.Text))
                where += @" and p.cmc = '" + TxtCmc.Text.Trim() + "'";

            //filtro data de encaminhamento
            if (CbDataConcDe != null && CbDataConcAte != null)
            {
                where += @" and vfiscst.data_inclusao BETWEEN '" + String.Format("{0:dd/MM/yyyy}", CbDataConcDe.Date) + "' AND '" + String.Format("{0:dd/MM/yyyy}", CbDataConcAte.Date) + "'";
            }

            // filtro combo fiscais
            if (CbFiscais.SelectedIndex > -1)
            {
                where += @" and exists(
                              select 1
                              from vs_fiscalizacao_fiscal fiscal
                              where fiscal.id_fiscalizacao_setor = vfiscst.id
                              and fiscal.id_fiscal = " + CbFiscais.Value + ") ";
            }

            //filtro bairros
            if (CbBairros.SelectedIndex != -1)
            {
                innerJoinEndereco = "inner join siatublu.vi_endereco endereco " +
                                    "on endereco.id_endereco = p.id_endereco_fisico";

                where += " and endereco.id_bairro = " + Convert.ToInt32(CbBairros.Value);
            }

            //filtro por processo
            if (!string.IsNullOrEmpty(TxtProcessoString.Text))
                condicaoProcesso = "where processo='" + TxtProcessoString.Text.Trim() + "'";

            string sql = @"select *
  from (select vfiscst.*,
               pro.id_processo,
               p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               tpProc.Nome tipo_processo
          from vs_fiscalizacao vfisc
         inner join vs_fiscalizacao_setor vfiscst
            on vfiscst.id_fiscalizacao = vfisc.id
            " + somenteReenviados + @"
         inner join vs_alvara_sanitario vas
            on vas.id_processo = vfisc.id_processo
         inner join siatublu.pessoa p
            on p.id_pessoa = vas.id_pessoa
         inner join vs_tipo_processo tp
            on tp.id = vas.id_tipo_processo
         inner join siatublu.processo pro
            on pro.id_processo = vfisc.id_processo
            " + innerJoinEndereco + @"
         inner join vs_tipo_processo tpProc on tpProc.Id = vas.Id_Tipo_Processo
        " + where + atoAlvara + " and vas.ativo = " + somenteAtivos + @"

        union
        --inclusão de RT
        select vfiscst.*,
               pro.id_processo,
               p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               'Inclusão de responsável técnico' tipo_processo
          from vs_fiscalizacao vfisc
         inner join vs_fiscalizacao_setor vfiscst
            on vfiscst.id_fiscalizacao = vfisc.id
            " + somenteReenviados + @"
         inner join vs_alvara_sanit_inc_rt vai
            on vai.id_processo = vfisc.id_processo
         inner join vs_alvara_sanitario vas
            on vas.id = vai.id_alvara_sanitario
         inner join siatublu.pessoa p
            on p.id_pessoa = vas.id_pessoa
         inner join siatublu.processo pro
            on pro.id_processo = vfisc.id_processo
          " + innerJoinEndereco + @"
        " + where + atoAlvara + " and vai.ativo = '1' " + @"

        union
        --Inclusao atividade
        select vfiscst.*,
               pro.id_processo,
               p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               'Inclusão de atividade' tipo_processo
          from vs_fiscalizacao vfisc
         inner join vs_fiscalizacao_setor vfiscst
            on vfiscst.id_fiscalizacao = vfisc.id
            " + somenteReenviados + @"
         inner join vs_alvara_inclusao_atividade inc
            on inc.id_processo = vfisc.id_processo
         inner join vs_alvara_sanitario vas
            on vas.id_processo = inc.id_processo_original
         inner join siatublu.pessoa p
            on p.id_pessoa = vas.id_pessoa
         inner join siatublu.processo pro
            on pro.id_processo = vfisc.id_processo
          " + innerJoinEndereco + @"
        " + where + atoAlvara + " and inc.ativo = '1'" + @"

        union
        --baixa de RT
        select vfiscst.*,
               pro.id_processo,
               p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               'Baixa de responsável técnico' tipo_processo
          from vs_fiscalizacao vfisc
         inner join vs_fiscalizacao_setor vfiscst
            on vfiscst.id_fiscalizacao = vfisc.id
            " + somenteReenviados + @"
         inner join vs_alvara_sanit_baixa_rt vab
            on vab.id_processo = vfisc.id_processo
         inner join vs_alvara_sanitario vas
            on vas.id = vab.id_alvara_sanitario
         inner join siatublu.pessoa p
            on p.id_pessoa = vas.id_pessoa
         inner join siatublu.processo pro
            on pro.id_processo = vfisc.id_processo
         " + innerJoinEndereco + @"
        " + where + atoAlvara + @"

        union
        --Licenças
        select vfiscst.*,
               pro.id_processo,
               p.id_pessoa,
               pro.numero || '/' || pro.exercicio processo,
               p.nome pessoa_nome,
               p.cpf_cnpj,
               p.cmc,
               tpProc.Nome tipo_processo
          from vs_fiscalizacao vfisc
         inner join vs_fiscalizacao_setor vfiscst
            on vfiscst.id_fiscalizacao = vfisc.id
            " + somenteReenviados + @"
         inner join vs_licenca_transporte vas
            on vas.id_processo = vfisc.id_processo
         inner join siatublu.pessoa p
            on p.id_pessoa = vas.id_pessoa
         inner join vs_tipo_processo tp
            on tp.id = vas.id_tipo_processo
         inner join siatublu.processo pro
            on pro.id_processo = vfisc.id_processo
         " + innerJoinEndereco + @"
         inner join vs_tipo_processo tpProc on tpProc.Id = vas.Id_Tipo_Processo
        " + where + atoAlvara + " and vas.ativo = " + somenteAtivos + @"
            )" + condicaoProcesso;
            return sql;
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
            var flFiltro = nvOpcoes.Groups[0].FindControl("flFiltro") as ASPxFormLayout;
            var cbSetor = flFiltro.FindControl("cbSetor") as ASPxComboBox;
            if (cbSetor.Value != null)
                e.InputParameters["idSetor"] = cbSetor.Value;
            else
                e.Cancel = true;
        }

        protected void odsAtos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            var flFiltro = nvOpcoes.Groups[0].FindControl("flFiltro") as ASPxFormLayout;
            var cbSetor = flFiltro.FindControl("cbSetor") as ASPxComboBox;
            if (cbSetor.Value != null)
                e.InputParameters["idSetor"] = cbSetor.Value;
            else
                e.Cancel = true;
        }

        protected void gvFiscalizacao_HtmlRowPrepared(object sender, ASPxGridViewTableRowEventArgs e)
        {
            var origem = Convert.ToInt32(e.GetValue("ORIGEM"));
            if (origem > 0)
            {
                e.Row.BackColor = System.Drawing.Color.IndianRed;
                e.Row.ForeColor = System.Drawing.Color.White;
            }

            var fiscalInativadoDoSetor = !String.IsNullOrEmpty(Convert.ToString(e.GetValue("FISCAL_INATIVADO_DO_SETOR"))) ?
                                         Convert.ToBoolean(Convert.ToInt32(Convert.ToString(e.GetValue("FISCAL_INATIVADO_DO_SETOR")))) :
                                         false;

            if (fiscalInativadoDoSetor)
                e.Row.BackColor = System.Drawing.Color.LightBlue;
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
            var flFiltro = nvOpcoes.Groups[0].FindControl("flFiltro") as ASPxFormLayout;
            var cbFiscais = flFiltro.FindControl("cbFiscais") as ASPxComboBox;
            var cbSetor = flFiltro.FindControl("cbSetor") as ASPxComboBox;
            var rblSituacao = flFiltro.FindControl("rblSituacao") as ASPxRadioButtonList;

            cbFiscais.ClientEnabled = (EhCoordenador() && Convert.ToInt32(rblSituacao.Value) != 0);

            if (!EhCoordenador())
            {
                //cbFiscais.ClientEnabled = false;
                SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));
                if (fiscal != null)
                    cbFiscais.Value = fiscal.Id.ToString();
            }
        }

        protected void btnExportPdf_Click(object sender, EventArgs e)
        {
            gvFiscalizacao.Columns["Ação"].Visible = false;
            gvFiscalizacao.Columns["CMC"].Visible = false;
            gvFiscalizacao.Columns["ENDERECO"].Visible = true;
            gvFiscalizacao.Columns["NUMERO"].Visible = true;
            gdExporter.WritePdfToResponse("Fiscalizacoes", true);
            gvFiscalizacao.Columns["CMC"].Visible = true;
            gvFiscalizacao.Columns["Ação"].Visible = true;
            gvFiscalizacao.Columns["ENDERECO"].Visible = false;
            gvFiscalizacao.Columns["NUMERO"].Visible = false;
        }

        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            gvFiscalizacao.Columns["Ação"].Visible = false;
            gvFiscalizacao.Columns["CMC"].Visible = false;
            gvFiscalizacao.Columns["ENDERECO"].Visible = true;
            gvFiscalizacao.Columns["NUMERO"].Visible = true;
            gdExporter.WriteXlsToResponse("Fiscalizacoes", true, new XlsExportOptionsEx { ExportType = ExportType.WYSIWYG });
            gvFiscalizacao.Columns["Ação"].Visible = true;
            gvFiscalizacao.Columns["CMC"].Visible = true;
            gvFiscalizacao.Columns["ENDERECO"].Visible = false;
            gvFiscalizacao.Columns["NUMERO"].Visible = false;
        }

        protected void cbFiscais_Callback(object sender, CallbackEventArgsBase e)
        {
            var flFiltro = nvOpcoes.Groups[0].FindControl("flFiltro") as ASPxFormLayout;
            var cbFiscais = flFiltro.FindControl("cbFiscais") as ASPxComboBox;
            cbFiscais.DataBind();
        }

        protected void bntVisualizar_Init(object sender, EventArgs e)
        {
            var btnVisualizar = sender as ASPxButton;
            var container = btnVisualizar.NamingContainer as GridViewDataItemTemplateContainer;

            if (container.VisibleIndex == -1)
                return;

            string fiscalizacaoSetor = gvFiscalizacao.GetRowValues(container.VisibleIndex, "ID").ToString();
            if (String.IsNullOrEmpty(fiscalizacaoSetor))
                return;

            string processoId = Singleton<ClassUCrypt>.Instance.Encrypt(gvFiscalizacao.GetRowValues(container.VisibleIndex, "ID_PROCESSO").ToString());
            string fiscalizacaoId = Singleton<ClassUCrypt>.Instance.Encrypt(fiscalizacaoSetor);

            btnVisualizar.ClientSideEvents.Click = @"function(s, e) {javascript:window.parent.CreateWindow('win_detalhes','Detalhes da fiscalização','Pages/FiscalizacaoProcesso/FiscalizacaoDetalhes.aspx?idProcesso=" + processoId + "&idFiscalizacaoSetor=" + fiscalizacaoId + "');}";
        }

        protected void rblSituacao_Init(object sender, EventArgs e)
        {
            (sender as ASPxRadioButtonList).SelectedIndex = EhCoordenador() ? 0 : 1;
        }

        protected void gvFiscalizacao_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName.Equals("ProntoParaCampo"))
            {
                var pronto = e.GetListSourceFieldValue("PRONTO_PARA_CAMPO");
                e.Value = !String.IsNullOrEmpty(pronto.ToString()) && Convert.ToInt32(pronto).Equals(1) ? true : false;
            }

            if (e.Column.FieldName.Equals("BAIRRO"))
            {
                var endereco = Singleton<ViEnderecoBLL>.Instance.RetornaEnderecoPorIdProcesso(Convert.ToInt32(e.GetListSourceFieldValue("ID_PROCESSO")));

                e.Value = endereco != null ? endereco.Bairro : "";
            }

            if (e.Column.FieldName.Equals("NUMERO"))
            {
                var endereco = Singleton<ViEnderecoBLL>.Instance.RetornaEnderecoPorIdProcesso(Convert.ToInt32(e.GetListSourceFieldValue("ID_PROCESSO")));

                e.Value = endereco != null ? endereco.Numero : "";
            }

            if (e.Column.FieldName.Equals("ENDERECO"))
            {
                var endereco = Singleton<ViEnderecoBLL>.Instance.RetornaEnderecoPorIdProcesso(Convert.ToInt32(e.GetListSourceFieldValue("ID_PROCESSO")));

                e.Value = endereco != null ? endereco.Endereco : "";
            }


        }

        protected void btnImprimirCapa_Click(object sender, EventArgs e)
        {
            var idsProcesso = gvFiscalizacao.GetSelectedFieldValues("ID_PROCESSO");
            if (!idsProcesso.Any()) return;

            var processos = new List<ProcessoCDL>();
            foreach (var item in idsProcesso)
                processos.Add(Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(item)));

            var report = new MultCapaProcesso();
            report.Processos = processos;
            report.GerarRelatorio();

            var mem = new MemoryStream();
            report.ExportToPdf(mem);
            byte[] bytes = mem.ToArray();
            mem.Flush();
            mem.Close();

            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Capa do processo.pdf");
            Response.AddHeader("Content-Length", bytes.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(bytes);

        }
    }
}